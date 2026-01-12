using Aruba.MessageBrokerSystem.Entities;
using Confluent.Kafka;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading;

namespace Aruba.Workflow.WebApi.ArubaCoreSso
{
    public class UserMigrationResultListener : IDisposable
    {
        private static readonly string KafkaUrl = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.Kafka.Url"];
        private static readonly string KafkaSslCaPem = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.Kafka.SslCaPem"];
        private static readonly string KafkaSslCertificatePem = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.Kafka.SslCertificatePem"];
        private static readonly string KafkaSslKeyPem = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.Kafka.SslKeyPem"];
        private static readonly string KafkaStatusTopic = ConfigurationManager.AppSettings["ArubaCoreSso.UserMigration.Kafka.StatusTopic"];

        private IConsumer<Ignore, string> consumer;
        private CancellationTokenSource ctsForFatalError = new CancellationTokenSource();
        private Error consumerFatalError;

        private bool isInitialized;
        private Exception initializationError;
        private readonly List<string> connectionLog = new List<string>();

        public static UserMigrationResultListener Initialize(string listenerId, CancellationToken cancellationToken)
        {
            var listener = new UserMigrationResultListener();
            listener.InitializeConsumer(listenerId, cancellationToken);

            if (cancellationToken.IsCancellationRequested)
            {
                listener.EnsureInitialized();
                throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_MIGRATION_CONSUMERINITTIMEOUTEXCEEDED);
            }

            return listener;
        }

        private UserMigrationResultListener()
        {
        }

        private void InitializeConsumer(string listenerId, CancellationToken cancellationToken)
        {
            var ctsForInit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, ctsForFatalError.Token);

            var config = new ConsumerConfig()
            {
                BootstrapServers = KafkaUrl,
                GroupId = $"OneArchitecture.AcuSso.{listenerId}",
                SecurityProtocol = SecurityProtocol.Ssl,
                SslCaPem = KafkaSslCaPem,
                SslCertificatePem = KafkaSslCertificatePem,
                SslKeyPem = KafkaSslKeyPem
            };

            var consumerBuilder = new ConsumerBuilder<Ignore, string>(config);
            consumerBuilder.SetErrorHandler(OnConsumerError);
            consumerBuilder.SetPartitionsAssignedHandler((consumer, partitions) => ctsForInit.Cancel());

            try
            {
                connectionLog.Add("Init/Build/begin");
                consumer = consumerBuilder.Build();
                connectionLog.Add("Init/Build/end");

                connectionLog.Add("Init/Subscribe/begin");
                consumer.Subscribe(KafkaStatusTopic);
                connectionLog.Add("Init/Subscribe/end");

                connectionLog.Add("Init/Consume/begin");
                consumer.Consume(ctsForInit.Token);
                connectionLog.Add("Init/Consume/end");
            }
            catch (OperationCanceledException)
            {
                if (consumerFatalError != null)
                {
                    initializationError = new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_MIGRATION_CONSUMERINITFATALERROR.AddPar(consumerFatalError.Code, consumerFatalError.Reason));
                    return;
                }
                else if (cancellationToken.IsCancellationRequested)
                {
                    initializationError = new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_MIGRATION_CONSUMERINITTIMEOUTEXCEEDED.AddPar(string.Join(" ||| ", connectionLog)));
                    return;
                }
            }
            catch (Exception ex)
            {
                initializationError = new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_MIGRATION_CONSUMERINITGENERICERROR, ex);
                return;
            }

            isInitialized = true;
        }

        private void OnConsumerError(IConsumer<Ignore, string> consumer, Error error)
        {
            if (error.IsFatal)
            {
                consumerFatalError = error;
                ctsForFatalError.Cancel();
            }
            else
            {
                connectionLog.Add($"{error.Reason} ({error.Code})");
            }
        }

        public void EnsureInitialized()
        {
            if (!isInitialized)
            {
                throw initializationError;
            }
        }

        public void WaitForCompletion(string login, CancellationToken cancellationToken)
        {
            EnsureInitialized();

            var ctsForConsume = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, ctsForFatalError.Token);

            try
            {
                while (!ctsForConsume.IsCancellationRequested)
                {
                    var message = consumer.Consume(ctsForConsume.Token);
                    var result = UserMigrationResult.Parse(message?.Message?.Value);

                    if (result?.LoginAruba == login)
                    {
                        if (!result.IsMigrationSuccess())
                        {
                            throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_MIGRATION_RESULTNOTSUCCESSFUL.AddPar(JsonConvert.SerializeObject(result)));
                        }

                        return;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                if (consumerFatalError != null)
                {
                    throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_MIGRATION_CONSUMERFATALERROR.AddPar(consumerFatalError.Code, consumerFatalError.Reason));
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_MIGRATION_CONSUMERGENERICERROR, ex);
            }

            throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_MIGRATION_RESULTTIMEOUTEXCEEDED);
        }

        public void Dispose()
        {
            try
            {
                consumer?.Close();
            }
            catch
            {
            }

            consumer?.Dispose();
        }
    }
}