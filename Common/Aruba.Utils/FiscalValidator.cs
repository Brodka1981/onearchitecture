using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.Utils
{
    public static class FiscalValidator
    {
        private static string ItCountryCode = "IT";
        private static string stringaMesi = "ABCDEHLMPRST";
        private static string regexFormalValidation = @"^([A-Za-z]{6}[0-9LMNPQRSTUVlmnpqrstuv]{2}[A-Za-z]{1}[0-9LMNPQRSTUVlmnpqrstuv]{2}[A-Za-z]{1}[0-9LMNPQRSTUVlmnpqrstuv]{3}[A -Za-z]{1})$";
        private static int CFLength = 16;
        private static Dictionary<string, string> vatRegEx = new Dictionary<string, string>()
        {
            { "AT", "^(AT)?U[0-9]{8}$" },
            { "BE", "^(BE)?0[0-9]{9}$" },
            { "CY", "^(CY)?[0-9]{8}[a-zA-Z]?$" },
            { "DK", "^(DK)?[0-9]{8}$" },
            { "EE", "^(EE)?[0-9]{9}$" },
            { "FI", "^(FI)?[0-9]{8}$" },
            { "FR", "^(FR)?[0-9A-Za-z]{2}[0-9]{9}$" },
            { "DE", "^(DE)?[0-9]{9}$" },
            { "GR", "^(EL)?[0-9]{9}$" },
            { "IE", "^(IE)?([0-9][A-Za-z0-9][0-9]{5}[A-Za-z]|[0-9]{7}[A-Za-z]{2})$" },
            { "LV", "^(LV)?[0-9]{11}$" },
            { "LT", "^(LT)?([0-9]{9}|[0-9]{12})$" },
            { "LU", "^(LU)?[0-9]{8}$" },
            { "MT", "^(MT)?[0-9]{8}$" },
            { "NL", "^(NL)?[0-9]{9}B[0-9]{2}$" },
            { "PL", "^(PL)?[0-9]{10}$" },
            { "PT", "^(PT)?[0-9]{9}$" },
            { "GB", "^(GB)?([0-9]{9}([0-9]{3})?|GD[0-9]{3}|HA[0-9]{3})$" },
            { "CZ", "^(CZ)?[0-9]{8,10}$" },
            { "RO", "^(RO)?[0-9]{2,10}$" },
            { "SK", "^(SK)?[0-9]{10}$" },
            { "SI", "^(SI)?[0-9]{8}$" },
            { "ES", "(^(ES)?[a-zA-Z][0-9]{7}[a-zA-Z]$)|(^(ES)?[a-zA-Z][0-9]{7}[0-9]$)|(^(ES)?[0-9][0-9]{7}[a-zA-Z]$)" },
            { "SE", "^(SE)?[0-9]{12}$" },
            { "HU", "^(HU)?[0-9]{8}$" },
            { "BG", "^(BG)?[0-9]{9,10}$" },
            { "HR", "^(HR)?[0-9]{11}$" }
        };


        public static bool IsVatValid(string vatNumber, string countryCode)
        {
            countryCode = countryCode.ToUpper();
            vatNumber = vatNumber.ToUpper();

            if (countryCode == ItCountryCode)
            {
                try
                {
                    // normalizziamo la cifra
                    if (vatNumber.StartsWith("IT"))
                        vatNumber = vatNumber.Substring(2);
                    if (vatNumber.Length != 11)
                        return false;

                    int tot = 0;
                    int dispari = 0;

                    for (int i = 0; i < 10; i += 2)
                        dispari += int.Parse(vatNumber.Substring(i, 1));

                    for (int i = 1; i < 10; i += 2)
                    {
                        tot = (int.Parse(vatNumber.Substring(i, 1))) * 2;
                        tot = (tot / 10) + (tot % 10);
                        dispari += tot;
                    }

                    int controllo = int.Parse(vatNumber.Substring(10, 1));

                    if (((dispari % 10) == 0 && (controllo == 0)) || ((10 - (dispari % 10)) == controllo))
                        return true;
                    else
                        return false;
                }
                catch
                {
                    return false;
                }
            }
            else
            {
                if (vatRegEx.ContainsKey(countryCode))
                {
                    return Regex.Match(vatNumber, vatRegEx[countryCode]).Success;
                }
                return true;
            }
        }

        public static bool IsFiscalCodeValid(string fiscalCode, string name, string surname, string countryCode, bool noName = false)
        {
            if (!noName)
            {
                if (string.IsNullOrWhiteSpace(fiscalCode) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(countryCode))
                {
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(fiscalCode) || string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(countryCode))
                {
                    return false;
                }

            }

            int annoSoglia = (DateTime.Now.Year - 100);

            if (countryCode == ItCountryCode)
            {
                var formalValidation = new Regex(regexFormalValidation);
                //Validazione formale + controllo correttezza nome cognome, cin e data di nascita
                if (!(formalValidation.Match(fiscalCode)).Success || !CheckLastChar(fiscalCode) || TryGetAge(fiscalCode, annoSoglia) < 0)
                {
                    return false;
                }
                //Controllo nome e cognome
                else if (!CheckFiscalCodeNameSurname(fiscalCode, name, surname,noName))
                {
                    return false;
                }
                //Controllo maggiore età
                else if (!CheckFiscalCodeMajorAge(fiscalCode, annoSoglia))
                {
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(fiscalCode) || fiscalCode.Length > 20)
                {
                    return false;
                }
            }
            return true;
        }

        public static bool IsFiscalCodeValidUnderage(string fiscalCode, string name, string surname, string countryCode, bool noName = false)
        {
            if (!noName)
            {
                if (string.IsNullOrWhiteSpace(fiscalCode) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(countryCode))
                {
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(fiscalCode) || string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(countryCode))
                {
                    return false;
                }
            }

            int annoSoglia = (DateTime.Now.Year - 100);

            if (countryCode == ItCountryCode)
            {
                var formalValidation = new Regex(regexFormalValidation);
                //Validazione formale + controllo correttezza nome cognome, cin e data di nascita
                if (!(formalValidation.Match(fiscalCode)).Success || !CheckLastChar(fiscalCode) || TryGetAge(fiscalCode, annoSoglia) < 0)
                {
                    return false;
                }
                //Controllo nome e cognome
                else if (!CheckFiscalCodeNameSurname(fiscalCode, name, surname, noName))
                {
                    return false;
                }
                //Deve essere minorenne
                else if (CheckFiscalCodeMajorAge(fiscalCode, annoSoglia))
                {
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(fiscalCode) || fiscalCode.Length > 20)
                {
                    return false;
                }
            }
            return true;
        }


        public static bool IsFiscaleCodeUderage(string fiscalCode)
        {
            int annoSoglia = (DateTime.Now.Year - 100);
            return !CheckFiscalCodeMajorAge(fiscalCode, annoSoglia);
        }

        /// <summary>
        /// Controllo su nome e cognome
        /// </summary>
        /// <param name="codFiscale"></param>
        /// <param name="cognome"></param>
        /// <param name="nome"></param>
        /// <returns></returns>
        private static bool CheckFiscalCodeNameSurname(string codFiscale, string nome, string cognome, bool noName = false)
        {
            string strVocali = "";
            string strConsonanti = "";
            string strCodFis = "";
            if (!noName)
            {
                if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(cognome))
                    return true;
            }
            else
            {
                if (string.IsNullOrEmpty(cognome))
                    return true;
            }
            // RICAVO IL COGNOME (123)
            foreach (char c in cognome.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length < 3)
            {
                if (strVocali.Length < 3)
                {
                    while (strVocali.Length < 3)
                    { strVocali += "X"; }
                }
                strConsonanti += strVocali.Substring(0, 3 - strConsonanti.Length);
            }

            if (strConsonanti.Length < 3)
                strConsonanti += ("XXX").Substring(0, 3 - strConsonanti.Length);

            strCodFis = strConsonanti.Substring(0, 3);

            if (noName)
            {
                return string.Equals(strCodFis, codFiscale.Substring(0, 3), StringComparison.InvariantCultureIgnoreCase);

            }
            //
            // RICAVO IL NOME (456)
            //
            strVocali = "";
            strConsonanti = "";
            foreach (char c in nome.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length >= 4)
                strConsonanti = strConsonanti.Substring(0, 1) + strConsonanti.Substring(2, 2);
            else if (strConsonanti.Length == 3)
            {
                //strConsonanti = strConsonanti;
            }
            else if (strConsonanti.Length < 3)
            {
                //                                 ""     +    IO
                //strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                //if (strConsonanti.Length < 3)
                //    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);

                strConsonanti = ((string)(strConsonanti + strVocali));
                if (strConsonanti.Length < 3)
                {
                    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);
                }
                else
                {
                    strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                }
            }

            strCodFis += strConsonanti.Substring(0, 3);


            return string.Equals(strCodFis, codFiscale.Substring(0, 6), StringComparison.InvariantCultureIgnoreCase);

        }

        /// <summary>
        /// Controllo su maggiore eta in base alla data di nascita del codice fiscale
        /// </summary>
        /// <param name="codFiscale"></param>
        /// <param name="annoDiSoglia"></param>
        private static bool CheckFiscalCodeMajorAge(string codFiscale, int annoDiSoglia)
        {
            int age = TryGetAge(codFiscale, annoDiSoglia);

            if (age < 1)
                return false;

            return age >= 18;
        }

        /// <summary>
        /// Controllo sul cin
        /// </summary>
        /// <param name="codFiscale"></param>
        /// <returns></returns>
        private static bool CheckLastChar(string codFiscale)
        {
            codFiscale = codFiscale.ToUpper();
            bool isValid = true;

            int tempNum = 0;
            int i = 0;
            int appo = 0;

            while (true)
            {
                char c = codFiscale[i];
                //I DISPARI
                appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
                if (i >= 15 || i >= codFiscale.Length)
                    break;

                c = codFiscale[i];

                //I PARI
                appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
            }

            tempNum %= 26;
            string lastChar = ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);

            if (!string.Equals(codFiscale.Last().ToString(), lastChar, StringComparison.InvariantCultureIgnoreCase))
            {
                isValid = false;

                string cfOmoCodico = ConvertAllCodiceFiscaleXOmocodia(codFiscale);
                string cfCalcolato = codFiscale.Substring(0, codFiscale.Length - 1);
                cfCalcolato += lastChar;

                if (cfCalcolato == cfOmoCodico)
                {
                    isValid = true;
                }
            }
            return isValid;
        }

        /// <summary>
        /// Converte il CodiceFiscale se Onocodico nel codice fiscale 'Originale'
        /// </summary>
        /// <param name="codiceFiscale">Se il CF è [xxxyyy99z00a123z] sono la sottostringa "99,00,123"</param>
        /// <returns>restituisce il vero CodiceFiscale</returns>
        private static string ConvertAllCodiceFiscaleXOmocodia(string codiceFiscale)
        {
            if (!Regex.IsMatch(codiceFiscale, "^[A-Za-z]{6}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{3}[A -Za-z]{1}$", RegexOptions.IgnoreCase))
                return codiceFiscale;     //NON è Omocodiaco
            else
            {
                //PUO ESSERE OMOCODIACO:

                //Per prima cosa controllo se l'ultima cifra e corretta rispetto alle altre
                string strCodFis = codiceFiscale.Substring(0, 15);

                #region Mi calcolo l'ultima cifra in base al codice fiscale ricreato
                int tempNum = 0;
                int i = 0;
                int appo = 0;

                while (true)
                {
                    char c = strCodFis[i];
                    //I DISPARI
                    appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                    if (i >= 15 || i > strCodFis.Length)
                        break;

                    c = strCodFis[i];

                    //I PARI
                    appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                }

                tempNum %= 26;
                strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);
                #endregion

                if (strCodFis != codiceFiscale)
                    return codiceFiscale;

                //Le cifre sono sostituite da caratteri (a partire da quello più a destra) secondo la Tabella B
                //Ci sono arrivati codici fiscale da parte dei clienti per cui non era l'ultima lettera quella piu a destra quella cambiata
                Dictionary<string, string> tabellaB = new Dictionary<string, string>();
                #region inizializza Tabella B
                tabellaB.Add("L", "0");
                tabellaB.Add("M", "1");
                tabellaB.Add("N", "2");
                tabellaB.Add("P", "3");
                tabellaB.Add("Q", "4");
                tabellaB.Add("R", "5");
                tabellaB.Add("S", "6");
                tabellaB.Add("T", "7");
                tabellaB.Add("U", "8");
                tabellaB.Add("V", "9");
                #endregion

                //Devo prendere i caratteri in posizione 6, 7, 9, 10, 12, 13 e 14
                List<int> Posomocodici = new List<int>();
                #region inizializza Tabella Pos omocodici
                Posomocodici.Add(6);
                Posomocodici.Add(7);
                Posomocodici.Add(9);
                Posomocodici.Add(10);
                Posomocodici.Add(12);
                Posomocodici.Add(13);
                Posomocodici.Add(14);
                #endregion

                foreach (int Pos in Posomocodici)
                {
                    string carattere = codiceFiscale.Substring(Pos, 1);
                    if (tabellaB.ContainsKey(carattere))
                        codiceFiscale = codiceFiscale.Substring(0, Pos) + tabellaB[carattere] + codiceFiscale.Substring(Pos + 1);
                }
                strCodFis = codiceFiscale.Substring(0, 15);

                #region Mi calcolo l'ultima cifra in base al codice fiscale ricreato
                tempNum = 0;
                i = 0;
                appo = 0;

                while (true)
                {
                    char c = strCodFis[i];
                    //I DISPARI
                    appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                    if (i >= 15 || i > strCodFis.Length)
                        break;

                    c = strCodFis[i];

                    //I PARI
                    appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                }

                tempNum %= 26;
                strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);
                #endregion

                return strCodFis;
            }
        }

        private static int TryGetAge(string codFiscale, int annoDiSoglia)
        {
            int age = -1;

            try
            {
                codFiscale = codFiscale.ToUpper();
                string stringaDataNascita = codFiscale.Substring(6, 5);
                string carattereMese = stringaDataNascita.Substring(2, 1);

                int annoNascitaCalcolato = 1900 + Convert.ToInt32(stringaDataNascita.Substring(0, 2));
                annoNascitaCalcolato = annoNascitaCalcolato < annoDiSoglia ? 2000 + Convert.ToInt32(stringaDataNascita.Substring(0, 2)) : annoNascitaCalcolato;

                int meseNascita = stringaMesi.IndexOf(carattereMese) + 1;
                int giornoNacita = Convert.ToInt32(stringaDataNascita.Substring(3, 2));

                if (giornoNacita > 40)
                    giornoNacita -= 40;

                DateTime dataNascitaCalcolata = new DateTime(annoNascitaCalcolato, meseNascita, giornoNacita);

                age = GetAge(dataNascitaCalcolata);
            }
            catch
            {
            }

            return age;
        }

        private static int GetAge(DateTime birhtDay)
        {
            DateTime now = DateTime.Today;
            int age = now.Year - birhtDay.Year;

            if (now < birhtDay.AddYears(age))
                age--;

            return age;
        }

        public static bool IsFormalFiscalCodeValid(string fiscalCode, string countryCode, bool italian = false)
        {
            int annoSoglia = (DateTime.Now.Year - 100);

            if (countryCode == ItCountryCode || italian)
            {
                if (string.IsNullOrWhiteSpace(fiscalCode))
                {
                    return false;
                }

                if (!CheckFiscalCodeLength(fiscalCode))
                {
                    return false;
                }

                if (!FormalValidation(fiscalCode) || !CheckLastChar(fiscalCode) || TryGetAge(fiscalCode, annoSoglia) < 0)
                {
                    return false;
                }
            }
            else
            {
                if (fiscalCode != null && fiscalCode.Length > 20)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Controllo lunghezza codice fiscale
        /// </summary>
        /// <param name="codFiscale"></param>
        /// <returns></returns>
        private static bool CheckFiscalCodeLength(string codFiscale)
        {
            return codFiscale.Length == CFLength;
        }

        /// <summary>
        /// Validazione formale con regular expression
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static bool FormalValidation(string value)
        {
            var formalValidation = new Regex(regexFormalValidation);
            return (formalValidation.Match(value)).Success;
        }
    }
}