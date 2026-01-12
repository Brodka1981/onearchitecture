using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractClientAreaDocument
    {
        public List<DocData> Data { get; set; }

    }

    public class TokenResponse
    {
        public string AccessToken { get; set; }
        public string TokenType { get; set; }
        public int ExpiresIn { get; set; }
        public string RefreshToken { get; set; } // Optional, depending on the flow
    }

    public class DocInfo
    {
        public string FileName { get; set; }
        public string FileId { get; set; }
    }

    public class DocData
    {
        public string FileName { get; set; }

        public byte[] Data { get; set; }
    }
}