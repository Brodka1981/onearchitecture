using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Mvc;

namespace Aruba.WebApi.ESecurity.Areas.OneWadl.Controllers
{
    public class WadlController : Controller
    {
        public WadlController()
            : this(GlobalConfiguration.Configuration)
        {
        }

        public WadlController(HttpConfiguration config)
        {
            Configuration = config;
        }

        public HttpConfiguration Configuration { get; private set; }

        //
        // GET: /OneWadl/Wadl/

        public JsonResult Index()
        {
            var apis = Configuration.Services.GetApiExplorer().ApiDescriptions;
            var apiGroups = apis.ToLookup(api => api.ActionDescriptor.ControllerDescriptor.ControllerName);

            var types = new Dictionary<string, TypeDescriptor>();

            var apisResult = apiGroups.Select(g => new GroupedApiDescriptors
            {
                Controller = g.Key,
                Actions = g.Select(a => GetApiDescriptor(a, types)).ToArray(),
            }).ToArray();

            var result = new WadlResult
            {
                AssemblyName = GetType().Assembly.GetName().Name,
                Apis = apisResult,
                Types = types.Values.ToArray()
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Api(string apiId)
        {
            var apis = Configuration.Services.GetApiExplorer().ApiDescriptions;
            var api = apis.FirstOrDefault(a => a.ID == apiId);
            if (api == null)
                return null;

            var types = new Dictionary<string, TypeDescriptor>();
            var action = GetApiDescriptor(api, types);

            var result = new ApiWadlResult
            {
                AssemblyName = GetType().Assembly.GetName().Name,
                Api = action,
                Types = types.Values.ToArray()
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        private ApiDescriptor GetApiDescriptor(ApiDescription api, Dictionary<string, TypeDescriptor> typesDic)
        {
            AddTypeDescriptor(api.ActionDescriptor.ReturnType, typesDic);
            foreach (var par in api.ParameterDescriptions)
                AddTypeDescriptor(par.ParameterDescriptor.ParameterType, typesDic);

            return new ApiDescriptor
            {
                ID = api.ID,
				HttpMethod = api.HttpMethod.Method,
                SupportedHttpMethods = api.ActionDescriptor.SupportedHttpMethods.Select(m => m.Method).ToArray(),
                ControllerName = api.ActionDescriptor.ControllerDescriptor.ControllerName,
                ActionName = api.ActionDescriptor.ActionName,
                Documentation = api.Documentation,
                RelativePath = api.RelativePath,
                ReturnType = GetTypeName(api.ActionDescriptor.ReturnType),
                Parameters = api.ParameterDescriptions.Select(p => new ParameterDescriptor
                {
                    Name = p.Name,
                    Documentation = p.Documentation,
                    ParameterType = GetTypeName(p.ParameterDescriptor.ParameterType),
                    Source = p.Source
                }).ToArray(),
            };
        }

        private static string GetTypeName(Type type)
        {
            if (type == null)
                return null;

            if (type.IsGenericType)
            {
                // Format the generic type name to something like: Generic{System.Int32,System.String}
                Type genericType = type.GetGenericTypeDefinition();
                Type[] genericArguments = type.GetGenericArguments();
                string typeName = genericType.FullName;

                // Trim the generic parameter counts from the name
                typeName = typeName.Substring(0, typeName.IndexOf('`'));
                string[] argumentTypeNames = genericArguments.Select(t => GetTypeName(t)).ToArray();
                return String.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}<{1}>", typeName, String.Join(",", argumentTypeNames));
            }

            return type.FullName ?? type.Name;
        }

        private static void AddTypeDescriptor(Type type, Dictionary<string, TypeDescriptor> typesDic)
        {
            if (type.FullName == null
                || type == typeof(Int64) || type == typeof(Int64?)
                || type == typeof(Int32) || type == typeof(Int32?)
                || type == typeof(Int16) || type == typeof(Int16?)
                || type == typeof(Decimal) || type == typeof(Decimal?)
                || type == typeof(Byte) || type == typeof(Byte?)
                || type == typeof(Boolean) || type == typeof(Boolean?)
                || type == typeof(Char) || type == typeof(Char?)
                || type == typeof(String)
                || type == typeof(DateTime) || type == typeof(DateTime?)
                || type == typeof(Enum)
                || type == typeof(Exception)
                || type == typeof(Type)
                || type == typeof(Array)
            )
            {
                return;
            }

            var fullName = GetTypeName(type);
            if (typesDic.ContainsKey(fullName))
                return;

            if (type.BaseType != null && type.BaseType != typeof(Object) && type.BaseType != typeof(ValueType))
            {
                AddTypeDescriptor(type.BaseType, typesDic);
            }

            if (type.IsGenericType)
            {
                Type genericType = type.GetGenericTypeDefinition();
                Type[] genericArguments = type.GetGenericArguments();


                if (genericType != typeof(Nullable)
                    && genericType != typeof(Nullable<>)
                    && genericType != typeof(List<>)
                    && genericType != typeof(IList<>)
                    && genericType != typeof(Dictionary<,>)
                    && genericType != typeof(IDictionary<,>)
                    && genericType != typeof(IEnumerable<>)
                    && genericType != typeof(IOrderedEnumerable<>)
                    && genericType != typeof(IQueryable)
                    && genericType != typeof(IQueryable<>)
                    && genericType != typeof(IOrderedQueryable<>))
                {
                    var genericTypeName = GetTypeName(genericType);
                    if (!typesDic.ContainsKey(genericTypeName))
                    {
                        typesDic.Add(genericTypeName, null);

                        if (genericType.BaseType != null && genericType.BaseType != typeof(Object) && genericType.BaseType != typeof(ValueType))
                        {
                            AddTypeDescriptor(genericType.BaseType, typesDic);
                        }

                        var props = genericType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly);
                        foreach (var prop in props)
                            AddTypeDescriptor(prop.PropertyType, typesDic);


                        typesDic[genericTypeName] = new TypeDescriptor
                        {
                            TypeFullName = genericTypeName,
                            BaseTypeFullName = GetTypeName(genericType.BaseType),
                            Properties = props.Select(p => new PropertyDescriptor { TypeFullName = GetTypeName(p.PropertyType), PropertyName = p.Name }).ToArray()
                        };
                    }
                }

                foreach (var arg in genericArguments)
                    AddTypeDescriptor(arg, typesDic);
            }
            else if (type.IsArray)
            {
                var elementType = type.GetElementType();
                AddTypeDescriptor(elementType, typesDic);
            }
            else if (type.IsClass)
            {
                if (!typesDic.ContainsKey(fullName))
                {
                    typesDic.Add(fullName, null);

                    var props = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly);
                    foreach (var prop in props)
                        AddTypeDescriptor(prop.PropertyType, typesDic);

                    typesDic[fullName] = new TypeDescriptor
                    {
                        TypeFullName = fullName,
                        BaseTypeFullName = GetTypeName(type.BaseType),
                        Properties = props.Select(p => new PropertyDescriptor { TypeFullName = GetTypeName(p.PropertyType), PropertyName = p.Name }).ToArray()
                    };
                }
            }
            else if (type.IsEnum)
            {
                if (!typesDic.ContainsKey(fullName))
                {
                    var underlyingType = type.GetEnumUnderlyingType();
                    var typeDesc = new TypeDescriptor
                    {
                        TypeFullName = fullName,
                        Properties = new PropertyDescriptor[] { },
                        IsEnum = true,
                        EnumUnderlyingType = GetTypeName(underlyingType),
                        EnumValues = Enum.GetNames(type).Select(n => new EnumValue { Name = n, Value = Convert.ChangeType(Enum.Parse(type, n), underlyingType).ToString() }).ToArray()
                    };
                    typesDic.Add(fullName, typeDesc);
                }
            }
        }
    }

    public class WadlResult
    {
        public string AssemblyName { get; set; }
        public GroupedApiDescriptors[] Apis { get; set; }
        public TypeDescriptor[] Types { get; set; }
    }

    public class ApiWadlResult
    {
        public string AssemblyName { get; set; }
        public ApiDescriptor Api { get; set; }
        public TypeDescriptor[] Types { get; set; }
    }

    public class GroupedApiDescriptors
    {
        public string Controller { get; set; }
        public ApiDescriptor[] Actions { get; set; }
    }

    public class ApiDescriptor
    {
        public string ID { get; set; }
		public string HttpMethod { get; set; }
        public string[] SupportedHttpMethods { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string Documentation { get; set; }
        public string RelativePath { get; set; }
        public string ReturnType { get; set; }
        public ParameterDescriptor[] Parameters { get; set; }
    }

    public class ParameterDescriptor
    {
        public string Name { get; set; }
        public string Documentation { get; set; }
        public string ParameterType { get; set; }
        public ApiParameterSource Source { get; set; }
    }

    public class TypeDescriptor
    {
        public string TypeFullName { get; set; }
        public string BaseTypeFullName { get; set; }
        public PropertyDescriptor[] Properties { get; set; }
        public bool IsEnum { get; set; }
		public string EnumUnderlyingType { get; set; }
        public EnumValue[] EnumValues { get; set; }
    }

    public class EnumValue
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public class PropertyDescriptor
    {
        public string PropertyName { get; set; }
        public string TypeFullName { get; set; }
    }
}
