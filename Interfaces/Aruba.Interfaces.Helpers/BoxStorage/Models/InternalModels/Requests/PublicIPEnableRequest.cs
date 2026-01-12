using Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Requests
{
    internal class PublicIPEnableRequest
    {
        //remove
        //[JsonProperty(PropertyName = "id")]
        //public int Id { get; set; }

        [JsonProperty(PropertyName = "status")]
        public string Status { get; set; }
        //remove
        //[JsonProperty(PropertyName = "created_timestamp")]
        //public DateTime CreationDate { get; set; }
        //remove
        //[JsonProperty(PropertyName = "modify_timestamp")]
        //public DateTime EditDate { get; set; }

        public PublicIPEnableRequest() { }

        public PublicIPEnableRequest(bool enable) 
        {
            SetStatus(enable);
        }

        //public PublicIPEnableRequest(bool enable, GetPublicIP publicIPResponse)
        //{
            //SetStatus(enable);
            
            //if(publicIPResponse != null)
            //{
            //    //Id = publicIPResponse.Id;
            //    //CreationDate = publicIPResponse.CreatedDate;
            //    //EditDate = publicIPResponse.UpdatedDate;
            //}
        //}
    
        private void SetStatus(bool enable)
        {
            if (enable)
            {
                Status = "up";
            }
            else
            {
                Status = "down";
            }
        }
    }
}
