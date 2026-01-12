using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.CloudFr.DAL
{
    public partial class ArubaCloudFrEntities
    {
        public const string Metadata = "res://*/ArubaCloudFrModel.csdl|res://*/ArubaCloudFrModel.ssdl|res://*/ArubaCloudFrModel.msl";

        public ArubaCloudFrEntities(string connectionString)
            : base(connectionString)
        { }

        public utente GetUser(int cloudUserId)
        {
            IQueryable<utente> users = utente;
            
            return users.FirstOrDefault(u => u.UseridReg == cloudUserId);
        }

        public IEnumerable<Ordini> GetOrders(int userId)
        {
            var orders = Ordini
                .Include("OrdiniStato").Include("Pagamenti").Include("Voucher")
                .Where(o => o.UtenteID == userId);

            return orders.ToList();
        }
    }
}
