namespace Aruba.Workflow.Cloud.Common
{
    public enum FPSWebApiEndpointType
    {
        BLACKLIST_CLOUD_INT,
        BLACKLIST_LOGIN_CLOUD
    }

    static class FPSWebApiEndpointTypeExt
    {
        public static string GetInsertOrUpdateEndpointName(this FPSWebApiEndpointType t)
        {
            if (t == FPSWebApiEndpointType.BLACKLIST_CLOUD_INT)
                return "InsertUpdateKnownObjectsBlackListCloud";
            else
                return "InsertUpdateKnownObjectsBlackListAccountCloud";
        }
    }
}
