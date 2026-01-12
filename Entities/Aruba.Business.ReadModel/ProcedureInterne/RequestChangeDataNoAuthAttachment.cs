using System;

namespace Aruba.Business.ReadModel
{
    public class RequestChangeDataNoAuthAttachment
    {
        public int IdAttachment { get; set; }
        public string Name { get; set; }
        public string Uri { get; set; }
        public string PathShare { get; set; }
        public int Size { get; set; }
        public DateTime DateIns { get; set; }
        public string PdaId { get; set; }
        public string DocNodeRef { get; set; }
        public string IdObjectStorage { get; set; }
    }
}
