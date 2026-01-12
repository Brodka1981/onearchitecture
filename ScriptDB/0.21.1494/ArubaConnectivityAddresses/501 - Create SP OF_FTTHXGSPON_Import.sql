USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'OF_FTTHXGSPON_Import')
    DROP PROCEDURE [dbo].[OF_FTTHXGSPON_Import]
GO

CREATE PROCEDURE [dbo].[OF_FTTHXGSPON_Import]
(
    @CSVFilePath VARCHAR(1000)
)
AS
BEGIN

    -- table representing the coverage file in-DB
    IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'OF_FTTHXGSPON_ImportResult')
    BEGIN
        DROP TABLE OF_FTTHXGSPON_ImportResult
    END

    CREATE TABLE OF_FTTHXGSPON_ImportResult (
        Pop VARCHAR(50)
    )

    -- loading data in 1:1 form into the DB
    EXEC ('BULK INSERT OF_FTTHXGSPON_ImportResult FROM ''' + @CSVFilePath + ''' WITH ( DATAFILETYPE = ''char'', FIRSTROW = 2, ROWTERMINATOR = ''0x0a'' )')

    IF NOT EXISTS (SELECT 1 FROM OF_FTTHXGSPON_ImportResult)
    BEGIN
        RAISERROR('No records loaded from the input file.', 16, 1)
        RETURN
    END

    BEGIN TRANSACTION

        DELETE FROM OF_FTTHXGSPON_Coverage

        INSERT INTO OF_FTTHXGSPON_Coverage (
            Pop
        )
        SELECT
            DISTINCT UPPER(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(Pop,CHAR(9),' '),CHAR(10),' '),CHAR(11),' '),CHAR(12),' '),CHAR(13),' '))))
        FROM OF_FTTHXGSPON_ImportResult

    COMMIT TRANSACTION

END