using Aruba.DAL.Common;
using System;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.Linq;

namespace Aruba.Technorail.DAL
{
    public class ArubaTechnorailDAL : DalBase
    {
        #region Fields
        
        private string arubaTechnorailContextConnectionString;       
        private Lazy<ArubaTechnorailEntities> arubaTechnorailContext;
        
        #endregion Fields

        #region Properties
        
        private ArubaTechnorailEntities ArubaTechnorailEntitiesFactory()
        {
            return new ArubaTechnorailEntities(arubaTechnorailContextConnectionString);
        }
       
        public ArubaTechnorailEntities ArubaTechnorailContext
        {
            get { return arubaTechnorailContext.Value; }
        }
        #endregion Properties

        public ArubaTechnorailDAL() 
            : base("ArubaTechnorail")
        {   
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = ArubaTechnorailEntities.Metadata
            };

            arubaTechnorailContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaTechnorailContext = new Lazy<ArubaTechnorailEntities>(ArubaTechnorailEntitiesFactory);
            
        }
        public bool Is_Swite_Configured(string domainName)
        {
            return this.arubaTechnorailContext.Value.Database.SqlQuery<int?>(
                 @"select top 1 1
                from swite sw
                where sw.NomeDominio like '%.' + @DomainName
                and sw.IsConfigured = 1",
                new SqlParameter("DomainName", domainName)
            )
            .SingleOrDefault()
            .HasValue;
        }

        public string Get_BaseKit_SslCertificateInstallServiceDomainName(string domainName)
        {
            return this.arubaTechnorailContext.Value.Database.SqlQuery<string>(
                 @"select top 1 
					ISNULL((select 'www.' + @DomainName
		                from basekit bk2 
		                where (bk2.Dominio = 'www.' + @DomainName or bk2.Dominio = @DomainName)
		                and bk2.IDDominio = bk.IDDominio 
		                and  bk2.IDStato not in (5 ,10,12, 30)),
	                    @DomainName)
                from basekit bk
                where (bk.Dominio like '%.' + @DomainName or bk.Dominio = @DomainName)
                and bk.IdStato = 2
                and bk.IdArticoloServizio in (1874, 1875)",
                new SqlParameter("DomainName", domainName)
            )
            .SingleOrDefault();
        }
        public string Get_Flazio_SslCertificateInstallServiceDomainName(string domainName)
        {
            return this.arubaTechnorailContext.Value.Database.SqlQuery<string>(
                 @"select top 1 
					ISNULL((select 'www.' + @DomainName
		                from BaseKit bk2 
		                where (bk2.Dominio = 'www.' + @DomainName or bk2.Dominio = @DomainName)
		                and bk2.IDDominio = bk.IDDominio 
		                and  bk2.IDStato not in (5 ,10,12, 30)),
	                    @DomainName)
                from basekit bk
                where (bk.Dominio like '%.' + @DomainName or bk.Dominio = @DomainName)
                and bk.IdStato = 2
                and bk.IdArticoloServizio in (7197, 7198, 7199, 7200)", 

                new SqlParameter("DomainName", domainName)
            )
            .SingleOrDefault();
        }

        public int? Get_IDBaseKit_By_Domain(string domain)
        {
            return this.arubaTechnorailContext.Value.Database.SqlQuery<int?>(
                 @"select IDBaseKit
                from basekit bk
                where bk.Dominio = @Domain",
                new SqlParameter("Domain", domain)
            )
            .SingleOrDefault();
        }

        public bool Has_EPages(string domainName)
        {
            return this.arubaTechnorailContext.Value.Database.SqlQuery<int?>(
                 @"select top 1 1 
                from epages ep
                where ep.DomainName like '%.' + @DomainName
                and ep.IdStato = 2
                and ep.IdArticoloServizio in (1850,1851,1852,1853,1854)",
                new SqlParameter("DomainName", domainName)
            )
            .SingleOrDefault()
            .HasValue;
        }

        public bool Is_DomainBlocked_By_OrderID(int orderID)
        {
            return this.arubaTechnorailContext.Value.Database.SqlQuery<int?>(
                @"select top 1 1
			    from GestioneOrdiniDomini god 
                join GestioneProblemi gp on gp.IDTabServizio = god.IDDominio
			    join problemi p on p.IDProblema = gp.IDProblema
			    where  god.IDOrdine = @OrderID
				    and gp.NomeTabServizio = 'Domini'
				    and p.BloccoServizio in (1,2) -- blocked
				    and gp.DataChiusura is null -- not closed",
                new SqlParameter("OrderID", orderID))
            .SingleOrDefault()
            .HasValue;
        }
    }
}
