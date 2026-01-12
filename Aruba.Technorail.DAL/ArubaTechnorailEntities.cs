using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Technorail.DAL
{
    public partial class ArubaTechnorailEntities
    {
        public const string Metadata = "res://*/ArubaTechnorailModel.csdl|res://*/ArubaTechnorailModel.ssdl|res://*/ArubaTechnorailModel.msl";

        public ArubaTechnorailEntities(string connectionString)
            : base(connectionString)
        { }

    }
}
