namespace Aruba.Business.ReadModel.Enums
{
    public enum Office365DomainTypes
    {
        /// <summary>
        /// Aruba Free Third Level
        /// </summary>
        Third_Level_Aruba = 1,

        /// <summary>
        /// Second Level Domain Name managed by Aruba
        /// </summary>
        Second_Level_Custom_Aruba = 2,

        /// <summary>
        /// Second Level Domain Name NOT managed by Aruba (External DNS or Other Provider)
        /// </summary>
        Second_Level_Custom_Aruba_External_Dns = 3
    }
}