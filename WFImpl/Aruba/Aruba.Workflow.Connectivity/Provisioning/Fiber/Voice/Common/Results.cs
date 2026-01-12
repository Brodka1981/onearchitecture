using System.Collections.Generic;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common
{
    internal class CreateOrActivateMNUserResult
    {
        public bool IsSuccess { get; private set; }
        public bool IsSkipped { get; private set; }
        public bool DidCreation { get; private set; }
        public bool DidActivation => !DidCreation;
        public string Uri { get; private set; }

        public DTO.Enums.FiberServiceEventType? CustomEventType { get; private set; }
        public Dictionary<string, string> CustomEventTypeParameters { get; private set; }

        public static CreateOrActivateMNUserResult Creation(bool isSuccess)
        {
            return new CreateOrActivateMNUserResult
            {
                IsSuccess = isSuccess,
                IsSkipped = false,
                DidCreation = true
            };
        }

        public static CreateOrActivateMNUserResult Activation(bool isSuccess, string uri = null)
        {
            return new CreateOrActivateMNUserResult
            {
                IsSuccess = isSuccess,
                IsSkipped = false,
                DidCreation = false,
                Uri = uri
            };
        }

        public static CreateOrActivateMNUserResult Skipped()
        {
            return new CreateOrActivateMNUserResult
            {
                IsSuccess = false,
                IsSkipped = true
            };
        }

        public CreateOrActivateMNUserResult WithCustomEvent(DTO.Enums.FiberServiceEventType eventType, Dictionary<string, string> eventTypeParameters)
        {
            CustomEventType = eventType;
            CustomEventTypeParameters = eventTypeParameters;

            return this;
        }

    }
}
