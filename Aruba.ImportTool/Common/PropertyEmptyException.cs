using System;

namespace Aruba.ImportTool
{
    public class PropertyEmptyException : ExporterException
    {
        public PropertyEmptyException(string propertyName, string itemDescription)
            : base(String.Format("Property with name\"{0}\" is empty in item described as: \"{1}\".", propertyName, itemDescription), null)
        {
            PropertyName = propertyName;
            ItemDescription = itemDescription;
        }

        public string PropertyName { get; set; }
        public string ItemDescription { get; set; }
    }
}