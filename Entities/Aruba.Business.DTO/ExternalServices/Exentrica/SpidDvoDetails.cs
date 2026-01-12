namespace Aruba.Business.DTO.ExternalServices.Exentrica
{
    public class SpidDvoDetails
    {
        public int Id { get; set; }
        public string Attributo { get; set; }
        public string Link { get; set; }

        public SpidDvoDetails() { }

        public SpidDvoDetails(
            int id,
            string attributo,
            string link
            )
        {
            Id = id;
            Attributo = attributo;
            Link = link;
        }
    }
}