using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Description;

namespace Aruba.WebApi.Infrastructure.Areas.HelpPage.ApiResponse
{
    public class ApiResponseDocumentation
    {
        public ApiResponseDocumentation(ApiDescription apiDescription, IApiResponseDescription api)
        {
            Description = api.GetResponseDocumentation(apiDescription.ActionDescriptor);
        }

        public string Description { get; set; }
    }
}