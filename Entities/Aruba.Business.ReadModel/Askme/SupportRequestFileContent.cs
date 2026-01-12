using System;

namespace Aruba.Business.ReadModel
{
    public class SupportRequestFileContent : SupportRequestFile
    {
        public byte[] Body { get; set; }
        public string Encoding { get; set; }
        public long Length { get; set; }
        public string Type { get; set; }

    }
}