using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public enum TipoPagamento
    {
        AltraModalita, BollettinoPostale, CartaDiCredito, BonificoBancario, BollettinoPremarcato, Credito,
        PagamentoPosticipato30, PagamentoPosticipato60, PagamentoPosticipato90, PayPal, Omaggio
    }

    public enum AreaVendita
    {
        Hosting_Italiano,
        Hosting_Spagnolo,
        Hosting_Inglese,
        Adsl,
        Free,
        Server_Dedicati_Italiano,
        ECommerce,
        Shop,
        Gprs,
        Adv,
        Commerce,
        Key_Position,
        Sms_Target,
        Arubait,
        Hosting_Tedesco,
        Elearning,
        Hdsl,
        Blog,
        FotoAlbum,
        Print,
        Pecit,
        Cloud_Computing,
        PecItTedesko,
        SuperSiteItaliano,
        SuperSiteInglese,
        NuovoHosting,
        NuovoHostingInglese,
        Office365,
        ContrattiCommerciali,
        DownloadIT
    }

    public enum LanguageType
    {
        it = 1,
        en = 2,
        es = 3,
        de = 4,
        fr = 5,
        cs = 6,
        pl = 7,
        hu = 8,
        sk = 9
    }

    public enum STD_TipoUtente
    {
        Persona_Fisica,
        Libero_Professionista,
        Azienda,
        Azienda_costituenda
    }

    public enum UserType
    {
        User = 1,
        Reseller
    }
}
