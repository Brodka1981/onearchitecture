using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using iText.Forms;
using iText.Forms.Fields;
using iText.Kernel.Pdf;
using iText.License;
using iText.License.Volume;
using System;
using System.Collections.Generic;
using System.IO;

namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Common
{
    public class PdfFileUtility
    {
        private readonly string inputPdfPath;
        private readonly string outputPdfPath;
        private readonly string nomeField = "Nome";
        private readonly string cognomeField = "Cognome";
        private readonly string codiceFiscaleField = "CodiceFiscale";
        private readonly string dataField = "DataNascita";
        private readonly string sessoField = "Sesso";
        private readonly string tipoeNumeroDocumentoField = "TipoeNumeroDocumento";
        private readonly string casellaPec = "casellapec";
        private readonly string pIvaTitolareField = "PIvaTitolare";
        private readonly string ragioneSocialeAziendaField = "RagioneSocialeAzienda";
        private readonly string codiceFiscaleAziendaField = "CodiceFiscaleAzienda";
        private readonly string nuovoIndirizzoEmailField = "NuovoIndirizzoEmail";
        private readonly string nuovoRecapitoTelefonicoField = "NuovoRecapitoTelefonico";
        private readonly string nuovoOTPDisplayField = "NuovoOTPDisplay";
        private readonly string tipologiaField = "Tipologia";
        private readonly string CheckNuovoIndirizzo = "CheckNuovoIndirizzo";
        private readonly string CheckNuovoRecapito = "CheckNuovoRecapito";
        private readonly string CheckOTPDisplay = "CheckOTPDisplay";
        private readonly RequestChangeDataNoAuthOnline _dossier;

        public PdfFileUtility(RequestChangeDataNoAuthOnline dossier, string dossierId, string inputPdfPath, string outputPdfPath, string iTextKeyLicescePath)
        {
            this.inputPdfPath = inputPdfPath;

            try
            {
                /*
                 * NuGet resolves dependencies at build time, but it doesn't automatically propagate
                 * them to dependent projects unless they are explicitly referenced. 
                 * This behavior prevents unnecessary or unused files from bloating the output directory.
                 * This ensures the compiler and linker recognize the DLL as being used, 
                 * so it will copy it to the output directory
                 * 
                 * It's not good...but it works
                 */
                var forceCopy = typeof(VolumeData);
                var a = forceCopy.FullName;

                LicenseKey.LoadLicenseFile(iTextKeyLicescePath);
            }
            catch (Exception)
            {
                // TODO: trace error 
            }

            this.outputPdfPath = outputPdfPath.Replace("{idDossier}", dossierId);
            string directoryPath = Path.GetDirectoryName(this.outputPdfPath);
            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            this._dossier = dossier;
        }
        public string FillPdf_and_Save()
        {

            PdfDocument pdfDoc = new PdfDocument(new PdfReader(inputPdfPath), new PdfWriter(outputPdfPath));
            PdfAcroForm form = PdfAcroForm.GetAcroForm(pdfDoc, true);

            var fields = form.GetFormFields();


            string _tipologia = "CheckPrivato";
            if (_dossier.Subject.SubjectType == ChangeDataNoAuthOnlineSubjectTypes.PersonaFisica
                || _dossier.Subject.SubjectType == ChangeDataNoAuthOnlineSubjectTypes.LiberoProfessionista
                || _dossier.Subject.SubjectType == ChangeDataNoAuthOnlineSubjectTypes.DittaIndividuale)
            {
                WriteText(fields, nomeField, _dossier.Subject.FirstName ?? "");
                WriteText(fields, cognomeField, _dossier.Subject.LastName ?? "");
                WriteText(fields, codiceFiscaleField, _dossier.Subject.FiscalCode ?? "");

                var birthDate = GetBirthDate(_dossier.Subject.FiscalCode);
                var birthDateString = birthDate.HasValue ? birthDate.Value.ToString("dd/MM/yyyy") : "";

                WriteText(fields, dataField, birthDateString);

                string GenderX = GetGender(_dossier.Subject.FiscalCode) == 'M' ? "/M" : "/F";
                WriteText(fields, sessoField, GenderX);
            }
            else
            {
                WriteText(fields, nomeField, "");
                WriteText(fields, cognomeField, "");
                WriteText(fields, codiceFiscaleField, "");
                WriteText(fields, dataField, "");
                WriteText(fields, sessoField, "");
            }
            WriteText(fields, tipoeNumeroDocumentoField, "");
            if (_dossier.Subject.SubjectType == ChangeDataNoAuthOnlineSubjectTypes.LiberoProfessionista
                || _dossier.Subject.SubjectType == ChangeDataNoAuthOnlineSubjectTypes.DittaIndividuale)
            {
                _tipologia = "CheckDittaIndividuale";

                WriteText(fields, pIvaTitolareField, _dossier.Subject.VatCode ?? "");
            }
            else
            {
                WriteText(fields, pIvaTitolareField, "");
            }

            if (_dossier.Subject.SubjectType == ChangeDataNoAuthOnlineSubjectTypes.Azienda
               || _dossier.Subject.SubjectType == ChangeDataNoAuthOnlineSubjectTypes.PubblicaAmministrazione
               || _dossier.Subject.SubjectType == ChangeDataNoAuthOnlineSubjectTypes.NoProfit)
            {
                _tipologia = "CheckAzienda";

                WriteText(fields, ragioneSocialeAziendaField, _dossier.Subject.BusinessName ?? "");
                WriteText(fields, codiceFiscaleAziendaField, _dossier.Subject.FiscalCode ?? "");
            }
            else
            {
                WriteText(fields, ragioneSocialeAziendaField, "");
                WriteText(fields, codiceFiscaleAziendaField, "");
            }

            WriteText(fields, tipologiaField, _tipologia); //in qualità di

            WriteText(fields, casellaPec, _dossier.Pec ?? "");

            string _contatti = "";
            if (!string.IsNullOrEmpty(_dossier.NewEmail))
            {
                _contatti = "/CheckNuovoIndirizzo";
                WriteText(fields, CheckNuovoIndirizzo, _contatti);
                WriteText(fields, nuovoIndirizzoEmailField, _dossier.NewEmail ?? "");
            }
            if (!string.IsNullOrEmpty(_dossier.NewMobilePhone ?? ""))
            {
                _contatti = "/CheckNuovoRecapito";
                WriteText(fields, CheckNuovoRecapito, _contatti);
                WriteText(fields, nuovoRecapitoTelefonicoField, _dossier.NewMobilePhone ?? "");
            }
            if (!string.IsNullOrEmpty(_dossier.NewOtpSerialNumber ?? ""))
            {
                _contatti = "/CheckNuovoOTPDisplay";
                WriteText(fields, CheckOTPDisplay, _contatti);
                WriteText(fields, nuovoOTPDisplayField, _dossier.NewOtpSerialNumber ?? "");
            }

            // Save the changes
            pdfDoc.Close();
            File.ReadAllBytes(outputPdfPath);
            return outputPdfPath;

        }

        //private static void WriteText(ref XGraphics gfx, string text, ref XFont font, int xXis, int yXis, ref PdfPage page)
        //{
        //    gfx.DrawString(text, font, XBrushes.Black, new XRect(xXis, yXis, page.Width, page.Height), XStringFormats.TopLeft);

        //}

        private static void WriteText(IDictionary<string, PdfFormField> fields, string fieldName, string value)
        {
            try
            {
                if (fields.ContainsKey(fieldName) && fields[fieldName] != null)
                {
                    fields[fieldName].SetValue(value);
                    fields[fieldName].SetReadOnly(true);
                }
            }
            catch (Exception) { }
        }

        #region Old code for pdf with AcroForm
        //private static void WriteText(PdfAcroForm form, string fieldName, string value)
        //{
        //    // Gestione di campi di testo
        //    PdfTextField textField = form.Fields[fieldName] as PdfTextField;
        //    PdfCheckBoxField checkBoxField = form.Fields[fieldName] as PdfCheckBoxField;
        //    PdfRadioButtonField radioButtonField = form.Fields[fieldName] as PdfRadioButtonField;
        //    PdfSignatureField signatureField = form.Fields[fieldName] as PdfSignatureField;

        //    if (textField != null)
        //    {
        //        PdfTextField NomeField = (PdfTextField)(form.Fields[fieldName]);
        //        NomeField.Value = new PdfString(value);
        //        textField.ReadOnly = true;  // Imposta il campo come "sola lettura"
        //        NomeField.BackColor = XColor.FromArgb(255, 255, 0, 0);
        //        NomeField.ForeColor = XColor.FromArgb(255, 0, 0, 0);
        //        NomeField.Font = new XFont("Arial", 10);
        //    }
        //    // Gestione di CheckBox
        //    else if (checkBoxField != null)
        //    {
        //        checkBoxField.Checked = true;
        //        checkBoxField.ReadOnly = true;  // Imposta il campo come "sola lettura"
        //    }
        //    // Gestione di RadioButton
        //    else if (radioButtonField != null)
        //    {
        //        // Imposta il valore del radio button (il valore deve corrispondere all'opzione disponibile)
        //        radioButtonField.Value = new PdfName(value);
        //        radioButtonField.ReadOnly = true;  // Imposta il campo come "sola lettura"
        //    }
        //    // Gestione di Signature
        //    else if (signatureField != null)
        //    {
        //        signatureField.Value = new PdfString(value);
        //        signatureField.ReadOnly = true;  // Imposta il campo come "sola lettura"

        //    }
        //}

        //private static void WriteText(ref XGraphics gfx, string text, ref XFont font, int xXis, int yXis, ref PdfPage page)
        //{
        //    gfx.DrawString(text, font, XBrushes.Black, new XRect(xXis, yXis, page.Width, page.Height), XStringFormats.TopLeft);

        //}

        //private static void WriteText(PdfAcroForm form, string fieldName, string value)
        //{
        //    // Gestione di campi di testo
        //    PdfTextField textField = form.Fields[fieldName] as PdfTextField;
        //    PdfCheckBoxField checkBoxField = form.Fields[fieldName] as PdfCheckBoxField;
        //    PdfRadioButtonField radioButtonField = form.Fields[fieldName] as PdfRadioButtonField;
        //    PdfSignatureField signatureField = form.Fields[fieldName] as PdfSignatureField;

        //    if (textField != null)
        //    {
        //        PdfTextField NomeField = (PdfTextField)(form.Fields[fieldName]);
        //        NomeField.Value = new PdfString(value);
        //        textField.ReadOnly = true;  // Imposta il campo come "sola lettura"
        //        NomeField.BackColor = XColor.FromArgb(255, 255, 0, 0);
        //        NomeField.ForeColor = XColor.FromArgb(255, 0, 0, 0);
        //        NomeField.Font = new XFont("Arial", 10);
        //    }
        //    // Gestione di CheckBox
        //    else if (checkBoxField != null)
        //    {
        //        checkBoxField.Checked = true;
        //        checkBoxField.ReadOnly = true;  // Imposta il campo come "sola lettura"
        //    }
        //    // Gestione di RadioButton
        //    else if (radioButtonField != null)
        //    {
        //        // Imposta il valore del radio button (il valore deve corrispondere all'opzione disponibile)
        //        radioButtonField.Value = new PdfName(value);
        //        radioButtonField.ReadOnly = true;  // Imposta il campo come "sola lettura"
        //    }
        //    // Gestione di Signature
        //    else if (signatureField != null)
        //    {
        //        signatureField.Value = new PdfString(value);
        //        signatureField.ReadOnly = true;  // Imposta il campo come "sola lettura"

        //    }
        //}
        #endregion
        private static char GetGender(string codiceFiscale)
        {
            if (string.IsNullOrEmpty(codiceFiscale) || codiceFiscale.Length != 16)
                throw new ArgumentException("Invalid codice fiscale.");

            string dayOfBirthPart = codiceFiscale.Substring(9, 2);
            int dayOfBirth;
            if (!int.TryParse(dayOfBirthPart, out dayOfBirth))
                throw new ArgumentException("Invalid day of birth part in codice fiscale.");

            return dayOfBirth > 31 ? 'F' : 'M';
        }

        private static DateTime? GetBirthDate(string fiscalCode)
        {
            if (string.IsNullOrEmpty(fiscalCode))
            {
                throw new ArgumentException("Codice fiscale nullo o vuoto.");
            }

            if (fiscalCode.Length != 16)
            {
                throw new ArgumentException("Codice fiscale deve essere di 16 caratteri.");
            }

            // Mappa per il mese
            Dictionary<char, int> monthsMap = new Dictionary<char, int>
            {
                { 'A', 1 }, { 'B', 2 }, { 'C', 3 }, { 'D', 4 }, { 'E', 5 }, { 'H', 6 },
                { 'L', 7 }, { 'M', 8 }, { 'P', 9 }, { 'R', 10 }, { 'S', 11 }, { 'T', 12 }
            };

            // Estrarre anno, mese e giorno/sesso
            string yearStr = fiscalCode.Substring(6, 2);
            char monthChar = fiscalCode[8];
            string dayStr = fiscalCode.Substring(9, 2);
            int year, month, day;

            if (!int.TryParse(yearStr, out year))
            {
                throw new ArgumentException("Anno non valido nel codice fiscale.");
            }

            if (!monthsMap.TryGetValue(monthChar, out month))
            {
                throw new ArgumentException("Mese non valido nel codice fiscale.");
            }

            if (!int.TryParse(dayStr, out day))
            {
                throw new ArgumentException("Giorno/sesso non valido nel codice fiscale.");
            }

            if (day > 40) // Il sesso è femminile
            {
                day -= 40;
            }

            // Determinare il secolo dell'anno di nascita
            int currentYear = DateTime.Now.Year % 100;
            int century = (year <= currentYear) ? 2000 : 1900;
            year += century;

            try
            {
                DateTime birthDate = new DateTime(year, month, day);
                return birthDate;
            }
            catch (Exception)
            {
                throw new ArgumentException("Data di nascita non valida nel codice fiscale.");
            }
        }
    }
}
