using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.ServerConsole
{
    public class QueueStatistic
    {
        public string ConfigQueueName { get; set; }
        public int NumberOfThreadsActive { get; set; }
        public int NumberOfThreadsWorking { get; set; }
        public int NumberOfThreadsStopping { get; set; }

        public int NumberOfMessagesProcessed { get; set; }
        public int NumberOfMessagesProcessedInOk { get; set; }
        public int NumberOfMessagesProcessedInError { get; set; }
        public int NumberOfMessagesProcessedInRetry { get; set; }
        public double NumberOfMessagesProcessedPerSec { get; set; }
        public TimeSpan AverageTimeProcessingMessage { get; set; }

        public QueueStatistic(string configQueueName, int numberOfThreadsActive, int numberOfThreadsWorking, int numberOfThreadsStopping, int numberOfMessagesProcessed, int numberOfMessagesProcessedInOk, int numberOfMessagesProcessedInError, int numberOfMessagesProcessedInRetry, double numberOfMessagesProcessedPerSec, TimeSpan averageTimeProcessingMessage)
        {
            ConfigQueueName = configQueueName;
            NumberOfThreadsActive = numberOfThreadsActive;
            NumberOfThreadsWorking = numberOfThreadsWorking;
            NumberOfThreadsStopping = numberOfThreadsStopping;

            NumberOfMessagesProcessed = numberOfMessagesProcessed;
            NumberOfMessagesProcessedInOk = numberOfMessagesProcessedInOk;
            NumberOfMessagesProcessedInError = numberOfMessagesProcessedInError;
            NumberOfMessagesProcessedInRetry = numberOfMessagesProcessedInRetry;
            NumberOfMessagesProcessedPerSec = numberOfMessagesProcessedPerSec;
            AverageTimeProcessingMessage = averageTimeProcessingMessage;
        }
    }
}
