using log4net.Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Aruba.Log
{
    public sealed class LoggerXmlConfigurator
    {
        // Summary:
        //     Automatically configures the log4net system based on the application's configuration
        //     settings.
        //
        // Remarks:
        //      Each application has a configuration file. This has the same name as the
        //     application with '.config' appended.  This file is XML and calling this function
        //     prompts the configurator to look in that file for a section called log4net
        //     that contains the configuration data.
        //     To use this method to configure log4net you must specify the log4net.Config.Log4NetConfigurationSectionHandler
        //     section handler for the log4net configuration section. See the log4net.Config.Log4NetConfigurationSectionHandler
        //     for an example.
        public static ICollection Configure()
        {
            return log4net.Config.XmlConfigurator.Configure();
        }
        //
        // Summary:
        //     Configures log4net using the specified configuration file.
        //
        // Parameters:
        //   configFile:
        //     The XML file to load the configuration from.
        //
        // Remarks:
        //      The configuration file must be valid XML. It must contain at least one element
        //     called log4net that holds the log4net configuration data.
        //     The log4net configuration file can possible be specified in the application's
        //     configuration file (either MyAppName.exe.config for a normal application
        //     on Web.config for an ASP.NET application).
        //     The first element matching <configuration> will be read as the configuration.
        //     If this file is also a .NET .config file then you must specify a configuration
        //     section for the log4net element otherwise .NET will complain. Set the type
        //     for the section handler to System.Configuration.IgnoreSectionHandler, for
        //     example:
        //     The following example configures log4net using a configuration file, of which
        //     the location is stored in the application's configuration file : using log4net.Config;
        //     using System.IO; using System.Configuration; ...  XmlConfigurator.Configure(new
        //     FileInfo(ConfigurationSettings.AppSettings["log4net-config-file"]));
        //     In the .config file, the path to the log4net can be specified like this :
        public static ICollection Configure(FileInfo configFile)
        {
            return log4net.Config.XmlConfigurator.Configure(configFile);
        }
        //
        // Summary:
        //     Automatically configures the log4net.Repository.ILoggerRepository using settings
        //     stored in the application's configuration file.
        //
        // Parameters:
        //   repository:
        //     The repository to configure.
        //
        // Remarks:
        //      Each application has a configuration file. This has the same name as the
        //     application with '.config' appended.  This file is XML and calling this function
        //     prompts the configurator to look in that file for a section called log4net
        //     that contains the configuration data.
        //     To use this method to configure log4net you must specify the log4net.Config.Log4NetConfigurationSectionHandler
        //     section handler for the log4net configuration section. See the log4net.Config.Log4NetConfigurationSectionHandler
        //     for an example.
        public static ICollection Configure(ILoggerRepository repository)
        {
            return log4net.Config.XmlConfigurator.Configure(repository);
        }
        //
        // Summary:
        //     Configures log4net using the specified configuration data stream.
        //
        // Parameters:
        //   configStream:
        //     A stream to load the XML configuration from.
        //
        // Remarks:
        //      The configuration data must be valid XML. It must contain at least one element
        //     called log4net that holds the log4net configuration data.
        //     Note that this method will NOT close the stream parameter.
        public static ICollection Configure(Stream configStream)
        {
            return log4net.Config.XmlConfigurator.Configure(configStream);
        }
        //
        // Summary:
        //     Configures log4net using the specified configuration URI.
        //
        // Parameters:
        //   configUri:
        //     A URI to load the XML configuration from.
        //
        // Remarks:
        //      The configuration data must be valid XML. It must contain at least one element
        //     called log4net that holds the log4net configuration data.
        //     The System.Net.WebRequest must support the URI scheme specified.
        public static ICollection Configure(Uri configUri)
        {
            return log4net.Config.XmlConfigurator.Configure(configUri);
        }
        //
        // Summary:
        //     Configures log4net using a log4net element
        //
        // Parameters:
        //   element:
        //     The element to parse.
        //
        // Remarks:
        //      Loads the log4net configuration from the XML element supplied as element.
        public static ICollection Configure(XmlElement element)
        {
            return log4net.Config.XmlConfigurator.Configure(element);
        }
        //
        // Summary:
        //     Configures the log4net.Repository.ILoggerRepository using the specified configuration
        //     file.
        //
        // Parameters:
        //   repository:
        //     The repository to configure.
        //
        //   configFile:
        //     The XML file to load the configuration from.
        //
        // Remarks:
        //      The configuration file must be valid XML. It must contain at least one element
        //     called log4net that holds the configuration data.
        //     The log4net configuration file can possible be specified in the application's
        //     configuration file (either MyAppName.exe.config for a normal application
        //     on Web.config for an ASP.NET application).
        //     The first element matching <configuration> will be read as the configuration.
        //     If this file is also a .NET .config file then you must specify a configuration
        //     section for the log4net element otherwise .NET will complain. Set the type
        //     for the section handler to System.Configuration.IgnoreSectionHandler, for
        //     example:
        //     The following example configures log4net using a configuration file, of which
        //     the location is stored in the application's configuration file : using log4net.Config;
        //     using System.IO; using System.Configuration; ...  XmlConfigurator.Configure(new
        //     FileInfo(ConfigurationSettings.AppSettings["log4net-config-file"]));
        //     In the .config file, the path to the log4net can be specified like this :
        public static ICollection Configure(ILoggerRepository repository, FileInfo configFile)
        {
            return log4net.Config.XmlConfigurator.Configure(configFile);
        }
        //
        // Summary:
        //     Configures the log4net.Repository.ILoggerRepository using the specified configuration
        //     file.
        //
        // Parameters:
        //   repository:
        //     The repository to configure.
        //
        //   configStream:
        //     The stream to load the XML configuration from.
        //
        // Remarks:
        //      The configuration data must be valid XML. It must contain at least one element
        //     called log4net that holds the configuration data.
        //     Note that this method will NOT close the stream parameter.
        public static ICollection Configure(ILoggerRepository repository, Stream configStream)
        {
            return log4net.Config.XmlConfigurator.Configure(repository, configStream);
        }
        //
        // Summary:
        //     Configures the log4net.Repository.ILoggerRepository using the specified configuration
        //     URI.
        //
        // Parameters:
        //   repository:
        //     The repository to configure.
        //
        //   configUri:
        //     A URI to load the XML configuration from.
        //
        // Remarks:
        //      The configuration data must be valid XML. It must contain at least one element
        //     called log4net that holds the configuration data.
        //     The System.Net.WebRequest must support the URI scheme specified.
        public static ICollection Configure(ILoggerRepository repository, Uri configUri)
        {
            return log4net.Config.XmlConfigurator.Configure(repository, configUri);
        }
        //
        // Summary:
        //     Configures the log4net.Repository.ILoggerRepository using the specified XML
        //     element.
        //
        // Parameters:
        //   repository:
        //     The repository to configure.
        //
        //   element:
        //     The element to parse.
        //
        // Remarks:
        //     Loads the log4net configuration from the XML element supplied as element.
        public static ICollection Configure(ILoggerRepository repository, XmlElement element)
        {
            return log4net.Config.XmlConfigurator.Configure(repository, element);
        }
        //
        // Summary:
        //     Configures log4net using the file specified, monitors the file for changes
        //     and reloads the configuration if a change is detected.
        //
        // Parameters:
        //   configFile:
        //     The XML file to load the configuration from.
        //
        // Remarks:
        //      The configuration file must be valid XML. It must contain at least one element
        //     called log4net that holds the configuration data.
        //     The configuration file will be monitored using a System.IO.FileSystemWatcher
        //     and depends on the behavior of that class.
        //     For more information on how to configure log4net using a separate configuration
        //     file, see Configure(FileInfo).
        public static ICollection ConfigureAndWatch(FileInfo configFile)
        {
            return log4net.Config.XmlConfigurator.Configure(configFile);
        }
        //
        // Summary:
        //     Configures the log4net.Repository.ILoggerRepository using the file specified,
        //     monitors the file for changes and reloads the configuration if a change is
        //     detected.
        //
        // Parameters:
        //   repository:
        //     The repository to configure.
        //
        //   configFile:
        //     The XML file to load the configuration from.
        //
        // Remarks:
        //      The configuration file must be valid XML. It must contain at least one element
        //     called log4net that holds the configuration data.
        //     The configuration file will be monitored using a System.IO.FileSystemWatcher
        //     and depends on the behavior of that class.
        //     For more information on how to configure log4net using a separate configuration
        //     file, see Configure(FileInfo).
        public static ICollection ConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
        {
            return log4net.Config.XmlConfigurator.Configure(repository, configFile);
        }
    }
}
