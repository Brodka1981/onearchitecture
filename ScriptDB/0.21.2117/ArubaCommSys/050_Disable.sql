USE [ArubaCommSys]
GO

SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

DECLARE @ConventionCode VARCHAR(20) = 'CNSCNG25',
		@ConventionID INT = NULL,
		@Today DATETIME = GETUTCDATE(),
		@End DATETIME = '2024-12-31 00:00:00.000'; --OLD VALUE: 2099-12-31 00:00:00.000

SELECT @ConventionID = ConventionID  
  FROM [ArubaCommSys].[dbo].[COMM_Conventions]
 WHERE ConventionCode = @ConventionCode
   AND ExpiresOnUtc >= @Today 

IF(@ConventionID IS NULL OR @ConventionID <= 0 )
	THROW 50100, 'Convention NOT FOUND OR DISABLED', 14

--2099-12-31 00:00:00.000
UPDATE [ArubaCommSys].[dbo].[COMM_Conventions]
   SET ExpiresOnUtc = @End
 WHERE ConventionID = @ConventionID