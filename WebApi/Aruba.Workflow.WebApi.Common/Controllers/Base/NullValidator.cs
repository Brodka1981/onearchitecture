using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.Workflow.WebApi.Common.Controllers.Validators
{
    public class NullValidator<T> : ApiControllerValidatorBase<T>
    {
        public NullValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(T value)
        {
        }
    }
}