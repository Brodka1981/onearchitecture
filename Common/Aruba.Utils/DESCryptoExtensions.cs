using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Aruba
{
    public static class DESCryptoExtensions
    {        
        private static readonly byte[] SALT = new byte[] { 0x26, 0xdc, 0xff, 0x00, 0xad, 0xed, 0x7a, 0xee, 0xc5, 0xfe, 0x07, 0xaf, 0x4d, 0x08, 0x22, 0x3c };

        private static string GetDefaultCryptoKey()
        {
            RegistryKey registryKey = null;

            try {
                registryKey = Registry.LocalMachine.OpenSubKey(@"Software\Aruba\OneArchitecture\TheKeys");

                if (registryKey == null)
                    registryKey = Registry.LocalMachine.OpenSubKey(@"Software\Wow6432Node\Aruba\OneArchitecture\TheKeys");

                if (registryKey == null)
                    throw new InvalidOperationException("Cannot find registry key [HKEY_LOCALMACHINE]/[Software]/[Aruba]/[OneArchitecture]/[TheKeys]");

            
                string pwd = (string)registryKey.GetValue("Key1");

                if (pwd.Length < 10)
                    throw new InvalidOperationException("Registry key [HKEY_LOCALMACHINE]/[Software]/[Aruba]/[OneArchitecture]/[TheKeys] contains a Key that is too short (min 10 chars)");
                
                return pwd;
            }
            finally
            {
                if(registryKey != null)
                    registryKey.Dispose();
            }
        }

        public static string Encrypt(this string originalString, string cryptKey)
        {
            if (string.IsNullOrEmpty(originalString))
            {
                return string.Empty;
            }
            
            var key = cryptKey;

            // Encrypt the string to an array of bytes. 
            return Convert.ToBase64String(EncryptStringToBytes(originalString, key));
        }

        public static string Encrypt(this string originalString)
        {
            var defaultCryptoKey = GetDefaultCryptoKey();
            return originalString.Encrypt(defaultCryptoKey);
        }
        
        public static string Decrypt(this string encryptedString)
        {
            var defaultCryptoKey = GetDefaultCryptoKey();
            return encryptedString.Decrypt(defaultCryptoKey);
        }

        ///// <summary>
        ///// Same as Decript, Method introduced to disambiguate the homonymous method present in Aruba.WebApi.ClientLegacy
        ///// </summary>
        //public static string Decrypt2(this string encryptedString)
        //{
        //    return Decrypt(encryptedString);
        //}

        public static string Decrypt(this string encryptedString, string cryptKey)
        {
            if (string.IsNullOrEmpty(encryptedString))
            {
                return "";
            }

            var key = cryptKey;

            try
            {
                var encryptedBytes = Convert.FromBase64String(encryptedString);
                using (var myRijndael = Rijndael.Create())
                {                  
                    // Decrypt the bytes to a string. 
                    return DecryptStringFromBytes(encryptedBytes, key);
                }
            }
            catch
            {
                //TOTO Mancini: mantenuta la compatibilità con DES             
            }           

			byte[] passsKey = ASCIIEncoding.ASCII.GetBytes(key);
            using (var cryptoProvider = new DESCryptoServiceProvider())
            {
                using (var memoryStream = new MemoryStream(Convert.FromBase64String(encryptedString)))
                {
                    using (var cryptoStream = new CryptoStream(memoryStream, cryptoProvider.CreateDecryptor(passsKey, passsKey), CryptoStreamMode.Read))
                    {
                        var reader = new StreamReader(cryptoStream);
                        return reader.ReadToEnd();
                    }
                }
            }
        }
               
        static byte[] EncryptStringToBytes(string plainText, string key)
        {
            // Check arguments. 
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("plainText");
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException("key");          
            byte[] encrypted;
            // Create an Rijndael object 
            // with the specified key and IV. 
            using (Rijndael rijAlg = Rijndael.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, SALT);
                rijAlg.Key = pdb.GetBytes(32);
                rijAlg.IV = pdb.GetBytes(16);

                // Create a decrytor to perform the stream transform.
                ICryptoTransform encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for encryption. 
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            // Return the encrypted bytes from the memory stream. 
            return encrypted;
        }
        
        static string DecryptStringFromBytes(byte[] cipherText, string key)
        {
            // Check arguments. 
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException("key");           

            // Declare the string used to hold 
            // the decrypted text. 
            string plaintext = null;

            // Create an Rijndael object 
            // with the specified key and IV. 
            using (Rijndael rijAlg = Rijndael.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, SALT);
                rijAlg.Key = pdb.GetBytes(32);
                rijAlg.IV = pdb.GetBytes(16);

                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for decryption. 
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {

                            // Read the decrypted bytes from the decrypting stream 
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }

            return plaintext;
        }
        
        public static string SHA512Crypt(string textToEncrypt, string salt)
        {           
            string pwdAndSalt = String.Concat(salt, textToEncrypt);
            UTF8Encoding encoder = new UTF8Encoding();
            SHA512Managed sha512hasher = new SHA512Managed();
            byte[] hashedDataBytes = sha512hasher.ComputeHash(encoder.GetBytes(pwdAndSalt));
            return byteArrayToString(hashedDataBytes);
            
        }

        private static string byteArrayToString(byte[] inputArray)
        {
            StringBuilder output = new StringBuilder("");
            for (int i = 0; i < inputArray.Length; i++)
            {
                output.Append(inputArray[i].ToString("X2"));
            }
            return output.ToString();
        }
        
        public static byte[] EncryptBytes(this byte[] originalArray, string key)
        {
            // Check arguments. 
            if (originalArray == null || originalArray.Length <= 0)
                throw new ArgumentNullException("originalArray");
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException("key");
            byte[] encrypted;
            // Create an Rijndael object 
            // with the specified key and IV. 
            using (Rijndael rijAlg = Rijndael.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, SALT);
                rijAlg.Key = pdb.GetBytes(32);
                rijAlg.IV = pdb.GetBytes(16);
                rijAlg.Padding = PaddingMode.Zeros;
                // Create a decrytor to perform the stream transform.
                ICryptoTransform encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for encryption. 
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        csEncrypt.Write(originalArray, 0, originalArray.Length);
                        csEncrypt.Close();
                        encrypted = msEncrypt.ToArray();                        
                    }
                }
            }

            // Return the encrypted bytes from the memory stream. 
            return encrypted;
        }
        public static byte[] DecryptBytes(this byte[] cipherText, string key)
        {
            // Check arguments. 
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException("key");

            byte[] copyArray = new byte[cipherText.Length];
            Buffer.BlockCopy(cipherText, 0, copyArray, 0, cipherText.Length);
            // Declare the string used to hold 
            // the decrypted text. 
            byte[] originalArray = null;

            // Create an Rijndael object 
            // with the specified key and IV. 
            using (Rijndael rijAlg = Rijndael.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, SALT);
                rijAlg.Key = pdb.GetBytes(32);
                rijAlg.IV = pdb.GetBytes(16);
                rijAlg.Padding = PaddingMode.Zeros;
                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for decryption. 
                using (MemoryStream msDecrypt = new MemoryStream(copyArray))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        csDecrypt.Read(copyArray, 0, copyArray.Length);
                        csDecrypt.Close();
                    }
                    originalArray = msDecrypt.ToArray();
                }
            }

            return originalArray;
        }
    }
}
