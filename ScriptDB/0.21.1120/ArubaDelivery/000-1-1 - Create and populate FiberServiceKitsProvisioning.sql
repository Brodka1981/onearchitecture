USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceKitsProvisioning')
BEGIN

	CREATE TABLE FiberServiceKitsProvisioning(
		Kit VARCHAR(100) NOT NULL,
		ProvinceCode NVARCHAR(2) NOT NULL,
	CONSTRAINT [PK_FiberServiceKitsProvisioning] PRIMARY KEY (Kit, ProvinceCode))

END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceKitsProvisioning') AND [name] = 'IX_FiberServiceKitsProvisioning_ProvinceCode')
BEGIN
	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceKitsProvisioning_ProvinceCode ON FiberServiceKitsProvisioning(ProvinceCode)
END


IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'AG')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'AG')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'AL')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'AL')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'AN')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'AN')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'AO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'AO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'AP')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'AP')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'AQ')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'AQ')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'AR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'AR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'AT')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'AT')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'AV')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'AV')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BA')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'BA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BG')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'BG')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BI')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'BI')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BL')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'BL')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BN')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'BN')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'BO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'BR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BS')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'BS')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BT')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'BT')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'BZ')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'BZ')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CA')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'CA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CB')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'CB')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CE')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'CE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CH')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'CH')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CL')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'CL')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CN')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'CN')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'CO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'CR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CS')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'CS')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CT')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'CT')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'CZ')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'CZ')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'EN')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'EN')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'FC')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'FC')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'FE')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'FE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'FG')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'FG')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'FI')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'FI')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'FM')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'FM')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'FR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'FR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'GE')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'GE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'GO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'GO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'GR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'GR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'IM')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'IM')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'IS')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'IS')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'KR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'KR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'LC')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'LC')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'LE')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'LE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'LI')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'LI')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'LO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'LO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'LT')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'LT')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'LU')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'LU')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'MB')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'MB')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'MC')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'MC')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'ME')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'ME')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'MI')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'MI')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'MN')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'MN')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'MO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'MO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'MS')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'MS')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'MT')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'MT')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'NA')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'NA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'NO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'NO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'NU')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'NU')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'OR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'OR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PA')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'PA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PC')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'PC')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PD')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'PD')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PE')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'PE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PG')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'PG')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PI')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'PI')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PN')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'PN')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'PO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'PR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PT')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'PT')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PU')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'PU')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PV')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'PV')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'PZ')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'PZ')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'RA')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'RA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'RC')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'RC')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'RE')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'RE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'RG')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'RG')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'RI')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'RI')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'RM')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'RM')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'RN')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'RN')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'RO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'RO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'SA')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'SA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'SI')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_AR_001', 'SI')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'SO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'SO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'SP')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'SP')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'SR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'SR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'SS')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'SS')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'SU')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'SU')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'SV')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'SV')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'TA')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'TA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'TE')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'TE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'TN')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'TN')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'TO')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'TO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'TP')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'TP')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'TR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'TR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'TS')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'TS')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'TV')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'TV')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'UD')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'UD')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'VA')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'VA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'VB')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'VB')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'VC')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'VC')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'VE')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'VE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'VI')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'VI')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'VR')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_BG_002', 'VR')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'VT')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'VT')

IF NOT EXISTS (SELECT 1 FROM FiberServiceKitsProvisioning WHERE ProvinceCode = 'VV')
	INSERT INTO FiberServiceKitsProvisioning(Kit, ProvinceCode)
	VALUES ('ARU_RM_001', 'VV')