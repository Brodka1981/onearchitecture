using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Aruba.Business.DTO
{
    public class PasswordResetDetailsSecure
    {
        SecureString ss = new SecureString();
        //private string _RequestToken;
        private string _NewPassword;

        public string RequestToken {get;set;}
        
               

        public string NewPassword
        {
            get
            {
                _NewPassword = ss.GetClearTextValue();
                return _NewPassword;
            }
            set
            {
                ss.SetClearTextValue(value);
                _NewPassword = ss.SecureData;
            }
        }
       
    }
       
    
}
