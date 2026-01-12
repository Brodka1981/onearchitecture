using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class UtenteFatturazioneBloccata
    {
        public int IDCloudComputing { get; set; }
        public int? UserID { get; set; }
        public int IDLogin { get; set; }
        public string Username { get; set; }
        public string Login { get; set; }
        public string Nome { get; set; }
        public string CognomeRS { get; set; }
        public string RagioneSociale { get; set; }
    }
}
