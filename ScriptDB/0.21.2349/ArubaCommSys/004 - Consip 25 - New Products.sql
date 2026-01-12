use ArubaCommSys

--Begin Transaction 

print '-----------------------------------------------------------------'
print '-----------------------------------------------------------------'
print '-- AGGIUNTA DEI NUOVI PRODOTTI AL CATALOGO CONSIP			  --'
print '-----------------------------------------------------------------'
print '-----------------------------------------------------------------'


	
DECLARE @TblNewProducts TABLE ( 
			Iterator INT IDENTITY(1, 1), 
			ProductCode varchar(50), 
			ProductName nvarchar(128), 
			ProductCategoryCode nvarchar(128), 
			ProductPrice decimal(18,2), 
			ProductTechnorailID int,
			
			NumCorePFRule 	bit,
			NumCpuPFRule	bit,			
			MinCpuPFRule	bit,
			NumCore			int,
			NumCpu			int
			)

	INSERT INTO @TblNewProducts
	--		ProductCode		| ProductName																|  PCCode		| Price		| TechnorailID	|	NumCorePFRule	| 	NumCpuPFRule	|	MinCpuPFRule	|	NumCore	| NumCpu  --	 
	VALUES 	('HWNV1_C25'	, 'AI - A108'																, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV2_C25'	, 'AI - A109'																, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV3_C25'	, 'Dell PowerEdge R7625'													, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV4_C25'	, 'AV - A106.1'																, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV5_C25'	, 'AV - A107.1'																, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV6_C25'	, 'AV - I104'																, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV7_C25'	, 'AV - A105'																, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV8_C25'	, 'Lenovo ThinkSystem SR250v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV9_C25'	, 'Lenovo ThinkSystem SR630v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV10_C25'	, 'Dell PowerEdge R7615'													, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV11_C25'	, 'Dell PowerEdge R7625'													, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV12_C25'	, 'Lenovo ThinkSystem SR630v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV13_C25'	, 'Lenovo ThinkSystem SR650v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV14_C25'	, 'Dell PowerEdge R7615'													, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV15_C25'	, 'Dell PowerEdge R7615'													, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV16_C25'	, 'Dell PowerEdge R7615'													, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV17_C25'	, 'Dell PowerEdge R7625'													, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV18_C25'	, 'Dell PowerEdge R7625'													, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV19_C25'	, 'Lenovo ThinkSystem SR250V3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV20_C25'	, 'Lenovo ThinkSystem SR650v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('HWNV21_C25'	, 'Lenovo ThinkSystem SR650v3'												, 'HWNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('FW1_C25'		, 'pfSense Netgate 1100'													, 'FW'			,   41.17	,	  7936		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('FW2_C25'		, 'Fortigate 40F with Forticare'											, 'FW'			,  106.69	,	  7937		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('FW3_C25'		, 'Fortigate 40F UTP with Forticare'										, 'FW'			,  208.50	,	  7938		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('FW4_C25'		, 'Fortigate 60F with Forticare'											, 'FW'			,  121.00	,	  7939		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('FW5_C25'		, 'Fortigate 60F UTP with Forticare'										, 'FW'			,  236.28	,	  7940		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('FW6_C25'		, 'Fortigate 100F with Forticare'											, 'FW'			,  420.02	,	  7941		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('FW7_C25'		, 'Fortigate 100F UTP with Forticare'										, 'FW'			,  833.46	,	  7942		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('SW1_C25'		, 'Switch Dell Powerconnect N2024 - 24 ports'								, 'SW'			,  135.83	,	  7943		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('SW2_C25'		, 'Switch Dell Powerconnect N2048 - 48 ports'								, 'SW'			,  232.00	,	  7944		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('SW3_C25'		, 'Switch as a Service - Size 1 VS L2'										, 'SWAAS'		,    3.52	,	  7945		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('SW4_C25'		, 'Switch as a Service - Size 3 VS L2'										, 'SWAAS'		,    9.46	,	  7946		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('SW5_C25'		, 'Switch as a Service - Size 5 VS L2'										, 'SWAAS'		,   14.07	,	  7947		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('SW6_C25'		, 'Switch as a Service - Size 10 VS L2'										, 'SWAAS'		,   23.57	,	  7948		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('CPNV1_C25'	, 'AMD Ryzen7 7700x o sup. 8 Core (Base 8x4,5 GHz; Turbo 8x5,4 GHz)'		, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  8	,	1		), 
			('CPNV2_C25'	, 'AMD Ryzen9 7900x o sup. 12 Core (Base 12x4,7 GHz; Turbo 12x5,6 GHz)'		, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 12 ,	1		), 
			('CPNV3_C25'	, '2x AMD EPYC 9124 16 core 3GHz'											, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 16 ,	2		), 
			('CPNV4_C25'	, 'AMD Ryzen7 7700x o sup. 8 Core (Base 8x4,5 GHz; Turbo 8x5,4 GHz)'		, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  8 ,	1		), 
			('CPNV5_C25'	, 'AMD Ryzen9 7900x o sup. 12 Core (Base 12x4,7 GHz; Turbo 12x5,6 GHz)'		, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 12 ,	1		), 
			('CPNV6_C25'	, 'Intel Raptor Lake I5 13500 o sup. 14 Core'								, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 14 ,	1		), 
			('CPNV7_C25'	, 'AMD Ryzen5 7600x o sup. 6 Core (Base 6x4,7 GHz; Turbo 6x5,3 GHz)'		, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  6 ,	1		), 
			('CPNV8_C25'	, 'Intel Xeon 6325P 4 Core (3.5GHz)'										, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  4 ,	1		), 
			('CPNV9_C25'	, 'Intel Xeon 4509Y 8 Core (2.60/4.1 GHz)'									, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  8 ,	1		), 
			('CPNV10_C25'	, 'AMD EPYC 9124 16 core 3GHz'												, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 16 ,	1		), 
			('CPNV11_C25'	, '2x AMD EPYC 9124 16 core 3GHz'											, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 16 ,	2		), 
			('CPNV12_C25'	, 'Intel Xeon 6542Y 24 Core (2.9 / 4.1 GHz)'								, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 24 ,	1		), 
			('CPNV13_C25'	, '2x Intel Xeon 6542Y 24 Core (2.9 / 4.1 GHz)'								, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 24 ,	2		), 
			('CPNV14_C25'	, 'AMD EPYC 9174F 16 core 4.1GHz'											, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 16 ,	1		), 
			('CPNV15_C25'	, 'AMD EPYC 9374F 3.85GHz (32C)'											, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 32 ,	1		), 
			('CPNV16_C25'	, 'AMD EPYC 9554P 3.10GHz (64C)'											, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 64 ,	1		), 
			('CPNV17_C25'	, '2x AMD EPYC GENOA 9354 3.25GHz (32C)'									, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 32 ,	2		), 
			('CPNV18_C25'	, '2x AMD EPYC GENOA 9354 3.25GHz (32C)'									, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 32 ,	2		), 
			('CPNV19_C25'	, 'Intel Xeon 6325P 4 Core (3.5GHz)'										, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  4 ,	1		), 
			('CPNV20_C25'	, 'Intel Xeon 4509Y 8 Core (2.60/4.1 GHz)'									, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		  8 ,	1		), 
			('CPNV21_C25'	, 'Intel Xeon Gold 6526Y 16 Core (2.8 / 3.9 GHz)'							, 'CPUNV'		,    0.00	,	   0		,		'true'		,		'true'		,		NULL		,		 16 ,	1		), 

			('RAMNV1_C25'	, '64 GB (DDR5 - on die ECC)'												, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV2_C25'	, '128 GB (DDR5 - on die ECC)'												, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV3_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV4_C25'	, '64 GB (DDR5 - on die ECC)'												, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV5_C25'	, '128 GB (DDR5 - on die ECC)'												, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV6_C25'	, '32 GB (DDR5 - on die ECC)'												, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV7_C25'	, '32 GB (DDR5 - on die ECC)'												, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV8_C25'	, '32 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV9_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV10_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV11_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV12_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV13_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV14_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV15_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV16_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV17_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV18_C25'	, '128 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV19_C25'	, '32 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV20_C25'	, '64 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('RAMNV21_C25'	, '64 GB (DDR5 - ECC)'														, 'RAMNV'		,    0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('GPNV1_C25'	, 'GeForce RTX4070 Super (12 GB)'											, 'GPUNV'	   ,	 0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('GPNV2_C25'	, 'GeForce RTX4080 Super (16GB)'											, 'GPUNV'	   ,	 0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('GPNV3_C25'	, 'Nvidia L40S (48GB GDDR6 with ECC)'										, 'GPUNV'	   ,	 0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('GPNV4_C25'	, 'Nvidia L40S (48GB GDDR6 with ECC)'										, 'GPUNV'	   ,	 0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('POWNV1_C25'	, '1 Power supply'															, 'POWNV'	   ,	 0.00	,	   0		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
																														  
			('MR1_C25'		, 'Upgrade RAM 128 GB (DDR5 - ECC)'											, 'RAM-UPD'		,   42.48	,	  7814		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR2_C25'		, 'Upgrade RAM 192 GB (DDR5 - ECC)'											, 'RAM-UPD'		,   42.48	,	  7815		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR3_C25'		, 'Upgrade RAM 256 GB (DDR5 - ECC)'											, 'RAM-UPD'		,   84.96	,	  7816		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR4_C25'		, 'Upgrade RAM 384 GB (DDR5 - ECC)'											, 'RAM-UPD'		,  169.92	,	  7817		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR5_C25'		, 'Upgrade RAM 512 GB (DDR5 - ECC)'											, 'RAM-UPD'		,  254.88	,	  7818		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR6_C25'		, 'Upgrade RAM 768 GB (DDR5 - ECC)'											, 'RAM-UPD'		,  424.80	,	  7819		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR7_C25'		, 'Upgrade RAM 1024 GB (DDR5 - ECC)'										, 'RAM-UPD'		,  594.72	,	  7820		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR8_C25'		, 'Upgrade RAM 1280 GB (DDR5 - ECC)'										, 'RAM-UPD'		,  764.64	,	  7821		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR9_C25'		, 'Upgrade RAM 1536 GB (DDR5 - ECC)'										, 'RAM-UPD'		,  934.56	,	  7822		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR10_C25'		, 'Upgrade RAM 64 GB (DDR5 - ECC)'											, 'RAM-UPD'		,   21.24	,	  7823		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR11_C25'		, 'Upgrade RAM 96 GB (DDR5 - ECC)'											, 'RAM-UPD'		,   42.48	,	  7824		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR12_C25'		, 'Upgrade RAM 128 GB (DDR5 - ECC)'											, 'RAM-UPD'		,   63.72	,	  7825		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('MR13_C25'		, 'Upgrade RAM 2048 GB (DDR5 - ECC)'										, 'RAM-UPD'		, 1274.40	,	  7826		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('CO1_C25'		, 'PERC 11 (H755) controller'												, 'RAIDNV'		,    0.00	,	  7875		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('CO2_C25'		, 'Software'																, 'RAIDNV'		,    0.00	,	  7876		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('CO3_C25'		, 'Controller RAID 9350-8i 2GB'												, 'RAIDNV'		,    0.00	,	  7877		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('CO4_C25'		, 'Controller 9350i-16 4GB'													, 'RAIDNV'		,    0.00	,	  7878		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
																														  
			('DI1_C25'		, 'HDD SATA 4 TB'															, 'HDD'			,    8.71	,	  7798		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI2_C25'		, 'HDD SATA 8 TB'															, 'HDD'			,   15.34	,	  7799		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI3_C25'		, 'HDD SATA 12 TB'															, 'HDD'			,   20.91	,	  7800		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI4_C25'		, 'SSD SATA 960 GB'															, 'HDD'			,    7.25	,	  7801		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI5_C25'		, 'SSD SATA 1920 GB'														, 'HDD'			,   17.61	,	  7802		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI6_C25'		, 'SSD SATA 480 GB'															, 'HDD'			,    9.95	,	  7803		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI7_C25'		, 'SSD SATA 3840 GB'														, 'HDD'			,   23.57	,	  7804		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI8_C25'		, 'SSD SATA 7680 GB'														, 'HDD'			,   41.72	,	  7805		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI9_C25'		, 'SSD NVMe 960 GB'															, 'HDD'			,   41.43	,	  7806		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI10_C25'		, 'SSD NVMe 1920 GB'														, 'HDD'			,   19.74	,	  7807		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI11_C25'		, 'SSD NVMe 3840 GB'														, 'HDD'			,   46.62	,	  7808		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI12_C25'		, 'SSD NVMe 7680 GB'														, 'HDD'			,   91.56	,	  7809		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI13_C25'		, 'SSD NVMe 2 TB'															, 'HDD'			,    0.00	,	  7810		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI14_C25'		, 'SSD NVMe 1 TB'															, 'HDD'			,    0.00	,	  7811		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI15_C25'		, 'SSD NVMe 500 GB'															, 'HDD'			,    0.00	,	  7812		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DI16_C25'		, 'HDD 8TB SAS'																, 'HDD'			,   13.52	,	  7813		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('OS1_C25'		, 'AI FRAMEWORK (Ollama + WebUI) on Ubuntu 22.04'							, 'OS-Framework'	,    5.10	,	  7827		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS2_C25'		, 'AI FRAMEWORK (Ollama + WebUI) on Ubuntu 24.04'							, 'OS-Framework'	,    5.10	,	  7828		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS3_C25'		, 'Rocky Linux 9 + Latest CUDa Driver'										, 'OS-RockyLinux'	,    0.00	,	  7829		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS4_C25'		, 'Rocky Linux 8 + Latest CUDa Driver'										, 'OS-RockyLinux'	,    0.00	,	  7830		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS5_C25'		, 'Ubuntu 22.04 LTS Server Edition 64bit + Latest CUDA Driver'				, 'OS-Ubuntu'		,    0.00	,	  7831		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS6_C25'		, 'Ubuntu 24.04 LTS Server Edition 64bit + Latest CUDA Driver'				, 'OS-Ubuntu'		,    0.00	,	  7832		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS7_C25'		, 'Debian GNU/Linux 12  64bit + Latest CUDA Driver'							, 'OS-Debian'		,    0.00	,	  7833		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS8_C25'		, 'Proxmox VE 8'															, 'OS-Proxmox'		,    0.00	,	  7834		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS9_C25'		, 'CentOS 9 Stream'															, 'OS-CentOs'		,    0.00	,	  7835		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS10_C25'		, 'Almalinux 9'																, 'OS-Alma'			,    0.00	,	  7836		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS11_C25'		, 'Almalinux 8'																, 'OS-Alma'			,    0.00	,	  7837		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS12_C25'		, 'Rocky Linux 8'															, 'OS-RockyLinux'	,    0.00	,	  7838		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS13_C25'		, 'Rocky Linux 9'															, 'OS-RockyLinux'	,    0.00	,	  7839		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS14_C25'		, 'Ubuntu 22.04 LTS Server Edition 64bit'									, 'OS-Ubuntu'		,    0.00	,	  7840		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS15_C25'		, 'Ubuntu 24.04 LTS Server Edition 64bit'									, 'OS-Ubuntu'		,    0.00	,	  7841		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS16_C25'		, 'Debian GNU/Linux 11 64bit'												, 'OS-Debian'		,    0.00	,	  7842		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OS17_C25'		, 'Debian GNU/Linux 12 64bit'												, 'OS-Debian'		,    0.00	,	  7843		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('OSW1_C25'		, 'Windows Server 2022 Standard 64bit + Latest CUDA Driver'					, 'OS-Win-2022'		,    5.01	,	  7844		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW2_C25'		, 'Windows Server 2022 Datacenter  64bit + Latest CUDA Driver'				, 'OS-Win-2022'		,   34.65	,	  7845		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW3_C25'		, 'Windows Server 2025 Standard 64bit + Latest CUDA Driver'					, 'OS-Win-2025'		,    5.01	,	  7846		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW4_C25'		, 'Windows Server 2025 Datacenter  64bit + Latest CUDA Driver'				, 'OS-Win-2025'		,   34.65	,	  7847		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW5_C25'		, 'Windows Server 2019 Standard 64bit'										, 'OS-Win-2019'		,    5.01	,	  7848		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW6_C25'		, 'Windows Server 2019 Datacenter 64bit'									, 'OS-Win-2019'		,   34.65	,	  7849		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW7_C25'		, 'Windows Server 2022 Standard 64bit'										, 'OS-Win-2022'		,    5.01	,	  7850		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW8_C25'		, 'Windows Server 2022 Datacenter  64bit'									, 'OS-Win-2022'		,   34.65	,	  7851		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW9_C25'		, 'Windows Server 2025 Standard 64bit'										, 'OS-Win-2025'		,    5.01	,	  7852		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSW10_C25'	, 'Windows Server 2025 Datacenter  64bit'									, 'OS-Win-2025'		,   34.65	,	  7853		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('DB1_C25'		, 'SQL Server 2016 Web'														, 'DB-MSSQL'		,    9.38	,	  7854		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB2_C25'		, 'SQL Server 2017 Web'														, 'DB-MSSQL'		,    9.38	,	  7855		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB3_C25'		, 'SQL Server 2019 Web'														, 'DB-MSSQL'		,    9.38	,	  7856		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB4_C25'		, 'SQL Server 2022 Web'														, 'DB-MSSQL'		,    9.38	,	  7857		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB5_C25'		, 'SQL Server 2016 Standard'												, 'DB-MSSQL'		,  148.27	,	  7858		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB6_C25'		, 'SQL Server 2017 Standard'												, 'DB-MSSQL'		,  148.27	,	  7859		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB7_C25'		, 'SQL Server 2019 Standard'												, 'DB-MSSQL'		,  148.27	,	  7860		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB8_C25'		, 'SQL Server 2022 Standard'												, 'DB-MSSQL'		,  148.27	,	  7861		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB9_C25'		, 'SQL Server 2016 Enterprise'												, 'DB-MSSQL'		,  557.94	,	  7862		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB10_C25'		, 'SQL Server 2017 Enterprise'												, 'DB-MSSQL'		,  557.94	,	  7863		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB11_C25'		, 'SQL Server 2019 Enterprise'												, 'DB-MSSQL'		,  557.94	,	  7864		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('DB12_C25'		, 'SQL Server 2022 Enterprise'												, 'DB-MSSQL'		,  557.94	,	  7865		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('PSKN1_C25'	, 'Web Admin Edition (10 domains)'											, 'PSK'				,   10.57	,	  7866		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('PSKN2_C25'	, 'Web Pro Edition (30 domains)'											, 'PSK'				,   18.20	,	  7867		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('PSKN3_C25'	, 'Web Host Edition (Unlimited domains)'									, 'PSK'				,   44.13	,	  7868		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('PSKNA1_C25'	, 'Plesk Language Pack'														, 'PSKLP_15A'		,    4.96	,	  7869		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('PSKNA2_C25'	, 'Plesk Unlimited Language Packs'											, 'PSKLP_15A'		,   30.50	,	  7870		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('PSKNA3_C25'	, 'Plesk Power Pack'														, 'PSKM'			,   11.44	,	  7871		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('PSKNA4_C25'	, 'Plesk Web Presence Builder Multilanguage 30 Websites'					, 'PSKMGWP'			,    2.29	,	  7872		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('PSKNA5_C25'	, 'Plesk Web Presence Builder Multilanguage 100 Websites'					, 'PSKMGWP'			,    7.63	,	  7873		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('PSKNA6_C25'	, 'Plesk Web Presence Builder Multilanguage 1000 Websites'					, 'PSKMGWP'			,   15.25	,	  7874		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('OSL1_C25'		, 'Windows Remote Desktop Services Licenses, 5 users'						, 'OSL'			,   65.55	,		7879		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSL2_C25'		, 'Windows Remote Desktop Services Licenses, 10 users'						, 'OSL'			,  131.10	,		7880		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSL3_C25'		, 'Windows Remote Desktop Services Licenses, 20 users'						, 'OSL'			,  262.20	,		7881		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('OSL4_C25'		, 'Windows Remote Desktop Services Licenses, 50 users'						, 'OSL'			,  655.50	,		7882		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('IP_C25'		, '2nd IP Address'															, 'IP'			,    3.30	,		7883		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('IP_C25_1'		, '5 IP Addresses'															, 'IP'			,   16.52	,		7884		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('IP_C25_2'		, '10 IP Addresses'															, 'IP'			,   33.04	,		7884		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('IP_C25_3'		, '15 IP Addresses'															, 'IP'			,   49.56	,		7884		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('IP_C25_4'		, '20 IP Addresses'															, 'IP'			,   66.08	,		7884		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('IP_C25_6'		, '30 IP Addresses'															, 'IP'			,   99.12	,		7884		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('IP_C25_8'		, '40 IP Addresses'															, 'IP'			,  132.15	,		7884		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('LOC1_C25'		, 'Arezzo Campus'															, 'LOCATION'	,    0.00	,		7885		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('LOC2_C25'		, 'Global Cloud Data Center IT3 - Bergamo'									, 'LOCATION'	,    0.00	,		7886		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
																														  
			('NE1_C25'		, 'Additional Dual Port 10/25 Gigabit SFP Ethernet network card'			, 'NE'			,   13.30	,	    7890		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('NE2_C25'		, 'Additional Quad Port 10/25 Gigabit SFP Ethernet network card'			, 'NE'			,   25.50	,	    7891		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('NE3_C25'		, 'Additional Broadcom Quad Port 10/25Gbps SFP28 OCP network card'			, 'NE'			,   25.50	,	    7892		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('BF1_C25'		, 'Banda: 1 Gb/s Traffico: Illimitato'										, 'BF'			,    0.00	,	    7889		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('CR1_C25'		, 'iDRAC9'																	, 'SLA'			,    0.00	,	    7887		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),
			('CR2_C25'		, 'XClarity Controller 2 (XCC)'												, 'SLA'			,    0.00	,	    7888		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	),

			('COMDSC_C25'	, 'Sconto commitment Consip'												, 'DED-SRV'		,    0.00	,	    7893		,		NULL		,		NULL		,		NULL		,	NULL	,	NULL	)

 	print 'inzializzata tabella temporanea dei nuovi prodotti del listino'

DECLARE @MappingTypeTechnorail int
	
DECLARE @GlobalIterator int
DECLARE @MaxGlobalIterator int

SELECT @MaxGlobalIterator = MAX(Iterator), @GlobalIterator = 1
FROM   @TblNewProducts

WHILE @GlobalIterator <= @MaxGlobalIterator 
BEGIN

	--select @GlobalIterator 
	declare @NewProductCode varchar(50) 			= NULL
	declare @NewProductName nvarchar(128) 			= NULL
	declare @NewProductCategoryCode nvarchar(128) 	= NULL
	declare @NewProductPrice decimal(18,2) 			= NULL
	declare @NewProductTechnorailID int 			= NULL

	declare @NumCorePFRule 	bit 					= NULL
	declare @NumCpuPFRule	bit 					= NULL
	declare @MinCpuPFRule	bit 					= NULL
	
	declare @NumCore		int 					= NULL
	declare @NumCpu			int 					= NULL

			SELECT 
			@NewProductCode 			= ProductCode,
			@NewProductName 			= ProductName,
			@NewProductCategoryCode 	= ProductCategoryCode,
			@NewProductPrice 			= ProductPrice,
			@NewProductTechnorailID 	= ProductTechnorailID,
			@NumCorePFRule 				= NumCorePFRule,
			@NumCpuPFRule				= NumCpuPFRule,
			@MinCpuPFRule				= MinCpuPFRule,
			@NumCore					= NumCore,
			@NumCpu						= NumCpu
		FROM 
			@TblNewProducts 
		WHERE Iterator = @GlobalIterator


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		---CREA NUOVI PRODOTTI 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) + CHAR(13) + CHAR(13)
		print '--------------------------------------------------------------------------------------------------------------------------------'
		print 'GESTIONE INSERIMENTO NUOVO PRODOTTO  ' +  @NewProductName + ' - ' + @NewProductCode
		print '--------------------------------------------------------------------------------------------------------------------------------'

		declare @NewProductId int
		declare @NewProductCategoryId int
		declare @CompanyId int

		SET @NewProductId = NULL
		SET @NewProductCategoryId = NULL
		SET @CompanyId = NULL

		select @NewProductId = ProductID from COMM_Products where ProductCode = @NewProductCode
		select @NewProductCategoryId = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = @NewProductCategoryCode
		select @CompanyId = SubjectId from CUST_Subjects where SubjectCode = 'ARUBA'

		if @NewProductId is null 
		begin

			INSERT INTO [dbo].[COMM_Products]
				   ([ProductCode]
				   ,[Name]
				   ,[VatRateID]
				   ,[SellerSubjectID]
				   ,[ProductCategoryID]
				   ,[DisplayName])
			 VALUES
				   (@NewProductCode
				   ,N'' + @NewProductName + ''
				   ,1
				   ,@CompanyId
				   ,@NewProductCategoryId
				   ,@NewProductName)

			SET @NewProductId = SCOPE_IDENTITY()

			print 'inserito nuovo prodotto: '  + CAST(@NewProductId AS NVARCHAR(30))
		end
		else
		begin
			print 'prodotto già esistente: '  + CAST(@NewProductId AS NVARCHAR(30))
			update COMM_products
			   set Name = N'' + @NewProductName + '', DisplayName = N'' + @NewProductName + ''
			where ProductID = @NewProductId
			print 'aggiornato COMM_products.Name: ' + CAST(@NewProductName AS NVARCHAR(128))
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--LE PRICELISTELEM VANNO INSERITE SOLO PER IL NUOVO PRICELIST DEI SERVER DEDICATI DCSERVICE_22D
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) 
		print 'GESTIONE PRICELIST-ELEMENTS'
		print '---------------------------'

		if @NewProductCode = 'COSTO_ATTIVAZIONE_DCSERVICE'
		begin
			print 'nessuna operazione eseguita'
		end
		else
		begin

			declare @PeriodTypeId int
			select @PeriodTypeId = PeriodTypeId from COMM_PeriodTypes where Description = 'mese/i'
			   
			declare @MaxIterator INT = 0
			declare @Iterator INT  = 0

			CREATE TABLE #TblPriceLists( Iterator INT IDENTITY(1, 1), PriceListID INT )

			INSERT INTO #TblPriceLists( PriceListID )
			SELECT [PriceListID]
			  FROM [ArubaCommSys].[dbo].[COMM_PriceLists] pl
			  WHERE PriceListCode = 'CLOUDDCS_CONSIP25'
			print 'caricamento tabella temp @TblPriceLists'

			SELECT @MaxIterator = MAX(Iterator), @Iterator = 1
			FROM   #TblPriceLists

			--select @MaxIterator, @Iterator 

			WHILE @Iterator <= @MaxIterator 
			   BEGIN 

					declare @PriceListId int 
					SET @PriceListId = NULL
					select @PriceListId = PriceListId from #TblPriceLists where Iterator = @Iterator

					declare @NewPriceListElementId int
					set @NewPriceListElementId = NULL
					select @NewPriceListElementId = PriceListElementId from COMM_PriceListElements where PriceListID = @PriceListId and ProductID = @NewProductId and PricingTypeID = 2

					if @NewPriceListElementId is null 
					begin	
						INSERT INTO [dbo].[COMM_PriceListElements]
						   ([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy])
						VALUES (@NewProductPrice,12,1,@PeriodTypeId,2,@NewProductId,1,@PriceListId,GETUTCDATE(),'system')
						print 'insert - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' plist: ' + CAST(@PriceListId AS NVARCHAR(30)) + ' price: ' + CAST(@NewProductPrice AS NVARCHAR(30))
					end
					else
					begin	
						update [COMM_PriceListElements]  
						   set Price = @NewProductPrice
						 where PriceListElementID = @NewPriceListElementId
						print 'update - prod: ' + CAST(@NewProductId AS NVARCHAR(30)) + ' plist: ' + CAST(@PriceListId AS NVARCHAR(30)) + ' price: ' + CAST(@NewProductPrice AS NVARCHAR(30)) + ' prcelistelem: '+ CAST(@NewPriceListElementId AS NVARCHAR(30))
					end

					SET @Iterator = @Iterator + 1;
			   END

			DROP TABLE #TblPriceLists 
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--GESTIONE PRODUCT FEATURES (per cpu, ram e dischi)
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) 
		print 'GESTIONE PRODUCT FEATURES'
		print '-------------------------'
		
		if @NumCorePFRule = 'true'
		begin

			if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'NUM_CORE')
			begin	
				INSERT INTO [dbo].[COMM_ProductFeatures]
					   ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				 VALUES (@NewProductId,'NUM_CORE','NUMERO CORE (Per calcolo licenze)',@NumCore,10)           
				 print 'regola NUM_CORE inserita'
			end
			else
			begin 
				print 'regola NUM_CORE già presente nel db'
			end
		end

		if @NumCpuPFRule = 'true'
		begin
			if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'NUM_CPU')
			begin	
				INSERT INTO [dbo].[COMM_ProductFeatures]
					   ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				 VALUES (@NewProductId,'NUM_CPU','NUMERO CPU (Per calcolo licenze)',@NumCpu,10)           
				 print 'regola NUM_CPU inserita'
			end
			else
			begin 
				print 'regola NUM_CPU già presente nel db'
			end
		end

		if @MinCpuPFRule = 'true'
		begin
			if not exists (select 1 from COMM_ProductFeatures where ProductId = @NewProductId and ProductFeatureCode = 'MIN_CPU')
			begin	
				INSERT INTO [dbo].[COMM_ProductFeatures]
					   ([ProductID],[ProductFeatureCode],[Name],[Value],[UnitOfMeasurementID])
				 VALUES (@NewProductId,'MIN_CPU','MIN CPU (Per applicabilità)',@NumCpu,10)           
				 print 'regola MIN_CPU inserita'
			end
			else
			begin 
				print 'regola MIN_CPU già presente nel db'
			end
		end
		
		if @NumCorePFRule is null and @NumCpuPFRule is null  and @MinCpuPFRule is null 
		begin
			print 'nessuna operazione eseguita'
		end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------



		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		--MAPPINGS (SIA DI TIPO 1 CHE 2, RISPETT. VERSO IDTECHNORAIL E COD NUMERICO = 5) 
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
		print CHAR(13) + CHAR(13) 
		print 'GESTIONE MAPPING TECHNORAIL DI TIPO 1 e 2'
		print '-----------------------------------------'

		print 'mapping tipo 1:'
		if @NewProductTechnorailID > 0 and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 1 and ProductID = @NewProductId and TechnorailId = @NewProductTechnorailID)
			begin
				insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
				values(1, @NewProductId, @NewProductTechnorailID)			
				print 'mapping inserito sull''articolo' + CAST(@NewProductTechnorailID AS NVARCHAR(30)) 
			end
		else
			begin
				print 'nessuna operazione eseguita'
			end

		if @NewProductCategoryCode = 'BF'
		BEGIN
			set @MappingTypeTechnorail = 4
		END
		ELSE
		BEGIN
			set @MappingTypeTechnorail = 5
		END

		print 'mapping tipo 2:'
		if @NewProductTechnorailID > 0 and @NewProductCode <> 'COMDSC_C25' and not exists (select 1 from COMM_ProductTechnorailSingleMappings where MappingTypeID = 2 and ProductID = @NewProductId and TechnorailId = @MappingTypeTechnorail)
			begin		
				insert into COMM_ProductTechnorailSingleMappings (MappingTypeID,ProductId,TechnorailId)
				values(2, @NewProductId, @MappingTypeTechnorail)
				print 'mapping inserito sul codice numerico ' + CAST(@MappingTypeTechnorail as varchar)
			end
		else
			begin
				print 'nessuna operazione eseguita'
			end
		--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	SET @GlobalIterator = @GlobalIterator + 1
END                                                          		
--Rollback