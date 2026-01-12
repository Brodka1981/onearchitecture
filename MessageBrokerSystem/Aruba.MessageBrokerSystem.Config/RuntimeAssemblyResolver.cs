using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem
{
    public static class RuntimeAssemblyResolver
    {
        private static Object thisLock = new Object();
        private static BlockingCollection<Assembly> assembliesCache = new BlockingCollection<Assembly>();

        //private static string _assemblyPath;
        //public static string AssemblyPath
        //{
        //    get
        //    {
        //        if (string.IsNullOrEmpty(_assemblyPath))
        //            _assemblyPath = ConfigurationManager.AppSettings.Get("AssemblyPath");
        //        return _assemblyPath;
        //    }
        //}

        //private static string _assemblyPathWorkSpace;
        //public static string AssemblyPathWorkSpace
        //{
        //    get
        //    {
        //        if (string.IsNullOrEmpty(_assemblyPathWorkSpace))
        //            _assemblyPathWorkSpace = Path.Combine(ConfigurationManager.AppSettings.Get("AssemblyPathWorkSpace"), string.Format("{0}.{1}#{2}", Config.ConsoleName, Config.ConsoleId, Config.InstanceIdentifier.ToString()));
        //        return _assemblyPathWorkSpace;
        //    }
        //}

        public static IWorkflowBase GetWorkflowObject(MessageBrokerRequest message)
        {
            var assembly = LoadAssembly(message.WorkflowClassAssembly);
            if (assembly == null)
                throw new Exception(string.Format("Assembly not found: {0}", message.WorkflowClassAssembly));

            Type type = assembly.GetType(message.WorkflowClassName);
            if (type == null)
                throw new Exception(string.Format("Class {0} not found in assembly: {1}", message.WorkflowClassName, message.WorkflowClassAssembly));

            object instance = Activator.CreateInstance(type, message);
            if (instance != null && instance is IWorkflowBase)
            {
                var workflow = (IWorkflowBase)instance;
                return workflow;
            }
            else
            {
                string checkType = "";
                if (instance != null)
                    checkType = instance.GetType().Name;
                else
                    checkType = "null";
                throw new Exception(string.Format("Cannot instantiate class: {0} on assembly: {1}, type is: {2}", message.WorkflowClassName, message.WorkflowClassAssembly, checkType));
            }
        }

        //public static MessageBrokerRequest DeserializeMessage(BasicDeliverEventArgs ea)
        //{
        //    var ret = JsonSerializer.BytesToObject<MessageBrokerRequest>(ea.Body);
        //    return ret;
        //}

        public static MessageBrokerRequest DeserializeMessage(string json, out Exception exception)
        {
            try
            {   
                var ret = JsonSerializer.StringToObject<MessageBrokerRequest>(json);
                exception = null;
                return ret;
            }
            catch (Exception ex)
            {
                exception = ex;
                return null;
            }
        }

        public static MessageQueue DeserializeMessageQueue(byte[] bytes, out Exception exception)
        {
            try
            {
                var ret = JsonSerializer.BytesToObject<MessageQueue>(bytes);
                exception = null;
                return ret;
            }
            catch (Exception ex)
            {
                exception = ex;
                return null;
            }
        }

        //static RuntimeAssemblyResolver()
        //{
        //    AppDomain currentDomain = AppDomain.CurrentDomain;
        //    currentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;

        //    lock (thisLock)
        //    {
        //        var initAssemplyPath = AssemblyPath;
        //        var initAssemplyPathWorkSpace = AssemblyPathWorkSpace;
        //        if (!Directory.Exists(AssemblyPathWorkSpace))
        //            Directory.CreateDirectory(AssemblyPathWorkSpace);

        //        if (Directory.Exists(AssemblyPathWorkSpace))
        //        {
        //            string[] sourceFiles = Directory.GetFiles(AssemblyPath);
        //            foreach (string sourceFile in sourceFiles)
        //            {
        //                var sourceFileName = Path.GetFileName(sourceFile);
        //                var destFile = Path.Combine(AssemblyPathWorkSpace, sourceFileName);
        //                File.Copy(sourceFile, destFile, true);
        //            }
        //        }
        //    }
        //}

        public static Assembly LoadAssembly(string assemblyName)
        {
            var fileName = string.Format("{0}.{1}", assemblyName, "dll");
            var pathFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            
            Assembly assembly;
            assembly = assembliesCache.Where(x => x.GetName().Name.Equals(assemblyName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
            if (assembly == null)
            {
                lock (thisLock)
                {
                    //assembly = assembliesCache.Where(x => x.GetName().Name.IndexOf(assemblyName, StringComparison.InvariantCultureIgnoreCase) == 0).FirstOrDefault();
                    assembly = assembliesCache.Where(x => x.GetName().Name.Equals(assemblyName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                    if (assembly == null)
                    {
                        // FIX: first search from loaded assembly on CurrentDomain
                        assembly = AppDomain.CurrentDomain.GetAssemblies().Where(x => x.GetName().Name.Equals(assemblyName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                        if (assembly != null)
                        {
                            assembliesCache.Add(assembly);
                        }
                        else if (System.IO.File.Exists(pathFileName))
                        {
                            // Caricando le dll in bytes alcune proprietà non vengono popolate
                            //   tipo location etc... andando in contro a possibili problemi (ad esempio nel config subclasser)
                            //var bytes = File.ReadAllBytes(pathFileName);
                            //assembly = Assembly.Load(bytes);

                            // Si è scelto quindi di caricare le dll da file
                            assembly = Assembly.LoadFrom(pathFileName);

                            assembliesCache.Add(assembly);
                        }
                    }
                }
            }
            return assembly;
        }

        static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
        {
            try
            {
                string decodedAssemblyName = "";
                if (args.Name.IndexOf(",") == -1)
                    decodedAssemblyName = args.Name;
                else
                    decodedAssemblyName = args.Name.Substring(0, args.Name.IndexOf(","));
                var assembly = LoadAssembly(decodedAssemblyName);
                if (assembly != null)
                    return assembly;
            }
            catch { }
            return null;
        }

        public static bool InitAssemblies(out Exception ex)
        {
            try
            {
                ex = null;

                // PreLoad  Assemblies
                var loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies().ToList();
                var loadedPaths = loadedAssemblies.Select(a => a.Location).ToArray();
                var referencedPaths = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll");
                var assemblyPathsToLoad = referencedPaths.Where(r => !loadedPaths.Contains(r, StringComparer.InvariantCultureIgnoreCase)).ToList();
                foreach (var assemblyPath in assemblyPathsToLoad)
                {
                    try
                    {
                        AppDomain.CurrentDomain.Load(AssemblyName.GetAssemblyName(assemblyPath));
                    }
                    catch
                    { }
                }

                AppDomain currentDomain = AppDomain.CurrentDomain;
                currentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;

                return true;
            }
            catch (Exception e)
            {
                ex = e;
                return false;
            }
        }
    }
}
