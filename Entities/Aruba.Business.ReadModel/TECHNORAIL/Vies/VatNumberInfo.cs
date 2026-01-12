using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class VatNumberInfo
    {
        private ValidationVatNumberVIES _ValidationVatNumberVIES;
        public string VatNumber { get; set; }
        public bool IsValid { get; private set; }
        public bool SetByOperator { get; private set; }
        public ValidationVatNumberVIES ValidationVatNumberVIES
        {
            get { return _ValidationVatNumberVIES; } 
            set {
                _ValidationVatNumberVIES = value;
                if (_ValidationVatNumberVIES.State == ValidationVatNumberVIESState.Valid)
                    IsValid = true;
                if (_ValidationVatNumberVIES.LastChangeOperator != null)
                    SetByOperator = true;
            } 
        }
    }
}
