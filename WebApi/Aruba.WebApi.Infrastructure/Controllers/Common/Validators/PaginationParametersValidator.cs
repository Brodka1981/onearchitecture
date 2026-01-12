using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.Infrastructure.Controllers.Common.Validators
{
    public static class PaginationParametersValidator
    {
        public static void Validate(int pageNum, int pageSize, MessageCode invalidPaginationMessageCode)
        {
            if (pageNum < 1)
                throw new WorkflowOperationException(invalidPaginationMessageCode);

            if (pageSize <= 0)
                throw new WorkflowOperationException(invalidPaginationMessageCode);
        }
    }
}