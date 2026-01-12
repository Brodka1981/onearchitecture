USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[FiberServiceAnonymizeContactData]
(	
	@ServiceId INT
)
AS
BEGIN
        
--ContactFirstName
DECLARE @ContactFirstName NVARCHAR(MAX) = TRIM((SELECT ContactFirstName FROM FiberServices WHERE ServiceId = @ServiceId)); 

IF(LEN(@ContactFirstName) > 1)
BEGIN

DECLARE @ContactFirstNameAnonymizedP1 NVARCHAR(MAX)
DECLARE @ContactFirstNameAnonymizedP2 NVARCHAR(MAX)

IF(LEN(@ContactFirstName) > 3)
 BEGIN
	SELECT @ContactFirstNameAnonymizedP1  = REPLACE(SUBSTRING(TRIM(@ContactFirstName), 1, LEN(@ContactFirstName) -3), SUBSTRING(TRIM(@ContactFirstName), 1, LEN(@ContactFirstName) -3), REPLICATE('*', LEN(@ContactFirstName) -3))
	SELECT @ContactFirstNameAnonymizedP2 = SUBSTRING(TRIM(@ContactFirstName), LEN(@ContactFirstNameAnonymizedP1) + 1, 3)
 END

IF(LEN(@ContactFirstName) = 3)
 BEGIN
	SELECT @ContactFirstNameAnonymizedP1  = SUBSTRING(TRIM(@ContactFirstName), 1, 1)
	SELECT @ContactFirstNameAnonymizedP2 = '**'
 END

IF(LEN(@ContactFirstName) = 2)
 BEGIN
	SELECT @ContactFirstNameAnonymizedP1  = SUBSTRING(TRIM(@ContactFirstName), 1, 1)
	SELECT @ContactFirstNameAnonymizedP2 = '*'
 END

 UPDATE FiberServices
	 SET ContactFirstName = @ContactFirstNameAnonymizedP1 + @ContactFirstNameAnonymizedP2
	 WHERE ServiceId = @ServiceId; 
END

--ContactLastName
DECLARE @ContactLastName NVARCHAR(MAX) = TRIM((SELECT ContactLastName FROM FiberServices WHERE ServiceId = @ServiceId));

IF(LEN(@ContactLastName) > 1)
BEGIN

DECLARE @ContactLastNameAnonymizedP2 NVARCHAR(MAX);
DECLARE @ContactLastNameAnonymizedP1 NVARCHAR(MAX);

IF(LEN(@ContactLastName) > 3)
 BEGIN
	SELECT @ContactLastNameAnonymizedP1 = REPLACE(SUBSTRING(TRIM(@ContactLastName), 1, LEN(@ContactLastName) -3), SUBSTRING(TRIM(@ContactLastName), 1, LEN(@ContactLastName) -3), REPLICATE('*', LEN(@ContactLastName) -3))
	SELECT @ContactLastNameAnonymizedP2 = SUBSTRING(TRIM(@ContactLastName), LEN(@ContactLastNameAnonymizedP1) + 1, 3)
 END

IF(LEN(@ContactLastName) = 3)
 BEGIN
	SELECT @ContactLastNameAnonymizedP1  = SUBSTRING(TRIM(@ContactLastName), 1, 1)
	SELECT @ContactLastNameAnonymizedP2 = '**'
 END

IF(LEN(@ContactLastName) = 2)
 BEGIN
	SELECT @ContactLastNameAnonymizedP1  = SUBSTRING(TRIM(@ContactLastName), 1, 1)
	SELECT @ContactLastNameAnonymizedP2 = '*'
 END

	UPDATE FiberServices
	 SET ContactLastName = @ContactLastNameAnonymizedP1 + @ContactLastNameAnonymizedP2
	 WHERE ServiceId = @ServiceId; 
END

--ContactPhoneNumber
DECLARE @ContactPhoneNumber NVARCHAR(MAX) = TRIM((SELECT ContactPhoneNumber FROM FiberServices WHERE ServiceId = @ServiceId));

IF(LEN(@ContactPhoneNumber) > 3)
BEGIN

DECLARE @ContactPhoneNumberAnonymizedP1 NVARCHAR(MAX) = REPLACE(SUBSTRING(TRIM(@ContactPhoneNumber), 1, LEN(@ContactPhoneNumber) -3), SUBSTRING(TRIM(@ContactPhoneNumber), 1, LEN(@ContactPhoneNumber) -3), REPLICATE('*', LEN(@ContactPhoneNumber) -3))
DECLARE @ContactPhoneNumberAnonymizedP2 NVARCHAR(MAX) = SUBSTRING(TRIM(@ContactPhoneNumber), LEN(@ContactPhoneNumberAnonymizedP1) + 1, 3)

	UPDATE FiberServices
	 SET ContactPhoneNumber= @ContactPhoneNumberAnonymizedP1 + @ContactPhoneNumberAnonymizedP2
	 WHERE ServiceId = @ServiceId; 
END


END
GO


