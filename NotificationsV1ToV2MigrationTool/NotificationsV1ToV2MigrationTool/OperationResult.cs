namespace NotificationsV1ToV2MigrationTool
{
    sealed class OperationResult
    {
        public bool IsSuccessful { get; private set; }
        public string Message { get; private set; }

        private OperationResult()
        { }

        public static OperationResult Ok(string infoMessage = null)
        {
            return new OperationResult() { IsSuccessful = true, Message = infoMessage };
        }

        public static OperationResult Ko(string errorMessage = null)
        {
            return new OperationResult() { IsSuccessful = false, Message = errorMessage };
        }
    }   
}
