USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.CUST_Regions') AND type = N'U')
BEGIN

	CREATE TABLE dbo.CUST_Regions
	(
        RegionID INT IDENTITY(1,1) NOT NULL,
        CountryID INT NOT NULL,
		NameEnglish VARCHAR(64) NOT NULL,

		CONSTRAINT PK_CUST_Regions PRIMARY KEY CLUSTERED (RegionID ASC),

        CONSTRAINT FK_CUST_Regions_CountryID FOREIGN KEY (CountryID) REFERENCES CUST_Countries(CountryID),
	) ON [PRIMARY]

    ALTER TABLE dbo.CUST_Provinces
        ADD RegionID INT NULL;

    ALTER TABLE dbo.CUST_Provinces
        ADD CONSTRAINT FK_CUST_Provinces_RegionID FOREIGN KEY (RegionID) REFERENCES CUST_Regions(RegionID);

END
GO

IF (SELECT COUNT(*) FROM dbo.CUST_Regions) = 0
BEGIN

    DECLARE @ItalyCountryID INT;
    SELECT @ItalyCountryID = CountryID
        FROM CUST_Countries
        WHERE IsoCode = 'IT';

    INSERT INTO dbo.CUST_Regions (CountryID, NameEnglish) VALUES
        (@ItalyCountryID, 'Abruzzo'),
        (@ItalyCountryID, 'Basilicata'),
        (@ItalyCountryID, 'Calabria'),
        (@ItalyCountryID, 'Campania'),
        (@ItalyCountryID, 'Emilia Romagna'),
        (@ItalyCountryID, 'Friuli Venezia Giulia'),
        (@ItalyCountryID, 'Lazio'),
        (@ItalyCountryID, 'Liguria'),
        (@ItalyCountryID, 'Lombardia'),
        (@ItalyCountryID, 'Marche'),
        (@ItalyCountryID, 'Molise'),
        (@ItalyCountryID, 'Piemonte'),
        (@ItalyCountryID, 'Puglia'),
        (@ItalyCountryID, 'Sardegna'),
        (@ItalyCountryID, 'Sicilia'),
        (@ItalyCountryID, 'Toscana'),
        (@ItalyCountryID, 'Trentino Alto Adige'),
        (@ItalyCountryID, 'Umbria'),
        (@ItalyCountryID, 'Valle d''Aosta'),
        (@ItalyCountryID, 'Veneto');

    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Abruzzo') WHERE CountryID = @ItalyCountryID AND Code IN ('AQ', 'CH', 'PE', 'TE')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Basilicata') WHERE CountryID = @ItalyCountryID AND Code IN ('MT', 'PZ')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Calabria') WHERE CountryID = @ItalyCountryID AND Code IN ('CS', 'CZ', 'KR', 'RC', 'VV')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Campania') WHERE CountryID = @ItalyCountryID AND Code IN ('AV', 'BN', 'CE', 'NA', 'SA')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Emilia Romagna') WHERE CountryID = @ItalyCountryID AND Code IN ('BO', 'FC', 'FE', 'MO', 'PC', 'PR', 'RA', 'RE', 'RN')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Friuli Venezia Giulia') WHERE CountryID = @ItalyCountryID AND Code IN ('GO', 'PN', 'TS', 'UD')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Lazio') WHERE CountryID = @ItalyCountryID AND Code IN ('FR', 'LT', 'RI', 'RM', 'VT')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Liguria') WHERE CountryID = @ItalyCountryID AND Code IN ('GE', 'IM', 'SP', 'SV')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Lombardia') WHERE CountryID = @ItalyCountryID AND Code IN ('BG', 'BS', 'CO', 'CR', 'LC', 'LO', 'MB', 'MI', 'MN', 'PV', 'SO', 'VA')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Marche') WHERE CountryID = @ItalyCountryID AND Code IN ('AN', 'AP', 'FM', 'MC', 'PU')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Molise') WHERE CountryID = @ItalyCountryID AND Code IN ('CB', 'IS')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Piemonte') WHERE CountryID = @ItalyCountryID AND Code IN ('AL', 'AT', 'BI', 'CN', 'NO', 'TO', 'VB', 'VC')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Puglia') WHERE CountryID = @ItalyCountryID AND Code IN ('BA', 'BR', 'BT', 'FG', 'LE', 'TA')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Sardegna') WHERE CountryID = @ItalyCountryID AND Code IN ('CA', 'NU', 'OR', 'SS', 'SU')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Sicilia') WHERE CountryID = @ItalyCountryID AND Code IN ('AG', 'CL', 'CT', 'EN', 'ME', 'PA', 'RG', 'SR', 'TP')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Toscana') WHERE CountryID = @ItalyCountryID AND Code IN ('AR', 'FI', 'GR', 'LI', 'LU', 'MS', 'PI', 'PO', 'PT', 'SI')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Trentino Alto Adige') WHERE CountryID = @ItalyCountryID AND Code IN ('BZ', 'TN')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Umbria') WHERE CountryID = @ItalyCountryID AND Code IN ('PG', 'TR')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Valle d''Aosta') WHERE CountryID = @ItalyCountryID AND Code IN ('AO')
    UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Veneto') WHERE CountryID = @ItalyCountryID AND Code IN ('BL', 'PD', 'RO', 'TV', 'VE', 'VI', 'VR')

	-- Suppressed (Sardegna)
	UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Sardegna') WHERE CountryID = @ItalyCountryID AND Code IN ('CI', 'VS', 'OG', 'OT')

	-- Lost after WW2 (ca. 1947)
	UPDATE CUST_Provinces SET RegionID=(SELECT RegionID FROM CUST_Regions WHERE NameEnglish='Friuli Venezia Giulia') WHERE CountryID = @ItalyCountryID AND Code IN ('FU', 'PL', 'ZA')

END
