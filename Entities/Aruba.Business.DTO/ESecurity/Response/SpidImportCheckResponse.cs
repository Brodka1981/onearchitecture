namespace Aruba.Business.DTO.ESecurity.Response
{
    public class SpidImportCheckResponse
    {
        public bool ExistsLogin { get; set; }
        public bool ExistsSPIDService { get; set; }
        public bool NewOrdersRequirePayments { get; set; }
        public bool RequireNewLogin { get; set; }
        public string AIDPFounded { get; set; }
        public string LoginFounded { get; set; }

        public SpidImportCheckResponse() { }

        public SpidImportCheckResponse(
                        bool existsLogin,
                        bool existsSPIDService,
                        bool newLoginRequire,
                        bool newOrdersRequirePayments,
                        string aidpfound,
                        string loginFounded
            )
        {
            ExistsLogin = existsLogin;
            ExistsSPIDService = existsSPIDService;
            RequireNewLogin = newLoginRequire;
            NewOrdersRequirePayments = newOrdersRequirePayments;
            AIDPFounded = aidpfound;
            LoginFounded = loginFounded;
        }
    }
}
