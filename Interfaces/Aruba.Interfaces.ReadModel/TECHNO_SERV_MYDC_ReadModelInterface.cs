using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.SDN;
using Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.Bundle;
using Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.SQLQueryResults;
using Aruba.Business.ReadModel.TECHNORAIL.DedicatedServers;
using Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers.SDN;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.PEC_FWServiceReference;
using Aruba.ServiceReferences.TechnorailSec;
using Aruba.ServiceReferences.WsMailService;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;


namespace Aruba.Interfaces.ReadModel
{
    public partial class TECHNO_SERV_ReadModelInterface
    {
        #region MYDC Costants

        private const string ID_ARTICOLI_SERVER = "35,375";
        private const string ID_ARTICOLO_HOUSING = "374";
        private const string ID_ARTICOLO_SERVERVIRTUALI = "800";
        private const string ID_ARTICOLO_SWITCH = "6192";
        private const string ID_ARTICOLO_FIREWALL = "6193";
        private const string ID_ARTICOLO_CLOUDBACKUP = "6194";
        private const string ID_ARTICOLO_BOXSTORAGE = "6866";
        private const string ID_ARTICOLO_SERVERDEDICATI = "35";
        private const string ID_ARTICOLI_PROXMOX = "6397,6405";

        private const string ID_CAT_SERVERDEDICATI = "11";
        private const string ID_CAT_HOUSING = "14";
        private const string ID_CAT_CLOUDBACKUP = "35";
        private const string ID_CAT_BOXSTORAGE = "25";

        private const string ID_SUBCAT_SERVER = "21";
        private const string ID_SUBCAT_HOUSING = "58";
        private const string ID_SUBCAT_SWITCH = "28";
        private const string ID_SUBCAT_SWITCH_SWAAS = "145";
        private const string ID_SUBCAT_FIREWALL = "31";
        private const string ID_SUBCAT_CLOUDBACKUP = "131";
        private const string ID_SUBCAT_BOXSTORAGE = "142";

        private const string SERVER_TABSERVIZIO = "serverdedicati";
        #endregion

        #region BASE Query Constants

        private string SQL_TEMP_SERVICES_TABLE = $@"
                DECLARE @servicesTable TABLE(
	                ServiceID int,
	                ServiceType int,
	                ServiceName varchar(50),
	                ServiceCustomName varchar(50),
	                TabName varchar(50),
                    OrderArtId varchar(150),
	                CatID int,
	                SubCatID int
                )

                -- SERVER
                IF @serviceType = 1	BEGIN 
	                INSERT INTO @servicesTable
		                SELECT 
			                @serviceID AS 'ServiceID',
			                @serviceType AS 'ServiceType', 
			                SD.NomeServer as 'ServiceName',
			                SD.NomeServerCustom AS 'ServiceCustomName',
			                'serverdedicati' AS 'TabName',
                            '{ID_ARTICOLI_SERVER}' AS 'OrderArtId',
			                {ID_CAT_SERVERDEDICATI} AS 'CatID',
			                {ID_SUBCAT_SERVER} AS 'SubCatID'
		                FROM ServerDedicati SD
		                WHERE SD.IDServerDedicato = @serviceID

                -- SWITCH
                END ELSE IF @serviceType = 2 BEGIN
	                INSERT INTO @servicesTable
		                SELECT 
			                @serviceID AS 'ServiceID',
			                @serviceType AS 'ServiceType', 
			                SDSW.NomeSwitch as 'ServiceName',
			                SDSW.NomeSwitchCustom AS 'ServiceCustomName',
			                'serverdedicatiswitch' AS 'TabName',
							'{ID_ARTICOLO_SWITCH}' AS 'OrderArtId',
			                {ID_CAT_SERVERDEDICATI} AS 'CatID',
                            A.IdSottoCategoria AS 'SubCatID'
		                FROM ServerDedicatiSwitch SDSW
                        INNER JOIN Articoli AS A ON SDSW.idarticolo = A.idarticolo 
		                WHERE SDSW.IdServerDedicatiSwitch = @serviceID

                -- FIREWALL
                END ELSE IF @serviceType = 3 BEGIN
	                INSERT INTO @servicesTable
		                SELECT 
			                @serviceID AS 'ServiceID',
			                @serviceType AS 'ServiceType', 
			                SDFW.NomeFirewall as 'ServiceName',
			                SDFW.NomeFirewallCustom AS 'ServiceCustomName',
			                'serverdedicatifirewall' AS 'TabName',
							'{ID_ARTICOLO_FIREWALL}' AS 'OrderArtId',
			                {ID_CAT_SERVERDEDICATI} AS 'CatID',
			                {ID_SUBCAT_FIREWALL} AS 'SubCatID'
		                FROM ServerDedicatiFirewall SDFW
		                WHERE SDFW.IdServerDedicatiFirewall = @serviceID

                -- CLOUD BACKUP
                END ELSE IF @serviceType = 4 BEGIN
	                INSERT INTO @servicesTable
		                SELECT 
			                @serviceID AS 'ServiceID',
			                @serviceType AS 'ServiceType', 
			                SDCB.NomeCloudBackup as 'ServiceName',
			                SDCB.NomeCloudBackupCustom AS 'ServiceCustomName',
			                'serverdedicaticloudbackup' AS 'TabName',
							'{ID_ARTICOLO_CLOUDBACKUP}' AS 'OrderArtId',
			                {ID_CAT_CLOUDBACKUP} AS 'CatID',
			                {ID_SUBCAT_CLOUDBACKUP} AS 'SubCatID'
		                FROM ServerDedicatiCloudBackup SDCB
		                WHERE SDCB.IdServerDedicatiCloudBackup = @serviceID

                -- BOX STORAGE
                END ELSE IF @serviceType = 5 BEGIN
	                INSERT INTO @servicesTable
		                SELECT 
			                @serviceID AS 'ServiceID',
			                @serviceType AS 'ServiceType', 
			                SDBS.NomeBoxStorage as 'ServiceName',
			                SDBS.NomeBoxStorageCustom AS 'ServiceCustomName',
			                'serverdedicatiboxstorage' AS 'TabName',
							'{ID_ARTICOLO_BOXSTORAGE}' AS 'OrderArtId',
			                {ID_CAT_BOXSTORAGE} AS 'CatID',
			                {ID_SUBCAT_BOXSTORAGE} AS 'SubCatID'
		                FROM ServerDedicatiBoxStorage SDBS
		                WHERE SDBS.IdServerDedicatiBoxStorage = @serviceID

                -- HOUSING
                END ELSE IF @serviceType = 99 BEGIN
	                INSERT INTO @servicesTable
		                SELECT 
			                @serviceID AS 'ServiceID',
			                @serviceType AS 'ServiceType', 
			                H.NomeServer as 'ServiceName',
			                NULL AS 'ServiceCustomName',
			                'housing' AS 'TabName',
							'374' AS 'OrderArtId',
			                {ID_CAT_HOUSING} AS 'CatID',
			                {ID_SUBCAT_HOUSING} AS 'SubCatID'
		                FROM Housing H
		                WHERE H.IDHousing = @serviceID

                END

        ";

        #endregion

        #region SWAAS constant and var
        //SwaasInterfaceReadModel _swaas;
        private string keyCloakApiUrlBase = ConfigurationManager.AppSettings["SDN.KeyCloak.ApiBaseUrl"];
        private string keyCloakClientId = ConfigurationManager.AppSettings["SDN.KeyCloak.ClientId"];
        private string keyCloakClientSecret = ConfigurationManager.AppSettings["SDN.KeyCloak.ClientSecret"];
        private string SDNApiUrlBase = ConfigurationManager.AppSettings["SDN.ApiBaseUrl"];
        private const string SDN_REFERRER_CONTEXT = "server-dedicati";
        private List<SDNVirtualNetworkStatus> virtualNetworkStatusesAllowed = new List<SDNVirtualNetworkStatus>() {
                    SDNVirtualNetworkStatus.Activating,
                    SDNVirtualNetworkStatus.Active,
                    SDNVirtualNetworkStatus.Deactivating,
                    SDNVirtualNetworkStatus.ActivationFailed,
                    SDNVirtualNetworkStatus.Suspended,
                    SDNVirtualNetworkStatus.Suspending,
                    SDNVirtualNetworkStatus.Desuspending
                };
        private List<SDNResourceStatus> resourcesStatusesAllowed = new List<SDNResourceStatus>() {
                    SDNResourceStatus.Activating,
                    SDNResourceStatus.Active,
                    SDNResourceStatus.Deactivating,
                    SDNResourceStatus.ActivationFailed,
                    SDNResourceStatus.Suspended,
                    SDNResourceStatus.Suspending,
                    SDNResourceStatus.Desuspending,
                    SDNResourceStatus.ActivationFinalization,
                    SDNResourceStatus.DeactivationFinalization,
                    SDNResourceStatus.ActivationCanceled
                };
        #endregion

        public DedicatedServerBundle GetDedicatedServerBundleID(int serverId)
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_GetBundleID(serverId).Select(bundle => new DedicatedServerBundle(bundle.BundleArticleID, bundle.PacchettoID)).FirstOrDefault();
        }

        public PaginatedResult<MyDatacenterModule> GetCustomerMyDatacenterModules(int? loginId, string moduleName, int? datacenterId, string sortBy, string sortMode, Nullable<int> pageSize, Nullable<int> pageNum, bool calculateMonthlyPrices = false, bool checkUnevadedItems = false)
        {

            var retModules = new ConcurrentBag<MyDatacenterModule>();
            var totRec = new ObjectParameter("TotRec", typeof(int));
            sortBy = (string.IsNullOrEmpty(sortBy)) ? sortBy : sortBy.ToUpper();

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);
            var baseConfigurations = readModelInterface.GetAllMyDatacenterBaseConfigurations();

            #region query

            var sql = @"IF @PageNum IS NULL BEGIN 
                            SET @PageNum = 1 
                        END 

                        IF @PageSize IS NULL BEGIN 
	                        SET @PageSize = 25 
                        END 

                        declare @FromIdx int = ((@PageNum -1) * @PageSize) + 1 
                        declare @ToIdx int = ((@PageNum) * @PageSize) 

                        create table #modules(
	                        Idx int, 
	                        Id int, 
	                        ModuleTypeId int, 
	                        StatusTypeId int, 
	                        ModuleName varchar(50) NULL, 
	                        ModuleCustomName varchar(500) NULL,
	                        OrderingName varchar(500) NULL, 
	                        ProductName varchar(500) NULL, 
	                        ActivationDate datetime NULL, 
	                        ExpiringDate datetime NULL,
                            ModeSetting varchar(50) NULL,
	                        IncludedInDataCenters varchar(500) NULL, 
	                        EnabledAutorenew bit NULL, 
	                        UnitPrice decimal NULL, 
	                        ServerHardDisk varchar(500) NULL, 
	                        ServerCPU varchar(500) NULL, 
	                        ServerRAM varchar(500) NULL, 
	                        ServerDataCenter varchar(500) NULL, 
	                        ServerIPAddress varchar(500) NULL, 
	                        ServerVDSSize varchar(500) NULL, 
	                        FirstOrderDate datetime, 
	                        MainArticleId int,
							HasUnevadedItems bit
                        ) 

                        INSERT INTO #modules  
                                SELECT  ROW_NUMBER() OVER (
				                        ORDER BY 
					                        CASE WHEN (@SortMode = 'ASC' AND @SortBy = 'Id') THEN t1.Id END ASC,
					                        CASE WHEN (@SortMode = 'DESC' AND @SortBy = 'Id') THEN t1.Id END DESC, 
					
					                        CASE WHEN (@SortMode = 'ASC' AND @SortBy = 'ModuleTypeId') THEN t1.ModuleTypeId END ASC, 
					                        CASE WHEN (@SortMode = 'DESC' AND @SortBy = 'ModuleTypeId') THEN t1.ModuleTypeId END DESC, 
					
					                        CASE WHEN (@SortMode = 'ASC' AND @SortBy = 'Status') THEN t1.StatusTypeId END ASC,
					                        CASE WHEN (@SortMode = 'DESC' AND @SortBy = 'Status' ) THEN t1.StatusTypeId END DESC, 
					
					                        CASE WHEN(@SortMode = 'ASC' AND @SortBy = 'Name') THEN t1.OrderingName END ASC,
					                        CASE WHEN(@SortMode = 'DESC' AND @SortBy = 'Name') THEN t1.OrderingName END DESC, 

					                        CASE WHEN(@SortMode = 'ASC' AND @SortBy = 'ModuleName') THEN t1.ModuleName END ASC,
					                        CASE WHEN(@SortMode = 'DESC' AND @SortBy = 'ModuleName') THEN t1.ModuleName END DESC, 

					                        CASE WHEN(@SortMode = 'ASC' AND @SortBy = 'ModuleCustomName') THEN t1.ModuleCustomName END ASC, 
					                        CASE WHEN(@SortMode = 'DESC' AND @SortBy = 'ModuleCustomName') THEN t1.ModuleCustomName END DESC,

					                        CASE WHEN(@SortMode = 'ASC' AND @SortBy = 'ProductName') THEN t1.ProductName END ASC, 
					                        CASE WHEN(@SortMode = 'DESC' AND @SortBy = 'ProductName') THEN t1.ProductName END DESC, 
					
					                        CASE WHEN(@SortMode = 'ASC' AND @SortBy = 'ExpirationDate') THEN t1.ExpiringDate END ASC, 
					                        CASE WHEN(@SortMode = 'DESC' AND @SortBy = 'ExpirationDate') THEN t1.ExpiringDate END DESC, 
                    
					                        CASE WHEN(@SortMode = 'ASC' AND @SortBy = 'ActivationDate') THEN t1.ActivationDate END ASC, 
					                        CASE WHEN(@SortMode = 'DESC' AND @SortBy = 'ActivationDate') THEN t1.ActivationDate END DESC
				                        ) AS Idx,
			                        Id, 
                                    ModuleTypeId, 
                                    StatusTypeId, 
                                    ModuleName, 
                                    ModuleCustomName,
			                        OrderingName,
                                    ProductName, 
                                    ActivationDate, 
                                    ExpiringDate,
                                    ModeSetting,
                                    IncludedInDataCenters, 
                                    EnabledAutorenew, 
                                    UnitPrice, 
                                    ServerHardDisk, 
                                    ServerCPU, 
                                    ServerRAM, 
                                    ServerDataCenter, 
                                    ServerIPAddress, 
                                    ServerVDSSize, 
                                    FirstOrderDate, 
                                    MainArticleId,
                                    HasUnevadedItems
                        FROM ( 
                            SELECT 
                                sd.IDServerDedicato AS Id, 
                                1 AS ModuleTypeId,
								CASE WHEN @CalculateUnevadedItems = 0 THEN 0 ELSE
						            CAST(CASE WHEN EXISTS (
			                                Select TOP 1 1 
			                                FROM Ordini O1 
				                                INNER JOIN items I1 ON O1.idordine = I1.idordine 
				                                INNER JOIN Articoli A1 ON I1.IdArticolo = A1.IdArticolo 
			                                WHERE O1.Annullato = 0 AND I1.FlagDisdetto = 0 
			                                    AND O1.IDArticolo IN (35,375) 
				                                AND I1.FlagEvaso = 0
			                                AND I1.IDCollegamento = sd.IDServerDedicato AND A1.IDCategoria IS NOT NULL) 
		                                THEN 1 ELSE 0 END AS BIT
                                    ) 
                                END AS HasUnEvadedItems,
                                CASE WHEN itemsPrimoOrdine.IDPagamento IS NULL THEN 0 ELSE --idpagamento = NULL-> 0 - Waiting
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 0 THEN 1 ELSE --idpagamento != NULL != 0 AND flagevaso = 0-> 1 - Activating
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND SD.ServerAttivo = 1 THEN 2 ELSE --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 1-> 2 - Active
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND SD.ServerAttivo = 0 THEN 99 --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 0-> 99 - Deleted
                                END END END END AS StatusTypeId, 
                                sd.NomeServer AS ModuleName, 
                                sd.NomeServerCustom AS ModuleCustomName, 
	                            (CASE WHEN sd.NomeServerCustom IS NOT NULL 
		                        THEN sd.NomeServerCustom 
		                        ELSE sd.NomeServer END) AS OrderingName, 
                                (
                                SELECT 
                                    TOP 1 replace(
                                    max(articoli.DescrizioneArt), 
                                    ' – Hardware', 
                                    ''
                                    ) 
                                FROM 
                                    serverscheda 
                                    INNER JOIN articoli ON articoli.idarticolo = serverscheda.idarticolo 
                                WHERE 
                                    articoli.idcategoria = 11 
                                    AND articoli.idsottocategoria = 21 
                                    AND TabServizio = 'serverdedicati' 
                                    AND serverscheda.idservizio = sd.IDServerDedicato 
                                GROUP BY 
                                    articoli.DescrizioneArt
                                ) ProductName, 
                                sd.DataAttivazione AS ActivationDate, 
                                sd.DataScadenza AS ExpiringDate, 
		                        NULL AS 'ModeSetting',
                                (
                                STUFF(
                                    (
                                    SELECT 
                                        ', ' + c.[MyDatacenterProjectName] FROM[dbo].[MyDatacenterProjectModules] m INNER JOIN[dbo].[MyDatacenterProjects] c ON m.[MyDatacenterProjectId] = c.[MyDatacenterProjectId] 
                                    WHERE 
                                        m.[ModuleServiceTypeId] = 1 
                                        AND m.[ModuleId] = sd.IDServerDedicato 
                                    GROUP BY 
                                        c.[MyDatacenterProjectName] FOR XML PATH('')
                                    ), 
                                    1, 
                                    2, 
                                    ''
                                )
                                ) AS IncludedInDataCenters, 
                                CAST(
                                ISNULL(addebitiAutomatici.Enabled, 0) AS bit
                                ) EnabledAutorenew, 
                                0 UnitPrice, 
                                --Hard Disk
                                (
                                STUFF(
                                    (
                                    SELECT 
                                        CAST(
                                        COUNT(*) AS varchar(10)
                                        ) + ' x ' + articoli.DescrizioneArt 
                                    FROM 
                                        serverscheda 
                                        INNER JOIN articoli ON articoli.idarticolo = serverscheda.idarticolo 
                                    WHERE 
                                        articoli.idcategoria = 11 
                                        AND articoli.idsottocategoria = 75 
                                        AND TabServizio = 'serverdedicati' 
                                        AND serverscheda.idservizio = sd.IDServerDedicato 
                                    GROUP BY 
                                        articoli.DescrizioneArt FOR XML PATH('')
                                    ), 
                                    1, 
                                    0, 
                                    ''
                                )
                                ) AS ServerHardDisk, 
                                --CPU->se vuota prendere configurazione base
                                (
                                SELECT TOP 1
                                    max(articoli.DescrizioneArt) 
                                FROM 
                                    serverscheda 
                                    INNER JOIN articoli ON articoli.idarticolo = serverscheda.idarticolo 
                                WHERE 
                                    articoli.idcategoria = 11 
                                    AND articoli.idsottocategoria = 39 
                                    AND TabServizio = 'serverdedicati' 
                                    AND serverscheda.idservizio = sd.IDServerDedicato 
                                GROUP BY 
                                    articoli.DescrizioneArt
                                ) ServerCPU, 
                                --RAM->se vuota prendere configurazione base
                                (
                                SELECT TOP 1
                                    max(articoli.DescrizioneArt) 
                                FROM 
                                    serverscheda 
                                    INNER JOIN articoli ON articoli.idarticolo = serverscheda.idarticolo 
                                WHERE 
                                    articoli.idcategoria = 11 
                                    AND articoli.idsottocategoria = 25 
                                    AND TabServizio = 'serverdedicati' 
                                    AND serverscheda.idservizio = sd.IDServerDedicato 
                                GROUP BY 
                                    articoli.DescrizioneArt
                                ) ServerRAM, 
                                --VDSSize->se vuota prendere configurazione base
                                (
                                SELECT TOP 1
                                    max(articoli.DescrizioneArt) 
                                FROM 
                                    serverscheda 
                                    INNER JOIN articoli ON articoli.idarticolo = serverscheda.idarticolo 
                                WHERE 
                                    articoli.idcategoria = 35 
                                    AND articoli.idsottocategoria = 139 
                                    AND TabServizio = 'serverdedicati' 
                                    AND serverscheda.idservizio = sd.IDServerDedicato 
                                GROUP BY 
                                    articoli.DescrizioneArt
                                ) ServerVDSSize, 
                                CASE WHEN ServerFarm.Name LIKE '%Arezzo%' THEN 'Campus Arezzo' WHEN ServerFarm.Name LIKE '%PSP%' THEN 'Global Cloud Data Center IT3 - Bergamo' ELSE '' END AS ServerDataCenter, 
                                ISNULL(
                                openStack.CloudServerIPAddress, 
                                (
                                    STUFF(
                                    (
                                        SELECT 
                                        TOP 1 ', ' + IPA.IPAddress FROM[dbo].[AssegnazioneIP] AIP 
                                        INNER JOIN IpAddress IPA ON IPA.IDIPAddress = AIP.IDIPAddress 
                                        WHERE 
                                        AIP.IDTabServizio = sd.IDServerDedicato 
                                        AND AIP.NomeTabServizio = 'ServerDedicati' 
                                        AND AIP.DataRevoca IS NULL 
                                        AND AIP.FlagPrimario = 1 FOR XML PATH('')
                                    ), 
                                    1, 
                                    2, 
                                    ''
                                    )
                                )
                                ) AS ServerIPAddress, 
                                PrimoOrdine.DataOrdine FirstOrderDate, 
                                itemsPrimoOrdine.IdArticolo MainArticleId 
                            FROM 
                                technorail.dbo.serverdedicati sd 
                                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = sd.IdServerDedicato 
                                AND ServiceType = 36 
                                INNER JOIN items itemsPrimoOrdine ON itemsPrimoOrdine.IdItems = (
                                SELECT 
                                    TOP 1 items.IdItems 
                                FROM 
                                    items 
                                    INNER JOIN Ordini ON Ordini.IdOrdine = items.IdOrdine 
                                    INNER JOIN Articoli ON Articoli.IdArticolo = items.IdArticolo 
                                WHERE 
                                    Ordini.IdArticolo in (35, 375) 
                                    AND Articoli.idCategoria = 11 
                                    AND Articoli.idSottoCategoria = 21 
                                    AND idcollegamento = sd.IDServerDedicato 
                                ORDER BY 
                                    items.IdItems
                                ) 
                                INNER JOIN Ordini PrimoOrdine ON PrimoOrdine.IdOrdine = itemsPrimoOrdine.IDOrdine 
                                LEFT JOIN ServerDedicatiVDSOpenStack openStack ON openStack.IDServerDedicato = sd.IDServerDedicato 
                                LEFT JOIN Island ON Island.IslandID = sd.IslandID 
                                LEFT JOIN ServerFarm ON ServerFarm.ServerFarmID = Island.ServerFarmID 
                                LEFT JOIN ServerPosition ON ServerPosition.ServerPositionID = sd.ServerPositionID 
                            WHERE 
                                sd.IDLogin = @idLogin 
                                AND sd.ServerAttivo = 1 
                                AND sd.ServerSpianato = 0 
                                AND itemsPrimoOrdine.IDAreaVendita = 6 
                                AND(
                                @ModuleName IS NULL 
                                OR(
                                    sd.NomeServer LIKE '%' + @ModuleName + '%' 
                                    OR sd.NomeServerCustom LIKE '%' + @ModuleName + '%'
                                )
                                ) 
                                AND(
                                @DataCenterId IS NULL 
                                OR EXISTS(
                                    SELECT 
                                    1 
                                    FROM 
                                    MyDatacenterProjects 
                                    INNER JOIN MyDatacenterProjectModules ON MyDatacenterProjectModules.[MyDatacenterProjectId] = MyDatacenterProjects.[MyDatacenterProjectId] 
                                    WHERE 
                                    MyDatacenterProjectModules.[ModuleServiceTypeId] = 1 
                                    AND MyDatacenterProjectModules.[ModuleId] = sd.IDServerDedicato 
                                    AND MyDatacenterProjectModules.[MyDatacenterProjectId] = @DataCenterId
                                )
                                ) 
                            UNION 
                            SELECT 
                                sds.IdServerDedicatiSwitch AS Id, 
                                2 AS ModuleTypeId,
								CASE WHEN @CalculateUnevadedItems = 0 THEN 0 ELSE
	                                CAST (CASE WHEN (SELECT TOP 1 1
						                             FROM ordini
						                             INNER JOIN items ON items.idordine=ordini.idordine
						                             WHERE items.IDCollegamento = sds.IdServerDedicatiSwitch
							                            and ordini.Annullato=0
							                            and items.FlagEvaso = 0
							                            and ordini.IDArticolo = 6192) > 0 THEN 1 
                                         ELSE 0 END AS BIT
                                    ) 
                                END AS HasUnEvadedItems,
                                CASE WHEN itemsPrimoOrdine.IDPagamento IS NULL 
                                AND itemsPrimoOrdine.FlagFatturaChiusura = 0 THEN 0 ELSE --idpagamento = NULL-> 0 - Waiting
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 0 THEN 1 ELSE --idpagamento != NULL != 0 AND flagevaso = 0-> 1 - Activating
                                CASE WHEN(
                                itemsPrimoOrdine.IDPagamento <> 0 
                                OR itemsPrimoOrdine.FlagFatturaChiusura = 1
                                ) 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND sds.Attivo = 1 THEN 2 ELSE --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 1-> 2 - Active
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND sds.Attivo = 0 THEN 99 --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 0-> 99 - Deleted
                                END END END END AS StatusTypeId, 
                                sds.NomeSwitch AS ModuleName, 
                                sds.NomeSwitchCustom AS ModuleCustomName, 
	                            (CASE WHEN sds.NomeSwitchCustom IS NOT NULL 
		                        THEN sds.NomeSwitchCustom 
		                        ELSE sds.NomeSwitch END) AS OrderingName, 
                                a.DescrizioneArt ProductName, 
                                sds.DataAttivazione AS ActivationDate, 
                                sds.DataScadenza AS ExpiringDate, 
		                        NULL AS 'ModeSetting',
                                (
                                STUFF(
                                    (
                                    SELECT 
                                        ', ' + c.[MyDatacenterProjectName] FROM[dbo].[MyDatacenterProjectModules] m INNER JOIN[dbo].[MyDatacenterProjects] c ON m.[MyDatacenterProjectId] = c.[MyDatacenterProjectId] 
                                    WHERE 
                                        m.[ModuleServiceTypeId] = 2 
                                        AND m.[ModuleId] = sds.IdServerDedicatiSwitch 
                                    GROUP BY 
                                        c.[MyDatacenterProjectName] FOR XML PATH('')
                                    ), 
                                    1, 
                                    2, 
                                    ''
                                )
                                ) AS IncludedInDataCenters, 
                                cast(
                                ISNULL(addebitiAutomatici.Enabled, 0) AS bit
                                ) EnabledAutorenew, 
                                0 UnitPrice, 
                                NULL AS ServerRAM, 
                                NULL AS ServerCPU, 
                                NULL AS ServerRAM, 
                                NULL AS ServerVDSSize, 
                                (
                                SELECT 
                                    CASE WHEN ServerFarm.Name LIKE '%Arezzo%' THEN 'Campus Arezzo' WHEN ServerFarm.Name LIKE '%PSP%' THEN 'Global Cloud Data Center IT3 - Bergamo' ELSE '' END
                                ) AS ServerDataCenter, 
                                NULL AS ServerIPAddress, 
                                PrimoOrdine.DataOrdine FirstOrderDate, 
                                itemsPrimoOrdine.IdArticolo MainArticleId 
                            FROM 
                                ServerDedicatiSwitch sds 
                                INNER JOIN items itemsPrimoOrdine ON itemsPrimoOrdine.IdItems = (
                                SELECT 
                                    TOP 1 items.IdItems 
                                FROM 
                                    items 
                                    INNER JOIN Ordini ON Ordini.IdOrdine = items.IdOrdine 
                                    INNER JOIN Articoli ON Articoli.IdArticolo = items.IdArticolo 
                                WHERE 
                                    Ordini.IdArticolo = 6192 
                                    AND Articoli.idCategoria = 11 
                                    AND Articoli.idSottoCategoria IN ( 28 , 145 ) 
                                    AND idcollegamento = sds.IdServerDedicatiSwitch 
                                ORDER BY 
                                    items.IdItems
                                ) 
                                INNER JOIN Ordini PrimoOrdine ON PrimoOrdine.IdOrdine = itemsPrimoOrdine.IDOrdine 
                                INNER JOIN articoli a ON a.idarticolo = sds.[IdArticolo] 
                                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = sds.IdServerDedicatiSwitch 
                                AND ServiceType = 40 
                                LEFT JOIN Island ON Island.isLandid = sds.isLandid 
                                LEFT JOIN ServerFarm ON ServerFarm.ServerFarmID = Island.ServerFarmID 
                                LEFT JOIN ServerPosition ON ServerPosition.ServerPositionID = sds.ServerPositionID 
                            WHERE 
                                sds.IDLogin = @idLogin 
                                AND sds.Attivo = 1 
                                AND(
                                @ModuleName IS NULL 
                                OR(
                                    sds.NomeSwitch LIKE '%' + @ModuleName + '%' 
                                    OR sds.NomeSwitchCustom LIKE '%' + @ModuleName + '%'
                                )
                                ) 
                                AND(
                                @DataCenterId IS NULL 
                                OR EXISTS(
                                    SELECT 
                                    1 
                                    FROM 
                                    MyDatacenterProjects 
                                    INNER JOIN MyDatacenterProjectModules ON MyDatacenterProjectModules.[MyDatacenterProjectId] = MyDatacenterProjects.[MyDatacenterProjectId] 
                                    WHERE 
                                    MyDatacenterProjectModules.[ModuleServiceTypeId] = 2 
                                    AND MyDatacenterProjectModules.[ModuleId] = sds.IdServerDedicatiSwitch 
                                    AND MyDatacenterProjectModules.[MyDatacenterProjectId] = @DataCenterId
                                )
                                ) 
                            union 
                            SELECT 
                                sdf.IdServerDedicatiFirewall AS Id, 
                                3 AS ModuleTypeId, 
								CASE WHEN @CalculateUnevadedItems = 0 THEN 0 else
	                                CAST (CASE WHEN (SELECT TOP 1 1
						                             FROM ordini
						                             INNER JOIN items on items.idordine=ordini.idordine
						                             WHERE items.IDCollegamento = sdf.IdServerDedicatiFirewall
							                            and ordini.Annullato=0
							                            and items.FlagEvaso = 0
							                            and ordini.IDArticolo = 6193) > 0 THEN 1 
                                         ELSE 0 END AS BIT
                                    ) 
                                END AS HasUnEvadedItems,
                                CASE WHEN itemsPrimoOrdine.IDPagamento IS NULL 
                                AND itemsPrimoOrdine.FlagFatturaChiusura = 0 THEN 0 ELSE --idpagamento = NULL-> 0 - Waiting
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 0 THEN 1 ELSE --idpagamento != NULL != 0 AND flagevaso = 0-> 1 - Activating
                                CASE WHEN(
                                itemsPrimoOrdine.IDPagamento <> 0 
                                OR itemsPrimoOrdine.FlagFatturaChiusura = 1
                                ) 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND sdf.Attivo = 1 THEN 2 ELSE --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 1-> 2 - Active
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND sdf.Attivo = 0 THEN 99 --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 0-> 99 - Deleted
                                END END END END AS StatusTypeId, 
                                sdf.NomeFirewall AS ModuleName, 
                                sdf.NomeFirewallCustom AS ModuleCustomName, 
	                            (CASE WHEN sdf.NomeFirewallCustom IS NOT NULL 
		                        THEN sdf.NomeFirewallCustom 
		                        ELSE sdf.NomeFirewall END) AS OrderingName, 
                                a.DescrizioneArt ProductName, 
                                sdf.DataAttivazione AS ActivationDate, 
                                sdf.DataScadenza AS ExpiringDate, 
		                        sdf.ModeSetting,
                                (
                                STUFF(
                                    (
                                    SELECT 
                                        ', ' + c.[MyDatacenterProjectName] FROM[dbo].[MyDatacenterProjectModules] m INNER JOIN[dbo].[MyDatacenterProjects] c ON m.[MyDatacenterProjectId] = c.[MyDatacenterProjectId] 
                                    WHERE 
                                        m.[ModuleServiceTypeId] = 3 
                                        AND m.[ModuleId] = sdf.IdServerDedicatiFirewall 
                                    GROUP BY 
                                        c.[MyDatacenterProjectName] FOR XML PATH('')
                                    ), 
                                    1, 
                                    2, 
                                    ''
                                )
                                ) AS IncludedInDataCenters, 
                                cast(
                                ISNULL(addebitiAutomatici.Enabled, 0) AS bit
                                ) EnabledAutorenew, 
                                0 UnitPrice, 
                                NULL AS ServerRAM, 
                                NULL AS ServerCPU, 
                                NULL AS ServerRAM, 
                                NULL AS ServerVDSSize, 
                                (
                                SELECT 
                                    CASE WHEN ServerFarm.Name LIKE '%Arezzo%' THEN 'Campus Arezzo' WHEN ServerFarm.Name LIKE '%PSP%' THEN 'Global Cloud Data Center IT3 - Bergamo' ELSE '' END --AS ServerPosition FROM serverdedicatifirewall AS sdfw
                                    --LEFT JOIN Island ON Island.isLandid=sdfw.isLandid
                                    --LEFT JOIN ServerFarm ON ServerFarm.ServerFarmID=Island.ServerFarmID
                                    --LEFT JOIN ServerPosition ON ServerPosition.ServerPositionID=sdfw.ServerPositionID
                                    --WHERE  sdfw.IdServerDedicatiFirewall = sdf.IdServerDedicatiFirewall
                                    ) AS ServerDataCenter, 
                                ISNULL(
                                sdf.IPModulo, 
                                (
                                    STUFF(
                                    (
                                        SELECT 
                                        TOP 1 ', ' + IPA.IPAddress FROM[dbo].[AssegnazioneIP] AIP 
                                        INNER JOIN IpAddress IPA ON IPA.IDIPAddress = AIP.IDIPAddress 
                                        WHERE 
                                        AIP.IDTabServizio = sdf.IdServerDedicatiFirewall 
                                        AND AIP.NomeTabServizio = 'ServerDedicatiFirewall' 
                                        AND AIP.DataRevoca IS NULL 
                                        AND AIP.FlagPrimario = 1 FOR XML PATH('')
                                    ), 
                                    1, 
                                    2, 
                                    ''
                                    )
                                )
                                ) AS ServerIPAddress, 
                                PrimoOrdine.DataOrdine FirstOrderDate, 
                                itemsPrimoOrdine.IdArticolo MainArticleId 
                            FROM 
                                ServerDedicatiFirewall sdf 
                                INNER JOIN items itemsPrimoOrdine ON itemsPrimoOrdine.IdItems = (
                                SELECT 
                                    TOP 1 items.IdItems 
                                FROM 
                                    items 
                                    INNER JOIN Ordini ON Ordini.IdOrdine = items.IdOrdine 
                                    INNER JOIN Articoli ON Articoli.IdArticolo = items.IdArticolo 
                                WHERE 
                                    Ordini.IdArticolo = 6193 
                                    AND Articoli.idCategoria = 11 
                                    AND Articoli.idSottoCategoria = 31 
                                    AND idcollegamento = sdf.IdServerDedicatiFirewall 
                                ORDER BY 
                                    items.IdItems
                                ) 
                                INNER JOIN articoli a ON a.idarticolo = sdf.[IdArticolo] 
                                INNER JOIN Ordini PrimoOrdine ON PrimoOrdine.IdOrdine = itemsPrimoOrdine.IDOrdine 
                                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = sdf.IdServerDedicatiFirewall 
                                AND ServiceType = 41 
                                LEFT JOIN Island ON Island.isLandid = sdf.isLandid 
                                LEFT JOIN ServerFarm ON ServerFarm.ServerFarmID = Island.ServerFarmID 
                                LEFT JOIN ServerPosition ON ServerPosition.ServerPositionID = sdf.ServerPositionID 
                            WHERE 
                                sdf.IDLogin = @idLogin 
                                AND sdf.Attivo = 1 
                                AND(
                                @ModuleName IS NULL 
                                OR(
                                    sdf.NomeFirewall LIKE '%' + @ModuleName + '%' 
                                    OR sdf.NomeFirewallCustom LIKE '%' + @ModuleName + '%'
                                )
                                ) 
                                AND(
                                @DataCenterId IS NULL 
                                OR EXISTS(
                                    SELECT 
                                    1 
                                    FROM 
                                    MyDatacenterProjects 
                                    INNER JOIN MyDatacenterProjectModules ON MyDatacenterProjectModules.[MyDatacenterProjectId] = MyDatacenterProjects.[MyDatacenterProjectId] 
                                    WHERE 
                                    MyDatacenterProjectModules.[ModuleServiceTypeId] = 3 
                                    AND MyDatacenterProjectModules.[ModuleId] = sdf.IdServerDedicatiFirewall 
                                    AND MyDatacenterProjectModules.[MyDatacenterProjectId] = @DataCenterId
                                )
                                ) 
                            
                            UNION
                            SELECT 
                                sdcb.IdServerDedicatiCloudBackup AS Id, 
                                4 AS ModuleTypeId, 
								CASE WHEN @CalculateUnevadedItems = 0 THEN 0 ELSE
	                                CAST (CASE WHEN (SELECT TOP 1 1
						                             FROM ordini
						                             INNER JOIN items ON items.idordine=ordini.idordine
						                             WHERE items.IDCollegamento = sdcb.IdServerDedicatiCloudBackup
							                            and ordini.Annullato=0
							                            and items.FlagEvaso = 0
							                            and ordini.IDArticolo = 6194) > 0 
						                            OR (SELECT TOP 1 1
							                            FROM ServerDedicatiCloudBackup_MyDCProvisioning 
							                            WHERE IdServerDedicatiCloudBackup = sdcb.IdServerDedicatiCloudBackup
								                            and TipoProvisioning = 1 
								                            and Processato = 0) > 0 THEN 1 
                                         ELSE 0 END AS BIT
                                    ) 
                                END AS HasUnEvadedItems,
                                CASE WHEN itemsPrimoOrdine.IDPagamento IS NULL 
                                AND itemsPrimoOrdine.FlagFatturaChiusura = 0 THEN 0 ELSE --idpagamento = NULL-> 0 - Waiting
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 0 THEN 1 ELSE --idpagamento != NULL != 0 AND flagevaso = 0-> 1 - Activating
                                CASE WHEN(
                                itemsPrimoOrdine.IDPagamento <> 0 
                                OR itemsPrimoOrdine.FlagFatturaChiusura = 1
                                ) 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND sdcb.Attivo = 1 THEN 2 ELSE --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 1-> 2 - Active
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND sdcb.Attivo = 0 THEN 99 --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 0-> 99 - Deleted
                                END END END END AS StatusTypeId, 
                                sdcb.NomeCloudBackup AS ModuleName, 
                                sdcb.NomeCloudBackupCustom AS ModuleCustomName, 
	                            (CASE WHEN sdcb.NomeCloudBackupCustom IS NOT NULL 
		                        THEN sdcb.NomeCloudBackupCustom 
		                        ELSE sdcb.NomeCloudBackup END) AS OrderingName, 
                                a.DescrizioneArt ProductName, 
                                sdcb.DataAttivazione AS ActivationDate, 
                                sdcb.DataScadenza AS ExpiringDate, 
		                        NULL AS 'ModeSetting',
                                (
                                STUFF(
                                    (
                                    SELECT 
                                        ', ' + c.[MyDatacenterProjectName] FROM[dbo].[MyDatacenterProjectModules] m INNER JOIN[dbo].[MyDatacenterProjects] c ON m.[MyDatacenterProjectId] = c.[MyDatacenterProjectId] 
                                    WHERE 
                                        m.[ModuleServiceTypeId] = 4 
                                        AND m.[ModuleId] = sdcb.IdServerDedicatiCloudBackup 
                                    GROUP BY 
                                        c.[MyDatacenterProjectName] FOR XML PATH('')
                                    ), 
                                    1, 
                                    2, 
                                    ''
                                )
                                ) AS IncludedInDataCenters, 
                                cast(
                                ISNULL(addebitiAutomatici.Enabled, 0) AS bit
                                ) EnabledAutorenew, 
                                0 UnitPrice, 
                                NULL AS ServerRAM, 
                                NULL AS ServerCPU, 
                                NULL AS ServerRAM, 
                                NULL AS ServerVDSSize, 
                                NULL AS ServerDataCenter, 
                                NULL AS ServerIPAddress, 
                                PrimoOrdine.DataOrdine FirstOrderDate, 
                                itemsPrimoOrdine.IdArticolo MainArticleId 
                            FROM 
                                ServerDedicatiCloudBackup sdcb 
                                INNER JOIN items itemsPrimoOrdine ON itemsPrimoOrdine.IdItems = (
                                SELECT 
                                    TOP 1 items.IdItems 
                                FROM 
                                    items 
                                    INNER JOIN Ordini ON Ordini.IdOrdine = items.IdOrdine 
                                    INNER JOIN Articoli ON Articoli.IdArticolo = items.IdArticolo 
                                WHERE 
                                    Ordini.IdArticolo = 6194 
                                    AND Articoli.idCategoria = 35 
                                    AND Articoli.idSottoCategoria = 131 
                                    AND idcollegamento = sdcb.IdServerDedicatiCloudBackup 
                                ORDER BY 
                                    items.IdItems
                                ) 
                                INNER JOIN articoli a ON a.idarticolo = sdcb.[IdArticolo] 
                                INNER JOIN Ordini PrimoOrdine ON PrimoOrdine.IdOrdine = itemsPrimoOrdine.IDOrdine 
                                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = sdcb.IdServerDedicatiCloudBackup 
                                AND ServiceType = 42 
                            WHERE 
                                sdcb.IDLogin = @idLogin 
                                AND sdcb.Attivo = 1 
                                AND(
                                @ModuleName IS NULL 
                                OR(
                                    sdcb.NomeCloudBackup LIKE '%' + @ModuleName + '%' 
                                    OR sdcb.NomeCloudBackupCustom LIKE '%' + @ModuleName + '%'
                                )
                                ) 
                                AND(
                                @DataCenterId IS NULL 
                                OR EXISTS(
                                    SELECT 
                                    1 
                                    FROM 
                                    MyDatacenterProjects 
                                    INNER JOIN MyDatacenterProjectModules ON MyDatacenterProjectModules.[MyDatacenterProjectId] = MyDatacenterProjects.[MyDatacenterProjectId] 
                                    WHERE 
                                    MyDatacenterProjectModules.[ModuleServiceTypeId] = 4 
                                    AND MyDatacenterProjectModules.[ModuleId] = sdcb.IdServerDedicatiCloudBackup 
                                    AND MyDatacenterProjectModules.[MyDatacenterProjectId] = @DataCenterId
                                )
                                )

                            UNION
							SELECT 
                                SDBS.IdServerDedicatiBoxStorage AS Id, 
                                5 AS ModuleTypeId, 
								CASE WHEN @CalculateUnevadedItems = 0 THEN 0 else
	                                CAST (CASE WHEN (SELECT TOP 1 1
						                             FROM ordini
						                             INNER JOIN items ON items.idordine=ordini.idordine
						                             WHERE items.IDCollegamento = SDBS.IdServerDedicatiBoxStorage
							                            and ordini.Annullato=0
							                            and items.FlagEvaso = 0
							                            and ordini.IDArticolo = 6866) > 0 THEN 1 
                                         ELSE 0 END AS BIT
                                    ) 
                                END AS HasUnEvadedItems,
                                CASE WHEN itemsPrimoOrdine.IDPagamento IS NULL 
                                AND itemsPrimoOrdine.FlagFatturaChiusura = 0 THEN 0 ELSE --idpagamento = NULL-> 0 - Waiting
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 0 THEN 1 ELSE --idpagamento != NULL != 0 AND flagevaso = 0-> 1 - Activating
                                CASE WHEN(
                                itemsPrimoOrdine.IDPagamento <> 0 
                                OR itemsPrimoOrdine.FlagFatturaChiusura = 1
                                ) 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND SDBS.Attivo = 1 THEN 2 ELSE --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 1-> 2 - Active
                                CASE WHEN itemsPrimoOrdine.IDPagamento <> 0 
                                AND itemsPrimoOrdine.FlagEvaso = 1 
                                AND SDBS.Attivo = 0 THEN 99 --idpagamento != NULL != 0 AND flagevaso = 1 AND ServerAttivo = 0-> 99 - Deleted
                                END END END END AS StatusTypeId, 
                                SDBS.NomeBoxStorage AS ModuleName, 
                                SDBS.NomeBoxStorageCustom AS ModuleCustomName, 
	                            (CASE WHEN SDBS.NomeBoxStorageCustom IS NOT NULL 
		                        THEN SDBS.NomeBoxStorageCustom 
		                        ELSE SDBS.NomeBoxStorage END) AS OrderingName, 
                                a.DescrizioneArt ProductName, 
                                SDBS.DataAttivazione AS ActivationDate, 
                                SDBS.DataScadenza AS ExpiringDate, 
		                        NULL AS 'ModeSetting',
                                (
                                STUFF(
                                    (
                                    SELECT 
                                        ', ' + c.[MyDatacenterProjectName] FROM[dbo].[MyDatacenterProjectModules] m INNER JOIN[dbo].[MyDatacenterProjects] c ON m.[MyDatacenterProjectId] = c.[MyDatacenterProjectId] 
                                    WHERE 
                                        m.[ModuleServiceTypeId] = 5 
                                        AND m.[ModuleId] = SDBS.IdServerDedicatiBoxStorage 
                                    GROUP BY 
                                        c.[MyDatacenterProjectName] FOR XML PATH('')
                                    ), 
                                    1, 
                                    2, 
                                    ''
                                )
                                ) AS IncludedInDataCenters, 
                                cast(
                                ISNULL(addebitiAutomatici.Enabled, 0) AS bit
                                ) EnabledAutorenew, 
                                0 UnitPrice, 
                                NULL AS ServerRAM, 
                                NULL AS ServerCPU, 
                                NULL AS ServerRAM, 
                                NULL AS ServerVDSSize, 
                                NULL AS ServerDataCenter, 
                                NULL AS ServerIPAddress, 
                                PrimoOrdine.DataOrdine FirstOrderDate, 
                                itemsPrimoOrdine.IdArticolo MainArticleId 
                            FROM 
                                ServerDedicatiBoxStorage SDBS 
                                INNER JOIN items itemsPrimoOrdine ON itemsPrimoOrdine.IdItems = (
                                SELECT 
                                    TOP 1 items.IdItems 
                                FROM 
                                    items 
                                    INNER JOIN Ordini ON Ordini.IdOrdine = items.IdOrdine 
                                    INNER JOIN Articoli ON Articoli.IdArticolo = items.IdArticolo 
                                WHERE 
                                    Ordini.IdArticolo = 6866 
                                    AND Articoli.idCategoria = 25 
                                    AND Articoli.idSottoCategoria = 142 
                                    AND idcollegamento = SDBS.IdServerDedicatiBoxStorage 
                                ORDER BY 
                                    items.IdItems
                                ) 
                                INNER JOIN articoli a ON a.idarticolo = SDBS.[IdArticolo] 
                                INNER JOIN Ordini PrimoOrdine ON PrimoOrdine.IdOrdine = itemsPrimoOrdine.IDOrdine 
                                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = SDBS.IdServerDedicatiBoxStorage 
                                AND ServiceType = 43 
                            WHERE 
                                SDBS.IDLogin = @idLogin 
                                AND SDBS.Attivo = 1 
                                AND(
                                @ModuleName IS NULL 
                                OR(
                                    SDBS.NomeBoxStorage LIKE '%' + @ModuleName + '%' 
                                    OR SDBS.NomeBoxStorageCustom LIKE '%' + @ModuleName + '%'
                                )
                                ) 
                                AND(
                                @DataCenterId IS NULL 
                                OR EXISTS(
                                    SELECT 
                                    1 
                                    FROM 
                                    MyDatacenterProjects 
                                    INNER JOIN MyDatacenterProjectModules ON MyDatacenterProjectModules.[MyDatacenterProjectId] = MyDatacenterProjects.[MyDatacenterProjectId] 
                                    WHERE 
                                    MyDatacenterProjectModules.[ModuleServiceTypeId] = 5 
                                    AND MyDatacenterProjectModules.[ModuleId] = SDBS.IdServerDedicatiBoxStorage 
                                    AND MyDatacenterProjectModules.[MyDatacenterProjectId] = @DataCenterId
                                )
                                )
                            ) T1



                        SELECT @TotRec = count(*) 
                        FROM #modules

                        SELECT A.* 
                        FROM (
		                        SELECT SUM(CASE WHEN T1.Id = T2.Id THEN 0 ELSE 1 END) 
				                        OVER(ORDER BY T1.idx) RankIdx, 
			                        T1.*
		                        FROM #modules T1
			                        LEFT JOIN #modules T2 ON T1.idx = T2.idx+1
		                        ) A
                        WHERE 
	                        Idx >= @FromIdx 
	                        AND Idx <= @ToIdx 

                        drop table #modules";

            #endregion

            #region parameters            

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)loginId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@ModuleName",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(moduleName) ? (object)moduleName : DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@DataCenterId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)datacenterId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@SortBy",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(sortBy) ? (object)sortBy : DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@SortMode",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(sortMode) ? (object)sortMode : DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@PageSize",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)pageSize ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@PageNum",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)pageNum ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@CalculateUnevadedItems",
                    SqlDbType = System.Data.SqlDbType.Bit,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = checkUnevadedItems
                },
                new SqlParameter("@TotRec",totRec)
                {
                    ParameterName = "@TotRec",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = totRec
                }
            };
            #endregion

            var modules = dal.ArubaTechnorailContext.Database.SqlQuery<GetCustomerMyDatacenterModules_QueryResult>(sql, parameters.ToArray()).ToList();

            var resultTotRec = parameters.FirstOrDefault(p => p.ParameterName == "@TotRec");

            List<Task> taskList = new List<Task>();

            foreach (var module in modules)
            {
                taskList.Add(Task.Factory.StartNew(() =>
                {
                    List<string> IncludedInDataCentersList = new List<string>();

                    if (module.IncludedInDataCenters != null)
                    {
                        IncludedInDataCentersList = module.IncludedInDataCenters.Split(new string[] { ", " }, StringSplitOptions.None).ToList();
                    }

                    var CustomInfos = new List<MyDataCenterModuleCustomInfo>();

                    if (((MyDatacenterModuleType)module.ModuleTypeId) == MyDatacenterModuleType.Server)
                    {
                        var baseConfigurationProducts = baseConfigurations.Where(bcp => bcp.TechnorailArticleId == module.MainArticleId && bcp.StartDate < module.FirstOrderDate);

                        //Hard Disk
                        var serverHardDisk = module.ServerHardDisk;
                        if (string.IsNullOrWhiteSpace(serverHardDisk))
                        {
                            var prod = baseConfigurationProducts.FirstOrDefault(bcp => bcp.ServerAddonProductCategoryCode == "HDDNV");
                            if (prod != null)
                            {
                                serverHardDisk = prod.ServerAddonName;
                            }
                        }
                        CustomInfos.Add(new MyDataCenterModuleCustomInfo { Key = "ServerHardDisk", Value = serverHardDisk });


                        //CPU
                        var serverCPU = module.ServerCPU;
                        if (string.IsNullOrWhiteSpace(serverCPU))
                        {
                            var prod = baseConfigurationProducts.FirstOrDefault(bcp => bcp.ServerAddonProductCategoryCode == "CPUNV");
                            if (prod != null)
                            {
                                serverCPU = prod.ServerAddonName;
                            }
                        }
                        CustomInfos.Add(new MyDataCenterModuleCustomInfo { Key = "ServerCPU", Value = serverCPU });

                        //RAM
                        var serverRAM = module.ServerRAM;
                        if (string.IsNullOrWhiteSpace(serverRAM))
                        {
                            var prod = baseConfigurationProducts.FirstOrDefault(bcp => bcp.ServerAddonProductCategoryCode == "RAMNV");
                            if (prod != null)
                            {
                                serverRAM = prod.ServerAddonName;
                            }
                        }
                        CustomInfos.Add(new MyDataCenterModuleCustomInfo { Key = "ServerRAM", Value = serverRAM });

                        CustomInfos.Add(new MyDataCenterModuleCustomInfo { Key = "ServerDataCenter", Value = module.ServerDataCenter });
                        CustomInfos.Add(new MyDataCenterModuleCustomInfo { Key = "ServerIPAddress", Value = module.ServerIPAddress });

                        if (!string.IsNullOrWhiteSpace(module.ServerVDSSize))
                        {
                            CustomInfos.Add(new MyDataCenterModuleCustomInfo { Key = "ServerVDSSize", Value = module.ServerVDSSize });
                        }

                    }

                    retModules.Add(
                                    new MyDatacenterModule
                                    {
                                        Id = (int)module.Id,
                                        LineIndex = module.Idx ?? 0,
                                        ModuleName = module.ModuleName,
                                        ModuleCustomName = module.ModuleCustomName,
                                        ModuleType = (MyDatacenterModuleType)module.ModuleTypeId,
                                        StatusTypeId = (int)module.StatusTypeId,
                                        ProductName = module.ProductName,
                                        ActivationDate = module.ActivationDate,
                                        ExpiringDate = module.ExpiringDate,
                                        ModeSetting = module.ModeSetting,
                                        IncludedInDataCenters = IncludedInDataCentersList,
                                        CustomInfos = CustomInfos,
                                        EnabledAutorenew = module.EnabledAutorenew ?? false,
                                        //MontlyUnitPrice = module.UnitPrice,
                                        MonthlyUnitPrice = calculateMonthlyPrices ? CalculateServicePrice(module.Id.Value, (MyDatacenterModuleType)module.ModuleTypeId, 1) : (decimal?)null,
                                        DataCenter = module.ServerDataCenter,
                                        IpAddress = module.ServerIPAddress,
                                        HasUnevadedItems = module.HasUnevadedItems ?? false
                                    });
                }));
            }

            Task.WaitAll(taskList.ToArray());

            return new PaginatedResult<MyDatacenterModule>()
            {
                Items = retModules.OrderBy(x => x.LineIndex).ToList(),
                PageNum = pageNum ?? 1,
                TotalItems = resultTotRec.Value.ToInt()
            };
        }

        public PaginatedResult<MyDataCenterProject> GetCustomerMyDataCenterProjects(int? iDLoginTechnorail, string projectName = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? pageNum = null)
        {
            var retDatacenters = new List<MyDataCenterProject>();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            //var datacenters = dal.ArubaTechnorailContext.USP_MyDatacenter_GetCustomerProjects(iDLoginTechnorail, moduleName, sortBy, sortMode, currentPage, pageSize, pageNum, totRec);
            const int daysBeforeExpiring = 7;

            #region query

            var sql = @"if @PageNum is null set @PageNum = 1
                        if @PageSize is null set @PageSize = 25

                        declare @FromIdx int = ((@PageNum - 1) * @PageSize) + 1
                        declare @ToIdx int = ((@PageNum) * @PageSize)

                        /***** Populating @tblServices with all services i have to consider: *****/
                        DECLARE @tblServices TABLE (    
                            ServiceID int,
                            ServiceType int,
                            ServiceName varchar(50),
                            DataScadenza datetime2,
	                        IsExpiring bit,
                            HasUnevadedItems bit
                        )

	                        INSERT INTO @tblServices -- tutti i moduli che sono coinvolti nei datacenter dell'utente.
                            SELECT SD.IDServerDedicato as 'ServiceID', 1 as 'ServiceType', 
                                    ISNULL(SD.NomeServerCustom, SD.NomeServer) as 'ServiceName', SD.DataScadenza,
			                        case when getdate() BETWEEN dateadd (DAY,-@DaysBeforeExpiring,[DataScadenza]) AND [DataScadenza] then 1 else 0 end as IsExpiring,
		                            CAST(CASE WHEN EXISTS (
			                            Select TOP 1 1 
			                            FROM Ordini O1 
				                            INNER JOIN items I1 ON O1.idordine = I1.idordine 
				                            INNER JOIN Articoli A1 ON I1.IdArticolo = A1.IdArticolo 
			                            WHERE O1.Annullato = 0 AND I1.FlagDisdetto = 0 
			                                AND O1.IDArticolo IN (35,375) 
				                            AND I1.FlagEvaso = 0
			                            AND I1.IDCollegamento = SD.IDServerDedicato AND A1.IDCategoria IS NOT NULL) 
		                            THEN 1 ELSE 0 END AS BIT) as HasUnEvadedItems
                                FROM ServerDedicati SD
                                    INNER JOIN MyDataCenterProjectModules PM on PM.[ModuleId]=SD.IDServerDedicato and PM.[ModuleServiceTypeId] = 1            
                                WHERE SD.ServerAttivo = 1 
		                          AND SD.IDLogin = @IdLogin 

                            UNION
                            SELECT SDSW.IdServerDedicatiSwitch as 'ServiceID', 2 as 'ServiceType', 
                                    ISNULL(SDSW.NomeSwitchCustom, SDSW.NomeSwitch) as 'ServiceName', SDSW.DataScadenza,
			                        case when getdate() BETWEEN dateadd (DAY,-@DaysBeforeExpiring,[DataScadenza]) AND [DataScadenza] then 1 else 0 end as IsExpiring,
	                                CAST (CASE WHEN (SELECT TOP 1 1
						                             from ordini
						                             inner join items on items.idordine=ordini.idordine
						                             where items.IDCollegamento = SDSW.IdServerDedicatiSwitch
							                            and ordini.Annullato=0
							                            and items.FlagEvaso = 0
							                            and ordini.IDArticolo = 6192) > 0 then 1 else 0 END AS BIT) AS HasUnEvadedItems
                                FROM ServerDedicatiSwitch SDSW
                                    INNER JOIN MyDataCenterProjectModules PM on PM.[ModuleId]=SDSW.IdServerDedicatiSwitch and PM.[ModuleServiceTypeId] = 2             
                                WHERE  SDSW.Attivo = 1 
		                          AND SDSW.IDLogin = @IdLogin 

                            UNION
                            SELECT SDFW.IdServerDedicatiFirewall as 'ServiceID', 3 as 'ServiceType', 
                                    ISNULL(SDFW.NomeFirewallCustom, SDFW.NomeFirewall) as 'ServiceName', SDFW.DataScadenza,
			                        case when getdate() BETWEEN dateadd (DAY,-@DaysBeforeExpiring,[DataScadenza]) AND [DataScadenza] then 1 else 0 end as IsExpiring,
	                                CAST (CASE WHEN (SELECT TOP 1 1
						                             from ordini
						                             inner join items on items.idordine=ordini.idordine
						                             where items.IDCollegamento = SDFW.IdServerDedicatiFirewall
							                            and ordini.Annullato=0
							                            and items.FlagEvaso = 0
							                            and ordini.IDArticolo = 6193) > 0 then 1 else 0 END AS BIT) AS HasUnEvadedItems
                                FROM ServerDedicatiFirewall SDFW
                                    INNER JOIN MyDataCenterProjectModules PM on PM.[ModuleId]=SDFW.IdServerDedicatiFirewall and PM.[ModuleServiceTypeId] = 3             
                                WHERE SDFW.Attivo = 1 
                                  AND SDFW.IDLogin = @IdLogin 

                            UNION
                            SELECT SDCB.IdServerDedicatiCloudBackup as 'ServiceID', 4 as 'ServiceType', 
                                    ISNULL(SDCB.NomeCloudBackupCustom, SDCB.NomeCloudBackup) as 'ServiceName', SDCB.DataScadenza,
			                        case when getdate() BETWEEN dateadd (DAY,-@DaysBeforeExpiring,[DataScadenza]) AND [DataScadenza] then 1 else 0 end as IsExpiring,
	                                CAST (CASE WHEN (SELECT TOP 1 1
						                             FROM ordini
						                             inner join items on items.idordine=ordini.idordine
						                             WHERE items.IDCollegamento = SDCB.IdServerDedicatiCloudBackup
							                            and ordini.Annullato=0
							                            and items.FlagEvaso = 0
							                            and ordini.IDArticolo = 6194) > 0 
						                            OR (SELECT TOP 1 1
							                            FROM ServerDedicatiCloudBackup_MyDCProvisioning 
							                            WHERE IdServerDedicatiCloudBackup = SDCB.IdServerDedicatiCloudBackup
								                            and TipoProvisioning = 1 
								                            and Processato = 0) > 0 
						                            then 1 else 0 END AS BIT) AS HasUnEvadedItems
                                FROM ServerDedicatiCloudBackup SDCB
                                    INNER JOIN MyDataCenterProjectModules PM on PM.[ModuleId]=SDCB.IdServerDedicatiCloudBackup and PM.[ModuleServiceTypeId] = 4            
                                WHERE SDCB.Attivo = 1 
		                        AND SDCB.IDLogin = @IdLogin

                            UNION
                            SELECT SDBS.IdServerDedicatiBoxStorage as 'ServiceID', 5 as 'ServiceType', 
                                    SDBS.NomeBoxStorage as 'ServiceName', SDBS.DataScadenza,
			                        case when getdate() BETWEEN dateadd (DAY,-@DaysBeforeExpiring,[DataScadenza]) AND [DataScadenza] then 1 else 0 end as IsExpiring,
	                                CAST (CASE WHEN (SELECT TOP 1 1
						                             FROM ordini
						                             inner join items on items.idordine=ordini.idordine
						                             WHERE items.IDCollegamento = SDBS.IdServerDedicatiBoxStorage
							                            and ordini.Annullato=0
							                            and items.FlagEvaso = 0
							                            and ordini.IDArticolo = 6866) > 0 
						                            then 1 else 0 END AS BIT) AS HasUnEvadedItems
                                FROM ServerDedicatiBoxStorage SDBS
                                    INNER JOIN MyDataCenterProjectModules PM on PM.[ModuleId]=SDBS.IdServerDedicatiBoxStorage and PM.[ModuleServiceTypeId] = 5            
                                WHERE SDBS.Attivo = 1 
		                        AND SDBS.IDLogin = @IdLogin
		
                        /***** end population of @tblServices *****/

                        /***** creating output table @dataCenters *****/
                        DECLARE @dataCenters TABLE(
	                        Idx int,
	                        ProjectID int,
	                        DataCenterName varchar(50),
	                        DataCenterCustomName varchar(50),
	                        AutoRenewEnabled bit,
							CreationDate datetime,
	                        HasExpiringServices bit,
	                        ServiceCounter int,
	                        ServiceNames varchar(max),
                            HasUnevadedItems bit
                        )


                        insert into @dataCenters
                        select ROW_NUMBER() OVER
                        (	
		                        order by 
			                        case when (@SortMode = 'ASC' and @SortBy = 'ProjectID') then t1.ProjectID end ASC,
			                        case when (@SortMode = 'DESC' and @SortBy = 'ProjectID') then t1.ProjectID end DESC,

			                        case when (@SortMode = 'ASC' and @SortBy = 'Name') then t1.DataCenterName end ASC,
			                        case when (@SortMode = 'DESC' and @SortBy = 'Name') then t1.DataCenterName end DESC,

			                        case when (@SortMode = 'ASC' and @SortBy = 'DataCenterCustomName') then t1.DataCenterCustomName end ASC,
			                        case when (@SortMode = 'DESC' and @SortBy = 'DataCenterCustomName') then t1.DataCenterCustomName end DESC,
        
			                        case when (@SortMode = 'ASC' and @SortBy = 'HasExpiringServices') then t1.HasExpiringServices end ASC,
			                        case when (@SortMode = 'DESC' and @SortBy = 'HasExpiringServices') then t1.HasExpiringServices end DESC,

			                        case when (@SortMode = 'ASC' and @SortBy = 'ServiceCounter') then t1.ServiceCounter end ASC,
			                        case when (@SortMode = 'DESC' and @SortBy = 'ServiceCounter') then t1.ServiceCounter end DESC,

			                        case when (@SortMode = 'ASC' and @SortBy = 'ActivationDate') then t1.CreationDate end ASC,
			                        case when (@SortMode = 'DESC' and @SortBy = 'ActivationDate') then t1.CreationDate end DESC

                        ) as 'Idx', T1.*
                        from 
                        (		
	                        select 
		                        dc.[MyDatacenterProjectId] as 'ProjectID',
		                        max(dc.[MyDatacenterProjectName]) as 'DataCenterName',
		                        max(dc.[MyDatacenterProjectCustomName]) as 'DataCenterCustomName',
		                        isnull(max(CAST(dc.AutoRenew AS INT)),0) as 'AutoRenewEnabled',
								dc.CreationDate as 'CreationDate',
		                        isnull(max(CAST(serv.IsExpiring AS INT)),0) as 'HasExpiringServices',
		                        count(serv.ServiceID) AS 'ServiceCounter',
		                        STUFF(
			                        (
				                        SELECT ',' + ServiceName
				                        FROM @tblServices s
				                        inner join MyDataCenterProjectModules on MyDataCenterProjectModules.ModuleServiceTypeId = s.ServiceType and MyDataCenterProjectModules.ModuleId = s.ServiceID
				                        where MyDataCenterProjectModules.MyDatacenterProjectId = dc.MyDatacenterProjectId
				                        FOR XML PATH('')
			                        ),
			                        1,
			                        1,
			                        ''
		                        ) AS 'ServiceNames',
                                CONVERT(BIT, MAX(CONVERT(INT, ISNULL(serv.HasUnevadedItems, 0)))) as 'HasUnevadedItems'
		                        from MyDataCenterProjects dc
		                        left join MyDatacenterProjectModules m on m.MyDatacenterProjectId = dc.MyDatacenterProjectId
		                        left join @tblServices serv on serv.ServiceType = m.ModuleServiceTypeId and serv.ServiceID = m.ModuleId
		                        where dc.IdLogin=@IdLogin
			                        and (@ProjectName is null or dc.MyDataCenterProjectName like '%' + @ProjectName + '%')
		                        group by dc.[MyDatacenterProjectId], dc.CreationDate
                        ) T1

                        select @TotRec = count(*) from(select 1 cnt from @dataCenters group by ProjectID) as A
	

                        select A.* from (
                        select SUM(CASE WHEN T1.ProjectID = T2.ProjectID THEN 0 ELSE 1 END) OVER(ORDER BY T1.idx) RankIdx,
		                        T1.*
                        from @dataCenters T1
	                        LEFT JOIN @dataCenters T2 ON T1.idx = T2.idx+1
	                        ) A
                            where RankIdx >= @FromIdx
                            and RankIdx <= @ToIdx";

            #endregion

            #region parameters

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)iDLoginTechnorail ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@ProjectName",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(projectName) ? (object)projectName : DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@SortBy",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(sortBy) ? (object)sortBy : DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@SortMode",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(sortMode) ? (object)sortMode : DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@PageSize",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)pageSize ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@PageNum",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)pageNum ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@DaysBeforeExpiring",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = daysBeforeExpiring
                },

                new SqlParameter("@TotRec",totRec)
                {
                    ParameterName = "@TotRec",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = totRec
                }
            };

            #endregion

            var datacenters = dal.ArubaTechnorailContext.Database.SqlQuery<GetCustomerMyDataCenterProjects_QueryResult>(sql, parameters.ToArray());
            var resultTotRec = parameters.FirstOrDefault(p => p.ParameterName == "@TotRec");

            foreach (var item in datacenters)
            {
                retDatacenters.Add(new MyDataCenterProject
                {
                    Id = (int)item.ProjectID,
                    DataCenterName = item.DataCenterName,
                    DataCenterCustomName = item.DataCenterCustomName,
                    AutoRenewEnabled = item.AutoRenewEnabled,
                    CreationDate = item.CreationDate,
                    HasExpiringServices = item.HasExpiringServices == null ? false : item.HasExpiringServices.Value,
                    ServiceCounter = item.ServiceCounter,
                    IncludedModules = item.ServiceNames == null ? new List<string>() : item.ServiceNames.Split(',').ToList(),
                    HasUnevadedItems = item.HasUnevadedItems
                });
            }

            return new PaginatedResult<MyDataCenterProject>()
            {
                Items = retDatacenters,
                PageNum = pageNum ?? 1,
                TotalItems = resultTotRec.Value.ToInt()
            };
        }

        public List<MyDatacenterProjectLite> GetCustomerMyDataCenterProjectsLite(int IDLogin)
        {
            var result = new List<MyDatacenterProjectLite>();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var projects = dal.ArubaTechnorailContext.USP_MyDatacenter_GetCustomerProjectsLite(IDLogin)
                                .Select(x => new MyDatacenterProjectLite(x.Id, x.DataCenterName, x.AutoRenewEnabled));

            result = projects.ToList();

            return result;
        }

        //multiple services check
        public CheckMyDatacenterOwnerResult CheckMyDatacenterServicesOwner(List<MyDatacenterModuleIdentifier> serviceList, int IDLogin)
        {
            CheckMyDatacenterOwnerResult result = new CheckMyDatacenterOwnerResult();

            #region query

            string sql = @"DECLARE 
	                        @moduleId int, 
	                        @moduleTypeId int,
	                        @splittedValue nvarchar(100),
	                        @foundModules int,	--temporary saving the count of found modules (to check if it's already inserted)
	                        @myDatacenterProjectId_check int = NULL,
	                        @myDatacenterModule_check int = NULL

                        DECLARE @splittedValues table(
	                        item nvarchar(100),
	                        evaluated bit
                        );

                        DECLARE @result bit = 1

                        DECLARE @currentValues table(
	                        id int IDENTITY(1,1),
	                        item nvarchar(100)
                        );

                        --Generating MyDatacenterProjectModules from @modules string variable:
                        INSERT INTO @splittedValues
                        SELECT Item,0 FROM fn_SplitString2(@moduleList,',');

                        WHILE((SELECT COUNT(*) FROM @splittedValues WHERE evaluated = 0) > 0) BEGIN
	                        DELETE FROM @currentValues;
	                        SET @myDatacenterModule_check = NULL;

	                        -- Getting one set of values
	                        SELECT TOP 1 @splittedValue = item FROM @splittedValues WHERE evaluated = 0

	                        -- Splitting values to obtain moduleId and moduleTypeID
	                        INSERT INTO @currentValues(item)
	                        SELECT Item FROM fn_SplitString2(@splittedValue,'-');

	                        IF((SELECT COUNT(*) FROM @currentValues) = 2) BEGIN
		                        SET @foundModules = 0;
		                        SELECT TOP 1 @moduleId = CONVERT(int,item) FROM @currentValues ORDER BY id;
		                        SELECT @moduleTypeId = CONVERT(int,item) FROM @currentValues ORDER BY id OFFSET 1 ROWS FETCH NEXT 1 ROWS ONLY;

		                        -- SELECT @moduleTypeId AS 'ModuleType', @moduleID AS 'ModuleID' --test purpose

		                        IF(@moduleTypeId = 1) BEGIN
			                        SELECT @myDatacenterModule_check = IDServerDedicato FROM ServerDedicati WHERE IdLogin = @IdLogin AND IDServerDedicato = @moduleId
		                        END ELSE IF (@moduleTypeId = 2) BEGIN
			                        SELECT @myDatacenterModule_check = IdServerDedicatiSwitch FROM ServerDedicatiSwitch WHERE IdLogin = @IdLogin AND IdServerDedicatiSwitch = @moduleId
		                        END ELSE IF (@moduleTypeId = 3) BEGIN
			                        SELECT @myDatacenterModule_check = IdServerDedicatiFirewall FROM ServerDedicatiFirewall WHERE IdLogin = @IdLogin AND IdServerDedicatiFirewall = @moduleId
		                        END ELSE IF (@moduleTypeId = 4) BEGIN
			                        SELECT @myDatacenterModule_check = IdServerDedicatiCloudBackup FROM ServerDedicatiCloudBackup WHERE IdLogin = @IdLogin AND IdServerDedicatiCloudBackup = @moduleId
		                        END ELSE IF (@moduleTypeId = 5) BEGIN
			                        SELECT @myDatacenterModule_check = IdServerDedicatiBoxStorage FROM ServerDedicatiBoxStorage WHERE IdLogin = @IdLogin AND IdServerDedicatiBoxStorage = @moduleId
		                        END ELSE IF (@moduleTypeId = 99) BEGIN
			                        SELECT @myDatacenterModule_check = IdHousing FROM Housing WHERE IdLogin = @IdLogin AND IdHousing = @moduleId
		                        END ELSE IF (@moduleTypeId = 101) BEGIN
			                        SELECT @myDatacenterModule_check = MyDatacenterProjectId FROM MyDatacenterProjects WHERE IdLogin = @IdLogin AND MyDatacenterProjectId = @moduleId
		                        END 

		                        IF (@myDatacenterModule_check IS NULL) BEGIN
			                        SET @result = 0;
			                        BREAK;
		                        END
	                        END

	                        UPDATE @splittedValues SET evaluated = 1 WHERE item = @splittedValue

                        END

                        SELECT @result AS 'IsOwner',@moduleId as 'ServiceID', @moduleTypeId as 'ServiceTypeID'";
            #endregion

            try
            {
                #region parameters

                List<string> moduleStringList = serviceList.Select(x => $"{x.ModuleId}-{(int)x.ModuleType}").ToList();
                string strModuleList = string.Join(",", moduleStringList);

                var parameters = new List<SqlParameter>(){
                    new SqlParameter()
                    {
                        ParameterName = "@IdLogin",
                        SqlDbType = System.Data.SqlDbType.Int,
                        Direction = System.Data.ParameterDirection.Input,
                        Value = (object)IDLogin ?? SqlInt32.Null
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@moduleList",
                        SqlDbType = System.Data.SqlDbType.VarChar,
                        Direction = System.Data.ParameterDirection.Input,
                        Value = (object)strModuleList
                    }
                };

                #endregion

                var checkOwner = dal.ArubaTechnorailContext.Database.SqlQuery<CheckMyDatacenterServicesOwner_QueryResult>(sql, parameters.ToArray()).FirstOrDefault();

                if (checkOwner != null)
                {
                    if (checkOwner.IsOwner)
                    {
                        result.Success = true;
                    }
                    else
                    {
                        result.ErrorModule = new MyDatacenterModuleIdentifier(checkOwner.ServiceID, (MyDatacenterModuleType)checkOwner.ServiceTypeID);
                    }
                }
            }
            catch
            {
                result.Success = true;
            }

            return result;
        }

        //single service check
        public CheckMyDatacenterOwnerResult CheckMyDatacenterServicesOwner(int serviceID, MyDatacenterModuleType serviceType, int IDLogin)
        {
            CheckMyDatacenterOwnerResult result;

            List<MyDatacenterModuleIdentifier> moduleList = new List<MyDatacenterModuleIdentifier>();
            moduleList.Add(new MyDatacenterModuleIdentifier(serviceID, serviceType));

            result = CheckMyDatacenterServicesOwner(moduleList, IDLogin);

            return result;
        }

        public List<MyDatacenterModuleLight> GetCustomerMyDataCenterModulesLite(int IDLogin)
        {
            var result = new List<MyDatacenterModuleLight>();

            #region query
            var sql = @"SELECT TBL.IDServerDedicato ModuleID, TBL.NomeServer ModuleName, TBL.NomeServerCustom ModuleCustomName, 1 ModuleType, TBL.DataAttivazione Activationdate, TBL.DataScadenza ExpirationDate
                        FROM ServerDedicati TBL
                        WHERE TBL.IdLogin = @IdLogin
                              AND TBL.ServerAttivo = 1
                              AND TBL.ServerSpianato = 0
                        UNION
                        SELECT TBL.IDServerDedicatiSwitch ModuleID, TBL.NomeSwitch ModuleName, TBL.NomeSwitchCustom ModuleCustomName, 2 ModuleType, TBL.DataAttivazione Activationdate, TBL.DataScadenza ExpirationDate
                        FROM ServerDedicatiSwitch TBL
                        WHERE TBL.IdLogin = @IdLogin
                              AND TBL.Attivo = 1

                        UNION
                        SELECT TBL.IDServerDedicatiFirewall ModuleID, TBL.NomeFirewall ModuleName, TBL.NomeFirewallCustom ModuleCustomName, 3 ModuleType, TBL.DataAttivazione Activationdate, TBL.DataScadenza ExpirationDate
                        FROM ServerDedicatiFirewall TBL
                        WHERE TBL.IdLogin = @IdLogin
                              AND TBL.Attivo = 1

                        UNION
                        SELECT TBL.IdServerDedicatiCloudBackup ModuleID, TBL.NomeCloudBackup ModuleName, TBL.NomeCloudBackupCustom ModuleCustomName, 4 ModuleType, TBL.DataAttivazione Activationdate, TBL.DataScadenza ExpirationDate
                        FROM ServerDedicatiCloudBackup TBL
                        WHERE TBL.IdLogin = @IdLogin
                              AND TBL.Attivo = 1

                        UNION
                        SELECT TBL.IdServerDedicatiBoxStorage ModuleID, TBL.NomeBoxStorage ModuleName, TBL.NomeBoxStorageCustom ModuleCustomName, 5 ModuleType, TBL.DataAttivazione Activationdate, TBL.DataScadenza ExpirationDate
                        FROM ServerDedicatiBoxStorage TBL
                        WHERE TBL.IdLogin = @IdLogin
                              AND TBL.Attivo = 1

                        ORDER BY ModuleType, ModuleID";
            #endregion

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)IDLogin ?? SqlInt32.Null
                }
            };
            #endregion

            var modules = dal.ArubaTechnorailContext.Database.SqlQuery<GetCustomerMyDataCenterModulesLite_QueryResult>(sql, parameters.ToArray())
                    .Select(x => new MyDatacenterModuleLight()
                    {
                        ModuleId = x.ModuleID.Value,
                        ModuleName = x.ModuleName,
                        ModuleType = (MyDatacenterModuleType)x.ModuleType,
                        ModuleCustomName = x.ModuleCustomName,
                        ActivationDate = x.Activationdate,
                        ExpirationDate = x.ExpirationDate
                    });

            result = modules.ToList();

            return result;
        }

        public DedicatedServerSwitchDetailsInfo GetDedicatedServerSwitchDetails(int idSwitch, bool returnNotActive = false)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            //COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var switchDetail = dal.ArubaTechnorailContext.USP_MyDatacenter_GetSwitchDetails(idSwitch)
                .Select(item =>
                    new DedicatedServerSwitchDetailsInfo()
                    {
                        Id = item.Id,
                        LoginID = item.IDLogin,
                        CustomerID = item.IDAnagrafica,
                        CustomName = item.CustomName,
                        AutoRenewFrequencyDuration = item.AutoRenewFrequencyDuration,
                        IsActive = item.Attivo,
                        Staccato = item.Staccato,
                        Spianato = item.Spianato,
                        DateFirstOrder = item.DateFirstOrder,
                        DateOffLine = item.DateOffLine,
                        DeviceID = item.DeviceID,
                        DeviceType = item.DeviceType,
                        EnableAutoRenew = item.EnableAutoRenew,
                        Name = item.Name,
                        StatusTypeID = (int)item.StatusTypeId,
                        ActivationDate = item.ActivationDate,
                        ExpiringDate = item.ExpiringDate,
                        NextRenewDate = item.NextRenewDate,
                        ArticleID = item.ArticleId,
                        UnitPrice = item.UnitPrice,
                        FutureUnitPrice = item.FutureUnitPrice,
                        LastOrderDuration = item.LastOrderDuration,
                        IsSwaas = item.IsSwaas.Value,
                        SwaasUsername = item.SwaasUsername,
                        SwaasMaxAvailability = item.SwaasMaxAvailability,
                        HasUnevadedItems = item.HasUnEvadedItems ?? false
                    }).FirstOrDefault();

            if (switchDetail != null && (switchDetail.IsActive || returnNotActive))
            {
                //set custom pricelist code if linked to the service or try to retrieve the right pricelist of this service
                var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(idSwitch, Business.ReadModel.Enums.ServiceType.ServerDedicatiSwitch, commReadModelInterface);
                switchDetail.PriceListCode = customPriceListInfo?.PriceListCode ?? commReadModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", switchDetail.DateFirstOrder.Value)?.PriceListCode;

                switchDetail.CustomPriceListInfo = customPriceListInfo != null && customPriceListInfo.IsConfigurationExpired ? null : customPriceListInfo;

                switchDetail.IncludedInDataCenters = GetServiceDatacenters(switchDetail.Id, MyDatacenterModuleType.Switch);

                var productMapping = commReadModelInterface.GetProductByTechnorailArticleId(switchDetail.ArticleID);
                if (productMapping != null)
                {
                    switchDetail.ProductCode = productMapping.ProductCode;
                    switchDetail.ProductName = productMapping.ProductName;
                }
            }
            else
            {
                switchDetail = null;
            }

            return switchDetail;
        }

        public DedicatedServerFirewallDetailsInfo GetDedicatedServerFirewallDetails(int idFirewall)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            //COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var firewallDetail = dal.ArubaTechnorailContext.USP_MyDatacenter_GetFirewallDetails(idFirewall)
                .Select(item =>
                    new DedicatedServerFirewallDetailsInfo()
                    {
                        Id = item.Id,
                        LoginID = item.IDLogin,
                        CustomerID = item.IDAnagrafica,
                        CustomName = item.CustomName,
                        AutoRenewFrequencyDuration = item.AutoRenewFrequencyDuration,
                        IsActive = item.Attivo,
                        Staccato = item.Staccato,
                        Spianato = item.Spianato,
                        DateFirstOrder = item.DateFirstOrder,
                        DateOffLine = item.DateOffLine,
                        DeviceID = item.DeviceID,
                        DeviceType = item.DeviceType,
                        EnableAutoRenew = item.EnableAutoRenew,
                        Name = item.Name,
                        StatusTypeID = (int)item.StatusTypeId,
                        ActivationDate = item.ActivationDate,
                        ExpiringDate = item.ExpiringDate,
                        NextRenewDate = item.NextRenewDate,
                        ArticleID = item.ArticleId,
                        UnitPrice = item.UnitPrice,
                        FutureUnitPrice = item.FutureUnitPrice,
                        LastOrderDuration = item.LastOrderDuration,
                        ModeSetting = item.ModeSetting,
                        IPAddress = item.IPModulo,
                        HasUnevadedItems = item.HasUnEvadedItems ?? false,
                    }).FirstOrDefault();

            //TODO: Change check of statusType with Active flag
            if (firewallDetail != null && firewallDetail.IsActive)
            {

                //set custom pricelist code if linked to the service or try to retrieve the right pricelist of this service
                var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(idFirewall, Business.ReadModel.Enums.ServiceType.ServerDedicatiFirewall, commReadModelInterface);
                firewallDetail.PriceListCode = customPriceListInfo?.PriceListCode ?? commReadModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", firewallDetail.DateFirstOrder.Value)?.PriceListCode;

                firewallDetail.CustomPriceListInfo = customPriceListInfo != null && customPriceListInfo.IsConfigurationExpired ? null : customPriceListInfo;

                firewallDetail.IncludedInDataCenters = GetServiceDatacenters(firewallDetail.Id, MyDatacenterModuleType.Firewall);

                var productMapping = commReadModelInterface.GetProductByTechnorailArticleId(firewallDetail.ArticleID);
                if (productMapping != null)
                {
                    firewallDetail.ProductCode = productMapping.ProductCode;
                    firewallDetail.ProductName = productMapping.ProductName;
                }

            }
            else
            {
                firewallDetail = null;
            }

            return firewallDetail;
        }

        public DedicatedServerCloudBackupDetailsInfo GetDedicatedServerCloudBackupDetails(int idCloudBackup)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            //COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var cloudBackupDetail = dal.ArubaTechnorailContext.USP_MyDatacenter_GetCloudBackupDetails(idCloudBackup)
                .Select(item =>
                    new DedicatedServerCloudBackupDetailsInfo()
                    {
                        Id = item.Id,
                        LoginID = item.IDLogin,
                        CustomerID = item.IDAnagrafica,
                        CustomName = item.CustomName,
                        AutoRenewFrequencyDuration = item.AutoRenewFrequencyDuration,
                        IsActive = item.Attivo,
                        Staccato = item.Staccato,
                        DateFirstOrder = item.DateFirstOrder,
                        DateOffLine = item.DateOffLine,
                        DeviceID = item.DeviceID,
                        DeviceType = item.DeviceType,
                        EnableAutoRenew = item.EnableAutoRenew ?? false,
                        Name = item.Name,
                        StatusTypeID = (int)item.StatusTypeId,
                        ActivationDate = item.ActivationDate,
                        ExpiringDate = item.ExpiringDate,
                        NextRenewDate = item.NextRenewDate,
                        UnitPrice = item.UnitPrice,
                        FutureUnitPrice = item.FutureUnitPrice,
                        AccountId = item.AccountId,
                        Url = item.Url,
                        Username = item.Username,
                        ArticleID = item.ArticleId,
                        LastOrderDuration = item.LastOrderDuration,
                        HasUnevadedItems = item.HasUnEvadedItems ?? false
                    }).FirstOrDefault();

            if (cloudBackupDetail != null && cloudBackupDetail.IsActive)
            {
                //set custom pricelist code if linked to the service or try to retrieve the right pricelist of this service                
                var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(idCloudBackup, Business.ReadModel.Enums.ServiceType.ServerDedicatiCloudBackup, commReadModelInterface);
                cloudBackupDetail.PriceListCode = customPriceListInfo?.PriceListCode ?? commReadModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", cloudBackupDetail.DateFirstOrder.Value)?.PriceListCode;

                cloudBackupDetail.CustomPriceListInfo = customPriceListInfo != null && customPriceListInfo.IsConfigurationExpired ? null : customPriceListInfo;

                cloudBackupDetail.IncludedInDataCenters = GetServiceDatacenters(cloudBackupDetail.Id, MyDatacenterModuleType.CloudBackup);

                var productMapping = commReadModelInterface.GetProductByTechnorailArticleId(cloudBackupDetail.ArticleID);
                if (productMapping != null)
                {
                    cloudBackupDetail.ProductCode = productMapping.ProductCode;
                    cloudBackupDetail.ProductName = productMapping.ProductName;
                }
            }
            else
            {
                cloudBackupDetail = null;
            }

            return cloudBackupDetail;
        }

        #region BoxStorage

        public DedicatedServerBoxStorageDetailsInfo GetDedicatedServerBoxStorageDetails(int idBoxStorage, bool returnNotActive = false)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            //COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var boxStorageDetail = dal.ArubaTechnorailContext.USP_MyDatacenter_GetBoxStorageDetails(idBoxStorage)
                .Select(item =>
                    new DedicatedServerBoxStorageDetailsInfo()
                    {
                        Id = item.Id,
                        LoginID = item.IDLogin,
                        CustomerID = item.IDAnagrafica,
                        CustomName = item.CustomName,
                        AutoRenewFrequencyDuration = item.AutoRenewFrequencyDuration,
                        IsActive = item.Attivo,
                        Staccato = item.Staccato,
                        DateFirstOrder = item.DateFirstOrder,
                        DateOffLine = item.DateOffLine,
                        DeviceID = item.DeviceID,
                        DeviceType = item.DeviceType,
                        EnableAutoRenew = item.EnableAutoRenew ?? false,
                        Name = item.Name,
                        StatusTypeID = (int)item.StatusTypeId,
                        ActivationDate = item.ActivationDate,
                        ExpiringDate = item.ExpiringDate,
                        NextRenewDate = item.NextRenewDate,
                        UnitPrice = item.UnitPrice,
                        FutureUnitPrice = item.FutureUnitPrice,
                        Url = item.Url,
                        IPAddress = item.IPAddress,
                        MaskSuffix = item.MaskSuffix,
                        ArticleID = item.ArticleId,
                        LastOrderDuration = item.LastOrderDuration,
                        MaxGBStorageSpace = item.MaxGBStorageSpace,
                        MaxDatasets = item.MaxDatasets,
                        MaxSnapshots = item.MaxSnapshots,
                        IncludeReplica = item.IncludeReplica ?? false,
                        FirstSetupDone = item.FirstSetupDone,
                        Spianato = item.Spianato,
                        HasUnevadedItems = item.HasUnEvadedItems ?? false,
                        BoxStorageInfo = null
                    }).FirstOrDefault();

            if (boxStorageDetail != null && (boxStorageDetail.IsActive || returnNotActive))
            {
                //set custom pricelist code if linked to the service or try to retrieve the right pricelist of this service
                var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(idBoxStorage, Business.ReadModel.Enums.ServiceType.ServerDedicatiBoxStorage, commReadModelInterface);
                boxStorageDetail.PriceListCode = customPriceListInfo?.PriceListCode ?? commReadModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", boxStorageDetail.DateFirstOrder.Value)?.PriceListCode;

                boxStorageDetail.CustomPriceListInfo = customPriceListInfo != null && customPriceListInfo.IsConfigurationExpired ? null : customPriceListInfo;

                boxStorageDetail.IncludedInDataCenters = GetServiceDatacenters(boxStorageDetail.Id, MyDatacenterModuleType.BoxStorage);

                var productMapping = commReadModelInterface.GetProductByTechnorailArticleId(boxStorageDetail.ArticleID);
                if (productMapping != null)
                {
                    boxStorageDetail.ProductCode = productMapping.ProductCode;
                    boxStorageDetail.ProductName = productMapping.ProductName;
                }

                //Getting DiskInfo from API:
                try
                {
                    var bsManager = InitBoxStorageManager(boxStorageDetail.Name);
                    boxStorageDetail.BoxStorageInfo = bsManager.GetBoxStorageInfo().Result;

                    //if status is suspended, it's like is "staccato":
                    if (boxStorageDetail.BoxStorageInfo.Status == DedicatedServerBoxStorageStatus.Suspend)
                    {
                        boxStorageDetail.Staccato = true;
                    }
                }
                catch
                {
                    //returning default value
                    boxStorageDetail.BoxStorageInfo = new DedicatedServerBoxStorageInfo();
                }
            }
            else
            {
                boxStorageDetail = null;
            }

            return boxStorageDetail;
        }

        public DedicatedServerBoxStorageConfiguration GetBoxStorageConfiguration(int idBoxStorage)
        {
            DedicatedServerBoxStorageConfiguration result = new DedicatedServerBoxStorageConfiguration();
            var boxStorageInfo = GetBoxStorageLimitsFromID(idBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageInfo.Name);
            var servicesFromApi = bsManager.GetBoxStorageConfiguration(boxStorageInfo.MaxSnapshots);

            result = servicesFromApi;

            //result.Add(new BoxStorageService(BoxStorageServiceType.SnapShotDirectoryDisplay, BoxStorageServiceStatus.Stopped));

            return result;
        }

        public List<DedicatedServerBoxStorageService> GetBoxStorageServicesConfiguration(int idBoxStorage)
        {
            List<DedicatedServerBoxStorageService> result = new List<DedicatedServerBoxStorageService>();
            var boxStorageName = GetBoxStorageNameFromID(idBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            var servicesFromApi = bsManager.GetBoxStorageServicesConfiguration().Result;

            result = servicesFromApi;

            return result;
        }

        public DedicatedServerBoxStorageDiskInfo GetBoxStorageDiskInfo(int idBoxStorage)
        {
            DedicatedServerBoxStorageDiskInfo result = new DedicatedServerBoxStorageDiskInfo();
            var boxStorageName = GetBoxStorageNameFromID(idBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            var diskInfo = bsManager.GetBoxStorageDiskInfo().Result;

            result = diskInfo;

            return result;
        }

        public DedicatedServerBoxStorageInfo GetBoxStorageInfo(int idBoxStorage)
        {
            DedicatedServerBoxStorageInfo result = new DedicatedServerBoxStorageInfo();
            var boxStorageName = GetBoxStorageNameFromID(idBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            result = bsManager.GetBoxStorageInfo().Result;

            return result;

        }

        public string GetBoxStorageNameFromID(int idBoxStorage)
        {
            string result = "";

            var sqlQuery = $"SELECT NomeBoxStorage FROM ServerDedicatiBoxStorage WHERE IDServerDedicatiBoxStorage = {idBoxStorage}";
            result = dal.ArubaTechnorailContext.Database.SqlQuery<string>(sqlQuery).FirstOrDefault();

            return result;
        }

        public int GetBoxStorageMaxSnapshotsFromID(int idBoxStorage)
        {
            int result = 0;

            var sqlQuery = $"SELECT MaxSnapshots FROM ServerDedicatiBoxStorage WHERE IDServerDedicatiBoxStorage = {idBoxStorage}";
            result = dal.ArubaTechnorailContext.Database.SqlQuery<int>(sqlQuery).FirstOrDefault();

            return result;
        }

        public int GetBoxStorageMaxDatasetsFromID(int idBoxStorage)
        {
            int result = 0;

            var sqlQuery = $"SELECT MaxDatasets FROM ServerDedicatiBoxStorage WHERE IDServerDedicatiBoxStorage = {idBoxStorage}";
            result = dal.ArubaTechnorailContext.Database.SqlQuery<int>(sqlQuery).FirstOrDefault();

            return result;
        }

        public string GetBoxStorageLogin(int ServiceId)
        {
            string result = "";

            var sqlQuery = $"SELECT TOP 1 [Login] FROM ServerDedicatiBoxStorage AS SS "+
                $" LEFT JOIN [Login] AS L ON SS.IdLogin = L.IDLogin "+
                $" WHERE IdServerDedicatiBoxStorage = {ServiceId}";
            result = dal.ArubaTechnorailContext.Database.SqlQuery<string>(sqlQuery).FirstOrDefault();

            return result;
        }

        public DedicatedServerBoxStorageLimitsInfo GetBoxStorageLimitsFromID(int idBoxStorage)
        {
            DedicatedServerBoxStorageLimitsInfo result = null;
            var sqlQuery = $"SELECT NomeBoxStorage, MaxSnapshots, MaxDatasets, IncludeReplica from ServerDedicatiBoxStorage WHERE IDServerDedicatiBoxStorage = {idBoxStorage}";
            var sqlResult = dal.ArubaTechnorailContext.Database.SqlQuery<GetBoxStorageLimitsFromID_QueryResult>(sqlQuery).FirstOrDefault();
            if (sqlResult != null)
            {
                result = new DedicatedServerBoxStorageLimitsInfo()
                {
                    Name = sqlResult.NomeBoxStorage,
                    IncludeReplica = sqlResult.IncludeReplica,
                    MaxDatasets = sqlResult.MaxDatasets,
                    MaxSnapshots = sqlResult.MaxSnapshots
                };
            }
            return result;
        }

        public int? GetDedicatedServerBoxStorageIdByName(string serviceName)
        {
            return dal.ArubaTechnorailContext.USP_MyDatacenter_GetBoxStorageIdByName(serviceName).SingleOrDefault();
        }

        public DedicatedServerBoxStorageDetailsInfo GetDedicatedServerBoxStorageDetailsByName(string serviceName, bool returnNotActive = false)
        {
            var serviceId = GetDedicatedServerBoxStorageIdByName(serviceName);
            if (!serviceId.HasValue)
            {
                return null;
            }
            return GetDedicatedServerBoxStorageDetails(serviceId.Value, returnNotActive);
        }

        public List<DedicatedServerBoxStorageDataset> GetBoxStorageDatasets(int idBoxStorage)
        {
            var result = new List<DedicatedServerBoxStorageDataset>();
            var boxStorageName = GetBoxStorageNameFromID(idBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            var dataSets = bsManager.GetBoxStorageDatasets().Result;

            result = dataSets;

            return result;
        }

        public List<DedicatedServerBoxStorageSnapshot> GetBoxStorageSnapshots(int idBoxStorage)
        {
            var result = new List<DedicatedServerBoxStorageSnapshot>();
            var boxStorageName = GetBoxStorageNameFromID(idBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            var snapshots = bsManager.GetBoxStorageSnapshots().Result;

            result = snapshots;

            return result;
        }

        public List<DedicatedServerBoxStorageSnapshotTask> GetBoxStorageSnapshotTasks(int idBoxStorage)
        {
            var result = new List<DedicatedServerBoxStorageSnapshotTask>();
            var boxStorageName = GetBoxStorageNameFromID(idBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            var snapshots = bsManager.GetBoxStorageSnapshotTasks().Result;

            result = snapshots;

            return result;
        }

        public DedicatedServerBoxStorageSnapshotsInfo GetBoxStorageSnapshotsInfo(int idBoxStorage)
        {
            var result = new DedicatedServerBoxStorageSnapshotsInfo();
            var boxStorageData = GetBoxStorageLimitsFromID(idBoxStorage);

            if (boxStorageData != null)
            {
                var bsManager = InitBoxStorageManager(boxStorageData.Name);
                result = bsManager.GetBoxStorageSnapshotsInfo(boxStorageData.MaxSnapshots).Result;
            }

            return result;
        }

        public DedicatedServerBoxStorageStats GetBoxStorageStats(string boxStorageName)
        {
            var result = new DedicatedServerBoxStorageStats();

            if (!string.IsNullOrEmpty(boxStorageName))
            {
                var bsManager = InitBoxStorageManager(boxStorageName);
                result = bsManager.GetBoxStorageStats().Result;
            }

            return result;
        }

        public DedicatedServerBoxStorageStats GetBoxStorageStats(int idBoxStorage)
        {
            string boxStorageName = GetBoxStorageNameFromID(idBoxStorage);
            var result = GetBoxStorageStats(boxStorageName);

            return result;
        }

        #endregion

        public List<MyDatacenterProjectLite> GetServiceDatacenters(int serviceID, MyDatacenterModuleType serviceType)
        {
            List<MyDatacenterProjectLite> result = dal.ArubaTechnorailContext.USP_MyDatacenter_GetIncludedInDataCenterProjectsList_ById(serviceID, (int)serviceType)
                .Select(x => new MyDatacenterProjectLite(x.Id, x.DataCenterName, x.AutoRenewEnabled))
                .ToList();

            return result;
        }

        public MyDataCenterProjectDetails GetMyDataCenterProjectDetails(int idDataCenter, bool calculateMonthlyPrices = false, bool checkUnevadedItems = false)
        {

            var totRec = new ObjectParameter("TotRec", typeof(int));

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var dataCenterDetail = dal.ArubaTechnorailContext.USP_MyDatacenter_GetProjectDetails(idDataCenter)
                .Select(item =>
                    new MyDataCenterProjectDetails
                    {
                        Id = item.Id,
                        CustomName = item.CustomName,
                        Name = item.Name,
                        CreationDate = item.CreationDate,
                        AutoRenew = item.AutoRenew,
                        DeviceID = item.DeviceID,
                        DeviceType = (DeviceType?)item.DeviceType,
                        AutoRenewFrequency = item.FrequenzaAutorinnovo,
                        LoginId = item.IdLogin
                    }).First();


            if (dataCenterDetail == null)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_DATACENTER_NOT_FOUND);
            }
            else
            {
                var modules = GetCustomerMyDatacenterModules(dataCenterDetail.LoginId, null, idDataCenter, null, null, int.MaxValue, 1, calculateMonthlyPrices, checkUnevadedItems);
                if (modules != null)
                {
                    dataCenterDetail.IncludedModules = modules.Items;
                    dataCenterDetail.MonthlyUnitPrice = modules.Items.Sum(x => x.MonthlyUnitPrice ?? 0);
                    dataCenterDetail.HasUnevadedItems = modules.Items.Where(x => x.HasUnevadedItems == true).Any();
                }
            }

            return dataCenterDetail;
        }

        public DedicatedServerInfoResult GetEnterpriseDedicatedServers(string login, string serverName, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var result = new DedicatedServerInfoResult
            {
                DedicatedServerInfoList = new List<DedicatedServerInfo>()
            };

            decimal? vatRate;
            try
            {
                vatRate = ConfigurationManager.AppSettings["order.vatrate"].ToDecimal() / 100;
            }
            catch { vatRate = null; }

            var totRec = 0;
            var serverList = dal.ArubaTechnorailContext.USP_MyDatacenter_GetEnterpriseServices(login, serverName, sortBy, sortMode, currentPage, pageSize).ToList();

            if (serverList.Count > 0)
            {
                totRec = serverList.First().ServerCount.Value;
            }

            var serverArticleIDs = serverList
                .Select(server => new { ServerID = server.IDServer, ArticleIDs = server.ArticleIDs.Split(',').Select(articleID => Int32.Parse(articleID)) })
                .ToLookup(serverArticleID => serverArticleID.ServerID, serverArticleID => serverArticleID.ArticleIDs)
                .ToDictionary(serverArticleID => serverArticleID.Key, serverArticleID => serverArticleID.SelectMany(articleID => articleID));

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var mappings = new Dictionary<int, List<ProductTechnorailMapping>>();
            foreach (var serverArticleID in serverArticleIDs)
            {
                mappings[serverArticleID.Key] = readModelInterface.MapTechnorailArticlesToCatalogProducts(serverArticleID.Value.ToList()).Mappings.Values.ToList();
            }

            var maxOrderIDsXML = string.Join(",", serverList
                .Select(server => server.MaxIDOrdine)
                .Distinct());

            var tmpOrders = dal.ArubaTechnorailContext.USP_DedicatedServers_GetOrdersByOrderIDs(maxOrderIDsXML).ToList();
            var orders = tmpOrders
                .Where(o => o.IsPartOfMultiOrder == false)
                .ToDictionary(order => new KeyValuePair<int, int>(order.IDOrdine, order.IDServerDedicato.Value).ToString(), order =>
                {
                    OrderStatus status;
                    if (!Enum.TryParse(order.Status.ToString(), out status))
                    {
                        throw new InvalidOperationException(String.Format("Invalid OrderStatus provided: {0}, for OrderID {1}.", order.Status, order.IDOrdine));
                    }

                    var hardwareElement = readModelInterface.MapTechnorailArticlesToCatalogProducts(order.ArticleIDs.Split(',').Select(articleID => Int32.Parse(articleID)).ToList()).Mappings.Values
                        .FirstOrDefault(item => item.ElementType == OrderElementType.Class);

                    return new OrderInfo
                    {
                        InsertedOnUtc = order.DataOrdine,
                        OrderCode = order.IDOrdine.ToString(),
                        Status = status,
                        TotalPriceBeforeVat = order.TotalCosto.Value,
                        TotalPriceWithVat = order.TotalCosto.Value + order.TotalCosto.Value * Int32.Parse(ConfigurationManager.AppSettings["order.vatrate"]) / 100,
                        CurrencyCode = "EUR",
                        Description = hardwareElement != null ? hardwareElement.Product.ProductName : null,
                        OrderPaymentStatusID = order.IDPagamento.HasValue ? (int)Business.DTO.Enums.OrderPaymentStatus.Paid : (int)Business.DTO.Enums.OrderPaymentStatus.NotPaid
                    };
                });

            foreach (var server in serverList)
            {
                var serverMappings = mappings[server.IDServer];
                var classArticle = serverMappings.FirstOrDefault(article => article.ElementType == OrderElementType.Class);
                var managedArticle = serverMappings.FirstOrDefault(article => article.ElementType == OrderElementType.Managed || article.ElementType == OrderElementType.WebMatrix);
                var serverType = managedArticle != null ? managedArticle.ElementType : OrderElementType.Server;
                var orderKey = new KeyValuePair<int, int>(server.MaxIDOrdine, server.IDServer).ToString();
                var associatedOrder = orders.ContainsKey(orderKey) ? orders[orderKey] : null;


                var serverItems = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerDetails(server.IDServer).Select(item => new ServerDetailsInfoElement
                {
                    ArticleId = item.IDArticolo,
                    Price = item.Costo,
                    FuturePrice = item.CostoFuturo,
                    Quantity = item.Quantita,
                    SumQuantity = item.SumQuantity ?? 0,
                    Duration = item.Durata,
                    DescriptionArt = item.DescrizioneArt,
                    DescriptionFullArt = item.DescrizioneFullArt,
                    ServerExpiration = item.DataScadenza,
                    UnitPrice = item.CostoUnitario ?? 0,
                    IsUpgrade = item.IsUpgrade == 1,
                    IsRenew = item.IsRenew == 1,
                    VatRate = vatRate,
                    RealArticleId = item.IDArticoloReale,
                    ArticleType = item.ArticleType,
                    OrderId = item.IdOrdine,
                    ProductCategoryId = item.IDCategoria ?? 0,
                    ProductSubCategoryId = item.IDSottoCategoria ?? 0
                }).ToList();

                FixDedicatedServerEvasion(serverItems);

                var serverDetailElementsMappings = MapServerDetailElements(serverItems).Mappings.Values.ToList();
                var serverArticles = serverItems.ToDictionary(item => item.ArticleId);

                var dedicatedServerArticleMapping = serverDetailElementsMappings.FirstOrDefault(sdemapping => sdemapping.ElementType == OrderElementType.Server);
                var hardwareArticleMapping = serverDetailElementsMappings.FirstOrDefault(sdemapping => sdemapping.ElementType == OrderElementType.Class);
                var dedicatedServerArticle = dedicatedServerArticleMapping != null && serverArticles.ContainsKey(dedicatedServerArticleMapping.ArticleID)
                            ? serverArticles[dedicatedServerArticleMapping.ArticleID]
                            : null;
                var hardwareArticle = hardwareArticleMapping != null && serverArticles.ContainsKey(hardwareArticleMapping.ArticleID)
                            ? serverArticles[hardwareArticleMapping.ArticleID]
                            : null;
                if (dedicatedServerArticle != null)
                {
                    if (serverType == OrderElementType.Server)
                    {
                        dedicatedServerArticle.Duration = hardwareArticle != null ? hardwareArticle.Duration : -1;
                        dedicatedServerArticle.ServerExpiration = server.DataScadenza;
                        dedicatedServerArticle.Price = 0;
                        dedicatedServerArticle.FuturePrice = 0;
                        dedicatedServerArticle.UnitPrice = 0;
                        dedicatedServerArticle.Quantity = 1;
                    }
                    else
                    {
                        serverArticles.Remove(dedicatedServerArticle.ArticleId);
                    }
                }

                var dedicatedServer = new DedicatedServerInfo
                {
                    Attributes = serverArticles.Values.ToList(),

                    LinkID = server.IDServer,
                    Name = server.NomeServer,
                    Label = server.NomeServer,
                    ServiceTypeID = (int)ServiceTypes.DedicatedServer,
                    ProductCode = classArticle != null ? classArticle.Product.ProductCode : null,
                    ProductDescription = classArticle != null ? classArticle.Product.ProductName : null,
                    IPAddress = server.IPAddress,
                    ActivatedOnUTC = server.DataAttivazione,
                    ExpiringOnUTC = server.DataScadenza,
                    Renewable = server.Renewable == 1,
                    StatusTypeID = server.Status,
                    IsManaged = serverType == OrderElementType.Managed,
                    IsWebMatrix = serverType == OrderElementType.WebMatrix,
                    GroupID = server.IDOfferta,
                    CommercialContractID = server.CommContractsID,
                    IsDummyContract = server.IsDummyContract ?? false,
                    DateFirstOrder = server.DataPrimoOrdine
                };

                // Only if the server is a new unpaid server, else return null
                if (associatedOrder != null && associatedOrder.Status == OrderStatus.Inserted)
                    dedicatedServer.AssociatedOrders.Add(associatedOrder);

                if (classArticle != null)
                {
                    dedicatedServer.OfferDetails = GetOfferDetails(classArticle.Product.ProductCode);
                }

                dedicatedServer.UpgradeDetails = GetUpgradeDetails(serverMappings);


                if (dedicatedServer.OfferDetails == null && (dedicatedServer.UpgradeDetails == null || !dedicatedServer.UpgradeDetails.ContainsKey("CPU")))
                {
                    //Adding to UpgradeDetails info about CPU in case that base server configuration contains more than one CPU, each one available in other price lists.
                    //Calculated only if server isn't  upgraded or sell as offer
                    var priceList = readModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", dedicatedServer.DateFirstOrder.Value);
                    if (priceList != null)
                    {
                        // Get baseConfiguration CPU name.
                        var cpuDisplayName = GetBaseConfigurationCpuName(dedicatedServer.ProductCode, priceList.PriceListCode);
                        if (!string.IsNullOrWhiteSpace(cpuDisplayName))
                        {
                            if (dedicatedServer.UpgradeDetails == null)
                            {
                                dedicatedServer.UpgradeDetails = new Dictionary<string, string>();
                            }
                            dedicatedServer.UpgradeDetails.Add("CPU", cpuDisplayName);
                        }
                    }
                }

                result.DedicatedServerInfoList.Add(dedicatedServer);
            }

            result.CurrentPage = currentPage;
            result.TotRec = totRec;

            return result;
        }

        public MyDatacenterFastRenewModulesDetails GetMyDatacenterFastRenewModulesDetails(int projectId)
        {
            #region query
            var sql = @"select ModuleServiceTypeId,ModuleId, ISNULL(PB.MyDatacenterProjectBundleCode, '') BundleCode
	                        from MyDatacenterProjectModules DCPM
	                        inner join ServerDedicati SD on SD.IDServerDedicato = DCPM.ModuleId
                            left join MyDatacenterProjects P on DCPM.MyDatacenterProjectId = P.MyDatacenterProjectId
                            left join MyDatacenterProjectBundles PB on PB.MyDatacenterProjectBundleId = P.MyDatacenterProjectBundleId
	                        where DCPM.MyDatacenterProjectId = @idProject
	                        and DCPM.ModuleServiceTypeId = 1
	                        and SD.ServerAttivo = 1
	                        union
	                    select ModuleServiceTypeId,ModuleId, ISNULL(PB.MyDatacenterProjectBundleCode, '') BundleCode
	                        from MyDatacenterProjectModules DCPM
	                        inner join ServerDedicatiSwitch SDS on SDS.IdServerDedicatiSwitch = DCPM.ModuleId
                            left join MyDatacenterProjects P on DCPM.MyDatacenterProjectId = P.MyDatacenterProjectId
                            left join MyDatacenterProjectBundles PB on PB.MyDatacenterProjectBundleId = P.MyDatacenterProjectBundleId
	                        where DCPM.MyDatacenterProjectId = @idProject
	                        and DCPM.ModuleServiceTypeId = 2
	                        and SDS.Attivo = 1
	                        union
	                    select ModuleServiceTypeId,ModuleId, ISNULL(PB.MyDatacenterProjectBundleCode, '') BundleCode
	                        from MyDatacenterProjectModules DCPM
	                        inner join ServerDedicatiFirewall SDFW on SDFW.IdServerDedicatiFirewall = DCPM.ModuleId
                            left join MyDatacenterProjects P on DCPM.MyDatacenterProjectId = P.MyDatacenterProjectId
                            left join MyDatacenterProjectBundles PB on PB.MyDatacenterProjectBundleId = P.MyDatacenterProjectBundleId
	                        where DCPM.MyDatacenterProjectId = @idProject
	                        and DCPM.ModuleServiceTypeId = 3
	                        and SDFW.Attivo = 1
	                        union
	                    select ModuleServiceTypeId,ModuleId, ISNULL(PB.MyDatacenterProjectBundleCode, '') BundleCode
	                        from MyDatacenterProjectModules DCPM
	                        inner join ServerDedicatiCloudBackup SDCB on SDCB.IdServerDedicatiCloudBackup = DCPM.ModuleId
                            left join MyDatacenterProjects P on DCPM.MyDatacenterProjectId = P.MyDatacenterProjectId
                            left join MyDatacenterProjectBundles PB on PB.MyDatacenterProjectBundleId = P.MyDatacenterProjectBundleId
	                        where DCPM.MyDatacenterProjectId = @idProject
	                        and DCPM.ModuleServiceTypeId = 4
	                        and SDCB.Attivo = 1
                        union
	                    select ModuleServiceTypeId,ModuleId, ISNULL(PB.MyDatacenterProjectBundleCode, '') BundleCode
	                        from MyDatacenterProjectModules DCPM
	                        inner join ServerDedicatiBoxStorage SDBS on SDBS.IdServerDedicatiBoxStorage = DCPM.ModuleId
                            left join MyDatacenterProjects P on DCPM.MyDatacenterProjectId = P.MyDatacenterProjectId
                            left join MyDatacenterProjectBundles PB on PB.MyDatacenterProjectBundleId = P.MyDatacenterProjectBundleId
	                        where DCPM.MyDatacenterProjectId = @idProject
	                        and DCPM.ModuleServiceTypeId = 5
	                        and SDBS.Attivo = 1";
            #endregion

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@idProject",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)projectId ?? SqlInt32.Null
                }
            };
            #endregion

            string bundleCode = "";

            var projectModulesWithBundle = dal.ArubaTechnorailContext.Database.SqlQuery<GetProjectModulesIdss_QueryResult>(sql, parameters.ToArray()).ToList();

            bundleCode = projectModulesWithBundle.FirstOrDefault().BundleCode;

            var projectModules = projectModulesWithBundle
                .Select(pm => new MyDatacenterFastRenewModuleSelected()
                {
                    ModuleType = (MyDatacenterModuleType)pm.ModuleServiceTypeId,
                    ModuleId = pm.ModuleId
                })
                .ToList();

            return GetMyDatacenterFastRenewModulesDetails(projectModules, bundleCode);
        }

        public MyDatacenterFastRenewModulesDetails GetMyDatacenterFastRenewModulesDetails(MyDatacenterModuleType moduleType, int moduleId)
        {
            return GetMyDatacenterFastRenewModulesDetails(new List<MyDatacenterFastRenewModuleSelected>() {
                new MyDatacenterFastRenewModuleSelected()
                {
                    ModuleType = moduleType,
                    ModuleId = moduleId
                }
            });
        }

        public MyDatacenterFastRenewModulesDetails GetMyDatacenterFastRenewModulesDetails(List<MyDatacenterFastRenewModuleSelected> modulesSelected, string bundleCode = "")
        {
            var result = new MyDatacenterFastRenewModulesDetails();
            foreach (var moduleSelected in modulesSelected)
            {
                switch (moduleSelected.ModuleType)
                {
                    case MyDatacenterModuleType.Server:
                        var detailServer = GetDedicatedServerDetails(moduleSelected.ModuleId);
                        if (detailServer != null)
                        {
                            result.Servers.Add(detailServer);
                        }
                        break;

                    case MyDatacenterModuleType.Switch:
                        var detailSwitch = GetDedicatedServerSwitchDetails(moduleSelected.ModuleId);
                        if (detailSwitch != null)
                        {
                            result.Switchs.Add(detailSwitch);
                        }
                        break;

                    case MyDatacenterModuleType.Firewall:
                        var detailFirewall = GetDedicatedServerFirewallDetails(moduleSelected.ModuleId);
                        if (detailFirewall != null)
                        {
                            result.Firewalls.Add(detailFirewall);
                        }
                        break;

                    case MyDatacenterModuleType.CloudBackup:
                        var detailCloudBackup = GetDedicatedServerCloudBackupDetails(moduleSelected.ModuleId);
                        if (detailCloudBackup != null)
                        {
                            result.CloudBackups.Add(detailCloudBackup);
                        }
                        break;

                    case MyDatacenterModuleType.BoxStorage:
                        var detailBoxStorage = GetDedicatedServerBoxStorageDetails(moduleSelected.ModuleId);
                        if (detailBoxStorage != null)
                        {
                            result.BoxStorages.Add(detailBoxStorage);
                        }
                        break;

                }
            }

            result.BundleCode = bundleCode;

            return result;
        }

        public bool IsCustomerMyDatacenterMigrated(int loginID)
        {
            bool result = false;

            var innerResult = dal.ArubaTechnorailContext.USP_MyDatacenter_IsCustomerMigrated(loginID).FirstOrDefault();
            result = innerResult.HasValue ? innerResult.Value : false;

            return result;
        }

        public bool GetCustomerHasModules(MyDatacenterModuleType moduleType, int loginID)
        {
            string idField = string.Empty;
            string moduleTable = string.Empty;
            string activeField = string.Empty;
            bool result = false;

            #region query

            switch (moduleType)
            {
                case MyDatacenterModuleType.BoxStorage:
                    idField = "IDServerDedicatiBoxStorage";
                    moduleTable = "ServerDedicatiBoxStorage";
                    activeField = "Attivo";
                    break;
                case MyDatacenterModuleType.Switch:
                    idField = "IDServerDedicatiSwitch";
                    moduleTable = "ServerDedicatiSwitch";
                    activeField = "Attivo";
                    break;
                case MyDatacenterModuleType.Firewall:
                    idField = "IDServerDedicatiFirewall";
                    moduleTable = "ServerDedicatiFirewall";
                    activeField = "Attivo";
                    break;
                case MyDatacenterModuleType.CloudBackup:
                    idField = "IDServerDedicatiCloudBackup";
                    moduleTable = "ServerDedicatiCloudBackup";
                    activeField = "Attivo";
                    break;
                case MyDatacenterModuleType.Housing:
                    idField = "IDHousing";
                    moduleTable = "Housing";
                    activeField = "ServerAttivo";
                    break;
                case MyDatacenterModuleType.Server:
                    idField = "IDServerDedicato";
                    moduleTable = "ServerDedicati";
                    activeField = "ServerAttivo";
                    break;
                default:
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_MODULETYPE_NOT_VALID);
            }

            string sql = $@"SELECT TOP 1 {idField}
                            FROM {moduleTable} 
                            WHERE {activeField} = 1 
                            AND IDLogin = @loginId";

            #endregion query

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter() 
                {
                    ParameterName = "@loginId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = loginID
                }
            };
            #endregion



            var userModule = dal.ArubaTechnorailContext.Database.SqlQuery<int?>(sql, parameters.ToArray()).FirstOrDefault();
            result = userModule.HasValue ? true : false;

            return result;
        }

        public bool IsOrderAFirstOrder(string IdMultiOrdine)
        {
            string query = $@" DECLARE @IdOrdine INT;
                 DECLARE @IdArticolo INT;
                 DECLARE @IdCollegamento INT;
                 DECLARE @IsFirstOrder BIT;
                 DECLARE @Result BIT = 0;
 
                 DECLARE OrderCursor CURSOR FAST_FORWARD FOR 
                 SELECT distinct o.IdOrdine,o.idarticolo,i.idcollegamento 
                   FROM MultiOrdine mo 
                   JOIN Ordini o ON o.IdOrdine = mo.IdOrdine 
                   JOIN Items i ON i.IdOrdine = o.IdOrdine 
                   WHERE mo.IdMultiOrdine = @MultiOrdineId 

                 OPEN OrderCursor; 
                 FETCH NEXT FROM OrderCursor INTO @IdOrdine, @IdArticolo, @IdCollegamento; 
                
                 WHILE @@FETCH_STATUS = 0 
                 BEGIN 
                
                 SELECT @IsFirstOrder = CASE WHEN COUNT(*) = 0 THEN 1 ELSE 0 END
                   FROM items i 
                   JOIN Ordini o ON i.IDOrdine = o.IDOrdine 
                   WHERE o.Annullato = 0 
                   AND i.idcollegamento = @IdCollegamento 
                   AND o.IdArticolo = @IdArticolo 
                   AND o.IdOrdine<> @IdOrdine 
                 
                 IF @IsFirstOrder = 0 
                 BEGIN 
                   SET @Result = 0 
                 BREAK 
                 END 
                 
                 FETCH NEXT FROM OrderCursor INTO @IdOrdine,@IdArticolo,@IdCollegamento; 
                 END 
                 CLOSE OrderCursor; 
                 DEALLOCATE OrderCursor; 
                 SELECT @IsFirstOrder";


            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@MultiOrdineId",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = IdMultiOrdine
                }
            };

            var result = dal.ArubaTechnorailContext.Database.SqlQuery<bool>(query, parameters.ToArray()).FirstOrDefault();
            return result;
        }

        public bool IsOrderCreatingAru(string multiOrderId, int? IdLogin = null)
        {
            return IsOrderAFirstOrder(multiOrderId); //IsOrderFitForAru(multiOrderId, IdLogin) && 
        }

        /// <summary>
        /// Indica se un ordine sta per creare una nuova Cloud login (ARU) escludendo servizi non migrati e non validi
        /// </summary>
        /// <returns></returns>
        [Obsolete]
        public bool IsOrderFitForAru(string multiOrderId, int? idLogin = null)
        {
            bool result = false;
            var loginQuery = string.Empty;
            if (idLogin == null)
            {
                var multiorderData =
                idLogin = GetIDLoginFromMultiorderID(multiOrderId);
                if (idLogin == null)
                {
                    throw new Exception($"LoginId for IdMultiordine {multiOrderId} not found");
                }
            }
                            
            string sql = $@"DECLARE @IdArticoloAmmessi TABLE (Value INT);

                                 -- Inserisci gli interi nell'elenco
                                 INSERT INTO @IdArticoloAmmessi (Value)
                                 VALUES (35),   --ServerDedicati
                                     (6193), --ServerDedicatiFirewall
                                (6192), --ServerDedicatiSwitch
                                (6866); --ServerDedicatiSmartStorage

                                 --declare @IdLogin int
                                 declare @OrdineConServiziValidi bit
                                 declare @OrdineConServerValidi bit
                                 declare @ServiziClienteOrdineEscluso int
                                 declare @Result bit
                                 DECLARE @IdSottocategoriaSwaas int = 145

                                 select @OrdineConServiziValidi = case when count(*)>0 then 0 else 1 end
                                   from MultiOrdine
                                   inner join Ordini on Ordini.IdOrdine=MultiOrdine.IdOrdine  
                                   inner join Items ON Items.IDOrdine = Ordini.IDOrdine
                                   inner join Articoli ON Articoli.IDArticolo = Items.IDArticolo
                                  where MultiOrdine.IdMultiOrdine = @MultiOrdineId
                                        and Ordini.annullato = 0 AND
                                    ( Ordini.IDArticolo not in (select Value from @IdArticoloAmmessi)
                                      or Articoli.IDSottoCategoria = @IdSottocategoriaSwaas
                                        )
                                   
               --check VDS
             select @OrdineConServerValidi = case when count(*)>0 then 0 else 1 end
              from [ServerDedicatiVDSOpenStack] where IDServerDedicato in
              (
              select items.idcollegamento from MultiOrdine
                                   inner join Ordini on Ordini.IdOrdine=MultiOrdine.IdOrdine
              inner join items on items.IDOrdine = ordini.IDOrdine
              where MultiOrdine.IdMultiOrdine = @MultiOrdineId  
                                      and Ordini.annullato = 0
                                   and Ordini.IDArticolo = 35
              )

                                 if @OrdineConServiziValidi = 0  OR @OrdineConServerValidi = 0
                                 begin
                                  --L'ordine ha servizi non validi
                                  set @Result = 0
                                 end
                                 else
                                 begin
                                     --Ordine ha servizi validi ora
                                  --verifico i servizi del cliente
                                  --per verificare che sia un cliente nuovo
                                  --verifico se abbia servizi escludendo quelli nell'ordine
                                  select @ServiziClienteOrdineEscluso = sum(A.countServices)
                                    from (select count(1) countServices
                                      from ServerDedicati 
                                      where IdLogin = @IdLogin
                                      and ServerDedicati.ServerAttivo = 1
                                     and not exists (
                                      select 1
                                        from MultiOrdine
                                        inner join Ordini on Ordini.IdOrdine=MultiOrdine.IdOrdine
                                        inner join Items on Items.IdOrdine = Ordini.IdOrdine		 
                                       where MultiOrdine.IdMultiOrdine = @MultiOrdineId
                                         and Ordini.IDArticolo = 35
                                         and Items.IDCollegamento = ServerDedicati.IDServerDedicato
                                          and Ordini.Annullato = 0
                                     )
                                    union
                                    select count(1) countServices
                                      from ServerDedicatiBoxStorage 
                                      where IdLogin = @IdLogin
                                      and ServerDedicatiBoxStorage.Attivo = 1
                                     and not exists (
                                      select 1
                                        from MultiOrdine
                                        inner join Ordini on Ordini.IdOrdine=MultiOrdine.IdOrdine
                                        inner join Items on Items.IdOrdine = Ordini.IdOrdine		 
                                       where MultiOrdine.IdMultiOrdine = @MultiOrdineId
                                         and Ordini.IDArticolo = 6866
                                         and Items.IDCollegamento = ServerDedicatiBoxStorage.IDServerDedicatiBoxStorage
                                          and Ordini.Annullato = 0
                                     )
                                    union
                                    select count(1) countServices
                                      from ServerDedicatiCloudBackup 
                                      where IdLogin = @IdLogin
                                      and ServerDedicatiCloudBackup.Attivo = 1
                                     and not exists (
                                      select 1
                                        from MultiOrdine
                                        inner join Ordini on Ordini.IdOrdine=MultiOrdine.IdOrdine
                                        inner join Items on Items.IdOrdine = Ordini.IdOrdine		 
                                       where MultiOrdine.IdMultiOrdine = @MultiOrdineId
                                         and Ordini.IDArticolo = 6194
                                         and Items.IDCollegamento = ServerDedicatiCloudBackup.IDServerDedicatiCloudBackup
                                          and Ordini.Annullato = 0
                                     )
                                    union
                                    select count(1) countServices
                                      from ServerDedicatiFirewall 
                                      where IdLogin = @IdLogin
                                      and ServerDedicatiFirewall.Attivo = 1
                                     and not exists (
                                      select 1
                                        from MultiOrdine
                                        inner join Ordini on Ordini.IdOrdine=MultiOrdine.IdOrdine
                                        inner join Items on Items.IdOrdine = Ordini.IdOrdine		 
                                       where MultiOrdine.IdMultiOrdine = @MultiOrdineId
                                         and Ordini.IDArticolo = 6193
                                         and Items.IDCollegamento = ServerDedicatiFirewall.IDServerDedicatiFirewall
                                          and Ordini.Annullato = 0
                                     )
                                    union
                                    select count(1) countServices
                                      from ServerDedicatiSwitch 
                                      where IdLogin = @IdLogin
                                      and ServerDedicatiSwitch.Attivo = 1
                                     and not exists (
                                      select 1
                                        from MultiOrdine
                                        inner join Ordini on Ordini.IdOrdine=MultiOrdine.IdOrdine
                                        inner join Items on Items.IdOrdine = Ordini.IdOrdine
                                        inner join Articoli on Articoli.IDArticolo = Items.IDArticolo
                                       where MultiOrdine.IdMultiOrdine = @MultiOrdineId
                                         and Ordini.IDArticolo = 6192
                                         and Items.IDCollegamento = ServerDedicatiSwitch.IDServerDedicatiSwitch
                                         and Articoli.IDSottoCategoria <> @IdSottocategoriaSwaas
                                          and Ordini.Annullato = 0
                                     )
                                    ) A

                                   if @ServiziClienteOrdineEscluso>0 
                                   begin
                                    set @Result = 0
                                   end
                                   else
                                   begin
                                    set @Result = 1
                                   end
                                 end

                                 select @Result";



            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@MultiOrdineId",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = multiOrderId
                },
                new SqlParameter()
                            {
                                ParameterName = "@IdLogin",
                                SqlDbType = System.Data.SqlDbType.Int,
                                Direction = System.Data.ParameterDirection.Input,
                    Value = idLogin
                            }
            };

            result = dal.ArubaTechnorailContext.Database.SqlQuery<bool>(sql, parameters.ToArray()).FirstOrDefault();
            return result;
        }

        public MyDatacenterCustomerStateInfo GetMyDatacenterCustomerStateByMultiOrderId(string multiOrderId)
        {
            var result = new MyDatacenterCustomerStateInfo();
            var custState = dal.ArubaTechnorailContext.USP_MyDatacenter_GetCustomerStateByMultiOrderId(multiOrderId).FirstOrDefault();

            if (custState != null)
            {
                result.CustomerState = custState.CustomerState;
                result.CustomerEmail = custState.CustomerEmail;
        }

            if (custState.CloudUserExsists)
            {
                result.FlowType = "EXISTING_ARU";
            }
            else if (IsOrderCreatingAru(multiOrderId))
            {
                result.FlowType = "NEW_ARU";
            }
            else
            {
                result.FlowType = "LEGACY_LOGIN";
            }

            return result;
        }

        public List<MyDatacenterOrderDataForNotification> GetMyDatacenterMultiOrderDataForNotification(string multiOrderID)
        {
            List<MyDatacenterOrderDataForNotification> result = new List<MyDatacenterOrderDataForNotification>();
            var readModelInterface = new COMM_ReadModelInterface(UserContext);

            #region DatabaseQuery

            string sql = $@"
                    SELECT 
						CAST(ROW_NUMBER() OVER (ORDER BY OrderID) AS INT) AS NumberService,
						*
					FROM (
                    /* SERVER DEDICATI */
                    SELECT 
	                    O.IDOrdine AS 'OrderID'
	                    ,SD.IDServerDedicato AS 'ServiceID'
	                    ,1 AS 'ServiceType'
						,SD.CloudDcsUsername
						,SD.IDLogin as 'LoginID'
						,A.DescrizioneArt AS 'ServiceDescription'
	                    ,CASE WHEN EXISTS (SELECT 1 FROM serverscheda where IDServizio = SD.IDServerDedicato and TabServizio = 'serverdedicati' and IDArticolo in ({ID_ARTICOLI_PROXMOX})) THEN 'root' ELSE SD.NomeServer END AS 'UserName'
	                    ,CASE WHEN VDS.IDServerDedicato IS NOT NULL THEN VDS.CloudServerIPAddress ELSE IPP.IPAddress END AS 'NetworkAddress'
	                    ,CASE WHEN VDS.IDServerDedicato IS NOT NULL THEN NULL ELSE IPR.IPAddress END AS 'IDRAC'
						,CASE WHEN VDS.IDServerDedicato IS NOT NULL THEN NULL ELSE IPP.Class END AS 'IPClass'
	                    ,CASE WHEN VDS.IDServerDedicato IS NOT NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS 'IsVDS'
	                    ,A.IDArticolo AS 'TechnorailArticleID' 
						,BND.MyDatacenterProjectBundleCode AS 'BundleCode'
						,CASE WHEN EXISTS (SELECT 1 FROM serverscheda where IDServizio = SD.IDServerDedicato and TabServizio = 'serverdedicati' and IDArticolo in ({ID_ARTICOLI_PROXMOX})) THEN CAST(1 as BIT) ELSE CAST(0 as BIT) END AS 'IsProxmox'
						,CAST(CASE WHEN EXISTS (
							SELECT 	1
							FROM
								ServerScheda SS  		
								INNER JOIN Articoli Art1 ON SS.IDArticolo = Art1.IDArticolo		
							WHERE
								Art1.IDCategoria = 12 AND Art1.IDSottoCategoria in (54,55)		
								AND SS.idservizio = SD.IDServerDedicato AND SS.tabservizio = 'serverdedicati') 
							THEN 1 ELSE 0 END AS BIT) as 'HasPleskLicense'
                    FROM MultiOrdine MO
	                    INNER JOIN Ordini O ON MO.IDOrdine = O.IDOrdine
	                    INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo in ({ID_ARTICOLI_SERVER}) 
	                    INNER JOIN Articoli A ON I.IDArticolo = A.IDArticolo AND A.IDCategoria = {ID_CAT_SERVERDEDICATI} AND A.IDSottoCategoria = {ID_SUBCAT_SERVER}
	                    INNER JOIN ServerDedicati SD ON I.IDCollegamento = SD.IDServerDedicato
	                    LEFT OUTER JOIN ServerDedicatiVDSOpenStack VDS ON VDS.IDServerDedicato = SD.IDServerDedicato
	                    LEFT OUTER JOIN (SELECT AIP.IDTabServizio, MAX(IPS.IPAddress) IPAddress, CIP.Class 
										 FROM AssegnazioneIP AIP LEFT OUTER JOIN IPAddress IPS ON AIP.IDIPAddress = IPS.IDIPAddress 
											INNER JOIN ClassIP CIP on CIP.ClassIPID = IPS.ClassIPID 
										 WHERE AIP.NomeTabServizio = 'serverdedicati' AND AIP.FlagPrimario = 1 AND AIP.DataRevoca IS NULL 
										 GROUP BY AIP.IDTabServizio, CIP.Class) IPP ON IPP.IDTabServizio = SD.IDServerDedicato
	                    LEFT OUTER JOIN (SELECT AIP.IDTabServizio, MAX(IPS.IPAddress) IPAddress 
										 FROM AssegnazioneIP AIP 
                                            LEFT OUTER JOIN IPAddress IPS ON AIP.IDIPAddress = IPS.IDIPAddress 
										 WHERE AIP.NomeTabServizio = 'serverdedicati' AND AIP.FlagControlloRemoto = 1 AND AIP.DataRevoca IS NULL 
										 GROUP BY AIP.IDTabServizio) IPR ON IPR.IDTabServizio = SD.IDServerDedicato
						LEFT OUTER JOIN W_CloudDcs_Bundle_Modules BND ON BND.ModuleID = SD.IDServerDedicato and BND.ModuleServiceTypeId = {((int)MyDatacenterModuleType.Server).ToString()}

                    WHERE MO.IdMultiOrdine = @idMultiOrdine

                    /* HOUSING */
                    UNION
                    SELECT 
	                    O.IDOrdine AS 'OrderID'
	                    ,H.IDHousing AS 'ServiceID'
	                    ,99 AS 'ServiceType'
						,'-' AS 'CloudDcsUsername'
						,H.IDLogin as 'LoginID'
	                    ,A.DescrizioneArt AS 'ServiceDescription'
	                    ,H.NomeServer AS 'UserName'
	                    ,MAX(IPS.IPAddress) AS 'NetworkAddress'
	                    ,NULL AS 'IDRAC'
						,NULL AS 'IPClass'
	                    ,CAST(0 AS BIT) AS 'IsVDS'
	                    ,A.IDArticolo AS 'TechnorailArticleID'
						,NULL AS 'BundleCode'
						,CAST(0 as BIT) AS 'IsProxmox'
						,CAST(0 as BIT) AS 'HasPleskLicense'
                    FROM MultiOrdine MO
	                    INNER JOIN Ordini O ON MO.IDOrdine = O.IDOrdine
	                    INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo = {ID_ARTICOLO_HOUSING}
	                    INNER JOIN Articoli A ON I.IDArticolo = A.IDArticolo AND A.IDCategoria = {ID_CAT_HOUSING} AND A.IDSottoCategoria = {ID_SUBCAT_HOUSING}
	                    INNER JOIN Housing H ON I.IDCollegamento = H.IDHousing
	                    LEFT OUTER JOIN AssegnazioneIP AIP ON AIP.IDTabServizio = H.IDHousing AND AIP.NomeTabServizio = 'housing' AND AIP.FlagPrimario = 1 AND AIP.DataRevoca IS NULL
	                    LEFT OUTER JOIN IPAddress IPS ON AIP.IDIPAddress = IPS.IDIPAddress
                    WHERE MO.IdMultiOrdine = @idMultiOrdine
                    GROUP BY O.IDOrdine, H.IDHousing, H.IDLogin, A.DescrizioneArt,H.NomeServer, A.IDArticolo

                    /* SWITCH */
                    UNION
                    SELECT 
	                    O.IDOrdine AS 'OrderID'
	                    ,SDSW.IdServerDedicatiSwitch AS 'ServiceID'
	                    ,2 AS 'ServiceType'
						,SDSW.CloudDcsUsername
						,SDSW.IDLogin as 'LoginID'
	                    ,A.DescrizioneArt AS 'ServiceDescription'
	                    ,SDSW.NomeSwitch AS 'UserName'
	                    ,IPP.IPAddress AS 'NetworkAddress'
						,IPR.IPAddress AS 'IDRAC'
						,IPP.Class AS 'IPClass'
	                    ,CAST(0 AS BIT) AS 'IsVDS'
	                    ,A.IDArticolo AS 'TechnorailArticleID'
						,BND.MyDatacenterProjectBundleCode AS 'BundleCode'
						,CAST(0 as BIT) AS 'IsProxmox'
						,CAST(0 as BIT) AS 'HasPleskLicense'
                    FROM MultiOrdine MO
	                    INNER JOIN Ordini O ON MO.IDOrdine = O.IDOrdine
	                    INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo = {ID_ARTICOLO_SWITCH}
	                    INNER JOIN Articoli A ON I.IDArticolo = A.IDArticolo AND A.IDCategoria = {ID_CAT_SERVERDEDICATI} AND A.IDSottoCategoria IN ( {ID_SUBCAT_SWITCH} ,  {ID_SUBCAT_SWITCH_SWAAS} ) 
	                    INNER JOIN ServerDedicatiSwitch SDSW ON I.IDCollegamento = SDSW.IdServerDedicatiSwitch
	                    LEFT OUTER JOIN (SELECT AIP.IDTabServizio, MAX(IPS.IPAddress) IPAddress, CIP.Class 
										 FROM AssegnazioneIP AIP LEFT OUTER JOIN IPAddress IPS ON AIP.IDIPAddress = IPS.IDIPAddress 
											INNER JOIN ClassIP CIP on CIP.ClassIPID = IPS.ClassIPID 
										 WHERE AIP.NomeTabServizio = 'serverdedicatiswitch' AND AIP.FlagPrimario = 1 AND AIP.DataRevoca IS NULL 
										 GROUP BY AIP.IDTabServizio, CIP.Class) IPP ON IPP.IDTabServizio = SDSW.IdServerDedicatiSwitch
	                    LEFT OUTER JOIN (SELECT AIP.IDTabServizio, MAX(IPS.IPAddress) IPAddress 
										 FROM AssegnazioneIP AIP LEFT OUTER JOIN IPAddress IPS ON AIP.IDIPAddress = IPS.IDIPAddress 
										 WHERE AIP.NomeTabServizio = 'serverdedicatiswitch' AND AIP.FlagControlloRemoto = 1 AND AIP.DataRevoca IS NULL 
										 GROUP BY AIP.IDTabServizio) IPR ON IPR.IDTabServizio = SDSW.IdServerDedicatiSwitch
						LEFT OUTER JOIN W_CloudDcs_Bundle_Modules BND ON BND.ModuleID = SDSW.IdServerDedicatiSwitch and BND.ModuleServiceTypeId = {((int)MyDatacenterModuleType.Switch).ToString()}
                    WHERE MO.IdMultiOrdine = @idMultiOrdine

                    /* FIREWALL */
                    UNION
                    SELECT 
	                    O.IDOrdine AS 'OrderID'
	                    ,SDFW.IdServerDedicatiFirewall AS 'ServiceID'
	                    ,3 AS 'ServiceType'
						,SDFW.CloudDcsUsername
						,SDFW.IDLogin as 'LoginID'
	                    ,A.DescrizioneArt AS 'ServiceDescription'
  						,'admin' AS 'UserName'
	                    ,IPP.IPAddress AS 'NetworkAddress'
						,IPR.IPAddress AS 'IDRAC'
						,IPP.Class AS 'IPClass'
	                    ,CAST(0 AS BIT) AS 'IsVDS'
	                    ,A.IDArticolo AS 'TechnorailArticleID'
						,BND.MyDatacenterProjectBundleCode AS 'BundleCode'
						,CAST(0 as BIT) AS 'IsProxmox'
						,CAST(0 as BIT) AS 'HasPleskLicense'
                    FROM MultiOrdine MO
	                    INNER JOIN Ordini O ON MO.IDOrdine = O.IDOrdine
	                    INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo = {ID_ARTICOLO_FIREWALL}
	                    INNER JOIN Articoli A ON I.IDArticolo = A.IDArticolo AND A.IDCategoria = {ID_CAT_SERVERDEDICATI} AND A.IDSottoCategoria = {ID_SUBCAT_FIREWALL}
	                    INNER JOIN ServerDedicatiFirewall SDFW ON I.IDCollegamento = SDFW.IdServerDedicatiFirewall
	                    LEFT OUTER JOIN (SELECT AIP.IDTabServizio, MAX(IPS.IPAddress) IPAddress, CIP.Class 
										 FROM AssegnazioneIP AIP LEFT OUTER JOIN IPAddress IPS ON AIP.IDIPAddress = IPS.IDIPAddress 
											INNER JOIN ClassIP CIP on CIP.ClassIPID = IPS.ClassIPID 
										 WHERE AIP.NomeTabServizio = 'serverdedicatifirewall' AND AIP.FlagPrimario = 1 AND AIP.DataRevoca IS NULL 
										 GROUP BY AIP.IDTabServizio, CIP.Class) IPP ON IPP.IDTabServizio = SDFW.IdServerDedicatiFirewall
	                    LEFT OUTER JOIN (SELECT AIP.IDTabServizio, MAX(IPS.IPAddress) IPAddress 
										 FROM AssegnazioneIP AIP LEFT OUTER JOIN IPAddress IPS ON AIP.IDIPAddress = IPS.IDIPAddress 
										 WHERE AIP.NomeTabServizio = 'serverdedicatifirewall' AND AIP.FlagControlloRemoto = 1 AND AIP.DataRevoca IS NULL 
										 GROUP BY AIP.IDTabServizio) IPR ON IPR.IDTabServizio = SDFW.IdServerDedicatiFirewall
						LEFT OUTER JOIN W_CloudDcs_Bundle_Modules BND ON BND.ModuleID = SDFW.IdServerDedicatiFirewall and BND.ModuleServiceTypeId = {((int)MyDatacenterModuleType.Firewall).ToString()}
                    WHERE MO.IdMultiOrdine = @idMultiOrdine

                    /* BOX STORAGE */
                    UNION
                    SELECT 
	                    O.IDOrdine AS 'OrderID'
	                    ,SDBS.IdServerDedicatiBoxStorage AS 'ServiceID'
	                    ,5 AS 'ServiceType'
						,SDBS.CloudDcsUsername
						,SDBS.IDLogin as 'LoginID'
	                    ,A.DescrizioneArt AS 'ServiceDescription'
	                    ,SDBS.NomeBoxStorage AS 'UserName'
	                    ,SDBS.[Url] AS 'NetworkAddress'
	                    ,NULL AS 'IDRAC'
						,NULL AS 'IPClass'
	                    ,CAST(0 AS BIT) AS 'IsVDS'
	                    ,A.IDArticolo AS 'TechnorailArticleID'
						,NULL AS 'BundleCode'
						,CAST(0 as BIT) AS 'IsProxmox'
 						,CAST(0 as BIT) AS 'HasPleskLicense'
                    FROM MultiOrdine MO
	                    INNER JOIN Ordini O ON MO.IDOrdine = O.IDOrdine
	                    INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo = {ID_ARTICOLO_BOXSTORAGE}
	                    INNER JOIN Articoli A ON I.IDArticolo = A.IDArticolo AND a.IDCategoria = {ID_CAT_BOXSTORAGE} AND a.IDSottoCategoria = {ID_SUBCAT_BOXSTORAGE}
	                    INNER JOIN ServerDedicatiBoxStorage SDBS ON I.IDCollegamento = SDBS.IdServerDedicatiBoxStorage
                    WHERE MO.IdMultiOrdine = @idMultiOrdine
                ) OrderServices";

            #endregion

            var sqlParameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@idMultiordine",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Size = 50,
                    Value = multiOrderID
                },
            };

            var dbResult = dal.ArubaTechnorailContext.Database.SqlQuery<GetOrdersEmailInfoFromMultiOrder_QueryResult>(sql, sqlParameters.ToArray());

            result = dbResult.Select(x => new MyDatacenterOrderDataForNotification()
                {
                    NumberService = x.NumberService,
                    OrderID = x.OrderID,
                    LoginID = x.LoginID,
                    ServiceID = x.ServiceID,
                    ServiceType = x.ServiceType,
                    TechnorailArticleID = x.TechnorailArticleID,
                    ServiceDescription = x.ServiceDescription,
                    NetworkAddress = x.NetworkAddress,
                    IDRAC = x.IDRAC,
                    IPClass = x.IPClass,
                    UserName = x.UserName,
                    IsVDS = x.IsVDS,
                    BundleCode = x.BundleCode,
                    IsProxmox = x.IsProxmox,
                    HasPleskLicense = x.HasPleskLicense,
                    CloudDcsUsername = x.CloudDcsUsername,
                }).ToList();

            result.ForEach(service =>
            {
                //Trying to get commercial product name from ArubaCommSys. If not found, I still use the existing description in Technorail DB
                string productName = readModelInterface.GetProductDescriptionFromTechnorailArticleId(service.TechnorailArticleID);

                if (!string.IsNullOrEmpty(productName))
                {
                    service.ServiceDescription = productName;
                }
            });

            return result;
        }

        #region SWAAS

        public DedicatedServerSwitchDetailsInfo MyDatacenter_UserIsSwitchOwner(int idSwitch, bool checkIdentity, bool checkSwaas)
        {
            var sw = GetDedicatedServerSwitchDetails(idSwitch);

            if (sw == null)
            {
                throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(new string[] { idSwitch.ToString(), MyDatacenterModuleType.Switch.ToString() }).Code);
            }

            if (checkIdentity && sw.LoginID != UserContext.IDLoginTechnorail)
            {
                throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_OWNERMISMATCH.Message);
            }

            if (checkSwaas && !sw.IsSwaas)
            {
                throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_NOTSWAAS.AddPar(new string[] { idSwitch.ToString() }).Message);
            }
            return sw;
        }

        public string GetSwaasUsernameById(int swaasId)
        {
            string result = string.Empty;
            string sql = "SELECT Username FROM ServerDedicatiSwitchSWAAS WHERE IdServerDedicatiSwitch = @swaasId";
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@swaasId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)swaasId ?? SqlInt32.Null
                }
            };

            result = dal.ArubaTechnorailContext.Database.SqlQuery<string>(sql, parameters.ToArray()).FirstOrDefault();

            return result;
        }
        public List<SDNVirtualNetworkResponse> GetSWAASVirtualNetworks(string swaasUsername)
        {
            var result = new List<SDNVirtualNetworkResponse>();
            var allVirtualNetworks = InitSDNInterface().GetVirtualNetworks(swaasUsername);
            result = allVirtualNetworks.Where(x => virtualNetworkStatusesAllowed.Contains(x.Status)).ToList();
            return result;
        }

        public List<SDNVirtualNetworkResponse> GetSWAASVirtualNetworks(int swaasId)
        {
            var result = new List<SDNVirtualNetworkResponse>();
            string swaasUsername = GetSwaasUsernameById(swaasId);
            result = GetSWAASVirtualNetworks(swaasUsername);
            return result;
        }


        public SDNVirtualNetworkDetailsResponse GetSWAASVirtualNetwork(int idSwitch, string idVirtualNetwork, string swaasUsername)
        {
            SDNVirtualNetworkDetailsResponse result = null;
            var currentNetworks = GetSWAASVirtualNetworks(swaasUsername);
            var vNetwork = currentNetworks.FirstOrDefault(x => x.NetworkId.Equals(idVirtualNetwork));
            if (vNetwork != null)
            {

                var currentSwitch = GetDedicatedServerSwitchDetails(idSwitch);
                if (currentSwitch == null)
                {
                    throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(new string[] { idSwitch.ToString(), MyDatacenterModuleType.Switch.ToString() }).Code);
                }

                result = InitSDNInterface().GetVirtualNetwork(idVirtualNetwork, currentSwitch.SwaasUsername);
            }
            else
            {
                throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS.AddPar(new string[] { idVirtualNetwork, idSwitch.ToString() }).Code);
            }
            return result;
        }

        public SDNVirtualNetworkDetailsResponse GetSWAASVirtualNetwork(string swaasUsername, string networkId)
        {
            var result = InitSDNInterface().GetVirtualNetwork(networkId, swaasUsername);
            //AA camuffare i 3 nuovi stati per il prov
            foreach (var temp_res in result.Resources)
            {
                switch (temp_res.Status)
                {
                    case SDNResourceStatus.ActivationFinalization:
                        temp_res.Status = SDNResourceStatus.Activating;
                        break;
                    case SDNResourceStatus.DeactivationFinalization:
                        temp_res.Status = SDNResourceStatus.Deactivating;
                        break;
                    case SDNResourceStatus.ActivationCanceled:
                        temp_res.Status = SDNResourceStatus.ActivationFailed;
                        break;
                }
            }
            return result;
        }

        public string GetServicePod(int idServerDedicato, MyDatacenterModuleType tipoServizio)
        {
            string serviceTableName = string.Empty;
            string serviceIdName = string.Empty;
            switch (tipoServizio)
            {
                case MyDatacenterModuleType.Firewall:
                    serviceTableName = "serverDedicatiFirewall";
                    serviceIdName = "IdServerDedicatiFirewall";
                    break;
                case MyDatacenterModuleType.Server:
                    serviceTableName = "serverDedicati";
                    serviceIdName = "IdServerdedicato";
                    break;
                default:
                    serviceTableName = "";
                    break;
            }

            string pod = string.Empty;

            string sql = "SELECT TOP 1 SUBSTRING(ServerFarm.Name, 1, 3) + " +
                            "CASE WHEN SUBSTRING(ServerFarm.Name,1,3) = 'IT3'  THEN " +
                                " CASE " +
                                    " WHEN RIGHT(ServerFarm.Name, 3) = 'DCA' THEN 'A' " +
                                    " WHEN RIGHT(ServerFarm.Name, 3) = 'DCB' THEN 'B' " +
                                    " WHEN RIGHT(ServerFarm.Name, 3) = 'DCC' THEN 'C' " +
                                    " ELSE '' END " +
                            "ELSE '' END " +
                            " + '-' + Room + '-' + Row + '-' + cast(Rack as nvarchar) as ResourcePod " +
                            " FROM " + serviceTableName + " AS SD " +
                            " INNER JOIN ServerPosition ON ServerPosition.ServerPositionID = SD.ServerPositionID " +
                            " INNER JOIN Island ON Island.IslandID = SD.IslandID " +
                            " INNER JOIN ServerFarm ON ServerFarm.ServerFarmID = Island.ServerFarmID " +
                            " WHERE SD." + serviceIdName + " = @IdServerDedicato" +
                            " ORDER BY 1 DESC ";

            try
            {
                var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdServerDedicato",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = idServerDedicato
                }
            };

                pod = dal.ArubaTechnorailContext.Database.SqlQuery<string>(sql, parameters.ToArray()).FirstOrDefault();
            }
            catch
            {
                //check if pod start with "it1-","it2-" or "it3[A|B|C]-.." and throw ex if not
            }


            return pod;
        }

        /// <summary>
        /// get dedicate server' switch info and check if server name match the swaas user server
        /// </summary>
        /// <param name="nomeServer"></param>
        /// <param name="idSwitch"></param>
        /// <returns></returns>
        public DTO.MyDatacenterSWAASSwitchInfo GetServerDedicatoSwitchInfo(string nomeServer, int idSwitch, string resourceType)
        {

            DTO.MyDatacenterSWAASSwitchInfo switchInfo = new DTO.MyDatacenterSWAASSwitchInfo();
            MyDatacenterModuleType modtype = (MyDatacenterModuleType)Enum.Parse(typeof(MyDatacenterModuleType), resourceType, true);

            switch (modtype)
            {
                case MyDatacenterModuleType.Firewall:
                    switchInfo.SwitchName = "Not Found";
                    switchInfo.SwitchIP = "Not Found";
                    switchInfo.SwitchPort = "Not Found";
                    break;

                case MyDatacenterModuleType.Server:
            string sql = "SELECT SD.NomeServer as ServiceName, S.IP_Management AS SwitchIP, S.Nome_Switch as SwitchName, CAST (SD.Porta_Switch  AS varchar ) AS SwitchPort " +
                " FROM ServerDedicati AS SD " +
                " INNER JOIN Switch AS S ON S.IDSwitch = SD.IDSwitch " +
                " WHERE SD.NomeServer = @nomeServer";
            try
            {
                var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@nomeServer",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = nomeServer
                }
            };

                switchInfo = dal.ArubaTechnorailContext.Database.SqlQuery<DTO.MyDatacenterSWAASSwitchInfo>(sql, parameters.ToArray()).FirstOrDefault();
                        if (switchInfo == null || string.IsNullOrEmpty(switchInfo.SwitchPort) || string.IsNullOrEmpty(switchInfo.SwitchIP) || string.IsNullOrEmpty(switchInfo.SwitchName))
                {
                    switchInfo = new DTO.MyDatacenterSWAASSwitchInfo();
                    switchInfo.SwitchName = "Not Found";
                    switchInfo.SwitchIP = "Not Found";
                    switchInfo.SwitchPort = "Not Found";

                }
                var switchLogin = GetDedicatedServerSwitchDetails(idSwitch, true).LoginID;
                        //get loginid 'cause we dunno if this is called from frontend or scheduler 
                        //string sqlForLogin = "SELECT TOP 1 IdLogin FROM ServerDedicatiSwitch WHERE IdServerDedicatiSwitch = @IdSwitch";
                        //var parametersForLoginQuery = new List<SqlParameter>()
                        //{
                        //    new SqlParameter()
                        //    {
                        //        ParameterName = "@IdSwitch",
                        //        SqlDbType = System.Data.SqlDbType.BigInt,
                        //        Direction = System.Data.ParameterDirection.Input,
                        //        Value = idSwitch
                        //    }
                        //};
                        //var switchLogin = dal.ArubaTechnorailContext.Database.SqlQuery<int>(sqlForLogin, parametersForLoginQuery.ToArray()).FirstOrDefault();

                        var servers = GetDedicatedServerWithRegion(switchLogin, false);

                        if (servers.FirstOrDefault(x => x.NomeServizio.ToUpper().Trim().Equals(nomeServer.ToUpper().Trim())) == null)
                {
                    //reset because there is no match
                    switchInfo = new DTO.MyDatacenterSWAASSwitchInfo();
                    switchInfo.SwitchName = "Server Not Match";
                    switchInfo.SwitchIP = "Server Not Match";
                    switchInfo.SwitchPort = "Server Not Match";
                }
            }
                    catch (Exception ex)
            {
                //fails in different ways
                        switchInfo.SwitchName += " (" + ex.Message +")";
            }
                    break;
                default:
                    switchInfo.SwitchName = "no module type recognized";
                    break;
            }
            return switchInfo;
        }

        public DTO.MyDatacenterSWAASServiceInfo GetServiceLogin(int idService, MyDatacenterModuleType tipoServizio)
        {
            string viewServiceName = string.Empty;
            switch (tipoServizio)
            {
                case MyDatacenterModuleType.Server:
                    viewServiceName += "w_serverdedicati_mydatacenter_server";
                    break;
                case MyDatacenterModuleType.Firewall:
                    viewServiceName += "w_serverdedicati_mydatacenter_firewall";
                    break;
                default:
                    throw new Exception("SERVICETYPE_NOT_HANDLED");
            }
            string sql = "SELECT TOP 1 idlogin ,nomeServizio FROM " + viewServiceName + " WHERE idcollegamento = @idService ORDER BY 1 DESC";
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@idService",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = idService
                }
            };

            var login = dal.ArubaTechnorailContext.Database.SqlQuery<DTO.MyDatacenterSWAASServiceInfo>(sql, parameters.ToArray()).FirstOrDefault();
            return login;

        }

        #endregion

        #region SWAAS COLLEGAMENTI-RESOURCES
        public List<SDNResourceDetailsResponse> GetSWAASVirtualNetworksResources(int idSwitch)
        {
            var swaasUsername = GetSwaasUsernameById(idSwitch);

            var result = new List<SDNResourceDetailsResponse>();
            var vNetworks = GetSWAASVirtualNetworks(swaasUsername);
            foreach (var vn in vNetworks)
            {
                var vnDetail = InitSDNInterface().GetVirtualNetwork(vn.NetworkId, swaasUsername);
                foreach (var vnResource in vnDetail.Resources)
                {
                    //filter for statuses active | activating | deactivating
                    if (resourcesStatusesAllowed.Contains(vnResource.Status))
                    {
                        var resName = vnResource.ResourceName.Split('_').Last();
                        MyDatacenterModuleType modtype = (MyDatacenterModuleType)Enum.Parse(typeof(MyDatacenterModuleType), vnResource.ResourceType, true);
                        var serviceId = GetServiceIdByServiceName(resName, modtype);
                        if (serviceId.HasValue)
                        {
                            result.Add(new SDNResourceDetailsResponse()
                            {
                                Resource = new SDNResourceDetail()
                                {
                                    ResourceType = vnResource.ResourceType,
                                    CreateDate = vnResource.CreateDate,
                                    CreationUserId = vnResource.CreationUserId,
                                    DeleteDate = vnResource.DeleteDate,
                                    ModuleType = modtype,
                                    NomeServizio = resName,
                                    IdServizio = serviceId.Value,
                                    ResourceName = vnResource.ResourceName,
                                    Operations = vnResource.Operations,// ConvertSDNOperations(vnResource.Operations),
                                    ResourceId = vnResource.ResourceId,
                                    ResourcePod = vnResource.ResourcePod,
                                    Status = EvalueSDNResourceStatus(vnResource.Status, vn.Status),
                                    VlanId = vnResource.VlanId
                                },
                                VirtualNetwork = vn
                            });
                        }
                        else
                        {
                            throw new Exception($"Cannot find service id of {resName}");
                        }
                    }
                }
            }

            return result;
        }

        #endregion

        #region SWAAS UTILITIES

        private List<SDNOperationDetails> ConvertSDNOperations(List<SDNOperationDetails> ops)
        {
            var operations = new List<SDNOperationDetails>();
            foreach (var op in ops)
            {
                operations.Add(new SDNOperationDetails()
                {
                    callbackUrl = op.callbackUrl,
                    createdAt = op.createdAt,
                    id = op.id,
                    responseErrorCode = op.responseErrorCode,
                    responseErrorMessage = op.responseErrorMessage
                 ,
                    status = op.status,
                    type = op.type
                });
            }
            return operations;
        }

        private SDNResourceStatus EvalueSDNResourceStatus(SDNResourceStatus resStatus, SDNVirtualNetworkStatus vNetworkStatus)
        {
            var status = resStatus;
            //in few cases resource inherit virtual network status
            switch (vNetworkStatus)
            {
                case SDNVirtualNetworkStatus.Suspending:
                    status = SDNResourceStatus.Suspending;
                    break;
                case SDNVirtualNetworkStatus.Suspended:
                    status = SDNResourceStatus.Suspended;
                    break;
                case SDNVirtualNetworkStatus.Desuspending:
                    status = SDNResourceStatus.Desuspending;
                    break;
            }

            switch (resStatus)
            {
                case SDNResourceStatus.ActivationFinalization:
                    status = SDNResourceStatus.Activating;
                    break;
                case SDNResourceStatus.DeactivationFinalization:
                    status = SDNResourceStatus.Deactivating;
                    break;
                case SDNResourceStatus.ActivationCanceled:
                    status = SDNResourceStatus.ActivationFailed;
                    break;
            }

            return status;
        }

        private SDNInterface InitSDNInterface()
        {


            if (string.IsNullOrEmpty(keyCloakApiUrlBase) ||
                    string.IsNullOrEmpty(keyCloakClientId) ||
                    string.IsNullOrEmpty(keyCloakClientSecret) ||
                    string.IsNullOrEmpty(SDNApiUrlBase))
            {
                throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_MISSINGCONFIGURATION.Message);
            }
            var keycloak_access_token = new SDNWithKeyClockInterfaceReadModel(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret).GetToken();
            SDNInterface sdn = new SDNInterface(SDNApiUrlBase, keycloak_access_token, SDN_REFERRER_CONTEXT);
            return sdn;
        }

        public List<DedicatedServerWithRegionResponse> GetDedicatedServerWithRegion(int idlogin = 0, bool useNomeCustom = true)
        {
            string partial_query = useNomeCustom ? " COALESCE ( NULLIF( nomeservercustom,'' ) , NomeServer ) " : " NomeServer ";
            List<DedicatedServerWithRegionResponse> result = new List<DedicatedServerWithRegionResponse>();
            string sql = "SELECT IdServerDedicato AS IdServizio,  " + partial_query + " AS NomeServizioCustom, UPPER(SUBSTRING(ServerFarm.Name,1,3)) AS Region,1 AS TipoServizio , NomeServer AS NomeServizio " +
                "  FROM ServerDedicati " +
                " INNER JOIN ServerPosition ON ServerPosition.ServerPositionID = serverdedicati.ServerPositionID " +
                " INNER JOIN Island ON Island.IslandID = serverdedicati.IslandID " +
                " INNER JOIN ServerFarm ON ServerFarm.ServerFarmID = Island.ServerFarmID " +
                " WHERE idlogin = @IdLogin AND ServerAttivo = 1";

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value =(int) idlogin> 0? idlogin : UserContext.IDLoginTechnorail
                }
            };
            result = dal.ArubaTechnorailContext.Database.SqlQuery<DedicatedServerWithRegionResponse>(sql, parameters.ToArray()).ToList();
            return result;
        }

        public List<DedicatedServerWithRegionResponse> GetFirewallWithRegion(int idlogin = 0, bool useNomeCustom = true)
        {
            string partial_query = useNomeCustom ? " COALESCE ( NULLIF( nomeFirewallCustom,'' ) , NomeFirewall ) " : " NomeFirewall ";
            List<DedicatedServerWithRegionResponse> result = new List<DedicatedServerWithRegionResponse>();
            string sql = "SELECT IdServerDedicatifirewall AS IdServizio,  " + partial_query + " AS NomeServizioCustom, UPPER(SUBSTRING(ServerFarm.Name,1,3)) AS Region, 3 AS TipoServizio , NomeFirewall AS NomeServizio " +
                "  FROM ServerDedicatiFirewall AS SDF" +
                " INNER JOIN ServerPosition SP ON SP.ServerPositionID = SDF.ServerPositionID " +
                " INNER JOIN Island ON Island.IslandID = SDF.IslandID " +
                " INNER JOIN ServerFarm ON ServerFarm.ServerFarmID = Island.ServerFarmID " +
                " INNER join FirewallArticlesAvailableForSWAAS as FAAF ON FAAF.IdArticoloFirewall = SDF.IdArticolo " +
                " AND FAAF.ModeSetting = SDF.ModeSetting " +
                " WHERE  FAAF.[Enabled] = 1 AND idlogin = @IdLogin AND Attivo = 1";

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value =(int) idlogin> 0? idlogin : UserContext.IDLoginTechnorail
                }
            };
            result = dal.ArubaTechnorailContext.Database.SqlQuery<DedicatedServerWithRegionResponse>(sql, parameters.ToArray()).ToList();
            return result;
        }

        #endregion

        public MyDatacenterOrderDataForUpgradeNotification GetMyDatacenterOrderDataForUpgradeNotification(int orderID)
        {
            MyDatacenterOrderDataForUpgradeNotification result = new MyDatacenterOrderDataForUpgradeNotification();
            var readModelInterface = new COMM_ReadModelInterface(UserContext);

            #region DatabaseQuery

            string sql = $@"
                    /* SERVER DEDICATI */
                    SELECT
                        SD.IDServerDedicato AS 'ServiceID'
                        ,1 AS 'ServiceType'
                        ,COALESCE(SD.NomeServer,SD.NomeServerCustom) AS 'ServiceName'
                        ,L.Login
                        ,A.Email
                        ,A.Nome
                        ,A.CognomeRs
                        ,ADA.CommLanguage
                        ,MO.IDMultiordine
                    FROM Ordini O
                        INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo in ({ID_ARTICOLI_SERVER})
                        INNER JOIN ServerDedicati SD ON I.IDCollegamento = SD.IDServerDedicato
                        INNER JOIN Login L on L.IdLogin = SD.IdLogin
                        INNER JOIN Anagrafica A on A.IDAnagrafica = L.IDAnagrafica
                        LEFT OUTER JOIN Multiordine MO ON O.IDOrdine = MO.IDOrdine
                        LEFT OUTER JOIN AnagraficaDatiAggiuntivi ADA ON A.IDAnagrafica = ADA.IDAnagrafica
                    WHERE O.IDOrdine = @idOrdine
                    /* HOUSING */
                    UNION
                    SELECT 
                       H.IDHousing AS 'ServiceID'
                        ,99 AS 'ServiceType'
                        ,H.NomeServer AS 'ServiceName'
                        ,L.Login
                        ,A.Email
                        ,A.Nome
                        ,A.CognomeRs
                        ,ADA.CommLanguage
                        ,MO.IDMultiordine
                    FROM Ordini O
                        INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo = {ID_ARTICOLO_HOUSING}
                        INNER JOIN Housing H ON I.IDCollegamento = H.IDHousing
                        INNER JOIN Login L on L.IdLogin = H.IdLogin 
                        INNER JOIN Anagrafica A on A.IDAnagrafica = L.IDAnagrafica
                        LEFT OUTER JOIN Multiordine MO ON O.IDOrdine = MO.IDOrdine
                        LEFT OUTER JOIN AnagraficaDatiAggiuntivi ADA ON A.IDAnagrafica = ADA.IDAnagrafica
                    WHERE O.IDOrdine = @idOrdine
                    /* SWITCH */
                    UNION
                    SELECT
                        SDSW.IdServerDedicatiSwitch AS 'ServiceID'
                        ,2 AS 'ServiceType'
                        ,COALESCE(SDSW.NomeSwitchCustom,SDSW.NomeSwitch) AS 'ServiceName'
                        ,L.Login
                        ,A.Email
                        ,A.Nome
                        ,A.CognomeRs
                        ,ADA.CommLanguage
                        ,MO.IDMultiordine
                    FROM Ordini O
                        INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo = {ID_ARTICOLO_SWITCH}
                        INNER JOIN ServerDedicatiSwitch SDSW ON I.IDCollegamento = SDSW.IdServerDedicatiSwitch
                        INNER JOIN Login L on L.IdLogin = SDSW.IdLogin
                        INNER JOIN Anagrafica A on A.IDAnagrafica = L.IDAnagrafica
                        LEFT OUTER JOIN Multiordine MO ON O.IDOrdine = MO.IDOrdine
                        LEFT OUTER JOIN AnagraficaDatiAggiuntivi ADA ON A.IDAnagrafica = ADA.IDAnagrafica
                    WHERE O.IDOrdine = @idOrdine
                    /* FIREWALL */
                    UNION
                    SELECT
                        SDFW.IdServerDedicatiFirewall AS 'ServiceID'
                        ,3 AS 'ServiceType'
                        ,COALESCE(SDFW.NomeFirewallCustom,SDFW.NomeFirewall) AS 'ServiceName'    
                        ,L.Login
                        ,A.Email
                        ,A.Nome
                        ,A.CognomeRs
                        ,ADA.CommLanguage
                        ,MO.IDMultiordine
                    FROM Ordini O
                        INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo = {ID_ARTICOLO_FIREWALL}
                        INNER JOIN ServerDedicatiFirewall SDFW ON I.IDCollegamento = SDFW.IdServerDedicatiFirewall
                        INNER JOIN Login L on L.IdLogin = SDFW.IdLogin
                        INNER JOIN Anagrafica A on A.IDAnagrafica = L.IDAnagrafica
                        LEFT OUTER JOIN Multiordine MO ON O.IDOrdine = MO.IDOrdine
                        LEFT OUTER JOIN AnagraficaDatiAggiuntivi ADA ON A.IDAnagrafica = ADA.IDAnagrafica
                    WHERE O.IDOrdine = @idOrdine
                    /* CLOUD BACKUP */
                    UNION
                    SELECT
                        SDCB.IdServerDedicatiCloudBackup AS 'ServiceID'
                        ,4 AS 'ServiceType'
                        ,COALESCE(SDCB.NomeCloudBackupCustom,SDCB.NomeCloudBackup) AS 'ServiceName'
                        ,L.Login
                        ,A.Email
                        ,A.Nome
                        ,A.CognomeRs
                        ,ADA.CommLanguage
                        ,MO.IDMultiordine
                    FROM Ordini O
                        INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo = {ID_ARTICOLO_CLOUDBACKUP}
                        INNER JOIN ServerDedicatiCloudBackup SDCB ON I.IDCollegamento = SDCB.IdServerDedicatiCloudBackup
                        INNER JOIN Login L on L.IdLogin = SDCB.IdLogin
                        INNER JOIN Anagrafica A on A.IDAnagrafica = L.IDAnagrafica
                        LEFT OUTER JOIN Multiordine MO ON O.IDOrdine = MO.IDOrdine
                        LEFT OUTER JOIN AnagraficaDatiAggiuntivi ADA ON A.IDAnagrafica = ADA.IDAnagrafica
                    WHERE O.IDOrdine = @idOrdine
                    /* BOX STORAGE */
                    UNION
                    SELECT
                        SDBS.IdServerDedicatiBoxStorage AS 'ServiceID'
                        ,5 AS 'ServiceType'
                        ,COALESCE(SDBS.NomeBoxStorageCustom,SDBS.NomeBoxStorage) AS 'ServiceName'
                        ,L.Login
                        ,A.Email
                        ,A.Nome
                        ,A.CognomeRs
                        ,ADA.CommLanguage
                        ,MO.IDMultiordine
                    FROM Ordini O
                        INNER JOIN Items I ON I.IDOrdine = O.IDOrdine AND O.IDArticolo = {ID_ARTICOLO_BOXSTORAGE}
                        INNER JOIN ServerDedicatiBoxStorage SDBS ON I.IDCollegamento = SDBS.IdServerDedicatiBoxStorage
                        INNER JOIN Login L on L.IdLogin = SDBS.IdLogin
                        INNER JOIN Anagrafica A on A.IDAnagrafica = L.IDAnagrafica
                        LEFT OUTER JOIN Multiordine MO ON O.IDOrdine = MO.IDOrdine
                        LEFT OUTER JOIN AnagraficaDatiAggiuntivi ADA ON A.IDAnagrafica = ADA.IDAnagrafica
                    WHERE O.IDOrdine = @idOrdine";

            #endregion

            var sqlParameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@idOrdine",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Size = 50,
                    Value = orderID
                },
            };

            result = dal.ArubaTechnorailContext.Database.SqlQuery<GetMyDatacenterOrderDataForUpgradeNotification_QueryResult>(sql, sqlParameters.ToArray())
                .Select(x => new MyDatacenterOrderDataForUpgradeNotification()
                {
                    ServiceID = x.ServiceID,
                    ServiceType = x.ServiceType,
                    ServiceName = x.ServiceName,
                    Login = x.Login,
                    Email = x.Email,
                    FirstName = x.Nome,
                    BusinessName = x.CognomeRs,
                    CommLanguage = x.CommLanguage,
                    MultiorderID = x.IDMultiordine
                }).FirstOrDefault();

            return result;
        }

        public MyDatacenterOrderDataForServiceOfflineNotification GetMyDatacenterOrderDataForServiceOfflineNotification(int serviceID, DTO.Enums.MyDatacenterModuleType moduleType)
        {
            MyDatacenterOrderDataForServiceOfflineNotification result = new MyDatacenterOrderDataForServiceOfflineNotification();
            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            string strTabCollegamento = "ServerDedicati";
            string fieldName = "NomeServer";
            string fieldNameCustom = "NomeServerCustom";
            string fieldID = "IDServerDedicato";
            string condTabCollegamento = "";
            string selName = $"TBL.{fieldName}";

            string condArticle = "";

            //var per dynamic query:
            switch (moduleType)
            {
                case DTO.Enums.MyDatacenterModuleType.Server:
                    condTabCollegamento = "IS NULL";
                    condArticle = "AND O.IDArticolo IN (35,375)";
                    break;

                case DTO.Enums.MyDatacenterModuleType.Housing:
                    strTabCollegamento = "Housing";
                    condTabCollegamento = "IS NULL";
                    fieldName = "NomeServer";
                    selName = fieldName;
                    fieldID = "IDHousing";
                    condArticle = "AND O.IDArticolo = 374";

                    break;

                case DTO.Enums.MyDatacenterModuleType.Switch:
                    strTabCollegamento = "ServerDedicatiSwitch";
                    condTabCollegamento = $"= '{strTabCollegamento.ToLower()}'";
                    fieldName = "NomeSwitch";
                    fieldNameCustom = "NomeSwitchCustom";
                    fieldID = "IDServerDedicatiSwitch";
                    selName = $"COALESCE(TBL.{fieldNameCustom}, TBL.{fieldName})";
                    break;

                case DTO.Enums.MyDatacenterModuleType.Firewall:
                    strTabCollegamento = "ServerDedicatiFirewall";
                    condTabCollegamento = $"= '{strTabCollegamento.ToLower()}'";
                    fieldName = "NomeFirewall";
                    fieldNameCustom = "NomeFirewallCustom";
                    fieldID = "IDServerDedicatiFirewall";
                    selName = $"COALESCE(TBL.{fieldNameCustom}, TBL.{fieldName})";
                    break;

                case DTO.Enums.MyDatacenterModuleType.CloudBackup:
                    strTabCollegamento = "ServerDedicatiCloudBackup";
                    condTabCollegamento = $"= '{strTabCollegamento.ToLower()}'";
                    fieldName = "NomeCloudBackup";
                    fieldNameCustom = "NomeCloudBackupCustom";
                    fieldID = "IDServerDedicatiCloudBackup";
                    selName = $"COALESCE(TBL.{fieldNameCustom}, TBL.{fieldName})";
                    break;

                case DTO.Enums.MyDatacenterModuleType.BoxStorage:
                    strTabCollegamento = "ServerDedicatiBoxStorage";
                    condTabCollegamento = $"= '{strTabCollegamento.ToLower()}'";
                    fieldName = "NomeBoxStorage";
                    fieldNameCustom = "NomeBoxStorageCustom";
                    fieldID = "IDServerDedicatiBoxStorage";
                    selName = $"COALESCE(TBL.{fieldNameCustom}, TBL.{fieldName})";
                    break;
            }

            #region DatabaseQuery

            string sql = $@"SELECT TOP 1 
                                TBL.{fieldID} AS 'ServiceID',
                                TBL.DataScadenza,
                                '{moduleType}' AS 'ServiceType',
	                            {selName} AS 'ServiceName',
	                            I.IDOrdine AS 'OrderID',
	                            A.Email,
	                            A.Nome,
	                            A.CognomeRs,
                                L.Login,
                                MO.IDMultiordine AS 'MultiOrderID',
                                ADA.CommLanguage
                            FROM {strTabCollegamento} TBL
	                            INNER JOIN Items I ON I.IDCollegamento = TBL.{fieldID} AND I.NomeTabCollegamento {condTabCollegamento}
                                INNER JOIN Ordini O ON O.IDOrdine = I.IDOrdine
                                LEFT JOIN Multiordine MO ON MO.IDOrdine = O.IDOrdine
	                            LEFT JOIN Login L ON TBL.IdLogin = L.IDLogin
	                            LEFT JOIN Anagrafica A ON A.IDAnagrafica = L.IDAnagrafica
                                LEFT JOIN AnagraficaDatiAggiuntivi ADA ON A.IDAnagrafica = ADA.IDAnagrafica
                            WHERE TBL.{fieldID} = @idCollegamento
                                {condArticle}
                                AND I.FlagEvaso = 1
                                AND O.Annullato = 0
                            ORDER BY O.DataOrdine DESC";

            #endregion

            var sqlParameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@idCollegamento",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = serviceID
                },
            };

            result = dal.ArubaTechnorailContext.Database.SqlQuery<GetMyDatacenterOrderDataForServiceOfflineNotification_QueryResult>(sql, sqlParameters.ToArray())
                .Select(x => new MyDatacenterOrderDataForServiceOfflineNotification()
                {
                    ServiceID = x.ServiceID,

                    ServiceType = (MyDatacenterModuleType)Enum.Parse(typeof(MyDatacenterModuleType), x.ServiceType),
                    DataScadenza = x.DataScadenza,
                    ServiceName = x.ServiceName,
                    Login = x.Login,
                    Email = x.Email,
                    FirstName = x.Nome,
                    BusinessName = x.CognomeRs,
                    MultiOrderID = x.MultiOrderID.TrimEnd(),
                    OrderID = x.OrderID,
                    CommLanguage = x.CommLanguage
                }).FirstOrDefault();

            return result;
        }
        
        /*
        public bool CheckPendingUpgrade(int serviceID, MyDatacenterModuleType serviceType)
        {
            bool hasPendingUpgrade = false;

            try
            {

                switch (serviceType)
                {
                    case MyDatacenterModuleType.Housing:
                    case MyDatacenterModuleType.CloudBackup:
                    case MyDatacenterModuleType.Switch:
                        hasPendingUpgrade = GetPendingUpgradeByServiceId(serviceID, serviceType);
                        break;
                }
            }
            catch
            {
                hasPendingUpgrade = false;
            }

            return hasPendingUpgrade;
        }*/

        private bool GetPendingUpgradeByServiceId(int serviceID, MyDatacenterModuleType serviceType)
        {
            int idArticolo = 0;
            string provisioningCloudBackup = "";

            switch (serviceType)
            {
                case MyDatacenterModuleType.Housing:
                    idArticolo = 374;
                    break;
                case MyDatacenterModuleType.CloudBackup:
                    idArticolo = 6194;
                    provisioningCloudBackup = @"OR EXISTS(SELECT 1 
                                                       FROM ServerDedicatiCloudBackup_MyDCProvisioning 
                                                       WHERE IdServerDedicatiCloudBackup = @serviceID
                                                            and TipoProvisioning = 1
                                                            and Processato = 0)";
                    break;
                case MyDatacenterModuleType.Switch:
                    idArticolo = 6192;
                    break;
                case MyDatacenterModuleType.Firewall:
                    idArticolo = 6193;
                    break;
            }

            #region query
            var sql = $@"SELECT 
                            CAST (CASE WHEN count(*) > 0 {provisioningCloudBackup} THEN 1 ELSE 0 END AS BIT) AS HasUnevadedItems
                         FROM ordini
                         INNER JOIN items ON items.idordine=ordini.idordine
                         WHERE ordini.IDArticolo = @articleID
                            AND items.IDCollegamento = @serviceID
                            AND ordini.Annullato = 0
                            AND items.FlagEvaso = 0";
            #endregion

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@serviceID",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceID ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@articleID",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)idArticolo ?? SqlInt32.Null
                }
            };
            #endregion

            bool result;

            try
            {
                result = dal.ArubaTechnorailContext.Database.SqlQuery<bool>(sql, parameters.ToArray()).FirstOrDefault();
            }
            catch
            {
                result = false;
            }

            return result;
        }

        public decimal CalculateServicePrice(int serviceID, MyDatacenterModuleType serviceType, int duration)
        {
            decimal totalPrice;

            var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {

                switch (serviceType)
                {
                    case MyDatacenterModuleType.Server:
                        var dedicatedServerInfo = readModelInterface.GetDedicatedServerDetails(serviceID);

                        totalPrice = readModelInterface.CalculateServicePrice(dedicatedServerInfo, serviceType, duration);

                        break;
                    case MyDatacenterModuleType.Housing:
                        var housingServerInfo = readModelInterface.GetHousingDetails(serviceID);

                        totalPrice = readModelInterface.CalculateServicePrice(housingServerInfo, serviceType, duration);

                        break;
                    case MyDatacenterModuleType.Firewall:
                        var firewallInfo = readModelInterface.GetCloudDcsFirewallDetails(serviceID);

                        totalPrice = firewallInfo.MonthlyUnitPrice;
                        break;
                    default:
                        totalPrice = readModelInterface.GetArticlePriceByServiceId(serviceID, serviceType, duration);
                        break;
                }
            }
            catch
            {
                totalPrice = new decimal(0.00);
            }

            return Math.Round(totalPrice, 2);
        }

        public decimal CalculateServicePrice(ServerBaseInfo serverBaseInfo, MyDatacenterModuleType moduleType, int duration)
        {
            var readModelInterface = new Aruba.Interfaces.ReadModel.COMM_ReadModelInterface(UserContext);
            var totalPrice = new decimal(0.00);
            int serviceType = 0;

            List<ServerDetailsInfoElement> attributeList = new List<ServerDetailsInfoElement>();
            List<ServerDetailsInfoElement> serverDetailsElements = new List<ServerDetailsInfoElement>();

            switch (moduleType)
            {
                case MyDatacenterModuleType.Housing:
                    attributeList = ((HousingDetailsInfo)serverBaseInfo).Attributes;
                    serviceType = (int)ServiceTypes.Housing;
                    break;
                case MyDatacenterModuleType.Server:
                    attributeList = ((DedicatedServerDetailsInfo)serverBaseInfo).Attributes;
                    serviceType = (int)ServiceTypes.DedicatedServer;
                    break;
            }

            serverDetailsElements = attributeList.Select(det => new ServerDetailsInfoElement
                                                            {
                                                                ArticleId = det.ArticleId,
                                                                ProductId = det.ProductId,
                                                                ProductCode = det.ProductCode,
                                                                ProductCategoryCode = det.ProductCategoryCode,
                                                                ParentCategoryCode = det.ParentCategoryCode,
                                                                ParentCategoryCodes = det.ParentCategoryCodes,
                                                                Price = det.Price,
                                                                UnitPrice = det.UnitPrice,
                                                                FuturePrice = det.FuturePrice,
                                                                VatRate = det.VatRate,
                                                                Quantity = det.Quantity,
                                                                SumQuantity = det.SumQuantity,
                                                                Duration = det.Duration,
                                                                DescriptionArt = det.DescriptionArt,
                                                                DescriptionFullArt = det.DescriptionFullArt,
                                                                ServerExpiration = det.ServerExpiration,
                                                                ProductCategoryId = det.ProductCategoryId,
                                                                IsUpgrade = det.IsUpgrade,
                                                                IsRenew = det.IsRenew,
                                                                ProductFeatures = det.ProductFeatures,
                                                                RealArticleId = det.RealArticleId,
                                                                ArticleType = det.ArticleType,
                                                                ProductSubCategoryId = det.ProductCategoryId,
                                                                OrderId = det.OrderId,
                                                                UpgradeBlocked = det.UpgradeBlocked
                                                            }).ToList<ServerDetailsInfoElement>();

            if (serverDetailsElements == null || serverDetailsElements.Count == 0 || serviceType == 0)
            {
                return totalPrice;
            }

            try
            {
                var mappingResult = readModelInterface.MapOrderToDedicatedServerOrderRenewAsIs(serverBaseInfo.OwnerIDAnagrafica.Value, duration, serverDetailsElements, serviceType);
                var dedicatedServerOrder = mappingResult.DedicatedServerOrder;

                dedicatedServerOrder.ServerName = serverBaseInfo.Name;
                dedicatedServerOrder.ServerID = serverBaseInfo.LinkID;

                var oneTimeArticleIDs = serverDetailsElements.Where(item => item.Duration == 0).Select(item => item.ArticleId).ToList();
                if (oneTimeArticleIDs.Count > 0)
                {
                    dedicatedServerOrder.ListOfProducts[0].Articles.ListOfArticles.RemoveAll(item => oneTimeArticleIDs.Contains(item.ProductID));
                }

                string priceListCode = null;
                if (serverBaseInfo != null && !string.IsNullOrEmpty(serverBaseInfo.PriceListCode))
                {
                    priceListCode = serverBaseInfo.PriceListCode;
                }

                var internalOrder = new Business.DTO.CustomerOrderInternal(mappingResult);

                var catalogServerDetailsProduct = serverDetailsElements.Where(sd => !sd.FuturePrice.HasValue && !string.IsNullOrWhiteSpace(sd.ProductCode)).ToList();

                if (catalogServerDetailsProduct.Any())
                {
                    var postOrderPriceModifier = PostOrderPriceModifier(internalOrder, readModelInterface, mappingResult, catalogServerDetailsProduct, priceListCode);
                    if (postOrderPriceModifier != null)
                    {
                        dedicatedServerOrder.AdditionalCost = postOrderPriceModifier.AdditionalCosts;
                        dedicatedServerOrder.AdditionalCostDuration = postOrderPriceModifier.AdditionalCostDuration;
                    }
                }

                totalPrice = dedicatedServerOrder.ListOfProducts.FirstOrDefault().Articles.ListOfArticles.Sum(a => a.FuturePrice.HasValue ?
                                                                                                                        (((a.FuturePrice ?? 0) / a.Duration) * a.Quantity) :
                                                                                                                        (a.Prices.FirstOrDefault().Value * a.Quantity)
                                                                                                              );
            }
            catch
            {
                totalPrice = new decimal(0.00);

                serverDetailsElements.Where(a => a.Duration > 0)
                                 .ToList()
                                 .ForEach(a =>
                                 {
                                     if (!a.FuturePrice.HasValue)
                                     {
                                         totalPrice += (a.UnitPrice ?? 0) * a.Quantity;
                                     }
                                     else
                                     {
                                         totalPrice += ((a.FuturePrice ?? 0) / a.Duration) * a.Quantity;
                                     }
                                 });
            }

            return Math.Round(totalPrice, 2, MidpointRounding.AwayFromZero);
        }

        private decimal GetArticlePriceByServiceId(int serviceID, MyDatacenterModuleType serviceType, int duration)
        {
            string serviceSuffix = serviceType.ToString();

            string tabServizio = (serviceType == MyDatacenterModuleType.Server || serviceType == MyDatacenterModuleType.Housing ? serviceType.ToString() : $"ServerDedicati{serviceSuffix}");

            #region query
            var sql = $@"SELECT 
                            SUM(ISNULL(I.CostoFuturo/I.Durata,ISNULL(A.prezzoNoleggio, 0.00))) prezzoNoleggio
                        FROM ServerScheda SS
                        INNER JOIN articoli A on A.idarticolo = SS.idarticolo
                        INNER JOIN items I on I.iditems= SS.idItems
                        WHERE I.Durata > 0 and SS.IdServizio = @serviceID and SS.TabServizio = '{tabServizio}'";
            #endregion

            #region parameters
            var parameters = new List<SqlParameter>()
                        {
                new SqlParameter()
                {
                    ParameterName = "@serviceID",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceID ?? SqlInt32.Null
                        }
            };
            #endregion

            decimal result;

            try
            {
                result = dal.ArubaTechnorailContext.Database.SqlQuery<decimal>(sql, parameters.ToArray()).FirstOrDefault();
            }
            catch
            {
                result = new decimal(0.0);
            }

            return result * duration;
        }

        #region TuxCare
        public TuxCareOrderStatus GetTuxCareOrderStatus(int serviceId, int articleId, DateTime dataCoda)
        {
            List<TuxCareOrderStatus> result;
        

            #region Sql

            var sql = $@"SELECT 
	                        ISNULL(O.IDOrdine, 0) as idOrdine,
	                        ISNULL(I.IDPagamento, 0) as pagato,
	                        ISNULL(I.FlagEvaso, 0) as evaso
                        FROM ordini O
                        inner join items I on I.IDOrdine = O.IDOrdine
                        inner join ServerDedicati SD on SD.IDServerDedicato = I.IDCollegamento
                        WHERE SD.IDServerDedicato = @Server 
	                        and I.IDArticolo = @Articolo 
	                        and I.Rinnovo = 0
	                        and O.IDArticolo = {ID_ARTICOLO_SERVERDEDICATI}
                            and DATEADD(hh, DATEDIFF(hh, GETDATE(), GETUTCDATE()), O.DataOrdine) >= @DataCoda";

            #endregion

            #region Params
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@Server",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@Articolo",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)articleId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@DataCoda",
                    SqlDbType = System.Data.SqlDbType.DateTime,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)dataCoda ?? SqlDateTime.Null
                }
            };
            #endregion

            result = dal.ArubaTechnorailContext.Database.SqlQuery<TuxCareOrderStatus>(sql, parameters.ToArray()).ToList();

            if (result.Count == 0) { return new TuxCareOrderStatus(); }

            return result.FirstOrDefault();

        }
        public int UpdateTuxCareQueue(int queueId, string message, int queueStatus)
        {
            #region Sql
            var sql = @"UPDATE LicenzeTuxCareCoda 
                            SET Stato = @Stato
                            , DataPresaInCarico = GETUTCDATE()
                            , Errore = @Errore";

            if ((TuxCareOperationStatus)queueStatus == TuxCareOperationStatus.Done)
            {
                sql += ", DataFineElaborazione = GETUTCDATE()";
            }

            sql += " WHERE IdCoda = @IDcoda";
            #endregion

            #region Params
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@Stato",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (int)queueStatus
                },
                new SqlParameter()
                {
                    ParameterName = "@Errore",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)message ?? DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@IDcoda",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)queueId ?? SqlInt32.Null
                }
            };
            #endregion

            return dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());
        }
        public int DeleteTuxCareLicense(int serviceId, int articleId)
        {
            #region Sql
            var sql = $@"DELETE FROM serverscheda 
                        WHERE IDServizio = @IdServizio
                              and TabServizio = '{SERVER_TABSERVIZIO}'
                              and IDArticolo = @IdArticolo";
            #endregion

            #region Params
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdServizio",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@IdArticolo",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)articleId ?? SqlInt32.Null
                }
            };
            #endregion

            return dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());
        }
        #endregion

		#region Bundles
        public bool ProjectBundleExists(string bundleCode)
        {
            var readModelInterface = new COMM_ReadModelInterface(UserContext);

            var sql = @"
                SELECT COUNT(*)
                FROM MyDatacenterProjectBundles 
                WHERE MyDatacenterProjectBundleCode = @BundleCode";

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@BundleCode",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = bundleCode.Trim()
                }
            };

            int bundleFound = dal.ArubaTechnorailContext.Database.SqlQuery<int>(sql, parameters.ToArray()).FirstOrDefault();

            return bundleFound == 1;
        }
        /*
        public PaginatedResult<CloudDCSBundle> GetCloudDCSBundles(string bundleCode = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? pageNum = null) {
            var retBundles = new List<CloudDCSBundle>();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var readModelInterface = new COMM_ReadModelInterface(UserContext);

            var sql = @"if @PageNum is null set @PageNum = 1
                        if @PageSize is null set @PageSize = 25

                        DECLARE @FromIdx int = ((@PageNum - 1) * @PageSize) + 1
                        DECLARE @ToIdx int = ((@PageNum) * @PageSize)

                        SELECT ROW_NUMBER() OVER (
		                        order by 
			                        case when (@SortMode = 'ASC' and @SortBy = 'Id') then PB.MyDatacenterProjectBundleId end ASC,
			                        case when (@SortMode = 'DESC' and @SortBy = 'Id') then PB.MyDatacenterProjectBundleId end DESC,

			                        case when (@SortMode = 'ASC' and @SortBy = 'Code') then PB.MyDatacenterProjectBundleCode end ASC,
			                        case when (@SortMode = 'DESC' and @SortBy = 'Code') then PB.MyDatacenterProjectBundleCode end DESC,
                        ) RankIdx, PB.* 
                        INTO #PagedBundle 
                        FROM MyDatacenterProjectBundles PB
                        WHERE @BundleCode IS NULL 
                              OR MyDatacenterProjectBundleCode = @BundleCode

                        SELECT @TotRec = count(*) FROM #PagedBundle

                        SELECT RankIdx, MyDatacenterProjectBundleId, MyDatacenterProjectBundleCode, ISNULL(MyDatacenterProjectBundleDescription,'')
                        FROM #PagedBundle
                        WHERE RankIdx >= @FromIdx
                              AND RankIdx <= @ToIdx";

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@BundleCode",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(bundleCode) ? (object)(bundleCode.Trim()) : DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@SortBy",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(sortBy) ? (object)sortBy : DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@SortMode",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = !string.IsNullOrWhiteSpace(sortMode) ? (object)sortMode : DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@PageSize",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)pageSize ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@PageNum",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)pageNum ?? SqlInt32.Null
                },
                new SqlParameter("@TotRec",totRec)
                {
                    ParameterName = "@TotRec",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = totRec
                }
            };

            var bundles = dal.ArubaTechnorailContext.Database.SqlQuery<GetCloudDCSBundles_QueryResult>(sql, parameters.ToArray());
            var resultTotRec = parameters.FirstOrDefault(p => p.ParameterName == "@TotRec");

            foreach (var item in bundles)
            {
                retBundles.Add(new CloudDCSBundle
                {
                    Id = (int)item.MyDatacenterProjectBundleId,
                    BundleCode = item.MyDatacenterProjectBundleCode,
                    BundleDescription = item.MyDatacenterProjectBundleDescription
                });
            }

            return new PaginatedResult<CloudDCSBundle>()
            {
                Items = retBundles,
                PageNum = pageNum ?? 1,
                TotalItems = resultTotRec.Value.ToInt()
            };


        }
        */
        #endregion Bundles

        #region Helpers

        public MyDatacenterServiceCommercialInfo GetMyDatacenterServiceCommercialInfo(int serviceID, MyDatacenterModuleType serviceType)
        {
            MyDatacenterServiceCommercialInfo result = null;
            GetServiceProductInfo_QueryResult productInfo = null;

            productInfo = GetArticleCommercialInfo_fromServerScheda(serviceID, serviceType);


            //If not found in serverScheda, it means the order is still not processed.
            //I try to get the data through the Order Items:
            if (productInfo == null)
            {
                productInfo = GetArticleCommercialInfo_fromOrderItems(serviceID, serviceType);
            }

            if (productInfo != null)
            {
                //Ho trovato l'articolo, procedo a interrogare ArubaCommSys:
                var readModelInterface = new COMM_ReadModelInterface(UserContext);
                var description = readModelInterface.GetProductDescriptionFromTechnorailArticleId(productInfo.TechnorailArticleID);

                result = new MyDatacenterServiceCommercialInfo()
                {
                    ServiceID = productInfo.ServiceID,
                    ServiceType = (MyDatacenterModuleType)productInfo.ServiceType,
                    ServiceName = productInfo.ServiceName,
                    ServiceCustomName = productInfo.ServiceCustomName,
                    ServiceDescription = description,
                    TechnorailArticleID = productInfo.TechnorailArticleID
                };
            }
            else
            {
                result = new MyDatacenterServiceCommercialInfo()
                {
                    ServiceID = serviceID,
                    ServiceType = serviceType,
                    ServiceDescription = GetTableNameFromServiceType(serviceType)
                };
            }

            return result;
        }

        public string GetTableNameFromServiceType(MyDatacenterModuleType serviceType)
        {
            string tableName = "";
            switch (serviceType)
            {
                case MyDatacenterModuleType.Server:
                    tableName = "serverdedicati";
                    break;
                case MyDatacenterModuleType.Switch:
                    tableName = "serverdedicatiswitch";
                    break;
                case MyDatacenterModuleType.Firewall:
                    tableName = "serverdedicatifirewall";
                    break;
                case MyDatacenterModuleType.CloudBackup:
                    tableName = "serverdedicaticloudbakcup";
                    break;
                case MyDatacenterModuleType.BoxStorage:
                    tableName = "serverdedicatiboxstorage";
                    break;
                case MyDatacenterModuleType.Housing:
                    tableName = "housing";
                    break;

            }

            return tableName;
        }

        public int? GetServiceIdByServiceName(string serviceName, MyDatacenterModuleType serviceType)
        {
            string sql = string.Empty;
            int? result = null;

            switch (serviceType)
            {
                case MyDatacenterModuleType.Server:
                    sql = "SELECT IdServerDedicato FROM ServerDedicati WHERE NomeServer = @serviceName";
                    break;
                case MyDatacenterModuleType.Housing:
                    sql = "SELECT IdHousing FROM ServerDedicati WHERE NomeServer = @serviceName";
                    break;
                case MyDatacenterModuleType.Switch:
                    sql = "SELECT IdServerDedicatiSwitch FROM ServerDedicatiSwitch WHERE NomeSwitch = @serviceName";
                    break;
                case MyDatacenterModuleType.Firewall:
                    sql = "SELECT IdServerDedicatiFirewall FROM ServerDedicatiFirewall WHERE NomeFirewall = @serviceName";
                    break;
                case MyDatacenterModuleType.CloudBackup:
                    sql = "SELECT IdServerDedicatiCloudBackup FROM ServerDedicatiCloudBackup WHERE NomeCloudBackup = @serviceName";
                    break;
                case MyDatacenterModuleType.BoxStorage:
                    sql = "SELECT IdServerDedicatiBoxStorage FROM ServerDedicatiBoxStorage WHERE NomeBoxStorage = @serviceName";
                    break;
            }

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@serviceName",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceName ?? string.Empty
                }
            };

            if (!string.IsNullOrEmpty(sql))
            {
                result = dal.ArubaTechnorailContext.Database.SqlQuery<int?>(sql, parameters.ToArray()).FirstOrDefault();
            }
            else
            {
                throw new Exception("Service not supported");
            }

            return result;
        }

        private Helpers.BoxStorage.BoxStorageManager InitBoxStorageManager(string serviceName)
        {
            string endpoint = ConfigurationManager.AppSettings["BoxStorage.Endpoint"];
            string token = ConfigurationManager.AppSettings["BoxStorage.Token"];
            return new Helpers.BoxStorage.BoxStorageManager(endpoint, token, serviceName);
        }

        #region Private functions used by Helpers

        private GetServiceProductInfo_QueryResult GetArticleCommercialInfo_fromServerScheda(int serviceID, MyDatacenterModuleType serviceType)
        {
            GetServiceProductInfo_QueryResult result = null;

            #region sqlQuery

            string sql = $@"
                {SQL_TEMP_SERVICES_TABLE}

                SELECT TMP.ServiceID, TMP.ServiceType, TMP.ServiceName, TMP.ServiceCustomName
                    ,NULL AS 'ServiceDescription'
	                ,SS.IDArticolo AS 'TechnorailArticleID'
                FROM ServerScheda SS
	                INNER JOIN @servicesTable TMP ON SS.IDServizio = TMP.ServiceID AND SS.TabServizio =TMP.TabName
	                INNER JOIN Articoli A ON SS.IDArticolo = A.IDArticolo AND A.IDCategoria=TMP.CatID AND A.IDSottoCategoria = TMP.SubCatID
             ";

            #endregion

            var sqlParameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@serviceID",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = serviceID
                },
                new SqlParameter()
                {
                    ParameterName = "@serviceType",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (int)serviceType
                }
            };

            result = dal.ArubaTechnorailContext.Database.SqlQuery<GetServiceProductInfo_QueryResult>(sql, sqlParameters.ToArray()).FirstOrDefault();

            return result;
        }

        private GetServiceProductInfo_QueryResult GetArticleCommercialInfo_fromOrderItems(int serviceID, MyDatacenterModuleType serviceType)
        {
            GetServiceProductInfo_QueryResult result = null;

            #region sqlQuery

            string sql = $@"
                {SQL_TEMP_SERVICES_TABLE}

                SELECT TMP.ServiceID, TMP.ServiceType, TMP.ServiceName, TMP.ServiceCustomName
	                ,A.IDArticolo AS 'TechnorailArticleID'
                FROM Items I
                    INNER JOIN Ordini O on O.idordine = I.idordine
	                INNER JOIN @servicesTable TMP ON TMP.ServiceID = @serviceID AND TMP.ServiceType = @serviceType
	                INNER JOIN Articoli A ON I.IDArticolo = A.IDArticolo AND A.IDCategoria=TMP.CatID AND A.IDSottoCategoria = TMP.SubCatID
				WHERE I.IDCollegamento = @serviceID 
					AND I.Rinnovo = 0
					AND (EXISTS (Select 1 from fn_SplitString(TMP.OrderArtId, ',') where Item = O.IDArticolo))
            ";

            #endregion

            var sqlParameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@serviceID",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = serviceID
                },
                new SqlParameter()
                {
                    ParameterName = "@serviceType",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (int)serviceType
                }
            };

            result = dal.ArubaTechnorailContext.Database.SqlQuery<GetServiceProductInfo_QueryResult>(sql, sqlParameters.ToArray()).FirstOrDefault();

            return result;
        }

        #endregion

        #endregion Helpers

        #region AutoRenew

        public List<MyDatacenterRenewModuleInfo> GetAutoRenewModulesFromMultiOrder(string multiOrderID)
        {
            List<MyDatacenterRenewModuleInfo> result = new List<MyDatacenterRenewModuleInfo>();

            //var modulesData = dal.ArubaTechnorailContext.USP_MyDatacenter_GetAutoRenewModulesFromMultiOrder(multiOrderID);

            #region query
            var sql = @"-- INIT OF CONSTANTS --
	                    DECLARE @constants TABLE (
		                    NomeTabCollegamento varchar(50),
		                    IDArticolo int,
		                    ModuleType int,
		                    AutoRenewServiceType int
	                    );

	                    INSERT INTO @constants(NomeTabCollegamento,IDArticolo, ModuleType, AutoRenewServiceType)
	                    VALUES 
		                    ('ServerDedicati', 35, 1, 36),
	                        ('ServerDedicati', 375, 1, 36),
		                    ('ServerDedicatiSwitch', 6192, 2, 40),
		                    ('ServerDedicatiFirewall', 6193, 3, 41),
		                    ('ServerDedicatiCloudBackup', 6194, 4, 42),
                            ('ServerDedicatiBoxStorage', 6866, 5, 43),
	                        ('Housing', 374, 99, 37);

	                    -- QUERY --
	                    SELECT DISTINCT 
			                    I.IDCollegamento
			                    ,C.ModuleType
			                    ,CAST(CASE WHEN SAA.[Enabled] IS NULL THEN 0 ELSE SAA.[Enabled] END AS BIT) as AutoRenew
			                    ,SAA.DeviceID
			                    ,(SELECT Min(Durata) FROM Items
				                    WHERE Durata > 0
					                    AND IDOrdine = O.IDOrdine
			                    ) as Durata

	                    FROM dbo.MultiOrdine MO
		                    INNER JOIN Ordini O ON MO.IdOrdine = O.IDOrdine
		                    INNER JOIN Items I ON MO.IdOrdine = I.IDOrdine
	                        INNER JOIN @constants C ON C.IDArticolo = O.IdArticolo  --INNER JOIN @constants C ON COALESCE(I.NomeTabCollegamento,'ServerDedicati') = C.NomeTabCollegamento
		                    LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = I.IDCollegamento AND SAA.ServiceType = C.AutoRenewServiceType
	                    WHERE 
		                    MO.IDMultiordine = @IdMultiordine
		                    AND O.IDArticolo IN (SELECT IDArticolo FROM @constants)";
            #endregion

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdMultiordine",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)multiOrderID ?? DBNull.Value
                }
            };
            #endregion

            var modulesData = dal.ArubaTechnorailContext.Database.SqlQuery<GetAutoRenewModulesFromMultiOrder_QueryResult>(sql, parameters.ToArray()).ToList();

            if (modulesData != null)
            {
                var modules = modulesData.Select(x => new MyDatacenterRenewModuleInfo()
                {
                    AutoRenew = x.AutoRenew.Value,
                    DeviceID = x.DeviceID,
                    ModuleID = x.IDCollegamento.Value,
                    ModuleType = (MyDatacenterModuleType)x.ModuleType.Value,
                    FrequencyDuration = x.Durata
                }).ToList();

                result.AddRange(modules);
            }

            return result;
        }

        public MyDatacenterRenewModuleInfo GetAutoRenewModule(int moduleID, int moduleType)
        {
            MyDatacenterRenewModuleInfo result = null;

            //var module = dal.ArubaTechnorailContext.USP_MyDatacenter_GetAutoRenewModule(moduleID, moduleType).FirstOrDefault();

            #region query
            string sql;

            switch ((DTO.Enums.MyDatacenterAutoRenewModuleType)moduleType)
            {
                case DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer:
                    sql = @"SELECT
			                SD.IDServerDedicato AS 'IDModulo',
			                1 AS 'ModuleType',
			                SD.NomeServer AS 'Nome',
			                SD.NomeServerCustom AS 'NomeCustom',
			                SD.ServerAttivo AS 'Attivo',
			                CAST(CASE WHEN SAA.[Enabled] IS NULL THEN 0 ELSE SAA.[Enabled] END AS BIT) AS 'AutoRenew',
			                SD.FrequenzaAutoRinnovo,
			                SAA.DeviceID
		                FROM ServerDedicati SD
			                LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SD.IDServerDedicato AND SAA.ServiceType = 36
		                WHERE SD.IDServerDedicato = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Switch:
                    sql = @"SELECT
			                SDSW.IdServerDedicatiSwitch AS 'IDModulo',
			                2 AS 'ModuleType',
			                SDSW.NomeSwitch AS 'Nome',
			                SDSW.NomeSwitchCustom AS 'NomeCustom',
			                SDSW.Attivo AS 'Attivo',
			                CAST(CASE WHEN SAA.[Enabled] IS NULL THEN 0 ELSE SAA.[Enabled] END AS BIT) AS 'AutoRenew',
			                SDSW.FrequenzaAutoRinnovo,
			                SAA.DeviceID
		                FROM ServerDedicatiSwitch SDSW
			                LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SDSW.IdServerDedicatiSwitch AND SAA.ServiceType = 40
		                WHERE SDSW.IdServerDedicatiSwitch = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Firewall:
                    sql = @"SELECT
			                SDFW.IdServerDedicatiFirewall AS 'IDModulo',
			                3 AS 'ModuleType',
			                SDFW.NomeFirewall AS 'Nome',
			                SDFW.NomeFirewallCustom AS 'NomeCustom',
			                SDFW.Attivo AS 'Attivo',
			                CAST(CASE WHEN SAA.[Enabled] IS NULL THEN 0 ELSE SAA.[Enabled] END AS BIT) AS 'AutoRenew',
			                SDFW.FrequenzaAutoRinnovo,
			                SAA.DeviceID
		                FROM ServerDedicatiFirewall SDFW
			                LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SDFW.IdServerDedicatiFirewall AND SAA.ServiceType = 41
		                WHERE SDFW.IdServerDedicatiFirewall = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.CloudBackup:
                    sql = @"SELECT
			                SDCB.IdServerDedicatiCloudBackup AS 'IDModulo',
			                4 AS 'ModuleType',
			                SDCB.NomeCloudBackup AS 'Nome',
			                SDCB.NomeCloudBackupCustom AS 'NomeCustom',
			                SDCB.Attivo AS 'Attivo',
			                SDCB.FrequenzaAutoRinnovo,
			                CAST(CASE WHEN SAA.[Enabled] IS NULL THEN 0 ELSE SAA.[Enabled] END AS BIT) AS 'AutoRenew',
			                SAA.DeviceID
		                FROM ServerDedicatiCloudBackup SDCB
			                LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SDCB.IdServerDedicatiCloudBackup AND SAA.ServiceType = 42
		                WHERE SDCB.IdServerDedicatiCloudBackup = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.BoxStorage:
                    sql = @"SELECT
			                SDBS.IdServerDedicatiBoxStorage AS 'IDModulo',
			                5 AS 'ModuleType',
			                SDBS.NomeBoxStorage AS 'Nome',
			                SDBS.NomeBoxStorageCustom AS 'NomeCustom',
			                SDBS.Attivo AS 'Attivo',
			                SDBS.FrequenzaAutoRinnovo,
			                CAST(CASE WHEN SAA.[Enabled] IS NULL THEN 0 ELSE SAA.[Enabled] END AS BIT) AS 'AutoRenew',
			                SAA.DeviceID
		                FROM ServerDedicatiBoxStorage SDBS
			                LEFT OUTER JOIN ServiziAddebitiAutomatici SAA ON SAA.ServiceID = SDBS.IdServerDedicatiBoxStorage AND SAA.ServiceType = 44
		                WHERE SDBS.IdServerDedicatiBoxStorage = @ServiceId";
                    break;
                default:
                    throw new Exception("No service found");
            }
            #endregion

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@ServiceId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)moduleID ?? SqlInt32.Null
                }
            };
            #endregion

            var module = dal.ArubaTechnorailContext.Database.SqlQuery<GetAutoRenewModule_QueryResult>(sql, parameters.ToArray()).FirstOrDefault();

            if (module != null)
            {
                result = new MyDatacenterRenewModuleInfo()
                {
                    AutoRenew = module.AutoRenew.Value,
                    DeviceID = module.DeviceID,
                    ModuleID = module.IDModulo,
                    ModuleType = (MyDatacenterModuleType)module.ModuleType,
                    FrequencyDuration = module.FrequenzaAutoRinnovo
                };
            }

            return result;
        }

        public MyDatacenterModuleOwnerInfo GetMyDatacenterModuleOwnerInfo(DTO.Enums.MyDatacenterAutoRenewModuleType serviceType, int serviceId)
        {
            MyDatacenterModuleOwnerInfo result = null;

            //var ownerInfo = dal.ArubaTechnorailContext.USP_MyDatacenter_GetModuleOwnerInfo((int)serviceType, serviceId).FirstOrDefault();

            #region query

            string sql;

            switch (serviceType)
            {
                case DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer:
                    sql = @"SELECT SD.IdLogin,
                                L.[Login],
				                L.IDAnagrafica,
				                SD.IdServerDedicato as 'IDModulo',
				                SD.NomeServer as 'NomeModulo',
				                SD.ServerAttivo as 'IsActivated',
				                SD.FrequenzaAutoRinnovo,
				                @ModuleType as 'ModuleType',
				                cast(isnull(addebitiAutomatici.Enabled, 0) as bit) AutoRenew,
                                SD.CloudDcsUsername
                         FROM ServerDedicati SD
                            INNER JOIN Login L on L.IDLogin = SD.IDLogin
                            LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = SD.IdServerDedicato and ServiceType = 36
                        WHERE IdServerDedicato = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Switch:
                    sql = @"SELECT SDSW.IdLogin,
				                L.[Login],
				                L.IDAnagrafica,
				                SDSW.IdServerDedicatiSwitch as 'IDModulo',
				                SDSW.NomeSwitch as 'NomeModulo',
				                SDSW.Attivo as 'IsActivated',
				                SDSW.FrequenzaAutoRinnovo,
				                @ModuleType as 'ModuleType',
				                cast(isnull(addebitiAutomatici.Enabled,0) as bit) AutoRenew,
                                SDSW.CloudDcsUsername
		                FROM ServerDedicatiSwitch SDSW
			                INNER JOIN Login L on L.IDLogin = SDSW.IDLogin
			                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = SDSW.IdServerDedicatiSwitch and addebitiAutomatici.ServiceType = 40
		                WHERE SDSW.IdServerDedicatiSwitch = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Firewall:
                    sql = @"SELECT SDFW.IdLogin,
				                L.[Login],
				                L.IDAnagrafica,
				                SDFW.IdServerDedicatiFirewall as 'IDModulo',
				                SDFW.NomeFirewall as 'NomeModulo',
				                SDFW.Attivo as 'IsActivated',
				                SDFW.FrequenzaAutoRinnovo,
				                @ModuleType as 'ModuleType',
				                cast(isnull(addebitiAutomatici.Enabled,0) as bit) AutoRenew,
                                SDFW.CloudDcsUsername
		                FROM ServerDedicatiFirewall SDFW
			                INNER JOIN Login L on L.IDLogin = SDFW.IDLogin
			                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = SDFW.IdServerDedicatiFirewall and addebitiAutomatici.ServiceType = 41
		                WHERE SDFW.IdServerDedicatiFirewall = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.CloudBackup:
                    sql = @"SELECT SDCB.IdLogin,
				                L.[Login],
				                L.IDAnagrafica,
				                SDCB.IdServerDedicatiCloudBackup as 'IDModulo',
				                SDCB.NomeCloudBackup as 'NomeModulo',
				                SDCB.Attivo as 'IsActivated',
				                SDCB.FrequenzaAutoRinnovo,
				                @ModuleType as 'ModuleType',
				                cast(isnull(addebitiAutomatici.Enabled,0) as bit) AutoRenew,
                                SDCB.CloudDcsUsername
		                FROM ServerDedicatiCloudBackup SDCB
			                INNER JOIN Login L on L.IDLogin = SDCB.IDLogin
			                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = sdcb.IdServerDedicatiCloudBackup and addebitiAutomatici.ServiceType = 42
		                WHERE SDCB.IdServerDedicatiCloudBackup = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.BoxStorage:
                    sql = @"SELECT SDBS.IdLogin,
				                L.[Login],
				                L.IDAnagrafica,
				                SDBS.IdServerDedicatiBoxStorage as 'IDModulo',
				                SDBS.NomeBoxStorage as 'NomeModulo',
				                SDBS.Attivo as 'IsActivated',
				                SDBS.FrequenzaAutoRinnovo,
				                @ModuleType as 'ModuleType',
				                cast(isnull(addebitiAutomatici.Enabled,0) as bit) AutoRenew,
                                SDBS.CloudDcsUsername
		                FROM ServerDedicatiBoxStorage SDBS
			                INNER JOIN Login L on L.IDLogin = SDBS.IDLogin
			                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = SDBS.IdServerDedicatiBoxStorage and addebitiAutomatici.ServiceType = 44
		                WHERE SDBS.IdServerDedicatiBoxStorage = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Housing:
                    sql = @"SELECT H.IdLogin,
				                L.[Login],
				                L.IDAnagrafica,
				                H.IDHousing as 'IDModulo',
				                H.NomeServer as 'NomeModulo',
				                H.ServerAttivo as 'IsActivated',
				                H.FrequenzaAutoRinnovo,
				                @ModuleType as 'ModuleType',
				                cast(isnull(addebitiAutomatici.Enabled,0) as bit) AutoRenew,
                                NULL AS CloudDcsUsername
		                FROM Housing H
			                INNER JOIN Login L on L.IDLogin = H.IDLogin
			                LEFT OUTER JOIN ServiziAddebitiAutomatici addebitiAutomatici ON addebitiAutomatici.ServiceId = H.IDHousing and addebitiAutomatici.ServiceType = 37
		                WHERE H.IDHousing = @ServiceId";
                    break;
                case DTO.Enums.MyDatacenterAutoRenewModuleType.Project:
                    sql = @"SELECT MYDC.IdLogin,
				                L.[Login],
				                L.IDAnagrafica,
				                CAST(1 AS BIT) as 'IsActivated',
				                MYDC.MyDatacenterProjectId as 'IDModulo',
				                MYDC.MyDatacenterProjectName as 'NomeModulo',
				                MYDC.FrequenzaAutoRinnovo as FrequenzaAutoRinnovo,
				                @ModuleType as 'ModuleType',
				                cast(isnull(MYDC.AutoRenew, 0) as bit) AutoRenew,
                                NULL AS CloudDcsUsername
		                FROM MyDatacenterProjects MYDC
			                INNER JOIN Login L on L.IDLogin = MYDC.IDLogin
		                WHERE MYDC.MyDatacenterProjectId = @ServiceId";
                    break;
                default:
                    throw new Exception("No service found");
            }

            #endregion

            #region parameters

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@ServiceId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@ModuleType",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)(int)serviceType ?? SqlInt32.Null
                }
            };

            #endregion

            var ownerInfo = dal.ArubaTechnorailContext.Database.SqlQuery<GetMyDatacenterModuleOwnerInfo_QueryResult>(sql, parameters.ToArray()).FirstOrDefault();

            if (ownerInfo != null)
            {
                result = new MyDatacenterModuleOwnerInfo()
                {
                    IdAnagrafica = ownerInfo.IDAnagrafica.Value,
                    IdLogin = ownerInfo.IdLogin.Value,
                    AutoRenew = ownerInfo.AutoRenew.HasValue ? ownerInfo.AutoRenew.Value : false,
                    AutoRenewFrequency = ownerInfo.FrequenzaAutoRinnovo.HasValue ? ownerInfo.FrequenzaAutoRinnovo.Value : 0,
                    IsActive = ownerInfo.IsActivated,
                    ModuleID = ownerInfo.IDModulo,
                    ModuleType = ownerInfo.ModuleType.Value,
                    Login = ownerInfo.Login,
                    ModuleName = ownerInfo.NomeModulo,
                    CloudDcsUsername = ownerInfo.CloudDcsUsername
                };
            }

            return result;
        }

        public List<MyDatacenterModuleToAutoRenew> GetMyDatacenterModulesToAutoRenew(int dayBeforeExpire, List<DeviceType> deviceTypeIds)
        {
            var deviceTypeIdsStr = string.Join(",", deviceTypeIds.Select(i => (int)i));

            #region query
            var sql = @";WITH CTE_DcServicesToAutoRenew (ServiceType, ServiceId, ExpireDate, AutoRenewFrequencyDuration, OrderIdNotPaid, ServiceName, UserName, CustomerId, IDLogin, DeviceType, CloudDcsUsername)
                          AS
                          (
                            SELECT 1                                   ServiceType,--DedicatedServer
                                   ServerDedicati.IDServerDedicato     ServiceId,
                                   ServerDedicati.DataScadenza         ExpireDate,
                                   ServerDedicati.FrequenzaAutoRinnovo AutoRenewFrequencyDuration,
                                   (SELECT TOP 1 CASE
                                                   WHEN Items.IDOrdine IS NOT NULL
                                                        AND Items.IDPagamento IS NULL THEN Items.IDOrdine
                                                   ELSE NULL
                                                 END OrderIdNotPaid
                                    FROM   ServiziAddebitiAutomaticiOrdini saao
                                           INNER JOIN ServiziAddebitiAutomatici saa
                                                   ON saao.[IDServizioAddebitoAutomatico] = saa.[IDServizioAddebitoAutomatico]
                                           INNER JOIN Items
                                                   ON Items.idOrdine = saao.IDOrdine
                                           INNER JOIN Ordini
                                                   ON Ordini.IdOrdine = Items.IdOrdine
                                    WHERE  saa.ServiceID = ServerDedicati.IDServerDedicato
                                           AND saa.ServiceType = 36
                                           AND Ordini.Annullato = 0
                                    ORDER  BY Items.IDOrdine DESC)     OrderIdNotPaid,
                                   ServerDedicati.NomeServer           ServiceName,
                                   Login.Login                         UserName,
                                   Login.IDAnagrafica                  CustomerId,
			                       Login.IDLogin,
                                   ServiziAddebitiAutomatici.DeviceType,
                                   ServerDedicati.CloudDcsUsername
                            FROM   ServiziAddebitiAutomatici
                                   INNER JOIN ServerDedicati
                                           ON ServerDedicati.IDServerDedicato = ServiziAddebitiAutomatici.ServiceID
                                   INNER JOIN Login
                                           ON Login.IDLogin = ServerDedicati.IDLogin
                            WHERE  ServiziAddebitiAutomatici.ServiceType = 36
                                   AND ServerDedicati.DataScadenza BETWEEN Cast(Getdate() AS DATE) AND Cast(Dateadd(d, @DayBeforeExpire, Getdate()) AS DATE)
                                   AND ServiziAddebitiAutomatici.Enabled = 1
                                   AND ServiziAddebitiAutomatici.Blocked = 0
                                   AND ( @DeviceTypeIds IS NULL
                                          OR ServiziAddebitiAutomatici.DeviceType IN (SELECT Item
                                                                                      FROM   Fn_splitstring(@DeviceTypeIds, ',')) )
                                   AND ServerDedicati.FrequenzaAutoRinnovo IS NOT NULL
                                   AND ServerDedicati.ServerAttivo = 1
                            UNION
                            SELECT 99                               ServiceType,-- Housing
                                   Housing.IDHousing               ServiceId,
                                   Housing.DataScadenza            ExpireDate,
                                   Housing.FrequenzaAutoRinnovo    AutoRenewFrequencyDuration,
                                   (SELECT TOP 1 CASE
                                                   WHEN Items.IDOrdine IS NOT NULL
                                                        AND Items.IDPagamento IS NULL THEN Items.IDOrdine
                                                   ELSE NULL
                                                 END OrderIdNotPaid
                                    FROM   ServiziAddebitiAutomaticiOrdini saao
                                           INNER JOIN ServiziAddebitiAutomatici saa
                                                   ON saao.[IDServizioAddebitoAutomatico] = saa.[IDServizioAddebitoAutomatico]
                                           INNER JOIN Items
                                                   ON Items.idOrdine = saao.IDOrdine
                                           INNER JOIN Ordini
                                                   ON Ordini.IdOrdine = Items.IdOrdine
                                    WHERE  saa.ServiceID = Housing.IDHousing
                                           AND saa.ServiceType = 37
                                           AND Ordini.Annullato = 0
                                    ORDER  BY Items.IDOrdine DESC) OrderIdNotPaid,
                                   Housing.NomeServer              ServiceName,
                                   Login.Login                     UserName,
                                   Login.IDAnagrafica              CustomerId,
			                       Login.IDLogin,
                                   ServiziAddebitiAutomatici.DeviceType,
                                   NULL as CloudDcsUsername 
                            FROM   ServiziAddebitiAutomatici
                                   INNER JOIN Housing
                                           ON Housing.IDHousing = ServiziAddebitiAutomatici.ServiceID
                                   INNER JOIN Login
                                           ON Login.IDLogin = Housing.IDLogin
                            WHERE  ServiziAddebitiAutomatici.ServiceType = 37
                                   AND Housing.DataScadenza BETWEEN Cast(Getdate() AS DATE) AND Cast(Dateadd(d, @DayBeforeExpire, Getdate()) AS DATE)
                                   AND ServiziAddebitiAutomatici.Enabled = 1
                                   AND ServiziAddebitiAutomatici.Blocked = 0
                                   AND ( @DeviceTypeIds IS NULL
                                          OR ServiziAddebitiAutomatici.DeviceType IN (SELECT Item
                                                                                      FROM   Fn_splitstring(@DeviceTypeIds, ',')) )
                                   AND Housing.FrequenzaAutoRinnovo IS NOT NULL
                                   AND Housing.ServerAttivo = 1
                            UNION
                            SELECT 2								ServiceType,-- ServerDedicatiSwitch
                                   SDSW.IdServerDedicatiSwitch		ServiceId,
                                   SDSW.DataScadenza				ExpireDate,
                                   SDSW.FrequenzaAutoRinnovo		AutoRenewFrequencyDuration,
                                   (SELECT TOP 1 CASE
                                                   WHEN Items.IDOrdine IS NOT NULL
                                                        AND Items.IDPagamento IS NULL THEN Items.IDOrdine
                                                   ELSE NULL
                                                 END OrderIdNotPaid
                                    FROM   ServiziAddebitiAutomaticiOrdini saao
                                           INNER JOIN ServiziAddebitiAutomatici saa
                                                   ON saao.[IDServizioAddebitoAutomatico] = saa.[IDServizioAddebitoAutomatico]
                                           INNER JOIN Items
                                                   ON Items.idOrdine = saao.IDOrdine
                                           INNER JOIN Ordini
                                                   ON Ordini.IdOrdine = Items.IdOrdine
                                    WHERE  saa.ServiceID = SDSW.IdServerDedicatiSwitch
                                           AND saa.ServiceType = 40
                                           AND Ordini.Annullato = 0
                                    ORDER  BY Items.IDOrdine DESC) OrderIdNotPaid,
                                   SDSW.NomeSwitch              ServiceName,
                                   Login.Login                     UserName,
                                   Login.IDAnagrafica              CustomerId,
			                       Login.IDLogin,
                                   ServiziAddebitiAutomatici.DeviceType,
                                   SDSW.CloudDcsUsername
                            FROM   ServiziAddebitiAutomatici
                                   INNER JOIN ServerDedicatiSwitch SDSW
                                           ON SDSW.IdServerDedicatiSwitch = ServiziAddebitiAutomatici.ServiceID
                                   INNER JOIN Login
                                           ON Login.IDLogin = SDSW.IDLogin
                            WHERE  ServiziAddebitiAutomatici.ServiceType = 40
                                   AND SDSW.DataScadenza BETWEEN Cast(Getdate() AS DATE) AND Cast(Dateadd(d, @DayBeforeExpire, Getdate()) AS DATE)
                                   AND ServiziAddebitiAutomatici.Enabled = 1
                                   AND ServiziAddebitiAutomatici.Blocked = 0
                                   AND ( @DeviceTypeIds IS NULL
                                          OR ServiziAddebitiAutomatici.DeviceType IN (SELECT Item
                                                                                      FROM   Fn_splitstring(@DeviceTypeIds, ',')) )
                                   AND SDSW.FrequenzaAutoRinnovo IS NOT NULL
                                   AND SDSW.Attivo = 1

                            UNION
                            SELECT 3								ServiceType,-- ServerDedicatiFirewall
                                   SDFW.IdServerDedicatiFirewall	ServiceId,
                                   SDFW.DataScadenza				ExpireDate,
                                   SDFW.FrequenzaAutoRinnovo		AutoRenewFrequencyDuration,
                                   (SELECT TOP 1 CASE
                                                   WHEN Items.IDOrdine IS NOT NULL
                                                        AND Items.IDPagamento IS NULL THEN Items.IDOrdine
                                                   ELSE NULL
                                                 END OrderIdNotPaid
                                    FROM   ServiziAddebitiAutomaticiOrdini saao
                                           INNER JOIN ServiziAddebitiAutomatici saa
                                                   ON saao.[IDServizioAddebitoAutomatico] = saa.[IDServizioAddebitoAutomatico]
                                           INNER JOIN Items
                                                   ON Items.idOrdine = saao.IDOrdine
                                           INNER JOIN Ordini
                                                   ON Ordini.IdOrdine = Items.IdOrdine
                                    WHERE  saa.ServiceID = SDFW.IdServerDedicatiFirewall
                                           AND saa.ServiceType = 41
                                           AND Ordini.Annullato = 0
                                    ORDER  BY Items.IDOrdine DESC)	OrderIdNotPaid,
                                   SDFW.NomeFirewall				ServiceName,
                                   Login.Login						UserName,
                                   Login.IDAnagrafica				CustomerId,
			                       Login.IDLogin,
                                   ServiziAddebitiAutomatici.DeviceType,
                                   SDFW.CloudDcsUsername
                            FROM   ServiziAddebitiAutomatici
                                   INNER JOIN ServerDedicatiFirewall SDFW
                                           ON SDFW.IdServerDedicatiFirewall = ServiziAddebitiAutomatici.ServiceID
                                   INNER JOIN Login
                                           ON Login.IDLogin = SDFW.IDLogin
                            WHERE  ServiziAddebitiAutomatici.ServiceType = 41
                                   AND SDFW.DataScadenza BETWEEN Cast(Getdate() AS DATE) AND Cast(Dateadd(d, @DayBeforeExpire, Getdate()) AS DATE)
                                   AND ServiziAddebitiAutomatici.Enabled = 1
                                   AND ServiziAddebitiAutomatici.Blocked = 0
                                   AND ( @DeviceTypeIds IS NULL
                                          OR ServiziAddebitiAutomatici.DeviceType IN (SELECT Item
                                                                                      FROM   Fn_splitstring(@DeviceTypeIds, ',')) )
                                   AND SDFW.FrequenzaAutoRinnovo IS NOT NULL
                                   AND SDFW.Attivo = 1

		                    UNION
                            SELECT 4								ServiceType,-- ServerDedicatiCloudBackup
                                   SDCB.IdServerDedicatiCloudBackup	ServiceId,
                                   SDCB.DataScadenza				ExpireDate,
                                   SDCB.FrequenzaAutoRinnovo		AutoRenewFrequencyDuration,
                                   (SELECT TOP 1 CASE
                                                   WHEN Items.IDOrdine IS NOT NULL
                                                        AND Items.IDPagamento IS NULL THEN Items.IDOrdine
                                                   ELSE NULL
                                                 END OrderIdNotPaid
                                    FROM   ServiziAddebitiAutomaticiOrdini saao
                                           INNER JOIN ServiziAddebitiAutomatici saa
                                                   ON saao.[IDServizioAddebitoAutomatico] = saa.[IDServizioAddebitoAutomatico]
                                           INNER JOIN Items
                                                   ON Items.idOrdine = saao.IDOrdine
                                           INNER JOIN Ordini
                                                   ON Ordini.IdOrdine = Items.IdOrdine
                                    WHERE  saa.ServiceID = SDCB.IdServerDedicatiCloudBackup
                                           AND saa.ServiceType = 42
                                           AND Ordini.Annullato = 0
                                    ORDER  BY Items.IDOrdine DESC)	OrderIdNotPaid,
                                   SDCB.NomeCloudBackup				ServiceName,
                                   Login.Login						UserName,
                                   Login.IDAnagrafica				CustomerId,
			                       Login.IDLogin,
                                   ServiziAddebitiAutomatici.DeviceType,
                                   SDCB.CloudDcsUsername
                            FROM   ServiziAddebitiAutomatici
                                   INNER JOIN ServerDedicatiCloudBackup SDCB
                                           ON SDCB.IdServerDedicatiCloudBackup = ServiziAddebitiAutomatici.ServiceID
                                   INNER JOIN Login
                                           ON Login.IDLogin = SDCB.IDLogin
                            WHERE  ServiziAddebitiAutomatici.ServiceType = 42
                                   AND SDCB.DataScadenza BETWEEN Cast(Getdate() AS DATE) AND Cast(Dateadd(d, @DayBeforeExpire, Getdate()) AS DATE)
                                   AND ServiziAddebitiAutomatici.Enabled = 1
                                   AND ServiziAddebitiAutomatici.Blocked = 0
                                   AND ( @DeviceTypeIds IS NULL
                                          OR ServiziAddebitiAutomatici.DeviceType IN (SELECT Item
                                                                                      FROM   Fn_splitstring(@DeviceTypeIds, ',')) )
                                   AND SDCB.FrequenzaAutoRinnovo IS NOT NULL
                                   AND SDCB.Attivo = 1

		                    UNION
                            SELECT 5								ServiceType,-- ServerDedicatiBoxStroage
                                   SDBS.IdServerDedicatiBoxStorage	ServiceId,
                                   SDBS.DataScadenza				ExpireDate,
                                   SDBS.FrequenzaAutoRinnovo		AutoRenewFrequencyDuration,
                                   (SELECT TOP 1 CASE
                                                   WHEN Items.IDOrdine IS NOT NULL
                                                        -- For box-storage services, it's essential to check the fulfillment flag (flagevaso).
                                                        -- This ensures, if the order was already paid, that on retry (e.g. after a failure on Classidra), we don't unintentionally create a new order
                                                        -- and charge the customer again during automatic renewals. Without this check, a retry potentially could trigger duplicate payments.
                                                        AND Items.flagevaso IS NULL OR Items.flagevaso = 0 THEN Items.IDOrdine
                                                   ELSE NULL
                                                 END OrderIdNotPaid
                                    FROM   ServiziAddebitiAutomaticiOrdini saao
                                           INNER JOIN ServiziAddebitiAutomatici saa
                                                   ON saao.[IDServizioAddebitoAutomatico] = saa.[IDServizioAddebitoAutomatico]
                                           INNER JOIN Items
                                                   ON Items.idOrdine = saao.IDOrdine
                                           INNER JOIN Ordini
                                                   ON Ordini.IdOrdine = Items.IdOrdine
                                    WHERE  saa.ServiceID = SDBS.IdServerDedicatiBoxStorage
                                           AND saa.ServiceType = 44
                                           AND Ordini.Annullato = 0
                                    ORDER  BY Items.IDOrdine DESC)	OrderIdNotPaid,
                                   SDBS.NomeBoxStorage				ServiceName,
                                   Login.Login						UserName,
                                   Login.IDAnagrafica				CustomerId,
			                       Login.IDLogin,
                                   ServiziAddebitiAutomatici.DeviceType,
                                   SDBS.CloudDcsUsername
                            FROM   ServiziAddebitiAutomatici
                                   INNER JOIN ServerDedicatiBoxStorage SDBS
                                           ON SDBS.IdServerDedicatiBoxStorage = ServiziAddebitiAutomatici.ServiceID
                                   INNER JOIN Login
                                           ON Login.IDLogin = SDBS.IDLogin
                            WHERE  ServiziAddebitiAutomatici.ServiceType = 44
                                   AND SDBS.DataScadenza BETWEEN Cast(Getdate() AS DATE) AND Cast(Dateadd(d, @DayBeforeExpire, Getdate()) AS DATE)
                                   AND ServiziAddebitiAutomatici.Enabled = 1
                                   AND ServiziAddebitiAutomatici.Blocked = 0
                                   AND ( @DeviceTypeIds IS NULL
                                          OR ServiziAddebitiAutomatici.DeviceType IN (SELECT Item
                                                                                      FROM   Fn_splitstring(@DeviceTypeIds, ',')) )
                                   AND SDBS.FrequenzaAutoRinnovo IS NOT NULL
                                   AND SDBS.Attivo = 1
                          )

                          -- Sdd orders that have gone in error must not be re-submitted automatically
                          SELECT  cte.*
                          FROM    CTE_DcServicesToAutoRenew cte
			                      LEFT JOIN MyDatacenterUtentiAbilitati MyDCUsers on cte.IDLogin = MyDCUsers.IDLogin
                                  LEFT JOIN PagamentiSDD psdd ON cte.OrderIdNotPaid = psdd.IDOrdine
                          WHERE   psdd.IDOrdine IS NULL
			                      AND MyDCUsers.IDLogin IS NOT NULL";
            #endregion

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@DayBeforeExpire",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)dayBeforeExpire ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@DeviceTypeIds",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)deviceTypeIdsStr ?? DBNull.Value
                }
            };
            #endregion

            //return dal.ArubaTechnorailContext.USP_MyDatacenter_GetServicesToAutoRenew(dayBeforeExpire, deviceTypeIdsStr)

            return dal.ArubaTechnorailContext.Database.SqlQuery<GetMyDatacenterModulesToAutoRenew_QueryResult>(sql, parameters.ToArray())
                .Select(s => new MyDatacenterModuleToAutoRenew()
                {
                    ExpireDate = s.ExpireDate.Value,
                    FrequencyDuration = s.AutoRenewFrequencyDuration.Value,
                    ServiceId = s.ServiceId,
                    ServiceType = (MyDatacenterModuleType)s.ServiceType,
                    OrderIdNotPaid = s.OrderIdNotPaid,
                    CustomerId = s.CustomerId ?? 0,
                    ServiceName = s.ServiceName,
                    UserName = s.UserName,
                    DeviceType = (DeviceType)s.DeviceType,
                    CloudDcsUsername = s.CloudDcsUsername
                })
                .ToList();
        }

        #endregion

        #region MyDatacenterSwitchSWAAS provisioning

        public List<PendingMyDatacenterSWAASProvisioning> GetPendingMyDatacenterSWAASProvisionings(int numMaxToPick, int numMaxRetry, PendingMyDatacenterSWAASProvisioningType? provType = null)
        {
            return dal.ArubaTechnorailContext.USP_MyDatacenter_GetPendingSwitchSWAASProvisionings(numMaxToPick, numMaxRetry, (int?)provType)
                .Select(p => new PendingMyDatacenterSWAASProvisioning()
                {
                    PendingMyDatacenterSWAASProvisioningId = p.IdServerDedicatiSwitchSWAAS_Provisioning,
                    ServiceId = p.IdServerDedicatiSwitch,
                    ProvisioningType = (PendingMyDatacenterSWAASProvisioningType)p.TipoProvisioning,
                    IDItems = p.IdItems,
                    OrderId = p.IdOrdine,
                }).ToList();
        }

        public List<MyDatacenterSWAASToBeDeprovisioned> GetSWAASToBeDeprovisioned(int cancelDaysOffset)
        {
            var result = new List<MyDatacenterSWAASToBeDeprovisioned>();

            var swaasList = dal.ArubaTechnorailContext.USP_MyDatacenter_GetSWAASToBeDeprovisioned(cancelDaysOffset)?.ToList();

            foreach (var curSwaas in swaasList)
            {

                var swaas = new MyDatacenterSWAASToBeDeprovisioned
                {
                    IdSwitch = curSwaas.IdSwitch,
                    NomeSwitch = curSwaas.NomeSwitch,
                    Username = curSwaas.Username,
                    Email = curSwaas.Email,
                    IdOrdine = curSwaas.IdOrdine,
                    DataScadenza = curSwaas.DataScadenza,
                    DataOffline = curSwaas.DataOffline,
                    Staccato = curSwaas.Staccato
                };

                result.Add(swaas);
            }

            return result;
        }
        #endregion

        #region MyDatacenterBoxStorage

        #region MyDatacenterBoxStorage provisioning

        public List<MyDatacenterBoxStorageProvisioningPendingRequest> GetPendingMyDatacenterBoxStorageProvisionings(int numMaxRequestsToProcess, int numMaxRetry, DedicatedServerBoxStorageProvisioningType? provisioningType = null)
        {
            return dal.ArubaTechnorailContext.USP_MyDatacenter_GetBoxStorageProvisioningPendingRequests(numMaxRequestsToProcess, numMaxRetry, (int?)provisioningType)
                .Select(pr => new MyDatacenterBoxStorageProvisioningPendingRequest
                {
                    RequestId = pr.IdServerDedicatiBoxStorage_Provisioning,
                    ServiceId = pr.IdServerDedicatiBoxStorage,
                    ProvisioningType = (DedicatedServerBoxStorageProvisioningType)pr.TipoProvisioning,
                    IDItems = pr.IdItems,
                    OrderId = pr.IdOrdine,
                    ArticleId = pr.IdArticolo,
                    Login = pr.Login,
                    OrderDate = pr.DataOrdine,
                    PaymentDate = pr.DataPagamento,
                    ToBeProcessedDate = pr.DataInCuiEseguire,
                    BoxStorageCurrentExpiryDate = pr.BoxStorageCurrentExpiryDate,
                    ApiRequestJson = pr.ApiRequestJson
                }).ToList();
        }

        public List<MyDatacenterBoxStorageProvisioningPendingRequest> GetPendingMyDatacenterBoxStorageProvisioningsByServiceId(int serviceId, DedicatedServerBoxStorageProvisioningType? provisioningType = null)
        {
            return dal.ArubaTechnorailContext.USP_MyDatacenter_GetBoxStorageProvisioningPendingRequestsByServiceId(serviceId, (int?)provisioningType)
                .Select(pr => new MyDatacenterBoxStorageProvisioningPendingRequest
                {
                    RequestId = pr.IdServerDedicatiBoxStorage_Provisioning,
                    ServiceId = pr.IdServerDedicatiBoxStorage,
                    ProvisioningType = (DedicatedServerBoxStorageProvisioningType)pr.TipoProvisioning,
                    IDItems = pr.IdItems,
                    OrderId = pr.IdOrdine,
                    ArticleId = pr.IdArticolo,
                    Login = pr.Login,
                    OrderDate = pr.DataOrdine,
                    PaymentDate = pr.DataPagamento,
                    ToBeProcessedDate = pr.DataInCuiEseguire,
                    BoxStorageCurrentExpiryDate = pr.BoxStorageCurrentExpiryDate,
                    ApiRequestJson = pr.ApiRequestJson
                }).ToList();
        }

        public MyDatacenterBoxStorageProvisioningRequest GetMyDatacenterBoxStorageProvisioningRequest(int requestId)
        {
            return dal.ArubaTechnorailContext.USP_MyDatacenter_GetBoxStorageProvisioningRequest(requestId)
                .Select(pr => new MyDatacenterBoxStorageProvisioningRequest
                {
                    RequestId = pr.IdServerDedicatiBoxStorage_Provisioning,
                    ServiceId = pr.IdServerDedicatiBoxStorage,
                    ProvisioningType = (DedicatedServerBoxStorageProvisioningType)pr.TipoProvisioning,
                    ItemId = pr.IdItems,
                    RequestDate = pr.DataInserimento,
                    ExecutionDate = pr.DataEsecuzione,
                    Processed = pr.Processato,
                    Retries = pr.NumRetry,
                    BoxStorageCurrentExpiryDate = pr.BoxStorageCurrentExpiryDate
                }).SingleOrDefault();
        }

        #endregion MyDatacenterBoxStorage provisioning

        public List<DedicatedServerBoxStorageDataToBeStoricized> GetMyDatacenterBoxStorageDataToBeStoricized()
        {
            List<DedicatedServerBoxStorageDataToBeStoricized> result = new List<DedicatedServerBoxStorageDataToBeStoricized>();

            var data = dal.ArubaTechnorailContext.USP_MyDatacenter_GetBoxStorageDataToBeStoricized();

            result = data.Select(x => new DedicatedServerBoxStorageDataToBeStoricized(x)).ToList();

            return result;
        }


        #endregion MyDatacenterBoxStorage

        #region CloudComputing


        public List<MyDatacenterLoginToAruQueueInfo> GetMultiOrderIdsToActivateCloudComputing()
        {
            List<MyDatacenterLoginToAruQueueInfo> myDatacenterLoginToAruQueueInfo = new List<MyDatacenterLoginToAruQueueInfo>() { };
            //read table
            var sql_query = " SELECT DISTINCT Q.IdMyDatacenterLoginToAruQueue, Q.IdMultiOrdine, Q.IdLogin, Q.IdCloudComputing, Q.NumRetry FROM[MyDatacenterLoginToAruQueue]  AS Q " +
                            " LEFT JOIN MultiOrdine AS MO ON MO.IdMultiOrdine = Q.IdMultiOrdine " +
                            " LEFT JOIN ORDINI AS O ON O.IDOrdine = MO.IdOrdine " +
                            " LEFT JOIN ITEMS AS I ON I.IDOrdine = O.IDOrdine " +
                            " WHERE " +
                            " Q.ELABORATO = 0 " +
                            " AND O.Annullato = 0 " +
                            " AND I.IDPagamento IS NOT NULL" +
                            " ORDER BY Q.IdMultiOrdine DESC ";
            myDatacenterLoginToAruQueueInfo = dal.ArubaTechnorailContext.Database.SqlQuery<MyDatacenterLoginToAruQueueInfo>(sql_query).ToList();
            return myDatacenterLoginToAruQueueInfo;
        }

        public int? GetIdCloudComputingFromPreviewMultiOrders(int IdLogin)
        {
            var query = "SELECT IdCloudComputing FROM [MyDatacenterLoginToAruQueue] WHERE IdLogin = " + IdLogin;
            var idCloudComputing = dal.ArubaTechnorailContext.Database.SqlQuery<int?>(query).FirstOrDefault();
            return idCloudComputing;
        }



        public CloudServiceState? GetCloudComputingStatusFromIdLogin(int IDLogin)
        {
            CloudServiceState? result = null;

            //2 active
            var ccActive = 0;
            var query_cc_active = "SELECT COUNT(*) FROM CloudComputing WHERE IDLogin  = @IDLogin AND IDStato = 2";
            ccActive = dal.ArubaTechnorailContext.Database.SqlQuery<int>(query_cc_active, new SqlParameter("@IDLogin", IDLogin)).FirstOrDefault();
            if (ccActive > 0)
            {
                return CloudServiceState.Active;
            }

            //6 waiting for payment (from first order)
            var ccWaiting = 0;
            var query_cc_waiting = "SELECT COUNT(*) FROM CloudComputing WHERE IDLogin  = @IDLogin AND IDStato = 6";
            ccWaiting = dal.ArubaTechnorailContext.Database.SqlQuery<int>(query_cc_waiting, new SqlParameter("@IDLogin", IDLogin)).FirstOrDefault();
            if (ccWaiting > 0)
            {
                result = CloudServiceState.WaitingForPayment;
            }

            //1 in activation (from migration)
            var ccInActivation = 0;
            var query_cc_inActivation = "SELECT COUNT(*) FROM CloudComputing WHERE IDLogin  = @IDLogin AND IDStato = 1";
            ccInActivation = dal.ArubaTechnorailContext.Database.SqlQuery<int>(query_cc_inActivation, new SqlParameter("@IDLogin", IDLogin)).FirstOrDefault();
            if (ccInActivation > 0)
            {
                result = CloudServiceState.InActivation;
            }

            return result;

        }

        //public bool HasMydatacenterServices(int IDLogin, string IdMultiOrdine)
        //{
        //    var sql = "SELECT COUNT(IdLogin) FROM ( SELECT IdLogin, IdServerDedicatiSwitch AS ids FROM ServerDedicatiSwitch " +
        //        " UNION SELECT IdLogin, IdServerDedicatiBoxStorage AS ids FROM serverdedicatiboxstorage " +
        //        " UNION SELECT IdLogin, IdServerDedicatiFirewall AS ids FROM serverdedicatifirewall " +
        //        " UNION SELECT IdLogin, IdServerDedicatiCloudBackup AS ids FROM ServerDedicatiCloudBackup " +
        //        " UNION SELECT IdLogin, IDHousing AS ids FROM housing " +
        //        " UNION SELECT IdLogin, IDServerDedicato AS ids FROM Serverdedicati " +
        //        " UNION SELECT IdLogin, IDServerVirtuale AS ids FROM  servervirtuali ) AS t " +
        //        " WHERE t.IdLogin = @IDLogin " +
        //        " AND ids NOT IN ( SELECT IdCollegamento FROM Ordini AS O LEFT JOIN Articoli AS A ON O.IDArticolo = A.IdArticolo " +
        //        " LEFT JOIN Items AS I ON I.IdOrdine = O.IdOrdine WHERE O.IdOrdine IN (SELECT IdOrdine FROM MultiOrdine " +
        //        " WHERE IdMultiOrdine = @IdMultiOrdine ) )";
        //    var parameters = new List<SqlParameter>()
        //    {
        //        new SqlParameter()
        //        {
        //            ParameterName = "@IdMultiOrdine",
        //            SqlDbType = System.Data.SqlDbType.VarChar,
        //            Direction = System.Data.ParameterDirection.Input,
        //            Value = IdMultiOrdine
        //        },
        //        new SqlParameter()
        //        {
        //            ParameterName = "@IDLogin",
        //            SqlDbType = System.Data.SqlDbType.Int,
        //            Direction = System.Data.ParameterDirection.Input,
        //            Value = IDLogin
        //        }
        //    };
        //    return dal.ArubaTechnorailContext.Database.SqlQuery<int>(sql, parameters.ToArray()).FirstOrDefault() > 0;

        //}


           
        public List<MyDatacenterOrderInfoForCloudDcsUpdate> GetServicesToBeUpdatedWithCloudDcsUsername(string IdMultiOrdine)
        {
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdMultiOrdine",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = IdMultiOrdine
                }
            };

            var sql_query = @"  SELECT DISTINCT IDCollegamento AS IdServizio, o.IdArticolo AS IdArticolo  
                                FROM Ordini AS O
                                    LEFT JOIN Items AS I ON O.IDOrdine = I.IdOrdine
                                    LEFT JOIN Articoli AS A ON A.IdArticolo = I.IdArticolo
                                WHERE   O.IdOrdine IN (
                                            SELECT IdOrdine 
                                            FROM MultiOrdine 
                                            WHERE IdMultiOrdine = @IdMultiOrdine )
                                        AND O.IdArticolo IN (35,6192,6193,6866)"; //SD, SWITCH, FIREWALL, SMARTStorage
                //" OR ( O.IdArticolo = 6192 AND A.IDSottoCategoria = 28 )" +//SWITCH NO SWAAS 
                //" ) ";
                //add from here other services to the query

            var res = dal.ArubaTechnorailContext.Database.SqlQuery<MyDatacenterOrderInfoForCloudDcsUpdate>(sql_query, parameters.ToArray()).ToList();
            return res;
        }

        public string GetAruFromCloudComputingByIdLogin(int IdLogin)
        {
            string result = null;
            var sql_query = "SELECT TOP 1 Username FROM CloudComputing WHERE IdLogin = @IdLogin AND IdStato = 2";
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = IdLogin
                }
            };
            result = dal.ArubaTechnorailContext.Database.SqlQuery<string>(sql_query, parameters.ToArray()).FirstOrDefault();


            return result;
        }

        public CloudDcsBundleConfigurationContent GetCloudDcsBundleConfigurationContent(string bundleConfigurationCode)
        {
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@configurationCode",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = bundleConfigurationCode
                }
            };

            var sqlQuery = @"select B.MyDatacenterProjectBundleCode BundleCode, BCM.ProductCode, BCM.Quantity
                                from MyDatacenterProjectBundleConfigurations BC
                                inner join MyDatacenterProjectBundles B 
                                    on B.MyDatacenterProjectBundleId = BC.MyDatacenterProjectBundleId
                                inner join MyDatacenterProjectBundleConfigurationModules BCM 
                                    on BCM.MyDatacenterProjectBundleConfigurationId = BC.MyDatacenterProjectBundleConfigurationId
                                where MyDatacenterProjectBundleConfigurationCode = @configurationCode
                            ";

            var result = dal.ArubaTechnorailContext.Database.SqlQuery<CloudDcsBundleConfigurationQueryRes>(sqlQuery, parameters.ToArray()).ToList();

            return MapConfigurationContent(result);
        }

        private CloudDcsBundleConfigurationContent MapConfigurationContent(List<CloudDcsBundleConfigurationQueryRes> configurationServices)
        {
            var configurationContent = new CloudDcsBundleConfigurationContent();

            configurationContent.BundleCode = configurationServices.FirstOrDefault().BundleCode;

            foreach(var service in configurationServices)
            {
                configurationContent.BundleServices.Add(new BundleService()
                {
                    ProductCode = service.ProductCode,
                    Quantity = service.Quantity,
                });
            }

            return configurationContent;
        }


        #endregion

    }

}
