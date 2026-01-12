using System;

namespace Aruba.Business.DTO
{
    public class BlacklistFps
    {
        public const int DEFAULT_BATCH_SIZE = 100;

        public string BlacklistKind { get; set; }
        public int? BatchSize { get; set; }
        public bool? ForceExecution { get; set; }
    }
}
