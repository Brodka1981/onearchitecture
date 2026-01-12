using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class LegacyCryptoExtension
    {

        public static string Hosting_Encrypt(string data, string key)
        {
            int Ora = 0;
            int Dato, Seguito, PasW1;
            string a = "";
            for (int Crypti = 1; Crypti <= data.Length; Crypti++)
            {
                Dato = (int)Encoding.ASCII.GetBytes(data.Substring(Crypti - 1, 1))[0];
                Ora = Ora + 1;
                if (key.Length < Ora) Ora = 1;
                PasW1 = (int)Encoding.ASCII.GetBytes(key.Substring(Ora - 1, 1))[0];
                Seguito = Dato * PasW1;
                a = a + "," + Seguito;
            }
            return a;
        }
    }
}
