namespace Aruba.Business.ReadModel
{
    public class ConnectivityRadiusUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Attribute { get; set; }
        public string Op { get; set; }
        public string Value { get; set; }
        public string Groupname { get; set; }
        public int Priority { get; set; }
    }
}