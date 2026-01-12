using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{
    public enum ArubaPaymentTypes
    {
        BollettinoPostale = 100,
        CartaDiCredito = 101,
        BonificoBancario = 102,
        Credito = 104,
        MandatoDiPagamento = 110,
        Omaggio = 106,
        PagamentoPosticipato30ggFineMese = 116,
        PagamentoPosticipato60ggFineMese = 117,
        PagamentoPosticipato90ggFineMese = 118,
        PagamentoPosticipato120ggFineMese = 120,
        PagamentoPosticipato180ggFineMese = 121,
        PayPal = 119,
        Ingenico = 124
    }

}