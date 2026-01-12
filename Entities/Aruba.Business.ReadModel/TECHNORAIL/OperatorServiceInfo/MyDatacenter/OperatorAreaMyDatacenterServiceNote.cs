using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class OperatorAreaMyDatacenterServiceNote
    {
        public int NoteRootID { get; set; }
        public int NoteID { get; set; }
        public string Description { get; set; }
        public string Operator {  get; set; }

        public OperatorAreaMyDatacenterServiceNote() 
        {
            Description = string.Empty;
            Operator = string.Empty;
        }

        public OperatorAreaMyDatacenterServiceNote(Technorail.DAL.USP_OperatorArea_GetServiceDetail_Result dbService)
        {
            NoteRootID = dbService.NoteRootID.Value;
            NoteID = dbService.NoteDetailID.Value;
            Description = dbService.NoteText;
            Operator = dbService.NoteOperator;
        }

        public OperatorAreaMyDatacenterServiceNote(Technorail.DAL.USP_OperatorArea_GetServicesToEnable_Result dbService)
        {
            NoteRootID = dbService.NoteRootID.Value;
            NoteID = dbService.NoteDetailID.Value;
            Description = dbService.NoteText;
            Operator = dbService.NoteOperator;
        }

    }
}
