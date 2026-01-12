using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class VDSOpenStackPendingProvisioning
    {
        public int PendingVDSOpenStackProvisioningId { get; set; }
        public VDSOpenStackPendingProvisioningType ProvisioningType { get; set; }

        public int? OrderId { get; set; }
        public int ServerId { get; set; }
        public string ServerName { get; set; }
        public string Secret { get; set; }
        public int? IDLogin { get; set; }
        public string ArubaLogin { get; set; }

        public List<ArubaProduct> ArubaProducts { get; set; }

        public int? JobId { get; set; }

        public int? CloudServerId { get; set; }

        public string Email { get; set; }

        public string CloudBackupUrl { get; set; }

        public string CloudBackupUsername { get; set; }

        public enum ProductType
        {
            None = 0,
            Server = 1,
            OS = 2,
            DBLicense = 3,
            CloudBackup = 4
        }

        public class ArubaProduct
        {
            public int ItemId { get; set; }

            public string ProductCode { get; set; }

            public int CategoryId { get; set; }

            public int SubCategoryId { get; set; }

            public bool Evaso { get; set; }

            public bool Rinnovo { get; set; }

            public ProductType ProductType
            {

                get
                {

                    if (CategoryId == 35 && SubCategoryId == 139)
                    {
                        return ProductType.Server;
                    }
                    else if (CategoryId == 12 && SubCategoryId == 22)
                    {
                        return ProductType.OS;
                    }
                    else if (CategoryId == 12 && SubCategoryId == 30)
                    {
                        return ProductType.DBLicense;
                    }
                    else if (CategoryId == 35 && SubCategoryId == 131) {
                        return ProductType.CloudBackup;
                    }

                    return ProductType.None;
                }
            }
        }
    }
}
