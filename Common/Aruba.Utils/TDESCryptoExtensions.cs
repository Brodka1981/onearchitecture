using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Aruba
{
    public class TDESCryptoExtensions : IDisposable
    {
        private readonly SymmetricAlgorithm _cryptoProvider;
        private readonly Encoding _encoding;

        public TDESCryptoExtensions(SymmetricAlgorithm symmetricAlgorithm, string key, string iv, Encoding encoding)
        {
            _cryptoProvider = symmetricAlgorithm;
            _cryptoProvider.Key = CryptoUtils.GetBytes(key);
            _cryptoProvider.IV = CryptoUtils.GetBytes(iv);
            _cryptoProvider.Mode = CipherMode.CBC;
            _cryptoProvider.Padding = PaddingMode.PKCS7;
            _encoding = encoding;
        }

        public TDESCryptoExtensions(SymmetricAlgorithm symmetricAlgorithm, string key, string iv)
            : this(symmetricAlgorithm, key, iv, Encoding.Default)
        { }

        public TDESCryptoExtensions(string key, string iv)
            : this(new TripleDESCryptoServiceProvider(), key, iv, Encoding.Default)
        { }

        public byte[] Encrypt(byte[] inputArray)
        {
            return Transform(inputArray, _cryptoProvider.CreateEncryptor());
        }

        public byte[] Decrypt(byte[] inputArray)
        {
            return Transform(inputArray, _cryptoProvider.CreateDecryptor());
        }

        public string Encrypt(string value)
        {
            var inputBytes = _encoding.GetBytes(value);
            var output = Encrypt(inputBytes);
            return Convert.ToBase64String(output);
        }

        public string Decrypt(string value)
        {
            var inputBytes = Convert.FromBase64String(value);
            var decrypt = Decrypt(inputBytes);
            var result = _encoding.GetString(decrypt);
            return result;
        }

        private static byte[] Transform(byte[] inputArray, ICryptoTransform transform)
        {
            byte[] result;
            using (var stream = new MemoryStream())
            {
                using (var encryptStream = new CryptoStream(stream, transform, CryptoStreamMode.Write))
                {
                    encryptStream.Write(inputArray, 0, (Int32)inputArray.Length);
                    encryptStream.FlushFinalBlock();
                    stream.Position = 0;
                    result = new Byte[(Int32)stream.Length];
                    stream.Read(result, 0, (Int32)result.Length);
                }
            }
            return result;
        }

        public void Dispose()
        {
            if (_cryptoProvider != null)
            {
                _cryptoProvider.Dispose();
            }
        }
    }

    public class CryptoUtils
    {
        public static Byte[] GetBytes(string hexString)
        {
            String newString = String.Empty;
            char c;
            for (Int32 i = 0; i < hexString.Length; i++)
            {
                c = hexString[i];
                if (IsHexDigit(c))
                    newString += c;
            }
            if (newString.Length % 2 != 0)
            {
                newString = newString.Substring(0, newString.Length - 1);
            }

            Int32 byteLength = newString.Length / 2;
            Byte[] bytes = new Byte[byteLength];
            String hex;
            Int32 j = 0;
            for (Int32 i = 0; i < bytes.Length; i++)
            {
                hex = new String(new Char[] { newString[j], newString[j + 1] });
                bytes[i] = HexToByte(hex);
                j = j + 2;
            }
            return bytes;
        }

        public static bool IsHexDigit(Char c)
        {
            Int32 numChar;
            Int32 numA = Convert.ToInt32('A');
            Int32 num1 = Convert.ToInt32('0');
            c = Char.ToUpper(c);
            numChar = Convert.ToInt32(c);
            if (numChar >= numA && numChar < (numA + 6))
                return true;
            if (numChar >= num1 && numChar < (num1 + 10))
                return true;
            return false;
        }

        private static byte HexToByte(String hex)
        {
            if ((hex.Length > 2) || (hex.Length <= 0))
                throw new ArgumentException("hex must be 1 or 2 characters in length");
            var newByte = Byte.Parse(hex, System.Globalization.NumberStyles.HexNumber);
            return newByte;
        }
    }
}
