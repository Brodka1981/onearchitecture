using System;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class ProductTechnorailMapping
    {
        public int ArticleID { get; set; }
        public ProductInternal Product { get; set; }
        public OrderElementType ElementType { get; set; }
    }
}