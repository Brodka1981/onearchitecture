using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using WebGrease;

namespace Aruba.Workflow.WebApi.Controllers.Customer
{
    public class VatValidator
    {
        public void Validate(string vat, string countryCode)
        {
            if (string.IsNullOrEmpty(vat) || vat.Length > 14)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_INVALID_VAT_FORMAT.AddPar(countryCode));

            vat = vat.ToUpper();

            switch (countryCode)
            {
                //http://ec.europa.eu/taxation_customs/vies/faq.html#item_11
                //28 items
                case "IT":
                    //IT-Italia	IT99999999999	1 block of 11 digits (it)
                    ValidateVatFormat(vat, "", countryCode);
                    break;
                case "AT":
                    //AT-Austria	ATU99999999	1 block of 9 characters (it)
                    //result = Regex.Match(vat, "^(AT)?(U)?[0-9]{8}$").Success;
                    ValidateVatFormat(vat, "^(AT)?U[0-9]{8}$", countryCode);
                    break;
                case "BE":
                    //BE-Belgio	BE0999999999	1 block of 10 digits
                    //result = Regex.Match(vat, "^(BE)?(0)?[0-9]{9}$").Success;
                    ValidateVatFormat(vat, "^(BE)?0[0-9]{9}$", countryCode);
                    break;
                case "CY":
                    //CY-Cipro	CY99999999L	1 block of 9 characters (it)
                    ValidateVatFormat(vat, "^(CY)?[0-9]{8}[a-zA-Z]?$", countryCode);
                    break;
                case "DK":
                    //DK-Danimarca	DK99 99 99 99	4 blocks of 2 digits (it)
                    ValidateVatFormat(vat, "^(DK)?[0-9]{8}$", countryCode);
                    break;
                case "EE":
                    //EE-Estonia	EE999999999	1 block of 9 digits (it)
                    ValidateVatFormat(vat, "^(EE)?[0-9]{9}$", countryCode);
                    break;
                case "FI":
                    //FI-Finlandia	FI99999999	1 block of 8 digits (it)
                    ValidateVatFormat(vat, "^(FI)?[0-9]{8}$", countryCode);
                    break;
                case "FR":
                    //FR-Francia	FRXX 999999999	1 block of 2 characters, 1 block of 9 digits (it)
                    ValidateVatFormat(vat, @"^(FR)?[0-9A-Za-z]{2}[0-9]{9}$", countryCode);
                    break;
                case "DE":
                    //DE-Germania	DE999999999	1 block of 9 digits (it)
                    ValidateVatFormat(vat, "^(DE)?[0-9]{9}$", countryCode);
                    break;
                case "GR":
                    //EL-Grecia	EL999999999	1 block of 9 digits (it)
                    ValidateVatFormat(vat, "^(EL)?[0-9]{9}$", countryCode);
                    break;
                case "IE":
                    //IE-Irlanda	IE9S99999L , IE9999999WI	1 block of 8 characters or 1 block of 9 characters
                    //result = Regex.Match(vat, "^(IE)?[a-zA-Z0-9]{9}$").Success;
                    ValidateVatFormat(vat, "^(IE)?([0-9][A-Za-z0-9][0-9]{5}[A-Za-z]|[0-9]{7}[A-Za-z]{2})$", countryCode);
                    break;
                case "LV":
                    //LV-Lettonia	LV99999999999	1 block of 11 digits (it)
                    ValidateVatFormat(vat, "^(LV)?[0-9]{11}$", countryCode);
                    break;
                case "LT":
                    //LT-Lituania	LT999999999 or LT999999999999 (it)	1 block of 9 digits, or 1 block of 12 digits (it)
                    ValidateVatFormat(vat, "^(LT)?([0-9]{9}|[0-9]{12})$", countryCode);
                    break;
                case "LU":
                    //LU-Lussemburgo	LU99999999	1 block of 8 digits (it)
                    ValidateVatFormat(vat, "^(LU)?[0-9]{8}$", countryCode);
                    break;
                case "MT":
                    //MT-Malta	MT99999999	1 block of 8 digits (it)
                    //result = Regex.Match(vat, "^(ME)?[0-9]{8}$").Success;
                    ValidateVatFormat(vat, "^(MT)?[0-9]{8}$", countryCode);
                    break;
                case "NL":
                    //NL-Paesi Bassi	NL999999999B99	1 block of 12 characters (it) The 10th position following the prefix is always "B"
                    ValidateVatFormat(vat, "^(NL)?[0-9]{9}B[0-9]{2}$", countryCode);
                    break;
                case "PL":
                    //PL-Polonia	PL9999999999	1 block of 10 digits (it)
                    ValidateVatFormat(vat, "^(PL)?[0-9]{10}$", countryCode);
                    break;
                case "PT":
                    //PT-Portogallo	PT999999999	1 block of 9 digits (it)
                    ValidateVatFormat(vat, "^(PT)?[0-9]{9}$", countryCode);
                    break;
                case "GB":
                    //GB-Regno Unito	GB999 9999 99 or GB999 9999 99 999 or GBGD999 or GBHA999 (it)	1 block of 3 digits, 1 block of 4 digits and 1 block of 2 digits; or the above followed by a block of 3 digits;	or 1 block of 5 characters (it)
                    //result = Regex.Match(vat, "^(GB)?([0-9]{9}([0-9]{3})?|[a-zA-Z]{2}[0-9]{3})$").Success;
                    ValidateVatFormat(vat, "^(GB)?([0-9]{9}([0-9]{3})?|GD[0-9]{3}|HA[0-9]{3})$", countryCode);
                    break;
                case "CZ":
                    //CZ-Repubblica ceca	CZ99999999 or CZ999999999 or CZ9999999999 (it)	1 block of either 8, 9 or 10 digits (it)
                    ValidateVatFormat(vat, "^(CZ)?[0-9]{8,10}$", countryCode);
                    break;
                case "RO":
                    //RO-Romania	RO999999999	1 block of minimum 2 digits and maximum 10 digits (it)
                    ValidateVatFormat(vat, "^(RO)?[0-9]{2,10}$", countryCode);
                    break;
                case "SK":
                    //SK-Slovacchia	SK9999999999	1 block of 10 digits (it)
                    ValidateVatFormat(vat, "^(SK)?[0-9]{10}$", countryCode);
                    break;
                case "SI":
                    //SI-Slovenia	SI99999999	1 block of 8 digits (it)
                    ValidateVatFormat(vat, "^(SI)?[0-9]{8}$", countryCode);
                    break;
                case "ES":
                    //ES-Spagna	ESX9999999X	1 block of 9 characters (it) The first and last characters may be alpha or numeric; but they may not both be numeric
                    ValidateVatFormat(vat, "^((ES)?[a-zA-Z][0-9]{7}[a-zA-Z-0-9]$)|((ES)?[a-zA-Z][0-9]{7}[a-zA-Z]$)|((ES)?[0-9]{8}[a-zA-Z]$)", countryCode);
                    break;
                case "SE":
                    //SE-Svezia	SE999999999999	1 block of 12 digits (it)
                    ValidateVatFormat(vat, "^(SE)?[0-9]{12}$", countryCode);
                    break;
                case "HU":
                    //HU-Ungheria	HU99999999	1 block of 8 digits (it)
                    ValidateVatFormat(vat, "^(HU)?[0-9]{8}$", countryCode);
                    break;
                case "BG":
                    //BG-Bulgaria	BG999999999 or BG9999999999 (it)	1 block of 9 digits or 1 block of 10 digits (it)
                    ValidateVatFormat(vat, "^(BG)?[0-9]{9,10}$", countryCode);
                    break;
                case "HR":
                    //HR-Croazia	HR99999999999	1 block of 11 digits
                    ValidateVatFormat(vat, "^(HR)?[0-9]{11}$", countryCode);
                    break;
                default:
                    break;
            }
        }

        private void ValidateVatFormat(string vatValue, string regEx, string countryCode)
        {
            if (string.IsNullOrWhiteSpace(regEx) || countryCode == "IT")
            {
                int[] ListaPari = { 0, 2, 4, 6, 8, 1, 3, 5, 7, 9 };
                // normalizziamo la cifra
                if (vatValue.Length < 11)
                    vatValue = vatValue.PadLeft(11, '0');
                if (vatValue.StartsWith("IT"))
                    vatValue = vatValue.Substring(2);
                // lunghezza errata non fa neanche il controllo
                if (vatValue.Length == 11)
                {
                    int Somma = 0;
                    for (int k = 0; k < 11; k++)
                    {
                        string s = vatValue.Substring(k, 1);
                        // otteniamo contemporaneamente
                        // il valore, la posizione e testiamo se ci sono
                        // caratteri non numerici
                        int i = "0123456789".IndexOf(s);
                        if (i != -1)
                        {
                            int x = int.Parse(s);
                            if (k % 2 == 1) // Pari perchè iniziamo da zero
                                x = ListaPari[i];
                            Somma += x;
                        }
                    }
                    if ((Somma%10 == 0) && (Somma != 0))
                        return;
                }

                throw new WorkflowOperationException(MessageCodesCustomer.VLD_INVALID_VAT_FORMAT.AddPar(countryCode));
            }

            if(!Regex.Match(vatValue, regEx).Success)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_INVALID_VAT_FORMAT.AddPar(countryCode));
        }
    }
}