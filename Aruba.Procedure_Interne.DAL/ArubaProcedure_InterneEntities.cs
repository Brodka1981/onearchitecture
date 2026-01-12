using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Aruba.Procedure_Interne.DAL
{
    public partial class Procedure_InterneEntities
    {
        public const string Metadata = "res://*/ArubaProcedure_InterneModel.csdl|res://*/ArubaProcedure_InterneModel.ssdl|res://*/ArubaProcedure_InterneModel.msl";

        public Procedure_InterneEntities(string connectionString)
            : base(connectionString)
        {
            
        }
    }
}
