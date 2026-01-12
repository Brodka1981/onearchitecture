using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace Aruba
{
    public class SecureString
    {
        private string CryptoKey;
        
        private bool IsKeyInitialized { get; set; }

        public bool IsCrypted { get; set; }

        private void InitKey()
        {
            if (!string.IsNullOrEmpty(CryptoKey))
                return;

            RegistryKey registryKey = null;
            IsKeyInitialized = false;

            try
            {
                try
                {
                    registryKey = Registry.LocalMachine.OpenSubKey(@"Software\Aruba\OneArchitecture\TheKeys");
                }
                catch (Exception) { }

                if (registryKey == null)
                {
                    try
                    {
                        registryKey = Registry.LocalMachine.OpenSubKey(@"Software\Wow6432Node\Aruba\OneArchitecture\TheKeys");
                    }
                    catch (Exception) { }

                }

                if (registryKey == null)
                {
                    return;
                }
                
                string key = (string)registryKey.GetValue("Key1");

                if (key.Length < 10)
                {
                    return;
                }

                CryptoKey = key;
                IsKeyInitialized = true;
            }
            finally
            {
                if (registryKey != null)
                    registryKey.Dispose();
            }

        }

        public SecureString()
        {   
        }

        public SecureString(string value)
            : this()
        {
            SecureData = value;
        }

        public SecureString(string value, bool isCrypted)
            : this()
        {
            IsCrypted = isCrypted;
            SecureData = value;
        }

        private string _secureData;
        public string SecureData
        {
            get
            {
                return _secureData;
            }
            set
            {
                SetClearTextValue(value);
            }
        }

        public void SetClearTextValue(string value)
        {
            InitKey();

            if (value == null)
            {
                _secureData = null;
            }
            else if (value == "")
            {
                _secureData = "";
            }
            else if (IsKeyInitialized && !IsCrypted)
            {
                _secureData = DESCryptoExtensions.Encrypt(value, CryptoKey);
                IsCrypted = true;
            }
            else
            {
                _secureData = value;
            }
        }

        public string GetClearTextValue()
        {
            InitKey();

            if (_secureData == null)
                return null;
            else if (_secureData == "")
                return "";
            else if (IsKeyInitialized && IsCrypted)
                return DESCryptoExtensions.Decrypt(_secureData, CryptoKey);
            else
                return _secureData;
        }

        public override string ToString()
        {
            return SecureData;
        }
    }
}
