using System;

namespace Aruba
{
    public class SortAttribute : Attribute
    {
        public string Name { get; set; }

        public SortAttribute(string name)
        {
            Name = name;
        }
    }
}
