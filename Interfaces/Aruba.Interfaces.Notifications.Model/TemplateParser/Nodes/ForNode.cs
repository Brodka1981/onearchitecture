using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;
using Newtonsoft.Json.Linq;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public sealed class ForNode : TreeNode
    {
        public string CollectionParameterName { get; set; }

        public string ItemParameterName { get; set; }

        public ForNode(string itemParameterName,
            string collectionParameterName)
        {
            CollectionParameterName = collectionParameterName;
            ItemParameterName = itemParameterName;
        }

        public override void Accept(VisitingContext context, INodeVisitor visitor)
        {
            visitor.VisitFor(this);
            var parametersResolver = context as IParametersResolver;
            var parametersModifier = context as IParametersModifier;
            if (parametersResolver != null && parametersModifier != null)
            {
                NotificationParameter collectionParameter;
                if (parametersResolver.TryGetParameterByName(CollectionParameterName, out collectionParameter))
                {
                    var array = JArray.Parse(collectionParameter.ParameterValue);
                    for(int i = 0; i < array.Count; i++)
                    {
                        var item = array[i];
                        var arrayParameters = item.Children<JProperty>()
                            .ToDictionary(
                                keySelector: prop => prop.Name,
                                elementSelector: prop => (string)prop.Value);
                        parametersModifier.SetArrayParameterValues(CollectionParameterName, ItemParameterName, arrayParameters);
                        base.Accept(context, visitor);
                    }
                }
            }
        }

        public override string ToString()
        {
            return "Foreach " + CollectionParameterName;
        }
    }
}
