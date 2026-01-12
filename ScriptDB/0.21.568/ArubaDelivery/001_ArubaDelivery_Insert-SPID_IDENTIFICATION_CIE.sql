USE ArubaDelivery
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- SET VALUE
DECLARE @RecordID INT = 0,
        @EletronicCode VARCHAR(250) = 'SPID_IDENTIFICATION_CIE',
        @EletronicDescription VARCHAR(250)  = 'SPID Identity Cie';

-- GET MAX ID FROM [SpidIdentificationTypes
SELECT  @RecordID = MAX(Id)
  FROM [ArubaDelivery].[dbo].[SpidIdentificationTypes] 

-- DON'T IF EXISTS 
IF(
    NOT EXISTS
    (
        SELECT 1 
        FROM [ArubaDelivery].[dbo].[SpidIdentificationTypes] 
        WHERE Code = @EletronicCode
    ) 
    AND @RecordID > 0 )
BEGIN

-- insert 
        SET @RecordID = @RecordID + 1
        INSERT INTO [ArubaDelivery].[dbo].[SpidIdentificationTypes] (Id,Code, Description)
        VALUES (@RecordID, @EletronicCode, @EletronicDescription)
    
END 

