using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class GetCgnCounterListResult
    {
        private DatiSportello[] datiSportello;
        private int returnValue;

        public DatiSportello[] DatiSportello
        {
            get
            {
                return datiSportello;
            }

            set
            {
                datiSportello = value;
            }
        }

        public int ReturnValue
        {
            get
            {
                return returnValue;
            }

            set
            {
                returnValue = value;
            }
        }
    }

    public class DatiSportello
    {
        private int IdCdrField;
        private int IdSportelloField;
        private string NomeField;
        private string RegioneField;
        private string ProvinciaField;
        private string CapField;
        private string ComuneField;
        private string IndirizzoField;
        private string Telefono1Field;
        private string Telefono2Field;

        public int IdCdrl
        {
            get
            {
                return IdCdrField;
            }

            set
            {
                IdCdrField = value;
            }
        }

        public int IdSportello
        {
            get
            {
                return IdSportelloField;
            }

            set
            {
                IdSportelloField = value;
            }
        }

        public string Nome
        {
            get
            {
                return NomeField;
            }

            set
            {
                NomeField = value;
            }
        }

        public string Regione
        {
            get
            {
                return RegioneField;
            }

            set
            {
                RegioneField = value;
            }
        }

        public string Provincia
        {
            get
            {
                return ProvinciaField;
            }

            set
            {
                ProvinciaField = value;
            }
        }

        public string Cap
        {
            get
            {
                return CapField;
            }

            set
            {
                CapField = value;
            }
        }

        public string Comune
        {
            get
            {
                return ComuneField;
            }

            set
            {
                ComuneField = value;
            }
        }

        public string Indirizzo
        {
            get
            {
                return IndirizzoField;
            }

            set
            {
                IndirizzoField = value;
            }
        }

        public string Telefono1
        {
            get
            {
                return Telefono1Field;
            }

            set
            {
                Telefono1Field = value;
            }
        }

        public string Telefono2
        {
            get
            {
                return Telefono2Field;
            }

            set
            {
                Telefono2Field = value;
            }
        }
    }

}
