using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Aruba.Voucher.Infrastructure;
using Aruba.Voucher.Domain;

namespace Aruba.Voucher.Domain
{
    public partial class VoucherService
    {
        private readonly IVoucherRepository voucherRepository;
        //private readonly IProductTypeRepository productTypeRepository;
        //private readonly ILoginRepository loginRepository;

        public VoucherService(IVoucherRepository voucherRepository)
        { 
            this.voucherRepository = voucherRepository;
            //this.productTypeRepository = productTypeRepository;
            //this.loginRepository = loginRepository;
        }
    }
}