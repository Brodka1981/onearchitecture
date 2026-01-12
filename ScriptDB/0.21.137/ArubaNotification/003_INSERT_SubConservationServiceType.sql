USE ArubaNotification
GO

IF NOT EXISTS (SELECT * FROM ServiceTypes WHERE ServiceTypeName = 'SubConservation')
BEGIN
	
	INSERT INTO ServiceTypes
           (ServiceTypeID
           ,ServiceTypeName
           ,CreatedOnUtc
           ,CreatedBy
           ,ModifiedOnUtc
           ,ModifiedBy)
     VALUES
           (33
           ,'SubConservation'
           ,GETUTCDATE()
           ,'system'
           ,NULL
           ,NULL)

END
