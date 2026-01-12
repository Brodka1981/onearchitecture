using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerAutoMigrateProduct
    {        
        public string OldProductCodeToMigrate { get; set; }
        public int OldArticleIdToMigrate { get; set; }
        public int IdServerScheda { get; set; }
        public ServerDetailsInfoElement NewServerDetailsInfoElement { get; set; }

    }
}