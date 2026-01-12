using System;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class UsedParameter
    {
        public string ParameterName { get; set; }
        public int ParameterTypeID { get; set; }

        public override bool Equals(object obj)
        {
            var parameter = obj as UsedParameter;
            return parameter != null &&
                   ParameterName == parameter.ParameterName &&
                   ParameterTypeID == parameter.ParameterTypeID;
        }

        public override int GetHashCode()
        {
            var hashName = ParameterName != null ? ParameterName.GetHashCode() : 0;
            var hashTypeID = ParameterTypeID.GetHashCode();
            return hashName ^ hashTypeID;
        }
    }
}
