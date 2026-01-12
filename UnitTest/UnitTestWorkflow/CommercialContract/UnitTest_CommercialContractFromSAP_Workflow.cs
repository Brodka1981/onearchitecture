using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.CommercialContract
{
    [TestClass]
    public class UnitTest_CommercialContractFromSAP_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFCommercialContractFromSAP_OK()
        {
            /*
           var contract = new DTO.CommercialContractFromSAP_Request() 
            {
                modalita = 2,
                //xCorrelationId = "CA77C54B-1EE7-44C2-B8BD-FDB3E911A88B",
                xCorrelationId = Guid.NewGuid().ToString(),
                idContratto =  1485,
                login = "10775458@aruba.it",
                idLogin = 10050402,
                idAnagrafica = 8513843,
                cloudUserName = null,
                codiceContratto = "4000001569-9",
                versioneContratto = "1",
                dataContratto = System.DateTime.Parse("2023-07-13 00:00:00.000"),
                //dataInizioCompetenza = System.DateTime.Parse("2023-05-09 00:00:00.000"),
                dataInizioCompetenza = System.DateTime.Parse("2023-07-15 00:00:00.000"),
                dataScadenzaContratto = System.DateTime.Parse("2044-05-15 00:00:00.000"),
                // Expiration Date must be greater than or equal to Next Renew Service Date
                mesiDurataContratto =3,
                rinnovoTacito = true,
                durataRinnovoTacito = 20,
                serviziContratto = new List<DTO.ServizioContrattoDettaglio> {
                    new DTO.ServizioContrattoDettaglio {
                        tipoAttivita = "C",
                        idArticolo = 5121,
                        posizioneSAP = 000010,
                        descrizione = "Custom - Hardware",
                        prezzoUnaTantum = (Decimal)52.0,
                        prezzoMensile = (Decimal)50.0,
                        quantita = 1,
                        prezziSulDettaglioPresenti = true,
                        dataInizioValidita =null,
                        dataFineValidita = null,
                        contrattoDiRiferimento = null,
                        posizioneContrattoDiRiferimento = null,
                        tipoServizio = 1,
                        idPacchetto = null,
                        idArticoloOrdine = 35,
                        idArticoloItem = 5121,
                        idOSA = null,
                        tipoMateriale = null,
                        codiceMaterialeSAP = "DC_CUS_HARDWARE",
                        configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{ },
                        items = new List<DTO.ItemDettaglio> {
                            new DTO.ItemDettaglio {
                                //tipoAttivita = "D",
                                tipoAttivita = "",
                                idArticolo = 4353,
                                posizioneSAP = 000060,
                                descrizione = "Hard Disk 999GB SATA",
                                quantita = 1,
                                prezzoUnaTantum = (Decimal)10.0,
                                prezzoMensile = (Decimal)0,
                                dataInizioValidita = null,
                                dataFineValidita = null,
                                contrattoDiRiferimento = null,
                                posizioneContrattoDiRiferimento = null,
                                idPacchetto = null,
                                idArticoloOrdine = 35,
                                idArticoloItem = 4353,
                                idOSA = null,
                                tipoMateriale = "item",
                                codiceMaterialeSAP = "DC_SD_RHE_30M_FA",
                                configurazioneMaterialeSAP = null
                            },
                            new DTO.ItemDettaglio {
                                tipoAttivita = "",
                                idArticolo = 6335,
                                posizioneSAP = 000020,
                                descrizione = "Custom - Hardware",
                                quantita = 1,
                                prezzoUnaTantum = null,
                                prezzoMensile = (Decimal)50.0,
                                dataInizioValidita = null,
                                dataFineValidita = null,
                                contrattoDiRiferimento = null,
                                posizioneContrattoDiRiferimento = null,
                                idPacchetto = null,
                                idArticoloOrdine = 35,
                                idArticoloItem = 6335,
                                idOSA = null,
                                tipoMateriale = null,
                                codiceMaterialeSAP = "DC_CUS_HARDWARE",
                                configurazioneMaterialeSAP = null
                            },
                            new DTO.ItemDettaglio {
                                tipoAttivita = "",
                                idArticolo = 4353,
                                posizioneSAP = 000030,
                                descrizione = "Intervento Remote Hands and Eyes, max 30",
                                quantita = 1,
                                prezzoUnaTantum = (Decimal)21.0,
                                prezzoMensile = (Decimal)0,
                                dataInizioValidita = null,
                                dataFineValidita = null,
                                contrattoDiRiferimento = null,
                                posizioneContrattoDiRiferimento = null,
                                idPacchetto = null,
                                idArticoloOrdine = 35,
                                idArticoloItem = 4353,
                                idOSA = null,
                                tipoMateriale = "item",
                                codiceMaterialeSAP = "DC_SD_RHE_30M_FA",
                                configurazioneMaterialeSAP = null
                            },
                            new DTO.ItemDettaglio {
                                tipoAttivita = "",
                                idArticolo = 4353,
                                posizioneSAP = 000040,
                                descrizione = "Intervento Remote Hands and Eyes, max 30",
                                quantita = 1,
                                prezzoUnaTantum = (Decimal)21.0,
                                prezzoMensile = (Decimal)0,
                                dataInizioValidita = null,
                                dataFineValidita = null,
                                contrattoDiRiferimento = null,
                                posizioneContrattoDiRiferimento = null,
                                idPacchetto = null,
                                idArticoloOrdine = 35,
                                idArticoloItem = 4353,
                                idOSA = null,
                                tipoMateriale = "item",
                                codiceMaterialeSAP = "DC_SD_RHE_30M_FA",
                                configurazioneMaterialeSAP = null
                            }
                        }
                    }
                }
            };
            */
                var contract =new DTO.CommercialContractFromSAP_Request{
					modalita= 1,
					xCorrelationId= "3a5c9a5a-f858-4196-95fa-1cfc45abb4d8",
					idContratto= null,
					login= "10775458@ARUBA.IT",
					idLogin= 10050402,
					idAnagrafica= 8513843,
					cloudUserName= null,
					codiceContratto= "4000001780",
					versioneContratto= "000",
					dataContratto= System.DateTime.Parse("2023-06-07T02:00:00+02:00"),
					dataInizioCompetenza= null,
					dataScadenzaContratto= null,
					mesiDurataContratto= 12,
					rinnovoTacito= false,
					durataRinnovoTacito= 0,
					serviziContratto= new List<DTO.ServizioContrattoDettaglio>{
                        new DTO.ServizioContrattoDettaglio {
                            tipoAttivita= "C",
                            idArticolo= 5221,
                            posizioneSAP= 10,
                            descrizione= "Data Room - 1 Rack Dedicato 19\" Standard",
                            prezzoUnaTantum= null,
                            prezzoMensile= (Decimal)2047.2,
                            quantita= 1,
                            prezziSulDettaglioPresenti= true,
                            dataInizioValidita= null,
                            dataFineValidita= null,
                            contrattoDiRiferimento= null,
                            posizioneContrattoDiRiferimento= null,
                            tipoServizio= 1,
                            idPacchetto= 5221,
                            idArticoloOrdine= 35,
                            idArticoloItem= null,
                            idOSA= null,
                            tipoMateriale= "package",
                            codiceMaterialeSAP= "DC_DC_RCK_46U_0600",
                            configurazioneMaterialeSAP= new List<ConfigurazioneMateriale>{
                                new ConfigurazioneMateriale{
                                    caratteristica= "DURATA_CONTRATTO",
                                    valore= "12"
                                },
                                new ConfigurazioneMateriale{
                                    caratteristica= "FATTURAZIONE",
                                    valore= "ANTICIPATA"
                                },
                                new ConfigurazioneMateriale{
                                    caratteristica= "FORMULA",
                                    valore= "RICORSIVA"
                                },
                                new ConfigurazioneMateriale{
                                    caratteristica= "FORMULA_C4C",
                                    valore= "RICORSIVA MENSILE"
                                },
                                new ConfigurazioneMateriale{
                                    caratteristica= "PERIODICITA",
                                    valore= "MENSILE"
                                },
                                new ConfigurazioneMateriale{
                                    caratteristica= "SITO",
                                    valore= "PONTE SAN PIETRO (IT3)"
                                },
                                new ConfigurazioneMateriale{
                                    caratteristica= "SPAZIO",
                                    valore= "DEDICATO"
                                },
                                new ConfigurazioneMateriale{
                                    caratteristica= "SPAZIO_C4C",
                                    valore= "DEDICATO"
                                },
                                new ConfigurazioneMateriale{
                                    caratteristica= "STATO",
                                    valore= "NUOVO"
                                },
                                new ConfigurazioneMateriale{
                                    caratteristica= "STATO_C4C",
                                    valore= "NUOVO"
                                }
                            },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita= "C",
                                    idArticolo= 4310,
                                    posizioneSAP= 20,
                                    descrizione= "Data Room - 1 Rack Dedicato 19\" Standard",
                                    quantita= 1,
                                    prezzoUnaTantum= null,
                                    prezzoMensile= (Decimal)920.0,
                                    dataInizioValidita= null,
                                    dataFineValidita= null,
                                    contrattoDiRiferimento= null,
                                    posizioneContrattoDiRiferimento= null,
                                    idPacchetto= 5221,
                                    idArticoloOrdine= 35,
                                    idArticoloItem= 4310,
                                    idOSA= null,
                                    tipoMateriale= "master",
                                    codiceMaterialeSAP= "DC_DC_RCK_46U_0600",
                                    configurazioneMaterialeSAP= new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 4319,
                                    posizioneSAP = 30,
                                    descrizione = "Power and cooling flat per Rack Dedicato",
                                    quantita = 2,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)200.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 4319,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_DC_RCK_PWR_0050",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 4319,
                                    posizioneSAP = 40,
                                    descrizione = "Power and cooling flat per Rack Dedicato",
                                    quantita = 3,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)300.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 4319,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_DC_RCK_PWR_0050",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5438,
                                    posizioneSAP = 50,
                                    descrizione = "Dell Networking S3148, 48x 1GbE + 4x 10G",
                                    quantita = 4,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)627.2,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5438,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_NET_S3148_PP",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio{
                            tipoAttivita= "C",
                            idArticolo= 5221,
                            posizioneSAP= 60,
                            descrizione= "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum= null,
                            prezzoMensile= (Decimal)195.0,
                            quantita= 1,
                            prezziSulDettaglioPresenti= true,
                            dataInizioValidita= null,
                            dataFineValidita= null,
                            contrattoDiRiferimento= null,
                            posizioneContrattoDiRiferimento= null,
                            tipoServizio= 1,
                            idPacchetto= 5221,
                            idArticoloOrdine= 35,
                            idArticoloItem= null,
                            idOSA= null,
                            tipoMateriale= "package",
                            codiceMaterialeSAP= "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP= new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items =  new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 70,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 80,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio{
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 90,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>(),
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 100,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 110,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio{
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 120,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 130,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                    },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 140,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio{
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 120,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>(),
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 130,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                    },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 140,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio{
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 150,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 160,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 170,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio {
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 180,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 190,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 200,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio {
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 210,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 220,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 230,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio {
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 240,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 250,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 260,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                         new DTO.ServizioContrattoDettaglio {
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 270,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{ 
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 280,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 290,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                         },
                        new DTO.ServizioContrattoDettaglio {
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 300,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 310,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 320,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
		                },
                        new DTO.ServizioContrattoDettaglio {
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 330,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 340,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 350,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio {
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 360,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 370,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                            new DTO.ItemDettaglio   {
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 380,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio {
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 390,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 400,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                            new DTO.ItemDettaglio   {
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 410,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        },
                        new DTO.ServizioContrattoDettaglio {
                            tipoAttivita = "C",
                            idArticolo = 5221,
                            posizioneSAP = 420,
                            descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                            prezzoUnaTantum = null,
                            prezzoMensile = (Decimal)195.0,
                            quantita = 1,
                            prezziSulDettaglioPresenti = true,
                            dataInizioValidita = null,
                            dataFineValidita = null,
                            contrattoDiRiferimento = null,
                            posizioneContrattoDiRiferimento = null,
                            tipoServizio = 1,
                            idPacchetto = 5221,
                            idArticoloOrdine = 35,
                            idArticoloItem = null,
                            idOSA = null,
                            tipoMateriale = "package",
                            codiceMaterialeSAP = "DC_SDO_PRO38E",
                            configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    },
                            items = new List<DTO.ItemDettaglio> {
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5013,
                                    posizioneSAP = 430,
                                    descrizione = "Pro 3.8E (R640 2.5\", 1 x Xeon Silver 420",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = (Decimal)195.0,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = 5221,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5013,
                                    idOSA = null,
                                    tipoMateriale = "master",
                                    codiceMaterialeSAP = "DC_SDO_PRO38E",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                },
                                new DTO.ItemDettaglio{
                                    tipoAttivita = "C",
                                    idArticolo = 5550,
                                    posizioneSAP = 440,
                                    descrizione = "PERC H740",
                                    quantita = 1,
                                    prezzoUnaTantum = null,
                                    prezzoMensile = null,
                                    dataInizioValidita = null,
                                    dataFineValidita = null,
                                    contrattoDiRiferimento = null,
                                    posizioneContrattoDiRiferimento = null,
                                    idPacchetto = null,
                                    idArticoloOrdine = 35,
                                    idArticoloItem = 5550,
                                    idOSA = null,
                                    tipoMateriale = "item",
                                    codiceMaterialeSAP = "DC_CTR_DELL_PERCH740",
                                    configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>{
                                        new ConfigurazioneMateriale{
                                            caratteristica= "DURATA_CONTRATTO",
                                            valore= "12"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FATTURAZIONE",
                                            valore= "ANTICIPATA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA",
                                            valore= "RICORSIVA"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "FORMULA_C4C",
                                            valore= "RICORSIVA MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "PERIODICITA",
                                            valore= "MENSILE"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SITO",
                                            valore= "PONTE SAN PIETRO (IT3)"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "SPAZIO_C4C",
                                            valore= "DEDICATO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO",
                                            valore= "NUOVO"
                                        },
                                        new ConfigurazioneMateriale{
                                            caratteristica= "STATO_C4C",
                                            valore= "NUOVO"
                                        }
                                    }
                                }
                            }
                        }
                    },
                    testi = new List<TestiContrattoDettaglio> {
                        new TestiContrattoDettaglio  {
                            idTesto = "0001",
                            numeroPosizione = "000000",
                            progressivoTesto = "1",
                            testo = "Test Aruba SPA Pre-UAT 07/06"
                        },
                        new TestiContrattoDettaglio   {
                            idTesto = "ZC48",
                            numeroPosizione = "000000",
                            progressivoTesto = "2",
                            testo = "13098_APOGEO_1_20230607_v1"
                        }
                    },
	                note = new List<NoteContrattoDettaglio>(),
	                documenti = new List<DocumentiContrattoDettaglio>()
                };

            var messageBrokerRequest = GetMessageBrokerRequest(contract, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFCommercialContractFromSAP(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
       
        [TestMethod]
        public void Test_WFElaboraRichiesteCommContractsSAP()
        {
            var request = new WFElaboraRichiesteCommContractsSAP_Request { MaxRequestToProcess = null };
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFElaboraRichiesteCommContractsSAP(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFDeleteSAPRichiesta()
        {
            //bool isCloudService = false;
            DTO.CommercialContractFromSAPDeleteRequest param = new DTO.CommercialContractFromSAPDeleteRequest()
            { IDRichiesta = 1291 }
;           
			var messageBrokerRequest = GetMessageBrokerRequest(param, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFCommercialContractFromSAPDeleteRequest(messageBrokerRequest);
            //need to process nested workflow
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();
            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_GetSequenzaOperazioni()
        {
            //CommercialContractFromSAPModalita metodoSAP = (CommercialContractFromSAPModalita)Enum.Parse(typeof(CommercialContractFromSAPModalita), "inserimento", true);
            CommercialContractFromSAPModalita metodoSAP = (CommercialContractFromSAPModalita)Enum.Parse(typeof(CommercialContractFromSAPModalita), "disdetta", true);
            var helper = new Aruba.Workflow.Operator.CommercialContract.SAPHelpers();
            Assert.AreNotEqual(0, helper.GetSequenzaOperazioni(metodoSAP).TotaleOperazioni);
        }

        [TestMethod]
        public void Test_WFInviaEsitoRichiesteCommContractsSAP()
        {
            var request = new WFInviaEsitoRichiesteCommContractsSAP_Request { MaxDataToProcess = null };
            //request.MaxDataToProcess = 5;
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFInviaEsitoRichiesteCommContractsSAP(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();
            /*
             * var dynamicObject = Json.Decode(jsonString); 
             * */
            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        [TestMethod]
        public void Test_WFCommercialContractSAPPreparaExport()
        {
            bool isCloudService = false;
            DTO.CommercialContractSAPPreparaExportRequest param = new DTO.CommercialContractSAPPreparaExportRequest
            {
                IsToPrepare = false,
                IsToExport = true,
                IsToValidate = false,
                IsCloudServices= isCloudService,
                ProcessByCondition = false,
                ContractsIDToProcess = new List<int>{ 2220 }, // contratti selezionati dall'elenco
                //List<int>{ 856 },//new List<int>(), //,
                SearchConditionToProcess = new DTO.CommercialContractSAPSearchCondition()
                {
                    PartitaIva = null,
                    RagioneSociale = null,
                    Login = null,
                    ContractCode = "SS-280123-1411",//"01S_testExport_01", //"856",//"01sSplitPrzTantumTest05",//"preparaSplit23",//"prepara101",//prepara97", //01S_testExport_01",//"01S_Repricing_DEV-14808_03",
                    ContractCodeList = null,//"1017",//"01sTestUnaTantum_05",//"01S_ExportSAP_01",//"01s,SAP",//01S_Repricing_DEV-14808_03",
                    OrderId = null,
                    MultiOrderId = null,
                    SalesOperatorAddressId = null,
                    IsCloudServices = isCloudService,
                    IDStatiPreparazione = null,
                    IDStatiExport = null,
                    ExportDateFrom = null,
                    ExportDateTo = null
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(param, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFCommercialContractSAPPreparaExport(messageBrokerRequest);
            //need to process nested workflow
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
    }
        [TestMethod]
        public void Test_GetSAPMaterialMappings()
        {
            var result = new List<Aruba.Business.ReadModel.CommContractsSAPMaterialMappings>();
            Aruba.Business.ReadModel.CommercialContractService service = new Aruba.Business.ReadModel.CommercialContractService();
            /****/
            /*
             * service = new Aruba.Business.ReadModel.CommercialContractService{
                ServiceId=25446,
                ServiceArticleId=4705,
                ServiceArticleCategoryId=20,
                ServiceArticleSubCategoryId=1,
                ServiceArticleCategoryName="Pacchetti",
                ServiceArticleSubCategoryName=null,
                Description="PROFESSIONAL 4.8 - Flat",
                PriceOneTime=(Decimal)0.0000,
                PriceMonthly=(Decimal)274.0000,
                Note=null,
                Quantity=1,
                HasPricesInItemsDetail=true,
                ServiceMetadataCollection=new List<Aruba.Business.ReadModel.CommercialContractServiceMetadata>(),
                IsMetadataReady=null,
                IsCustom=false,
                ServiceType= (Aruba.Business.ReadModel.CommercialContractServiceType)(CommercialContractServiceType)1,
                IsDeprovisioned=false,
                IdPosizioneSAP=1,
                Items=new List<Aruba.Business.ReadModel.CommercialContractServiceItem>{
                    new Aruba.Business.ReadModel.CommercialContractServiceItem{
                        ServiceItemId=261706,
                ArticleId=2583,
                CategoryId=13,
                SubCategoryId=23,
                Description="100 Mb/s flat",
                Quantity=1,
                ProductCode=null,
                IsBaseConfig=false,
                IsBundle=true,
                IsMasterServiceArticle=false,
                IsDiscountArticle=false,
                PriceOneTime=(Decimal)0.0000,
                PriceMonthly=(Decimal)0.0000,
                OriginalPrice=(Decimal)0.0,
                ArticleAccountingOneTime=false,
                ArticleAccountingRecurrent=true,
                ResourceCode=null,
                IdPosizioneSAP=1,
                ActivationDate=null,
                ExpirationDate=null,
                IdPosizioneSAPRif=null},
                    new Aruba.Business.ReadModel.CommercialContractServiceItem{
                ServiceItemId=261707,
                ArticleId=4703,
                CategoryId=11,
                SubCategoryId=21,
                Description="PROFESSIONAL 4.8 - Hardware",
                Quantity=1,
                ProductCode=null,
                IsBaseConfig=false,
                IsBundle=true,
                IsMasterServiceArticle=true,
                IsDiscountArticle=false,
                PriceOneTime=(Decimal)0.0000,
                PriceMonthly=(Decimal)168.0000,
                OriginalPrice=(Decimal)0.0,
                ArticleAccountingOneTime=true,
                ArticleAccountingRecurrent=true,
                ResourceCode=null,
                IdPosizioneSAP=2,
                ActivationDate=null,
                ExpirationDate=null,
                IdPosizioneSAPRif=null},
                    new Aruba.Business.ReadModel.CommercialContractServiceItem{
                        ServiceItemId=261708,
                        ArticleId=5626,
                        CategoryId=13,
                        SubCategoryId=23,
                        Description="Banda: 1 Gb/s  Traffico: Illimitato",
                        Quantity=1,
                        ProductCode=null,
                        IsBaseConfig=false,
                        IsBundle=true,
                        IsMasterServiceArticle=false,
                        IsDiscountArticle=false,
                        PriceOneTime=(Decimal)0.0000,
                        PriceMonthly=(Decimal)80.0000,
                        OriginalPrice=(Decimal)0.0,
                        ArticleAccountingOneTime=true,
                        ArticleAccountingRecurrent=true,
                        ResourceCode=null,
                        IdPosizioneSAP=3,
                        ActivationDate=null,
                        ExpirationDate=null,
                        IdPosizioneSAPRif=null
                    },
                    new Aruba.Business.ReadModel.CommercialContractServiceItem{
                        ServiceItemId=261709,
                        ArticleId=4735,
                        CategoryId=11,
                        SubCategoryId=75,
                        Description="Hard Disk SSD 480GB",
                        Quantity=1,
                        ProductCode=null,
                        IsBaseConfig=false,
                        IsBundle=false,
                        IsMasterServiceArticle=false,
                        IsDiscountArticle=false,
                        PriceOneTime=(Decimal)0.0000,
                        PriceMonthly=(Decimal)8.0000,
                        OriginalPrice=(Decimal)8.0000,
                        ArticleAccountingOneTime=true,
                        ArticleAccountingRecurrent=true,
                        ResourceCode=null,
                        IdPosizioneSAP=4,
                        ActivationDate=null,
                        ExpirationDate=null,
                        IdPosizioneSAPRif=null
                    },
                    new Aruba.Business.ReadModel.CommercialContractServiceItem{
                        ServiceItemId=261710,
                        ArticleId=4735,
                        CategoryId=11,
                        SubCategoryId=75,
                        Description="Hard Disk SSD Datacenter class 480 GB",
                        Quantity=1,
                        ProductCode=null,
                        IsBaseConfig=false,
                        IsBundle=false,
                        IsMasterServiceArticle=false,
                        IsDiscountArticle=false,
                        PriceOneTime=(Decimal)0.0000,
                        PriceMonthly=(Decimal)8.0000,
                        OriginalPrice=(Decimal)8.0000,
                        ArticleAccountingOneTime=true,
                        ArticleAccountingRecurrent=true,
                        ResourceCode=null,
                        IdPosizioneSAP=5,
                        ActivationDate=null,
                        ExpirationDate=null,
                        IdPosizioneSAPRif=null
                    },
                    new Aruba.Business.ReadModel.CommercialContractServiceItem{
                        ServiceItemId=261711,
                        ArticleId=1530,
                        CategoryId=11,
                        SubCategoryId=76,
                        Description="1 disco SATA 3,5\\ 2 TB aggiuntivo",
                        Quantity=1,
                        ProductCode=null,
                        IsBaseConfig=false,
                        IsBundle=false,
                        IsMasterServiceArticle=false,
                        IsDiscountArticle=false,
                        PriceOneTime=(Decimal)0.0000,
                        PriceMonthly=(Decimal)5.0000,
                        OriginalPrice=(Decimal)0.0,
                        ArticleAccountingOneTime=true,
                        ArticleAccountingRecurrent=true,
                        ResourceCode=null,
                        IdPosizioneSAP=6,
                        ActivationDate=System.DateTime.Parse("2022-06-10 00:00:00.000"),
                        ExpirationDate=System.DateTime.Parse("2022-09-09 00:00:00.000"),
                        IdPosizioneSAPRif=null
                    },
                    new Aruba.Business.ReadModel.CommercialContractServiceItem{
                        ServiceItemId=261712,
                        ArticleId=1530,
                        CategoryId=11,
                        SubCategoryId=76,
                        Description="1 disco SATA 3,5\\ 2 TB aggiuntivo",
                        Quantity=1,
                        ProductCode=null,
                        IsBaseConfig=false,
                        IsBundle=false,
                        IsMasterServiceArticle=false,
                        IsDiscountArticle=false,
                        PriceOneTime=null,
                        PriceMonthly=(Decimal)5.0000,
                        OriginalPrice=(Decimal)0.0,
                        ArticleAccountingOneTime=true,
                        ArticleAccountingRecurrent=true,
                        ResourceCode=null,
                        IdPosizioneSAP=8,
                        ActivationDate=System.DateTime.Parse("2022-06-11 00:00:00.000"),
                        ExpirationDate=System.DateTime.Parse("2022-09-09 00:00:00.000"),
                        IdPosizioneSAPRif=null
                    } 
                }
            };
            */
            /****/
            /**/
              Aruba.Interfaces.ReadModel.TECHNO_COMM_ReadModelInterface readModelInterface = new Aruba.Interfaces.ReadModel.TECHNO_COMM_ReadModelInterface(null);
              service = readModelInterface.GetCommercialContractServices(1272, 5).FirstOrDefault();
            /**/
            int articoloPacchetto = service.ServiceArticleId;
            List<int> IdArticoliPacchetto = service.Items.Where(x => x.IsBundle && x.ArticleId.HasValue).Select(x => x.ArticleId.Value).ToList();
            List<int> IdArticoliExtra = service.Items.Where(x => !x.IsBundle && x.ArticleId.HasValue).Select(x => x.ArticleId.Value).ToList();
            List<int> idArticoliSconto = service.Items.Where(x => x.ArticleId.HasValue && x.IsDiscountArticle).Select(x => x.ArticleId.Value).Distinct().ToList();
            bool isDiscountService = false;
            if (service.ServiceType == Aruba.Business.ReadModel.CommercialContractServiceType.Sconto)
            {
                isDiscountService = true;
            }
            var dbContext = new Aruba.WebApi.Operator.Controllers.CommercialContract.CommercialContractSysIntSapS4Migration.MappingMySqlDalBase();
            result = dbContext.GetSAPMaterialMappings(articoloPacchetto, IdArticoliPacchetto, IdArticoliExtra,idArticoliSconto,isDiscountService);

            Assert.IsTrue(result.Count >= 0, "Web api error: {0}", "error");

        }

        [TestMethod]
        public void Test_WFCommercialContractSAPResetPrepara()
        {
            var request = new CommercialContractSAPResetPreparaRequest()
            {
                IDExport = 3,
                IDContratto = 1529,
                IDVersione = 2
            };
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFCommercialContractSAPResetPrepara(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFCommContractsSAPFixContractDate()
        {
            var request = new WFCommContractsSAPFixContractDate_Request {
                ContractId= 93,
                ContractCode= "CRM2016AT0163",
                NewContractExpirationDate=null,
                FetchByKey=true,
                FetchBySAPRequest=false,
                MaxDataToProcess = null 
            };
           
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFCommContractsSAPFixContractDate(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();
            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }

}
