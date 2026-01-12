using System;

namespace Aruba.Business.ReadModel.Enums
{
    [Flags]
    public enum ProductTechnorailMappingAnnotation
    {
        Base = 0,
        NoMappingsForInputSet = 1,
        NoDedicatedServerArticle = 2,
        MoreThanOneDedicatedServerArticle = 4,
        MoreThanOneManagedOrWebMatrixArticle = 8,
        NoBandwidthArticle = 16,
        MoreThanOneBandwidthArticle = 32,
        NoHardwareArticle = 64,
        MoreThanOneHardwareArticle = 128
    }
}