using Aruba.Business.ReadModel.REDIRECT;
using Aruba.Interfaces.Common;
using Aruba.Redirect.DAL;

namespace Aruba.Interfaces.Model
{
    public class REDIRECT_ModelInterface : ModelInterfaceBase
    {
        private readonly ArubaRedirectDAL dal = new ArubaRedirectDAL();
        private System.Data.Entity.DbContextTransaction _transaction;

        public REDIRECT_ModelInterface(UserContext userContext) : base(userContext)
        { }

        public void BeginTransaction()
        {
            _transaction = dal.RedirectContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void BeginTransaction(System.Data.IsolationLevel isolationLevel)
        {
            _transaction = dal.RedirectContext.Database.BeginTransaction(isolationLevel);
        }

        public void RollbackTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Rollback();
                _transaction.Dispose();
                _transaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Commit();
                _transaction.Dispose();
                _transaction = null;
            }
        }

        public int SetDomainRedirect(DomainRedirection domainRedirection)
        {
            var result = dal.RedirectContext.USP_SetHostDomain(domainRedirection.DomainName, domainRedirection.DestinationUrl, domainRedirection.Protocol, domainRedirection.RedirectType);
            return result;
        }
    }
}
