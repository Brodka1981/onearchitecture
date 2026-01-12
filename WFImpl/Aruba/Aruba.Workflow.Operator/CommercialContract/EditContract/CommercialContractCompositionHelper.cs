using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator.CommercialContract
{
    public class CompositionHelper
    {
        private readonly TECHNO_COMM_ModelInterface modelInterface;

        public CompositionHelper(TECHNO_COMM_ModelInterface modelInterface)
        {
            this.modelInterface = modelInterface;
        }

        public void SaveNotes(int contractId, List<DTO.CommercialContractNote> notes, string savedBy, DateTime savedOn)
        {
            foreach (DTO.CommercialContractNote note in notes.OrderBy(n => n.NoteId))
            {
                if (note.IsAdded)
                {
                    if (note.IsFromSAP)
                    {
                        modelInterface.InsertCommercialContractNote(contractId, note.Content, string.IsNullOrWhiteSpace(note.User)?savedBy:note.User, note.ModifiedOn);
                    }
                    else
                    {
                        modelInterface.InsertCommercialContractNote(contractId, note.Content, savedBy, savedOn);
                    }
                  
                }
                else if (note.IsChanged)
                {
                    if (note.IsFromSAP)
                    {
                        modelInterface.UpdateCommercialContractNote(note.NoteId, note.Content, string.IsNullOrWhiteSpace(note.User) ? savedBy : note.User, note.ModifiedOn);
                    }
                    else
                    {
                        modelInterface.UpdateCommercialContractNote(note.NoteId, note.Content, savedBy, savedOn);
                    }
                }
                else if (note.IsDeleted)
                {
                    modelInterface.DeleteCommercialContractNote(note.NoteId);
                }
            }
        }
    }
}