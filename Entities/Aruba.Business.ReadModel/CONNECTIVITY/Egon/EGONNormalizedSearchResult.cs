using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.CONNECTIVITY.Egon
{

    public class PAR
    {
        public string RAGSOC { get; set; }
        public string RGSRIC { get; set; }
        public string PARIVA { get; set; }
        public string CODFIS { get; set; }
        public string LIVFIS { get; set; }
        public string DATNAS { get; set; }
        public string LOCNAS { get; set; }
        public string INDRES { get; set; }
        public string LIVENOR { get; set; }
        public string ESTLPO { get; set; }
        public string PERSO1 { get; set; }
        public string PERSO2 { get; set; }
        public string PERSO3 { get; set; }
        public string PERSO4 { get; set; }
        public string PERSO5 { get; set; }
        public string PERSO6 { get; set; }
        public string FLXZLM { get; set; }
        public string FLXCOM { get; set; }
        public string FLXMEM { get; set; }
        public string CDXLST { get; set; }
        public string TIMSTP { get; set; }
        public string INDCOO { get; set; }
        public string COOATL { get; set; }
        public string COONAV { get; set; }
        public string COODEF { get; set; }
        public string COOBES { get; set; }
        public string COOATT { get; set; }
        public string COOAPP { get; set; }
        public string MCZO91 { get; set; }
        public string MCZO01 { get; set; }
        public string MCZAPP { get; set; }
        public string MCZPUN { get; set; }
        public string NUMAPP { get; set; }
        public string CDXISO { get; set; }
        public string WPUSER { get; set; }
        public string WPPASW { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class KII
    {
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXPLCNAS
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class LOCNAS
    {
        public DSXPLCNAS DSXPLCNAS { get; set; }
        public string CDXZIPNAS { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class RGS010
    {
        public string CDXISO { get; set; }
        public string TPXANA { get; set; }
        public string FLXSEX { get; set; }
        public string DSXFRENAM { get; set; }
        public string DSXMIDNAM { get; set; }
        public string DSXNOM { get; set; }
        public string DSXTITACC { get; set; }
        public string DSXPRENOM { get; set; }
        public string DATNAS { get; set; }
        public string TPXCDK { get; set; }
        public LOCNAS LOCNAS { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class COD011
    {
        public string CDXISO { get; set; }
        public string TPXCOD { get; set; }
        public string DSXCOD { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TP9IND
    {
        public string lValue { get; set; }
    }

    public class TP9INDSOT
    {
        public string lValue { get; set; }
    }

    public class CDPLNG
    {
        public string lValue { get; set; }
    }

    public class DSXPLC
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class NRPNUMCIV
    {
        public string lValue { get; set; }
    }

    public class DSXST1
    {
        public string DSXDUG { get; set; }
        public string DSXVIA { get; set; }
        public NRPNUMCIV NRPNUMCIV { get; set; }
        public string DSXESP { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class NRPNUMCIV2
    {
        public string lValue { get; set; }
    }

    public class DSXST2
    {
        public string DSXDUG { get; set; }
        public string DSXVIA { get; set; }
        public NRPNUMCIV2 NRPNUMCIV { get; set; }
        public string DSXESP { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class INR020
    {
        public TP9IND TP9IND { get; set; }
        public TP9INDSOT TP9INDSOT { get; set; }
        public string CDXISO { get; set; }
        public string TPXCDK { get; set; }
        public string TPXTED { get; set; }
        public CDPLNG CDPLNG { get; set; }
        public DSXPLC DSXPLC { get; set; }
        public string CDXZIP { get; set; }
        public DSXST1 DSXST1 { get; set; }
        public DSXST2 DSXST2 { get; set; }
        public string DSXPREINR { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class ELETEL
    {
        public string CDXISO { get; set; }
        public string TPXTEL { get; set; }
        public string USOTEL { get; set; }
        public string PFXOPR { get; set; }
        public string PFXINT { get; set; }
        public string PFXNAZ { get; set; }
        public string NR9TEL { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TELUNI
    {
        public string CDXISOUNI { get; set; }
        public string TELUNI1 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TEL035
    {
        public List<ELETEL> ELETEL { get; set; }
        public TELUNI TELUNI { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class ELECLI
    {
        public bool __hashCodeCalc { get; set; }
    }

    public class KIO
    {
        public string FLXDOP { get; set; }
        public ELECLI ELECLI { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPTITACC
    {
        public string lValue { get; set; }
    }

    public class CDPTITAC2
    {
        public string lValue { get; set; }
    }

    public class CDPSPEGIU
    {
        public string lValue { get; set; }
    }

    public class DSXPLCNAS2
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPCNY
    {
        public string lValue { get; set; }
    }

    public class CDPSTA
    {
        public string lValue { get; set; }
    }

    public class CDPREG
    {
        public string lValue { get; set; }
    }

    public class CDPDPT
    {
        public string lValue { get; set; }
    }

    public class CDPCNL
    {
        public string lValue { get; set; }
    }

    public class CDPDS1
    {
        public string lValue { get; set; }
    }

    public class CDPDS2
    {
        public string lValue { get; set; }
    }

    public class CDPDS3
    {
        public string lValue { get; set; }
    }

    public class CDPPLCNAS
    {
        public CDPCNY CDPCNY { get; set; }
        public CDPSTA CDPSTA { get; set; }
        public CDPREG CDPREG { get; set; }
        public CDPDPT CDPDPT { get; set; }
        public CDPCNL CDPCNL { get; set; }
        public CDPDS1 CDPDS1 { get; set; }
        public CDPDS2 CDPDS2 { get; set; }
        public CDPDS3 CDPDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class ALTRO
    {
        public string DSXPRENOM { get; set; }
        public string CDXMATCOD { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class RGS610
    {
        public string CDXISO { get; set; }
        public string TPXANA { get; set; }
        public string FLXSEX { get; set; }
        public string DSXFRENAM { get; set; }
        public string DSXCOG { get; set; }
        public string DSXMIDNAM { get; set; }
        public string DSXNOM { get; set; }
        public string DSXSUFNAM { get; set; }
        public string DSXTITACC { get; set; }
        public CDPTITACC CDPTITACC { get; set; }
        public string DSXTITAC2 { get; set; }
        public CDPTITAC2 CDPTITAC2 { get; set; }
        public string DSXFRENAMABB { get; set; }
        public string DSXNOMABB { get; set; }
        public string DSXGIUUFF { get; set; }
        public string DSXGIUABB { get; set; }
        public CDPSPEGIU CDPSPEGIU { get; set; }
        public string DATNAS { get; set; }
        public DSXPLCNAS2 DSXPLCNAS { get; set; }
        public CDPPLCNAS CDPPLCNAS { get; set; }
        public ALTRO ALTRO { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class ELECOD
    {
        public string CDXISO { get; set; }
        public string TPXCOD { get; set; }
        public string DSXCOD { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class VLPBON
    {
        public string lValue { get; set; }
    }

    public class COD611
    {
        public ELECOD ELECOD { get; set; }
        public VLPBON VLPBON { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TP9IND2
    {
        public string lValue { get; set; }
    }

    public class TP9INDSOT2
    {
        public string lValue { get; set; }
    }

    public class DSXPLCUFF
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXPLCUSR
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXPLCABB
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXPLCSIG
    {
        public string DSXDPT { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPCNY2
    {
        public long lValue { get; set; }
    }

    public class CDPSTA2
    {
        public string lValue { get; set; }
    }

    public class CDPREG2
    {
        public long lValue { get; set; }
    }

    public class CDPDPT2
    {
        public long lValue { get; set; }
    }

    public class CDPCNL2
    {
        public long lValue { get; set; }
    }

    public class CDPDS12
    {
        public string lValue { get; set; }
    }

    public class CDPDS22
    {
        public string lValue { get; set; }
    }

    public class CDPDS32
    {
        public string lValue { get; set; }
    }

    public class CDPPLCOBJ
    {
        public CDPCNY2 CDPCNY { get; set; }
        public CDPSTA2 CDPSTA { get; set; }
        public CDPREG2 CDPREG { get; set; }
        public CDPDPT2 CDPDPT { get; set; }
        public CDPCNL2 CDPCNL { get; set; }
        public CDPDS12 CDPDS1 { get; set; }
        public CDPDS22 CDPDS2 { get; set; }
        public CDPDS32 CDPDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDXPLCOBJ
    {
        public string CDXCNY { get; set; }
        public string CDXSTA { get; set; }
        public string CDXREG { get; set; }
        public string CDXDPT { get; set; }
        public string CDXCNL { get; set; }
        public string CDXDS1 { get; set; }
        public string CDXDS2 { get; set; }
        public string CDXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDXSTAPLCOBJ
    {
        public string CDXCNL { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class FLXPLCOBJ
    {
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG
    {
        public string lValue { get; set; }
    }

    public class CDPLNG2
    {
        public string lValue { get; set; }
    }

    public class NRPPRG
    {
        public string lValue { get; set; }
    }

    public class LNGPLCCNY
    {
        public TPPLNG TPPLNG { get; set; }
        public CDPLNG2 CDPLNG { get; set; }
        public NRPPRG NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG2
    {
        public string lValue { get; set; }
    }

    public class CDPLNG3
    {
        public string lValue { get; set; }
    }

    public class NRPPRG2
    {
        public string lValue { get; set; }
    }

    public class LNGPLCSTA
    {
        public TPPLNG2 TPPLNG { get; set; }
        public CDPLNG3 CDPLNG { get; set; }
        public NRPPRG2 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG3
    {
        public string lValue { get; set; }
    }

    public class CDPLNG4
    {
        public string lValue { get; set; }
    }

    public class NRPPRG3
    {
        public string lValue { get; set; }
    }

    public class LNGPLCREG
    {
        public TPPLNG3 TPPLNG { get; set; }
        public CDPLNG4 CDPLNG { get; set; }
        public NRPPRG3 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG4
    {
        public string lValue { get; set; }
    }

    public class CDPLNG5
    {
        public string lValue { get; set; }
    }

    public class NRPPRG4
    {
        public string lValue { get; set; }
    }

    public class LNGPLCDPT
    {
        public TPPLNG4 TPPLNG { get; set; }
        public CDPLNG5 CDPLNG { get; set; }
        public NRPPRG4 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG5
    {
        public string lValue { get; set; }
    }

    public class CDPLNG6
    {
        public string lValue { get; set; }
    }

    public class NRPPRG5
    {
        public string lValue { get; set; }
    }

    public class LNGPLCCNL
    {
        public TPPLNG5 TPPLNG { get; set; }
        public CDPLNG6 CDPLNG { get; set; }
        public NRPPRG5 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG6
    {
        public string lValue { get; set; }
    }

    public class CDPLNG7
    {
        public string lValue { get; set; }
    }

    public class NRPPRG6
    {
        public string lValue { get; set; }
    }

    public class LNGPLCDS1
    {
        public TPPLNG6 TPPLNG { get; set; }
        public CDPLNG7 CDPLNG { get; set; }
        public NRPPRG6 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG7
    {
        public string lValue { get; set; }
    }

    public class CDPLNG8
    {
        public string lValue { get; set; }
    }

    public class NRPPRG7
    {
        public string lValue { get; set; }
    }

    public class LNGPLCDS2
    {
        public TPPLNG7 TPPLNG { get; set; }
        public CDPLNG8 CDPLNG { get; set; }
        public NRPPRG7 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG8
    {
        public string lValue { get; set; }
    }

    public class CDPLNG9
    {
        public string lValue { get; set; }
    }

    public class NRPPRG8
    {
        public string lValue { get; set; }
    }

    public class LNGPLCDS3
    {
        public TPPLNG8 TPPLNG { get; set; }
        public CDPLNG9 CDPLNG { get; set; }
        public NRPPRG8 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPOBJMRE
    {
        public string lValue { get; set; }
    }

    public class CDPOBJMRE
    {
        public string lValue { get; set; }
    }

    public class TPPLNG9
    {
        public string lValue { get; set; }
    }

    public class CDPLNG10
    {
        public string lValue { get; set; }
    }

    public class NRPPRG9
    {
        public string lValue { get; set; }
    }

    public class LNGMRE
    {
        public TPPLNG9 TPPLNG { get; set; }
        public CDPLNG10 CDPLNG { get; set; }
        public NRPPRG9 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class MRE
    {
        public TPPOBJMRE TPPOBJMRE { get; set; }
        public CDPOBJMRE CDPOBJMRE { get; set; }
        public LNGMRE LNGMRE { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPOBJPLC
    {
        public string lValue { get; set; }
    }

    public class TPPOBJSTR
    {
        public string lValue { get; set; }
    }

    public class DSXST12
    {
        public string DSXSTR { get; set; }
        public string DSXDUG { get; set; }
        public string DSXVIA { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXST22
    {
        public string DSXSTR { get; set; }
        public string DSXDUG { get; set; }
        public string DSXVIA { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXSTRUFF
    {
        public string DSXADD { get; set; }
        public DSXST12 DSXST1 { get; set; }
        public DSXST22 DSXST2 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXST13
    {
        public string DSXSTR { get; set; }
        public string DSXDUG { get; set; }
        public string DSXVIA { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXST23
    {
        public string DSXSTR { get; set; }
        public string DSXDUG { get; set; }
        public string DSXVIA { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXSTRUSR
    {
        public DSXST13 DSXST1 { get; set; }
        public DSXST23 DSXST2 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXST14
    {
        public string DSXSTR { get; set; }
        public string DSXDUG { get; set; }
        public string DSXVIA { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXST24
    {
        public string DSXSTR { get; set; }
        public string DSXDUG { get; set; }
        public string DSXVIA { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXSTRABB
    {
        public string DSXADD { get; set; }
        public DSXST14 DSXST1 { get; set; }
        public DSXST24 DSXST2 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPSTR
    {
        public long lValue { get; set; }
    }

    public class CDPDUG
    {
        public string lValue { get; set; }
    }

    public class CDPSTRST1
    {
        public CDPSTR CDPSTR { get; set; }
        public CDPDUG CDPDUG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPSTR2
    {
        public string lValue { get; set; }
    }

    public class CDPDUG2
    {
        public string lValue { get; set; }
    }

    public class CDPSTRST2
    {
        public CDPSTR2 CDPSTR { get; set; }
        public CDPDUG2 CDPDUG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDXSTRST1
    {
        public string CDX { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDXSTRST2
    {
        public string CDX { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class FLXSTRST1
    {
        public bool __hashCodeCalc { get; set; }
    }

    public class FLXSTRST2
    {
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG10
    {
        public string lValue { get; set; }
    }

    public class CDPLNG11
    {
        public string lValue { get; set; }
    }

    public class NRPPRG10
    {
        public string lValue { get; set; }
    }

    public class LNGSTRST1
    {
        public TPPLNG10 TPPLNG { get; set; }
        public CDPLNG11 CDPLNG { get; set; }
        public NRPPRG10 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG11
    {
        public string lValue { get; set; }
    }

    public class CDPLNG12
    {
        public string lValue { get; set; }
    }

    public class NRPPRG11
    {
        public string lValue { get; set; }
    }

    public class LNGSTRST2
    {
        public TPPLNG11 TPPLNG { get; set; }
        public CDPLNG12 CDPLNG { get; set; }
        public NRPPRG11 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class NRPNUMCIV3
    {
        public string lValue { get; set; }
    }

    public class CDPOBJCIV
    {
        public long lValue { get; set; }
    }

    public class CIVICOST1
    {
        public NRPNUMCIV3 NRPNUMCIV { get; set; }
        public string NRXNUMCIV { get; set; }
        public string DSXESP { get; set; }
        public CDPOBJCIV CDPOBJCIV { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class NRPNUMCIV4
    {
        public string lValue { get; set; }
    }

    public class CIVICOST2
    {
        public NRPNUMCIV4 NRPNUMCIV { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class ALTRO2
    {
        public string DSXPREINR { get; set; }
        public string DSXEXTURB { get; set; }
        public string CDXMATCOD { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXLPOUFF
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXLPOUSR
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXLPOABB
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXLPOSIG
    {
        public string DSXCNY { get; set; }
        public string DSXSTA { get; set; }
        public string DSXREG { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXDS2 { get; set; }
        public string DSXDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPCNY3
    {
        public string lValue { get; set; }
    }

    public class CDPSTA3
    {
        public string lValue { get; set; }
    }

    public class CDPREG3
    {
        public string lValue { get; set; }
    }

    public class CDPDPT3
    {
        public string lValue { get; set; }
    }

    public class CDPCNL3
    {
        public long lValue { get; set; }
    }

    public class CDPDS13
    {
        public string lValue { get; set; }
    }

    public class CDPDS23
    {
        public string lValue { get; set; }
    }

    public class CDPDS33
    {
        public string lValue { get; set; }
    }

    public class CDPLPOOBJ
    {
        public CDPCNY3 CDPCNY { get; set; }
        public CDPSTA3 CDPSTA { get; set; }
        public CDPREG3 CDPREG { get; set; }
        public CDPDPT3 CDPDPT { get; set; }
        public CDPCNL3 CDPCNL { get; set; }
        public CDPDS13 CDPDS1 { get; set; }
        public CDPDS23 CDPDS2 { get; set; }
        public CDPDS33 CDPDS3 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPLNG12
    {
        public string lValue { get; set; }
    }

    public class CDPLNG13
    {
        public string lValue { get; set; }
    }

    public class NRPPRG12
    {
        public string lValue { get; set; }
    }

    public class LNGLPO
    {
        public TPPLNG12 TPPLNG { get; set; }
        public CDPLNG13 CDPLNG { get; set; }
        public NRPPRG12 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TPPOBJLPO
    {
        public string lValue { get; set; }
    }

    public class NR9CND
    {
        public string lValue { get; set; }
    }

    public class TPPCND
    {
        public string lValue { get; set; }
    }

    public class CDPCND
    {
        public string lValue { get; set; }
    }

    public class TPPLNG13
    {
        public string lValue { get; set; }
    }

    public class CDPLNG14
    {
        public string lValue { get; set; }
    }

    public class NRPPRG13
    {
        public string lValue { get; set; }
    }

    public class LNGCND
    {
        public TPPLNG13 TPPLNG { get; set; }
        public CDPLNG14 CDPLNG { get; set; }
        public NRPPRG13 NRPPRG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class VL9PESASS
    {
        public string lValue { get; set; }
    }

    public class VL9PESREL
    {
        public string lValue { get; set; }
    }

    public class NR9PARPIU
    {
        public string lValue { get; set; }
    }

    public class NR9PARMEN
    {
        public string lValue { get; set; }
    }

    public class INRCND
    {
        public TPPCND TPPCND { get; set; }
        public CDPCND CDPCND { get; set; }
        public LNGCND LNGCND { get; set; }
        public VL9PESASS VL9PESASS { get; set; }
        public VL9PESREL VL9PESREL { get; set; }
        public NR9PARPIU NR9PARPIU { get; set; }
        public NR9PARMEN NR9PARMEN { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class DSXLPOROW
    {
        public string DSXROWLPO { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class ATTCIV
    {
        public string TPXINF { get; set; }
        public string DSXINF { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class ELEFONCIV
    {
        public string CDXFON { get; set; }
        public string DSXDPT { get; set; }
        public string DSXCNL { get; set; }
        public string DSXDS1 { get; set; }
        public string DSXST1 { get; set; }
        public List<ATTCIV> ATTCIV { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class INR620
    {
        public TP9IND2 TP9IND { get; set; }
        public TP9INDSOT2 TP9INDSOT { get; set; }
        public string CDXISO { get; set; }
        public DSXPLCUFF DSXPLCUFF { get; set; }
        public DSXPLCUSR DSXPLCUSR { get; set; }
        public DSXPLCABB DSXPLCABB { get; set; }
        public DSXPLCSIG DSXPLCSIG { get; set; }
        public CDPPLCOBJ CDPPLCOBJ { get; set; }
        public CDXPLCOBJ CDXPLCOBJ { get; set; }
        public CDXSTAPLCOBJ CDXSTAPLCOBJ { get; set; }
        public FLXPLCOBJ FLXPLCOBJ { get; set; }
        public LNGPLCCNY LNGPLCCNY { get; set; }
        public LNGPLCSTA LNGPLCSTA { get; set; }
        public LNGPLCREG LNGPLCREG { get; set; }
        public LNGPLCDPT LNGPLCDPT { get; set; }
        public LNGPLCCNL LNGPLCCNL { get; set; }
        public LNGPLCDS1 LNGPLCDS1 { get; set; }
        public LNGPLCDS2 LNGPLCDS2 { get; set; }
        public LNGPLCDS3 LNGPLCDS3 { get; set; }
        public MRE MRE { get; set; }
        public TPPOBJPLC TPPOBJPLC { get; set; }
        public TPPOBJSTR TPPOBJSTR { get; set; }
        public string CDXZIP { get; set; }
        public DSXSTRUFF DSXSTRUFF { get; set; }
        public DSXSTRUSR DSXSTRUSR { get; set; }
        public DSXSTRABB DSXSTRABB { get; set; }
        public CDPSTRST1 CDPSTRST1 { get; set; }
        public CDPSTRST2 CDPSTRST2 { get; set; }
        public CDXSTRST1 CDXSTRST1 { get; set; }
        public CDXSTRST2 CDXSTRST2 { get; set; }
        public FLXSTRST1 FLXSTRST1 { get; set; }
        public FLXSTRST2 FLXSTRST2 { get; set; }
        public LNGSTRST1 LNGSTRST1 { get; set; }
        public LNGSTRST2 LNGSTRST2 { get; set; }
        public CIVICOST1 CIVICOST1 { get; set; }
        public CIVICOST2 CIVICOST2 { get; set; }
        public ALTRO2 ALTRO { get; set; }
        public DSXLPOUFF DSXLPOUFF { get; set; }
        public DSXLPOUSR DSXLPOUSR { get; set; }
        public DSXLPOABB DSXLPOABB { get; set; }
        public DSXLPOSIG DSXLPOSIG { get; set; }
        public CDPLPOOBJ CDPLPOOBJ { get; set; }
        public LNGLPO LNGLPO { get; set; }
        public TPPOBJLPO TPPOBJLPO { get; set; }
        public NR9CND NR9CND { get; set; }
        public List<INRCND> INRCND { get; set; }
        public List<DSXLPOROW> DSXLPOROW { get; set; }
        public List<ELEFONCIV> ELEFONCIV { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class COO626
    {
        public bool __hashCodeCalc { get; set; }
    }

    public class MCZ627
    {
        public bool __hashCodeCalc { get; set; }
    }

    public class NRZELE
    {
        public string lValue { get; set; }
    }

    public class ELETEL2
    {
        public string CDXISO { get; set; }
        public string TPXTEL { get; set; }
        public string USOTEL { get; set; }
        public string PFXOPR { get; set; }
        public string PFXINT { get; set; }
        public string PFXNAZ { get; set; }
        public string NR9TEL { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class TEL635
    {
        public NRZELE NRZELE { get; set; }
        public List<ELETEL2> ELETEL { get; set; }
        public string NOTE { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPSEG
    {
        public string lValue { get; set; }
    }

    public class ERR610ELE
    {
        public string FLXSEG { get; set; }
        public CDPSEG CDPSEG { get; set; }
        public string DSXSEG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPSEG2
    {
        public string lValue { get; set; }
    }

    public class ERR611ELE
    {
        public string FLXSEG { get; set; }
        public CDPSEG2 CDPSEG { get; set; }
        public string DSXSEG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPSEG3
    {
        public string lValue { get; set; }
    }

    public class ERR620
    {
        public string FLXSEG { get; set; }
        public CDPSEG3 CDPSEG { get; set; }
        public string DSXSEG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class ERR620ELE
    {
        public List<ERR620> ERR_620 { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPSEG4
    {
        public string lValue { get; set; }
    }

    public class ERRGEOELE
    {
        public string FLXSEG { get; set; }
        public CDPSEG4 CDPSEG { get; set; }
        public string DSXSEG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class CDPSEG5
    {
        public string lValue { get; set; }
    }

    public class ERR635ELE
    {
        public string FLXSEG { get; set; }
        public CDPSEG5 CDPSEG { get; set; }
        public string DSXSEG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class SEG
    {
        public List<ERR610ELE> ERR_610_ELE { get; set; }
        public List<ERR611ELE> ERR_611_ELE { get; set; }
        public ERR620ELE ERR_620_ELE { get; set; }
        public List<ERRGEOELE> ERR_GEO_ELE { get; set; }
        public List<ERR635ELE> ERR_635_ELE { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class SOG
    {
        public PAR PAR { get; set; }
        public KII KII { get; set; }
        public RGS010 RGS_010 { get; set; }
        public List<COD011> COD_011 { get; set; }
        public INR020 INR_020 { get; set; }
        public TEL035 TEL_035 { get; set; }
        public KIO KIO { get; set; }
        public RGS610 RGS_610 { get; set; }
        public List<COD611> COD_611 { get; set; }
        public INR620 INR_620 { get; set; }
        public COO626 COO_626 { get; set; }
        public MCZ627 MCZ_627 { get; set; }
        public TEL635 TEL_635 { get; set; }
        public SEG SEG { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class WP9STC
    {
        public string lValue { get; set; }
    }

    public class ERR
    {
        public WP9STC WP9STC { get; set; }
        public string DSXERR { get; set; }
        public bool __hashCodeCalc { get; set; }
    }

    public class EGONNormalizedSearchResult
    {
        public List<SOG> SOG { get; set; }
        public ERR ERR { get; set; }
        public bool __hashCodeCalc { get; set; }
    }
}