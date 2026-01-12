using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class TripleDESCryptoExtensions
    {
        private string _key;
        public TripleDESCryptoExtensions(string key)
        {
            _key = key;
        }

        public string Decrypt(string value)
        {
            string ValoreInChiaro = "";
            if (value.Length > 0 || _key.Length > 0)
            {
                try
                {
                    byte[] VettoreChiavi;
                    // string appo = System.Web.HttpUtility.UrlDecode(_ValoreCodificato);
                    // byte[] toDecryptArray = Convert.FromBase64String(appo);
                    byte[] VettoreDaDecriptare = Convert.FromBase64String(value);
                    VettoreChiavi = UTF8Encoding.UTF8.GetBytes(_key);
                    using (TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider())
                    {
                        tdes.Key = VettoreChiavi;
                        tdes.Mode = CipherMode.ECB;
                        tdes.Padding = PaddingMode.PKCS7;
                        ICryptoTransform cTransform = tdes.CreateDecryptor();
                        byte[] VettoreRisultati = cTransform.TransformFinalBlock(VettoreDaDecriptare, 0, VettoreDaDecriptare.Length);
                        tdes.Clear();
                        ValoreInChiaro = UTF8Encoding.UTF8.GetString(VettoreRisultati);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("DecryptMessage: " + ex.Message);
                }
            }
            else
            {
                throw new Exception("DecryptMessage: Parametri input non validi");
            }
            return ValoreInChiaro;
        }

        public string Encrypt(string value)
        {
            string valoreCodificato = "";
            if (value.Length > 0 || _key.Length > 0)
            {
                try
                {
                    byte[] VettoreChiavi;
                    byte[] VettDaCriptare = UTF8Encoding.UTF8.GetBytes(value);
                    VettoreChiavi = UTF8Encoding.UTF8.GetBytes(_key);
                    using (TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider())
                    {
                        tdes.Key = VettoreChiavi;
                        tdes.Mode = CipherMode.ECB;
                        tdes.Padding = PaddingMode.PKCS7;
                        ICryptoTransform cTransform = tdes.CreateEncryptor();
                        byte[] VettRisultati = cTransform.TransformFinalBlock(VettDaCriptare, 0, VettDaCriptare.Length);
                        tdes.Clear();
                        valoreCodificato = Convert.ToBase64String(VettRisultati, 0, VettRisultati.Length);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("CriptaValore: " + ex.Message);
                }
            }
            else
            {
                throw new Exception("EncryptMessage: Parametri input non validi");
            }
            return valoreCodificato;
        }
    }
}
