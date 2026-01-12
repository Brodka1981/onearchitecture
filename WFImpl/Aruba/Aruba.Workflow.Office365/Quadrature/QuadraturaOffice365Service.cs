using Aruba.Business.ReadModel;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO.Compression;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Office365
{
    public static class QuadraturaOffice365Service
    {
        public static List<QuadraturaOffice365> CreateQuadratureFromEstrazioni(ConcurrentBag<QuadraturaEstrazioneDatiOffice365> estrazioniMS365, ConcurrentBag<QuadraturaEstrazioneDatiAruba> estrazioniAruba)
        {
            try
            {
                ConcurrentBag<QuadraturaOffice365> quadrature = new ConcurrentBag<QuadraturaOffice365>();
                ConcurrentBag<Tuple<QuadraturaEstrazioneDatiOffice365, QuadraturaEstrazioneDatiAruba>> estrazioniMS365WithAruba = new ConcurrentBag<Tuple<QuadraturaEstrazioneDatiOffice365, QuadraturaEstrazioneDatiAruba>>();
                ConcurrentBag<QuadraturaEstrazioneDatiAruba> estrazioniArubaNonSuMS365 = new ConcurrentBag<QuadraturaEstrazioneDatiAruba>();

                //Metcho le estrazioni Office al suo omonimo quadratura, se presente
                foreach (var estrazioneOffice in estrazioniMS365)
                {
                    QuadraturaEstrazioneDatiAruba estrazioneAruba = null;
                    estrazioneAruba = estrazioniAruba.Where(x =>
                        x.IdSottoscrizione != null && estrazioneOffice.IdSottoscrizione != null && x.IdSottoscrizione.Trim().Equals(estrazioneOffice.IdSottoscrizione.Trim())
                    ).FirstOrDefault();
                    estrazioniMS365WithAruba.Add(new Tuple<QuadraturaEstrazioneDatiOffice365, QuadraturaEstrazioneDatiAruba>(estrazioneOffice, estrazioneAruba));
                }

                //Creo ed aggiungo tutte le quadrature con estrazioni Office + Aruba o solo Office
                foreach (var estrazione in estrazioniMS365WithAruba)
                {
                    QuadraturaOffice365 quadratura = new QuadraturaOffice365(estrazione.Item1, estrazione.Item2);
                    quadrature.Add(quadratura);
                }

                //Prendo le quadrature solo Aruba (non presenti su Office)
                IEnumerable<QuadraturaEstrazioneDatiAruba> enumEstrazioniArubaNonSuMS365 = estrazioniAruba.Where(estrazioneAruba =>
                   (estrazioneAruba.IdSottoscrizione == null) ||
                   !quadrature.Where(x => x.SubscriptionIdAruba.Value != null).Any(x => x.SubscriptionIdAruba.Value.Equals(estrazioneAruba.IdSottoscrizione))
                );
                estrazioniArubaNonSuMS365 = new ConcurrentBag<QuadraturaEstrazioneDatiAruba>(enumEstrazioniArubaNonSuMS365);

                //Creo le quadrature solo Aruba (non presenti su Office)
                foreach (var estrazionEArubaNonSuMS365 in estrazioniArubaNonSuMS365)
                {
                    QuadraturaOffice365 quadratura = new QuadraturaOffice365(null, estrazionEArubaNonSuMS365);
                    quadrature.Add(quadratura);
                }


                return quadrature.ToList();
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static byte[] CreateHtmlQuadrature(List<QuadraturaOffice365> quadrature)
        {
            try
            {

                quadrature = quadrature.OrderByDescending(item => item.HasDiscrepanze)  
                                      .ThenBy(item => item.HasDiscrepanze && (item.nonpresenteAruba || item.nonpresente365) && !(!item.nonpresente365 && !item.nonpresenteAruba))  
                                      .ThenBy(item => item.HasDiscrepanze && !item.nonpresente365 && !item.nonpresenteAruba) 
                                      .ThenBy(item => !item.HasDiscrepanze && !item.ignoraDiscrepanze)  
                                      .ThenBy(item => !item.HasDiscrepanze && item.ignoraDiscrepanze) 
                                      .ToList();

                List<QuadraturaOffice365> quadratureConDiscrepanze = quadrature.Where(x => x.HasDiscrepanze == true).ToList();
                List<QuadraturaOffice365> quadratureConErrori = quadrature.Where(x => x.exception365 != null || x.exceptionAruba != null).ToList();
                List<QuadraturaOffice365> quadratureNonSuAruba = quadrature.Where(x => x.nonpresenteAruba).ToList();
                List<QuadraturaOffice365> quadratureNonSu365 = quadrature.Where(x => x.nonpresente365).ToList();
                int numeroDiscrepanze = 0;
                int quadratureTot = 0;
                string trQuadrature = "";
                string html = "";

                foreach (var quadratura in quadrature)
                {
                    quadratureTot++;

                    bool hasError = quadratura.exception365 != null || quadratura.exceptionAruba != null;
                    bool hasDiscrepanze = quadratura.HasDiscrepanze;
                    bool nonpresenteAruba = quadratura.nonpresenteAruba;
                    bool nonpresente365 = quadratura.nonpresente365;

                    numeroDiscrepanze += quadratura.NumDiscreapanze;

                    trQuadrature += $@"
                    <tr class=""quadratura {(nonpresente365 ? "quadratura-nonpresente365" : "")}  {(nonpresenteAruba ? "quadratura-nonpresenteAruba" : "")} {(hasError ? "quadratura-error" : "")} {(hasDiscrepanze ? "quadratura-discrepanza" : "")}"">
                        <td style=""text-align: center;"">
                        {(
                        quadratura.NomeClienteMS365.HasDiscrepanza ||
                        quadratura.NomeClienteAruba.HasDiscrepanza ||
                        quadratura.IdTenantAruba.HasDiscrepanza ||
                        quadratura.IdTenantMS365.HasDiscrepanza ||
                        quadratura.SubscriptionIdAruba.HasDiscrepanza ||
                        quadratura.SubscriptionIdMS365.HasDiscrepanza ||
                        quadratura.IdUtenteAmministratoreAruba.HasDiscrepanza ||
                        quadratura.IdUtenteAmministratore365.HasDiscrepanza ||
                        quadratura.StatoServizioAruba.HasDiscrepanza ||
                        quadratura.StatoServizioMS365.HasDiscrepanza ||
                        quadratura.PacchettoAcquistatoAruba.HasDiscrepanza ||
                        quadratura.PacchettoAcquistatoMS365.HasDiscrepanza ||
                        quadratura.NumeroLicenzeAruba.HasDiscrepanza ||
                        quadratura.NumeroLicenzeMS365.HasDiscrepanza ||
                        quadratura.DataAttivazioneAruba.HasDiscrepanza ||
                        quadratura.DataAttivazioneMS365.HasDiscrepanza ||
                        quadratura.DataScadenzaAruba.HasDiscrepanza ||
                        quadratura.DataScadenzaMS365.HasDiscrepanza ||
                        quadratura.DominioPrimarioAruba.HasDiscrepanza ||
                        quadratura.DominioPrimarioMS365.HasDiscrepanza ||
                        quadratura.DominioClienteAruba.HasDiscrepanza ||
                        quadratura.DominioClienteMS365.HasDiscrepanza ?
                    '1' : '0')}</td>
                        <td>{(!nonpresenteAruba ? "1" : "0")}</td>
                        <td>{(!nonpresente365 ? "1" : "0")}</td>
                        <td>{(quadratura.exceptionAruba != null ? "1" : "0")}</td>
                        <td>{(quadratura.exception365 != null ? "1" : "0")}</td>
                        <td {(quadratura.exceptionAruba != null ? "style=\"background-color: #fadede;\"" : "")}>{(quadratura.exceptionAruba != null ? quadratura.exceptionAruba.Message : "")}</td>
                        <td {(quadratura.exception365 != null ? "style=\"background-color: #fadede;\"" : "")}>{(quadratura.exception365 != null ? quadratura.exception365.Message : "")}</td>
                        <td {(quadratura.StatoServizioAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.StatoServizioAruba.Value}</td>
                        <td {(quadratura.StatoServizioMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.StatoServizioMS365.Value}</td>
                        <td {(quadratura.IdAnagrafica.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.IdAnagrafica.Value}</td>
                        <td {(quadratura.UsernameAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.UsernameAruba.Value}</td>
                        <td {(quadratura.NomeClienteAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.NomeClienteAruba.Value}</td>
                        <td {(quadratura.NomeClienteMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.NomeClienteMS365.Value}</td>
                        <td {(quadratura.IdTenantAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.IdTenantAruba.Value}</td>
                        <td {(quadratura.IdTenantMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.IdTenantMS365.Value}</td>
                        <td {(quadratura.SubscriptionIdAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.SubscriptionIdAruba.Value}</td>
                        <td {(quadratura.SubscriptionIdMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.SubscriptionIdMS365.Value}</td>
                        <td {(quadratura.IdUtenteAmministratoreAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.IdUtenteAmministratoreAruba.Value}</td>
                        <td {(quadratura.IdUtenteAmministratore365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.IdUtenteAmministratore365.Value}</td>
                        <td {(quadratura.PacchettoAcquistatoAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.PacchettoAcquistatoAruba.Value}</td>
                        <td {(quadratura.PacchettoAcquistatoMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.PacchettoAcquistatoMS365.Value}</td>
                        <td {(quadratura.NumeroLicenzeAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.NumeroLicenzeAruba.Value}</td>
                        <td {(quadratura.NumeroLicenzeMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.NumeroLicenzeMS365.Value}</td>
                        <td {(quadratura.DataAttivazioneAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DataAttivazioneAruba.Value?.ToString("d/M/yyyy HH:mm")}</td>
                        <td {(quadratura.DataAttivazioneMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DataAttivazioneMS365.Value?.ToString("d/M/yyyy HH:mm")}</td>
                        <td {(quadratura.DataScadenzaAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DataScadenzaAruba.Value?.ToString("d/M/yyyy HH:mm")}</td>
                        <td {(quadratura.DataScadenzaMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DataScadenzaMS365.Value?.ToString("d/M/yyyy HH:mm")}</td>
                        <td {(quadratura.DominioPrimarioAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DominioPrimarioAruba.Value}</td>
                        <td {(quadratura.DominioPrimarioMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DominioPrimarioMS365.Value}</td>
                        <td {(quadratura.DominioClienteAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DominioClienteAruba.Value}</td>
                        <td {(quadratura.DominioClienteMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DominioClienteMS365.Value}</td>
                        <td {(quadratura.RinnovoAutomaticoMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{(quadratura.RinnovoAutomaticoMS365.Value == null ? "0" : (bool)quadratura.RinnovoAutomaticoMS365.Value ? "1" : "0")}</td>
                        <td {(quadratura.RinnovoAutomaticoAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{(quadratura.RinnovoAutomaticoAruba.Value == null ? "0" : (bool)quadratura.RinnovoAutomaticoAruba.Value ? "1" : "0")}</td>
                        <td {(quadratura.DurataTermineMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DurataTermineMS365.Value}</td>
                        <td {(quadratura.DurataRinnovoAutomaticoAruba.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.DurataRinnovoAutomaticoAruba.Value}</td>
                        <td {(quadratura.FrequenzaFatturazioneMS365.HasDiscrepanza ? "style=\"background-color: #FAA0A0;\"" : "")}>{quadratura.FrequenzaFatturazioneMS365.Value}</td>
                    </tr>";
                }

                html = $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <title>Quadrature Office365 {DateTime.Now.ToShortDateString()}</title>
                        <style>

                        .tableFixHead {{overflow: auto;
                          height:  calc(100vh - 100px);
                          box-sizing: border-box;
                          margin: 0;
                          padding: 0;
                        }}

                        thead tr {{
                         position: sticky;
                         top: 100px;
                        }}
     
                        th{{
                         white-space: nowrap;
                        }}
                        h3 {{
                            margin-top: 2px;
                            margin-bottom: 2px;
                        }}

                        table {{
                          width: 100%;
                          border-collapse: collapse;
                        }}

                        th,
                        td {{
                          padding: 8px;
                          text-align: left;
                          /*border-bottom: 1px solid #ddd;*/
                          border: 1px solid #ddd;
                        }}

                        th {{
                          background-color: #f2f2f2;
                        }}

                        tr:nth-child(even) {{
                          background-color: #f9f9f9;
                        }}

                        .column-7 {{
                            float: left;
                            width: 14.2857%;
                            box-sizing: border-box;
                            border: 2px solid black;
                            padding: 10px;
                            background:white;
                        }}

                        .column-5 {{
                            float: left;
                            width: 20%;
                            box-sizing: border-box;
                            border: 2px solid black;
                            padding: 10px;
                            background:white;
                        }}

                        #top-div {{
                          position: fixed;
                          top: 0;
                          left: 0;
                          width: 100%;
                          height: 50px;
                          background-color: white;
                          z-index: 9999;
                        }}

                        #content {{
                          margin-top: 100px;
                          /* Spazio per il div in cima */
                          padding: 20px;
                        }}
  
                        </style>
                    </head>
                    <body>
                      <div id=""top-div"">
                        <div class=""column-7"" style=""background: skyblue;"">
                          <h3>Quadrature Totali: {quadratureTot}</h3>
                        </div>
                        <div class=""column-7"" style=""background: #f94449;"">
                          <h3 style="""">Con Discrepanze: {quadratureConDiscrepanze.Count}</h3>
                        </div>
                        <div class=""column-7"" style=""background: #f94449;"">
                          <h3 style="""">Num Discrepanze: {numeroDiscrepanze}</h3>
                        </div>
                        <div class=""column-7"" style=""background: burlywood;"">
                          <h3 style=""color: darkgreen;"">Con Errori: {quadratureConErrori.Count}</h3>
                        </div>
                        <div class=""column-7"" style=""background: grey;"">
                          <h3 style=""color: gainsboro;"">Sottoscrizioni non su 365: {quadratureNonSu365.Count}</h3>
                        </div>
                        <div class=""column-7"" style=""background: grey;"">
                          <h3 style=""color: gainsboro;"">Sottoscrizioni non su DB: {quadratureNonSuAruba.Count}</h3>
                        </div>
                        <div class=""column-7"">
                          <h3>{DateTime.Now.ToString("d/M/yyyy HH:mm")}</h3>
                        </div>
                        <div onclick=""showAllQuadrature()"" class=""column-5"" style=""display:flex;cursor: pointer;align-items: center;justify-content: center;color: white;background: black;"">
                          <h3>TUTTE LE QUADRATURE</h3>
                        </div>
                        <div onclick=""showQuadratureDiscrepanze()"" class=""column-5"" style=""display:flex;cursor: pointer;align-items: center;justify-content: center;color: burlywood;background: brown;"">
                          <h3>QUADRATURE CON DISCREPANZE</h3>
                        </div>
                        <div onclick=""showQuadratureErrori()"" class=""column-5"" style=""display:flex;cursor: pointer;align-items: center;justify-content: center;color: lightgray;background: darkslategrey;"">
                          <h3>QUADRATURE CON ERRORI</h3>
                        </div>
                        <div onclick=""showQuadratureNOAruba()"" class=""column-5"" style=""display:flex;cursor: pointer;align-items: center;justify-content: center;color: lightgray;background: lightslategray;"">
                          <h3>SOTTOSCRIZIONI NON SU DB</h3>
                        </div>
                        <div onclick=""showQuadratureNO365()"" class=""column-5"" style=""display:flex;cursor: pointer;align-items: center;justify-content: center;color: lightgray;background: lightslategray;"">
                          <h3>SOTTOSCRIZIONI NON SU MS365</h3>
                        </div>
                      </div>

                      <div id=""content"" class""tableFixHead"" >
                         <table>
                            <thead>
                                <tr>
                                    <th>Diff</th>
                                    <th>InAruba</th>
                                    <th>InMS365</th>
                                    <th>HasErrAruba</th>
                                    <th>HasErrMs365</th>
                                    <th>Errore In Estrazione Aruba</th>
                                    <th>Errore In Estrazione 365</th>
                                    <th>Stato Servizio Aruba</th>
                                    <th>Stato Servizio MS365</th>
                                    <th>IdAnagrafica</th>
                                    <th>UsernameAruba</th>
                                    <th>Nome Cliente Aruba</th>
                                    <th>Nome Cliente MS365</th>
                                    <th>IdTenantAruba</th>
                                    <th>IdTenantMS365</th>
                                    <th>SubscriptionIdAruba</th>
                                    <th>SubscriptionIdMS365</th>
                                    <th>IdUtenteAmministratoreAruba</th>
                                    <th>IdUtenteAmministratore365</th>
                                    <th>Pacchetto Acquistato Aruba</th>
                                    <th>Pacchetto Acquistato MS365</th>
                                    <th>Numero Licenze Aruba</th>
                                    <th>Numero Licenze MS365</th>
                                    <th>Data Attivazione Aruba</th>
                                    <th>Data Attivazione MS365</th>
                                    <th>Data Scadenza Aruba</th>
                                    <th>Data Scadenza MS365</th>
                                    <th>Dominio Primario Aruba</th>
                                    <th>Dominio Primario MS365</th>
                                    <th>Dominio Cliente Aruba</th>
                                    <th>Dominio Cliente MS365</th>
                                    <th>Rinnovo Automatico MS365</th>
                                    <th>Rinnovo Automatico Aruba</th>
                                    <th>Durata Termine MS365</th>
                                    <th>Durata Rinnovo Automatico Aruba</th>
                                    <th>Frequenza Fatturazione MS365</th>
                                </tr>
                            </thead>
                            <tbody>
                            {trQuadrature}
                            </tbody>
                         </table>
                      </div>
                      <script>

                        function showAllQuadrature(){{
                            let quadrature = document.getElementsByClassName(""quadratura"");
                            for (var i = 0; i < quadrature.length; i++ ) {{
                                quadrature[i].style.display = ""table-row"";
                            }}
                        }}

                        function showQuadratureDiscrepanze(){{
                            let quadrature = document.getElementsByClassName(""quadratura"");
                            for (var i = 0; i < quadrature.length; i++ ) {{
                                quadrature[i].style.display = ""none"";
                            }}

                            let quadratureDiscrepanze = document.getElementsByClassName(""quadratura-discrepanza"");
                            for (var i = 0; i < quadratureDiscrepanze.length; i++ ) {{
                                quadratureDiscrepanze[i].style.display = ""table-row"";
                            }}
                        }}

                        function showQuadratureErrori(){{
                            let quadrature = document.getElementsByClassName(""quadratura"");
                            for (var i = 0; i < quadrature.length; i++ ) {{
                                quadrature[i].style.display = ""none"";
                            }}

                            let quadratureError = document.getElementsByClassName(""quadratura-error"");
                            for (var i = 0; i < quadratureError.length; i++ ) {{
                                quadratureError[i].style.display = ""table-row"";
                            }}
                        }}

                        function showQuadratureNO365(){{
                            let quadrature = document.getElementsByClassName(""quadratura"");
                            for (var i = 0; i < quadrature.length; i++ ) {{
                                quadrature[i].style.display = ""none"";
                            }}

                            let quadratureError = document.getElementsByClassName(""quadratura-nonpresente365"");
                            for (var i = 0; i < quadratureError.length; i++ ) {{
                                quadratureError[i].style.display = ""table-row"";
                            }}
                        }}

                        function showQuadratureNOAruba(){{
                            let quadrature = document.getElementsByClassName(""quadratura"");
                            for (var i = 0; i < quadrature.length; i++ ) {{
                                quadrature[i].style.display = ""none"";
                            }}

                            let quadratureError = document.getElementsByClassName(""quadratura-nonpresenteAruba"");
                            for (var i = 0; i < quadratureError.length; i++ ) {{
                                quadratureError[i].style.display = ""table-row"";
                            }}
                        }}
                      </script>
                    </body>
                    </html>
                ";

                Encoding enc = Encoding.UTF8;
                return ComvertByteToZip(enc.GetBytes(html));

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #region private methods
        public static byte[] ComvertByteToZip(byte[] fileByte)
        {
            // Verifica che l'array di byte e il percorso del file ZIP siano validi
            if (fileByte == null || fileByte.Length == 0)
            {
                throw new ArgumentException("L'array di byte non può essere vuoto o nullo.");
            }

            // Crea un nuovo file ZIP
            using (var stream = new MemoryStream())
            {
                using (var zipArchive = new ZipArchive(stream, ZipArchiveMode.Create, true))
                {
                    // Crea un nuovo file all'interno del file ZIP
                    var zipEntry = zipArchive.CreateEntry($"Quadrature_{DateTime.Now.ToString("dd_MM_yyyy")}.html", CompressionLevel.Optimal);

                    // Scrivo i dati compressi all'interno dell'entry del file ZIP
                    using (var entryStream = zipEntry.Open())
                    using (var fileToCompressStream = new MemoryStream(fileByte))
                    {
                        fileToCompressStream.CopyTo(entryStream);
                    }
                }
                stream.Position = 0;

                // Restituisci i dati compressi come array di byte
                return stream.ToArray();
            }

        }
        #endregion
    }

}
