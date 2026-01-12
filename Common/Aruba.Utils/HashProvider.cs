using System;
using System.Security.Cryptography;
using System.Text;

namespace Aruba
{
    public static class HashProvider
    {
        public static string GenerateSHA256Hash(string source)
        {
            using (var alg = SHA256.Create())
            {
                return GenerateHash(source, alg);
            }
        }

        public static string GenerateSHA256Hash(byte[] source)
        {
            using (var alg = SHA256.Create())
            {
                return GenerateHash(source, alg);
            }
        }

        public static string GenerateMD5Hash(string source)
        {
            using (var alg = MD5.Create())
            {
                return GenerateHash(source, alg);
            }
        }


        private static string GenerateHash(string source, HashAlgorithm algorithm)
        {
            byte[] bytes = algorithm.ComputeHash(Encoding.UTF8.GetBytes(source));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();                        
        }

        private static string GenerateHash(byte[] source, HashAlgorithm algorithm)
        {
            byte[] bytes = algorithm.ComputeHash(source);
            return Convert.ToBase64String(bytes);            
        }
    }
}
