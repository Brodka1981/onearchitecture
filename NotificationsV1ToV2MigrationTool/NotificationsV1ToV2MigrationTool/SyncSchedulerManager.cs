using MongoDB.Driver;
using System;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Threading;
using static NotificationsV1ToV2MigrationTool.ConsoleLogging;

namespace NotificationsV1ToV2MigrationTool
{
    sealed class SyncSchedulerManager
    {
        const int TimeOutInSecondsBetweenPollingSyncStatus = 10;
        const int MaxNrOfPollingLoops = 3;
        const string SchedulerName = "NOTIFICATIONSV2_MONGODB_SYNC";

        readonly ArubaMessageBrokerEntities _msgBrokerContext;
        readonly IMongoCollection<DataSyncOperationBaseV2> _dataSyncOpCollection;
        bool _initialSchedulerStatus;
        int _schedulerId;

        public SyncSchedulerManager(ArubaMessageBrokerEntities msgBrokerContext,
            IMongoCollection<DataSyncOperationBaseV2> dataSyncOpCollection)
        {
            _msgBrokerContext = msgBrokerContext;
            _dataSyncOpCollection = dataSyncOpCollection;
        }

        public OperationResult SuspendSync()
        {
            //salvo lo stato iniziale dello scheduler
            var schedulerRecord = GetSchedulerRecord();
            _schedulerId = schedulerRecord.SchedulerID;
            _initialSchedulerStatus = schedulerRecord.Enabled;            
            //disabilito lo scheduler
            SetSchedulerEnabledStatus(false);
            //attendo finchè lo scheduler non è effettivamente fermo.
            //per es. se stava già girando devo attendere la fine
            var pollingLoopsCount = 0;
            while (GetSchedulerRecord().Enabled || IsDataSyncInProgressInMongoDB())
            {
                pollingLoopsCount++;
                if (pollingLoopsCount > MaxNrOfPollingLoops)
                    return OperationResult.Ko("Superato nr di iterazioni.");

                Warn("Lo scheduler di sync SQL->MongoDB è ancora attivo. " +
                    $"Attendo { TimeOutInSecondsBetweenPollingSyncStatus } secondi e ricontrollo...");
                Thread.Sleep(TimeSpan.FromSeconds(TimeOutInSecondsBetweenPollingSyncStatus));
            }

            return OperationResult.Ok();
        }

        public void RestoreSync()
        {
            // lo scheduler era già spento, non c'è bisogno di ripristinarlo
            if (!_initialSchedulerStatus)
                return;

            SetSchedulerEnabledStatus(_initialSchedulerStatus);
        }

        private Scheduler GetSchedulerRecord()
        {
            var record = _msgBrokerContext.Schedulers.Single(s => s.Name == SchedulerName);
            //devo essere sicuro che il record non sia la versione nella cache di EF
            _msgBrokerContext.Entry(record).Reload();
            return record;
        }

        private bool IsDataSyncInProgressInMongoDB()
        {
            var dataSyncDocument = _dataSyncOpCollection.AsQueryable().SingleOrDefault();
            return dataSyncDocument == null ? false : dataSyncDocument.Status != DataSyncStatusesV2.Ready;
        }

        private void SetSchedulerEnabledStatus(bool isEnabled)
        {
            var record = GetSchedulerRecord();
            record.Enabled = isEnabled;
            _msgBrokerContext.SaveChanges();
        }
    }
}
