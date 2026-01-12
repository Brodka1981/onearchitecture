using Aruba.WebApi.Client;
using Aruba.Business.ReadModel;
using ImportCompanyConsole.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Excel = Microsoft.Office.Interop.Excel;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO;
using ImportCompanyConsole.DB.Interfaces;

namespace ImportCompanyConsole.Entities
{
    public struct ImpCliente
    {
        public string CodCli;
        public string ragSociale;
        public string Nome;
        public string Cognome;
        public string Piva;
        public string CF;
        public string Indirizzo;
        public string Cap;
        public string Citta;
        public string Provincia;
        public string Nazione;
        public string EmailAdmin;
        public string EmailTech;
        public string Telefono;
        public string Telefono2;
        public string Cellulare;
        public string Fax;
        public int CodPagamento;
        public string Banca;
        public double? Sconto;
        public string Agente;
        public int? Tipo;
        public bool? Privato;
        public string Categoria;
        public string Sottocategoria;
        public string CountryCode;
        public bool Abilitato;
        public bool EvasioneAutomatica;
        public string Attivazione;
        public bool EvasioneAutomaticaRinnovo;
        public string Gruppo;
        public bool? Sospeso;
        public bool? Dns;
        public string Note;
        public string Listino;
        public string ListinoPer;
        public string Password;
        public string AZ;
        public DateTime Data;
        public bool Reseller;
        public int IdCustomization;
        public string Account_ID;

        public void SetUser()
        {
            try
            {
                this.Data = DateTime.Now;
                this.Abilitato = true;

                if (String.IsNullOrEmpty(this.CF))
                {
                    if (this.Tipo == (int)Enums.CostumerType.Company_Business)
                    {
                        if (String.IsNullOrEmpty(this.Piva) && !String.IsNullOrEmpty(this.CF))
                        {
                            this.Piva = this.CF;
                        }

                        this.CF = this.Piva;
                    }
                }
            }
            catch
            {
                throw new Exception("Initialization error.");
            }
        }
    }

    class ImportFile
    {
        #region Constants

        public const string START = "IMPORTSTART";
        public const string CONFIGURATION_ERROR = "CONFIGURATION_ERROR";
        public const string EXCEL_ERROR = "EXCEL_ERROR";
        public const string API_ERROR = "API_ERROR";
        public const string OK = "OK";
        public const string END = "IMPORTEND";

        #endregion

        public void LoadExcel(string filepath, int? C_Row_Start, int? C_Row_End)
        {                                                 
            Console.WriteLine("Read Excel");

            var xlApp = new Excel.Application();
            
            var C_Row = 0;
            var C_Col = 0;

            var readModelInterfaceCommSysImport = new IMPORT_ReadModelInterface(Configurations.CompanyID, Configurations.BrandID);
            var writeModelInterfaceCommSysImport = new IMPORT_WriteModelInterface(Configurations.CompanyID, Configurations.BrandID);

            try
            {                
                writeModelInterfaceCommSysImport.WriteImportLogLine(START, String.Empty, 0, true, "Start Import");

                //Get already imported user list
                var importedUserList = readModelInterfaceCommSysImport.GetImportedUsers();

                //Open excel file (customer list is in sheet number 4)
                var xlWorkbook = xlApp.Workbooks.Open(filepath, 0, true, 5, "", "", true, Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                var xlWorksheet = (Excel._Worksheet)xlWorkbook.Sheets[4];
                var xlRange = xlWorksheet.UsedRange;

                //Check if the App.Config parameters StartRow and EndRow aren't both null or both not null
                if ((C_Row_Start == null && C_Row_End != null) || (C_Row_Start != null && C_Row_End == null))
                {              
                    var message = "StartRow and EndRow should be both null or both not null";
                    writeModelInterfaceCommSysImport.WriteImportLogLine(CONFIGURATION_ERROR, String.Empty, 0, false, message);                    
                    throw new Exception(message);                    
                }

                //If the App.Config parameters StartRow and EndRow are both null, 
                //the first row to read is the row with index = 2 and then calculate the last row with data
                if ((C_Row_Start == null) && (C_Row_End == null))
                {
                    C_Row_Start = 2;
                    C_Row_End = xlWorksheet.Cells.Find("*", Type.Missing, Excel.XlFindLookIn.xlValues, Excel.XlLookAt.xlWhole, Excel.XlSearchOrder.xlByRows, Excel.XlSearchDirection.xlPrevious, false, false, Type.Missing).Row;
                }

                var totalRow = C_Row_End - C_Row_Start + 1;
                var counter = 1;
                                                              
                long colCount = (long)Enums.AnagraficaTip.EndColumn;

                var user = new ImpCliente();

                #region Data Read and Import

                for (C_Row = (int)C_Row_Start; C_Row <= (int)C_Row_End; C_Row++)   // rows
                {
                    Console.WriteLine(String.Format("Importing row {0}/{1}", counter, totalRow));

                    user = new ImpCliente();

                    try
                    {
                        #region ROW READING

                        for (C_Col = 1; C_Col <= colCount; C_Col++)         // columns
                        {
                            if (Utility.IsNotNull(xlRange.Cells[C_Row, C_Col] as Excel.Range))
                            {
                                #region COLUMN READING

                                switch (C_Col)
                                {
                                    case (int)Enums.AnagraficaTip.CodCli:
                                        #region CodCli

                                        user.CodCli = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.RagSociale:
                                        #region RagSociale

                                        user.ragSociale = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Nome:
                                        #region Nome

                                        user.Nome = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Cognome:
                                        #region Cognome

                                        user.Cognome = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Piva:
                                        #region Piva

                                        user.Piva = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();
                                        //if (!string.IsNullOrEmpty(user.Piva))
                                        //{
                                        //    user.Piva = user.Piva.Replace("§", string.Empty);
                                        //}

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.CF:
                                        #region CF

                                        user.CF = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();
                                        //if (!string.IsNullOrEmpty(user.CF))
                                        //{
                                        //    user.CF = user.CF.Replace("§", string.Empty);
                                        //}

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Indirizzo:
                                        #region Indirizzo

                                        user.Indirizzo = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();
                                        //if (!string.IsNullOrEmpty(user.Indirizzo))
                                        //{
                                        //    user.Indirizzo = user.Indirizzo.Replace("§", string.Empty);
                                        //}

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Cap:
                                        #region Cap

                                        user.Cap = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();
                                        //if (!string.IsNullOrEmpty(user.Cap))
                                        //{
                                        //    user.Cap = user.Cap.Replace("§", string.Empty);
                                        //}

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Citta:
                                        #region Citta

                                        user.Citta = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Provincia:
                                        #region Provincia

                                        user.Provincia = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Nazione:
                                        #region Nazione

                                        user.Nazione = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.EmailAdmin:
                                        #region EmailAdmin

                                        user.EmailAdmin = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.EmailTech:
                                        #region EmailTech

                                        user.EmailTech = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Telefono:
                                        #region Telefono

                                        user.Telefono = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();
                                        //if (!string.IsNullOrEmpty(user.Telefono))
                                        //{
                                        //    user.Telefono = user.Telefono.Replace("§", string.Empty);
                                        //}

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Telefono2:
                                        #region Telefono2

                                        user.Telefono2 = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Cellulare:
                                        #region Cellulare

                                        user.Cellulare = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Fax:
                                        #region Fax

                                        user.Fax = (xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2.ToString();
                                        //if (!string.IsNullOrEmpty(user.Fax))
                                        //{ 
                                        //    user.Fax = user.Fax.Replace("§", string.Empty); 
                                        //}

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.CodPagamento:
                                        #region CondPagamento

                                        user.CodPagamento = (int)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Banca:
                                        #region Banca

                                        user.Banca = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Sconto:
                                        #region Sconto

                                        user.Sconto = (double)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Agente:
                                        #region Agente

                                        user.Agente = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Tipo:
                                        #region Tipo

                                        user.Tipo = Utility.CustType((string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2);

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Privato:
                                        #region Privato

                                        user.Privato = (bool?)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Categoria:
                                        #region Categoria

                                        user.Categoria = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Sottocategoria:
                                        #region Sottocategoria

                                        user.Sottocategoria = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.CountryCode:
                                        #region CountryCode

                                        user.CountryCode = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Abilitato:
                                        #region Abilitato

                                        user.Abilitato = (double)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2 == 1 ? true : false;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.EvasioneAutomatica:
                                        #region EvasioneAutomatica

                                        user.EvasioneAutomatica = (double)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2 == 1 ? true : false;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Attivazione:
                                        #region Attivazione

                                        user.Attivazione = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.EvasioneAutomaticaRinnovo:
                                        #region EvasioneAutomaticaRinnovo

                                        user.EvasioneAutomaticaRinnovo = (double)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2 == 1 ? true : false;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Gruppo:
                                        #region Gruppo

                                        user.Gruppo = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Sospeso:
                                        #region Sospeso

                                        user.Sospeso = (double)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2 == 1 ? true : false;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.DNS:
                                        #region DNS

                                        user.Dns = (double)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2 == 1 ? true : false;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Note:
                                        #region Note

                                        user.Note = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                    case (int)Enums.AnagraficaTip.Listino:
                                        #region Listino

                                        user.Listino = (string)(xlRange.Cells[C_Row, C_Col] as Excel.Range).Value2;

                                        #endregion
                                        break;
                                }   // end switch 
                                #endregion
                            }
                            // ********************************************************************************************************************************//
                        } //end for colonna

                        #endregion

                        if (!Utility.IsNotNull(user.CodCli))
                        {
                            throw new Exception("Missing Mandatory Data: Customer Code Missing");   
                        }

                        if (importedUserList.Contains(user.CodCli))
                        {
                            counter++;
                            continue;
                        }

                        user.SetUser();

                        #region Call API
                        try
                        {
                            //1. Authenticate
                            var sessionID = Guid.NewGuid().ToString();

                            var apiRequest = ApiHelper.Authenticate<ImportedCustomer>(Configurations.Login,
                                                                                       Configurations.Password,
                                                                                       Configurations.CompanyID,
                                                                                       Configurations.ClientIP,
                                                                                       Configurations.AppName,
                                                                                       sessionID,
                                                                                       Configurations.RequiredRole,
                                                                                       Configurations.BrandID);

                            //2. GetCountries
                            var apiResponseGetCountries = ApiHelper.GetCountries<Country[]>(apiRequest);

                            //3. PostImportCustomer                        
                            var importCustomerResult = ApiHelper.ImportCustomer<ImportedCustomer>(apiRequest, apiResponseGetCountries.Body, user);

                            if (importCustomerResult.Success)
                            {
                                writeModelInterfaceCommSysImport.WriteImportLogLine(OK, user.CodCli, C_Row, false, OK);
                            }
                            else
                            {
                                writeModelInterfaceCommSysImport.WriteImportLogLine(API_ERROR, user.CodCli, C_Row, false, importCustomerResult.ResultMessage);
                            }
                        }
                        catch (Exception ex)
                        {
                            var message = String.Format("IMPORTING ERROR\nCustomer: {0}\nExcel Row: {1}\nError: {2}", user.CodCli, C_Row, ex);
                            
                            Console.WriteLine("Importing failed for customer {0} (Row {1}).", user.CodCli, C_Row);
                            Logger.Write(message);

                            writeModelInterfaceCommSysImport.WriteImportLogLine(API_ERROR, user.CodCli, C_Row, false, message);
                        }

                        #endregion                        
                    }
                    catch (Exception ex)
                    {
                        var message = String.Format("ERROR READING EXCEL\nRow: {0}\nColumn: {1}\nError: {2}", C_Row, C_Col, ex);

                        Console.WriteLine("ERROR Row {0}:  Reading Excel Failed ", C_Row);
                        Logger.Write(message);

                        writeModelInterfaceCommSysImport.WriteImportLogLine(EXCEL_ERROR, user.CodCli, C_Row, false, message);
                    }

                    counter++;
                } // end for 

                #endregion
            }
            catch (Exception ex)
            {
                var message = String.Format("ERROR READING EXCEL\nError: {0}", ex); 
                Console.WriteLine("ERROR Row {0}:  Reading Excel Failed ", C_Row);
                Logger.Write(message);

                writeModelInterfaceCommSysImport.WriteImportLogLine(EXCEL_ERROR, String.Empty, 0, false, message);
            }
            finally
            {
                //Close Excel File
                xlApp.Quit();

                writeModelInterfaceCommSysImport.WriteImportLogLine(END, String.Empty, 0, true, "End Import");
            }
        }
    }
}
