using System;

namespace Aruba.Config
{
    public class ErrorCode
    {
        public int ID { get; internal set; }
        public int ErrorCodeFamilyID { get; internal set; }
        public string Code { get; internal set; }
        public string Description { get; internal set; }
    }
}