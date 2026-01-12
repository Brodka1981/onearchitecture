namespace Aruba.Interfaces.Office365.Models
{
    internal class Role
    {
        public string   ObjectId { get; set; }
        public string   Name { get; set; }
        public string   Description { get; set; }
        public bool     IsEnabled { get; set; }
        public bool     IsSystem { get; set; }
    }
}