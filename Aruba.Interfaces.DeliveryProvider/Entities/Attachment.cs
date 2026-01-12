namespace Aruba.Interfaces.DeliveryProvider.Entities
{
    public class Attachment
    {
        /// <summary>
        /// File path
        /// </summary>
        public string FilePath { get; set; }
        /// <summary>
        /// If specified override file name
        /// </summary>
        public string FileName { get; set; }
    }
}
