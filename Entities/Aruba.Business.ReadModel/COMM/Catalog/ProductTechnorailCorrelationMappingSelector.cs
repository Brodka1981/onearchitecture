using System;

namespace Aruba.Business.ReadModel
{
    public class ProductTechnorailCorrelationMappingSelector
    {
        public ProductTechnorailCorrelationMappingSelector(int? serverTypeProductID, int? serviceClassProductID, int? productID)
        {
            ServerTypeProductID = serverTypeProductID;
            ServiceClassProductID = serviceClassProductID;
            ProductID = productID;
        }

        public int? ServerTypeProductID { get; set; }
        public int? ServiceClassProductID { get; set; }
        public int? ProductID { get; set; }

        public override int GetHashCode()
        {
            // sit down and relax... what you see below is Dan Bernstein's hashing method
            // it's widely known, proven to work and better than standard Tuple.GetHashCode implementation
            unchecked
            {
                int hash = 17;
                int multiplier = 31;
                hash = hash * multiplier + ServerTypeProductID.HasValue.GetHashCode();
                hash = hash * multiplier + ServerTypeProductID.GetHashCode();
                hash = hash * multiplier + ServiceClassProductID.HasValue.GetHashCode();
                hash = hash * multiplier + ServiceClassProductID.GetHashCode();
                hash = hash * multiplier + ProductID.HasValue.GetHashCode();
                hash = hash * multiplier + ProductID.GetHashCode();
                return hash;
            }
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException("obj");
            }
            var selector = obj as ProductTechnorailCorrelationMappingSelector;
            if (selector == null)
            {
                return false;
            }
            return this.ServerTypeProductID == selector.ServerTypeProductID
                && this.ServiceClassProductID == selector.ServiceClassProductID
                && this.ProductID == selector.ProductID;
        }
    }
}