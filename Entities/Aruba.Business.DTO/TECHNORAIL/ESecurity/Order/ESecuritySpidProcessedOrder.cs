namespace Aruba.Business.DTO
{
    public class ESecuritySpidProcessedOrder
    {
        /// <summary>
        /// Codice AIDP dell'identità
        /// </summary>
        public string IdentityId { get; set; }
        /// <summary>
        /// Durata espressa in mesi
        /// </summary>
        public int DurationInMonths { get; set; }
    }
}