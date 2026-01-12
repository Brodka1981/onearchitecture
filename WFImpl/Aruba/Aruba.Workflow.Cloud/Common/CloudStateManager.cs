using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using System;

namespace Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel
{
    public sealed class CloudStateManager : IDisposable
    {
        COMM_ReadModelInterface _readIntf;
        COMM_ModelInterface _writeIntf;
        CloudState _state;
        string _key;
        bool _isDisposed;

        public DateTime? LastSyncedDate
        {
            get
            {
                return _state.LastSyncedDate;
            }
        }

        private CloudStateManager(string key)
        {
            _isDisposed = false;
            _key = key;
            _readIntf = new COMM_ReadModelInterface(null);
            _writeIntf = new COMM_ModelInterface(null);
            _state = _readIntf.GetCloudState(key);
        }

        public static CloudStateManager BeginWork(string key, int? messageId, bool forceRun = false)
        {
            var csm = new CloudStateManager(key);
            if (csm._state.IsRunning && !forceRun)
                throw new Exception("Operation is already running");

            csm._state.IsRunning = true;
            csm._state.HasErrors = false;
            csm._state.ErrorMessage = null;
            csm._state.MessageBrokerMessageId = messageId;
            csm.SaveCurrentState();

            return csm;
        }

        private void SaveCurrentState()
        {
            _writeIntf.SaveCloudState(_key, _state);
        }

        public void SetError(AggregateException aggregateException)
        {
            SetError(aggregateException.ToString());
        }

        public void SetError(Exception ex)
        {
            SetError(ex.ToString());
        }

        public void SetError(string errorMessage)
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(CloudStateManager));

            _state.HasErrors = true;
            _state.ErrorMessage = errorMessage;
            SaveCurrentState();
        }

        public void SetInfoMessage(string infoMessage)
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(CloudStateManager));

            _state.InfoMessage = infoMessage;
            SaveCurrentState();
        }

        public void UpdateLastSyncDate(DateTime date)
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(CloudStateManager));

            _state.LastSyncedDate = date;
            SaveCurrentState();
        }

        public void Dispose()
        {
            try
            {
                _state.IsRunning = false;
                SaveCurrentState();
            }
            catch
            {

            }

            _readIntf = null;
            _writeIntf = null;
            _isDisposed = true;
        }
    }
}
