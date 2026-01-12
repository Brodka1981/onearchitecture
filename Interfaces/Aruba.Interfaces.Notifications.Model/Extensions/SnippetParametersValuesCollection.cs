using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.Model.Extensions
{
    public sealed class SnippetParametersValuesCollection
    {
        readonly List<string> _list;

        public string DefaultValue { get { return string.Empty; } }

        public string this[int position]
        {
            get
            {
                return GetParameterValueAtIndex(position);
            }
        }

        public SnippetParametersValuesCollection()
        {
            _list = new List<string>();
        }
        
        public SnippetParametersValuesCollection(IEnumerable<string> parametersValues) 
            : this()
        {
            _list.AddRange(parametersValues);
        }
        
        public string GetParameterValueAtIndex(int position)
        {
            if (position < 0)
                return DefaultValue;

            if (position >= _list.Count)
                return DefaultValue;

            return _list[position];
        }
    }
}
