USE [ArubaMessageBroker]
GO

BEGIN TRANSACTION
-- WFFixGatewayEdgeCommercialContract
DECLARE @SchedulerID INT,
		@Name NVARCHAR(250) = 'COMMERCIALCONTRACT_FIXGATEWAYEDGE'	        
        --		
		
IF EXISTS (SELECT 1 FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)
BEGIN
	SET @SchedulerID = (SELECT SchedulerID FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)
	
	UPDATE Scheduler SET 
		ExpiryDate = DATEADD(DD,7,InitialDate),
		Enabled = 1		
	WHERE SchedulerID = @SchedulerID

END
GO

COMMIT