SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBlackListPhoneNumberInfo')
	DROP PROCEDURE dbo.[GetBlackListPhoneNumberInfo]
GO

CREATE PROCEDURE [dbo].[GetBlackListPhoneNumberInfo]
	@PhoneNumber varchar(50)
AS
BEGIN

	SET @PhoneNumber = REPLACE(@PhoneNumber, ' ', '');

	IF NOT (LEN(@PhoneNumber) < 2 OR 
		LEFT(@PhoneNumber, 1) <> '+' OR 
		ISNUMERIC(@PhoneNumber) <> 1 )
	BEGIN
		SELECT c.IsoCode AS IsoCode, c.PhonePrefix AS PhonePrefix, SUBSTRING(@PhoneNumber, LEN(c.PhonePrefix) + 1, LEN(@PhoneNumber) - LEN(c.PhonePrefix)) AS PhoneNumber
		FROM [dbo].[CUST_Countries] c 
		WHERE 
			c.PhonePrefix LIKE '' + LEFT(@PhoneNumber, LEN(c.PhonePrefix)) + ''
		ORDER BY IsoCode
	END

END
GO

COMMIT
GO
