using Aruba.DAL.Common;
using System;
using System.Data.Entity.Core.EntityClient;

namespace Aruba.Procedure_Interne.DAL
{
    public class ArubaProcedure_InterneDAL : DalBase
    {
        #region Fields

        private string arubaProcedure_InterneContextConnectionString;
        private Lazy<Procedure_InterneEntities> arubaProcedure_InterneContext;

        #endregion Fields

        #region Properties

        private Procedure_InterneEntities ArubaProcedure_InterneEntitiesFactory()
        {
            return new Procedure_InterneEntities(arubaProcedure_InterneContextConnectionString);
        }

        public Procedure_InterneEntities ArubaProcedure_InterneContext
        {
            get { return arubaProcedure_InterneContext.Value; }
        }



        #endregion Properties

        public ArubaProcedure_InterneDAL()
            : base("ArubaProcedure_Interne")
        {
            var managementContextConnStrBuilder = new EntityConnectionStringBuilder()
            {
                ProviderConnectionString = ConnectionString,
                Provider = ProviderName,
                Metadata = Procedure_InterneEntities.Metadata
            };

            arubaProcedure_InterneContextConnectionString = managementContextConnStrBuilder.ToString();
            arubaProcedure_InterneContext = new Lazy<Procedure_InterneEntities>(ArubaProcedure_InterneEntitiesFactory);

        }

    }
}
