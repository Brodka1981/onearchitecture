using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class ProductTechnorailMappingResult
    {
        public Dictionary<int, ProductTechnorailMapping> Mappings { get; set; }
        public List<int> MissingMappings { get; set; }
        public ProductTechnorailMappingAnnotation Annotations { get; set; }
    }
}