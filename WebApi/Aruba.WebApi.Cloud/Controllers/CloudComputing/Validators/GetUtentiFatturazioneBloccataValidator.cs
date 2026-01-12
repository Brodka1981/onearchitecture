using Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using RM = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.CloudComputing
{
    public class GetUtentiFatturazioneBloccataValidator
    {
        private int PageNum { get; }
        private int PageSize { get; }
        private string SortBy { get; }
        private string SortMode { get; }

        public GetUtentiFatturazioneBloccataValidator(int pageNum, int pageSize, string sortBy, string sortMode)
        {
            PageNum = pageNum;
            PageSize = pageSize;
            SortBy = sortBy;
            SortMode = sortMode;
        }

        public void Validate()
        {
            if (PageNum < 1)
                throw new WorkflowOperationException(MessageCodesGeneric.VLD_INVALID_PAGING);

            if (PageSize <= 0)
                throw new WorkflowOperationException(MessageCodesGeneric.VLD_INVALID_PAGING);

            if (!"asc".Equals(SortMode, StringComparison.InvariantCultureIgnoreCase) && !"desc".Equals(SortMode, StringComparison.InvariantCultureIgnoreCase))
                throw new WorkflowOperationException(MessageCodesGeneric.VLD_INVALID_SORT_MODE);

            var validSortFields = new string[]
            {
                nameof(RM.UtenteFatturazioneBloccata.IDCloudComputing),
                nameof(RM.UtenteFatturazioneBloccata.UserID),
                nameof(RM.UtenteFatturazioneBloccata.IDLogin),
                nameof(RM.UtenteFatturazioneBloccata.Username),
                nameof(RM.UtenteFatturazioneBloccata.Login),
                nameof(RM.UtenteFatturazioneBloccata.Nome),
                nameof(RM.UtenteFatturazioneBloccata.CognomeRS),
                nameof(RM.UtenteFatturazioneBloccata.RagioneSociale)
            };

            if (!validSortFields.Contains(SortBy, StringComparer.InvariantCultureIgnoreCase))
                throw new WorkflowOperationException(MessageCodesGeneric.VLD_INVALID_SORT_FIELD
                    .AddPar(string.Join(", ", validSortFields)));
        }
    }
}