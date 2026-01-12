using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Internal;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Aruba.ConfigurationManagerSubclasser
{
    public sealed class ConfigSystem : IInternalConfigSystem
    {
        private static IInternalConfigSystem clientConfigSystem;

        private static List<string> AssembliePrefixNamesToSubclass { get; set; }

        private object appsettings;

        private object connectionStrings;

        public static void SubclassConfigurationManager(List<string> assembliePrefixNamesToSubclass)
        {
            AssembliePrefixNamesToSubclass = assembliePrefixNamesToSubclass;

            FieldInfo[] fiStateValues = null;
            Type tInitState = typeof(System.Configuration.ConfigurationManager).GetNestedType("InitState", BindingFlags.NonPublic);

            if (null != tInitState)
            {
                fiStateValues = tInitState.GetFields();
            }

            FieldInfo fiInit = typeof(System.Configuration.ConfigurationManager).GetField("s_initState", BindingFlags.NonPublic | BindingFlags.Static);
            FieldInfo fiSystem = typeof(System.Configuration.ConfigurationManager).GetField("s_configSystem", BindingFlags.NonPublic | BindingFlags.Static);

            if (fiInit != null && fiSystem != null && null != fiStateValues)
            {
                fiInit.SetValue(null, fiStateValues[1].GetValue(null));
                fiSystem.SetValue(null, null);
            }

            ConfigSystem confSys = new ConfigSystem();
            Type configFactoryType = Type.GetType("System.Configuration.Internal.InternalConfigSettingsFactory, System.Configuration, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
            IInternalConfigSettingsFactory configSettingsFactory = (IInternalConfigSettingsFactory)Activator.CreateInstance(configFactoryType, true);
            configSettingsFactory.SetConfigurationSystem(confSys, false);

            Type clientConfigSystemType = Type.GetType("System.Configuration.ClientConfigurationSystem, System.Configuration, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
            clientConfigSystem = (IInternalConfigSystem)Activator.CreateInstance(clientConfigSystemType, true);
        }

        public object GetSection(string configKey)
        {
            if (AssembliePrefixNamesToSubclass == null)
                return clientConfigSystem.GetSection(configKey);

            // CALCULATE CALLER FROM STACK
            var stackFrames = new StackTrace().GetFrames();
            Assembly callerAssembly = null;

            for (int i = 0; i < stackFrames.Count(); i++)
            {
                var x = stackFrames[i];
                var method = x.GetMethod();
                if (method != null && method.DeclaringType != null)
                {
                    var assembly = method.DeclaringType.Assembly;

                    foreach (var assembliePrefix in AssembliePrefixNamesToSubclass)
                    {
                        if (assembly.FullName.StartsWith(assembliePrefix))
                        {
                            callerAssembly = assembly;
                            break;
                        }
                    }
                }
            }

            // CALCULATE CONFIG FILE NAME
            var configFileName = string.Empty;
            if (callerAssembly != null)
            {
                configFileName = string.Format(@"{0}\{1}.config", Path.GetDirectoryName(callerAssembly.Location), Path.GetFileNameWithoutExtension(callerAssembly.Location));
            }
            else
            {
                return clientConfigSystem.GetSection(configKey);
            }

            // CHECKS
            if (AssembliePrefixNamesToSubclass == null || !AssembliePrefixNamesToSubclass.Any(x => configFileName.IndexOf(x) != 0))
                return clientConfigSystem.GetSection(configKey);

            if (!File.Exists(configFileName))
                return clientConfigSystem.GetSection(configKey);

            // READ CONFIG
            var exeConfigurationFileMap = new ExeConfigurationFileMap() { ExeConfigFilename = configFileName };
            var configuration = System.Configuration.ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);

            object objSection = configuration.GetSection(configKey);

            switch (configKey)
            {
                case "appSettings":
                    var appSettingsSection = ((AppSettingsSection)(objSection));

                    var nameValueCollection = new NameValueCollection();
                    foreach (KeyValueConfigurationElement element in appSettingsSection.Settings)
                    {
                        nameValueCollection.Add(element.Key, element.Value);
                    }

                    this.appsettings = nameValueCollection;
                    return this.appsettings;

                case "connectionStrings":
                    this.connectionStrings = configuration.ConnectionStrings;

                    return this.connectionStrings;

                default:
                    return objSection;
            }
        }

        public void RefreshConfig(string sectionName)
        {
            if (sectionName == "appSettings")
            {
                this.appsettings = null;
            }

            if (sectionName == "connectionStrings")
            {
                this.connectionStrings = null;
            }

            clientConfigSystem.RefreshConfig(sectionName);
        }

        public bool SupportsUserConfig
        {
            get { return clientConfigSystem.SupportsUserConfig; }
        }
    }
}
