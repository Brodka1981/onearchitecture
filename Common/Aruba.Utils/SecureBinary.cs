using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace Aruba
{
    public class SecureBinary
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

        public SecureBinary()
        {   
        }

        public SecureBinary(byte[] value)
            : this()
        {            
            SecureData = value;
        }

        public SecureBinary(byte[] value, bool isCrypted)
           : this()
        {
            IsCrypted = isCrypted;
            SecureData = value;
        }

        private byte[] _secureData;
        public byte[] SecureData
        {
            get
            {
                return _secureData;
            }
            set
            {
                SetValue(value);
            }
        }

        public void SetValue(byte[] value)
        {
            InitKey();

            if (value == null)
            {
                _secureData = null;
            }
            else if (value.Length == 0)
            {
                _secureData = null;
            }
            else if (IsKeyInitialized && !IsCrypted)
            {
                _secureData = DESCryptoExtensions.EncryptBytes(value, CryptoKey);
                IsCrypted = true;
            }
            else
            {
                _secureData = value;
            }
        }

        public byte[] GetClearValue()
        {
            InitKey();

            if (_secureData == null)
                return null;
            else if (_secureData.Length == 0)
                return null;
            else if (IsKeyInitialized && IsCrypted)
                return DESCryptoExtensions.DecryptBytes(_secureData, CryptoKey);
            else
                return _secureData;
        }                
    }
}
