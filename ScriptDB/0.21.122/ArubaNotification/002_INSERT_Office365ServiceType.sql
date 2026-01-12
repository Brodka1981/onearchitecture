USE ArubaNotification
GO

IF NOT EXISTS (SELECT * FROM ServiceTypes WHERE ServiceTypeName = 'Office365')
BEGIN
	
	INSERT INTO ServiceTypes
           (ServiceTypeID
           ,ServiceTypeName
           ,CreatedOnUtc
           ,CreatedBy
           ,ModifiedOnUtc
           ,ModifiedBy)
     VALUES
           (32
           ,'Office365'
           ,GETUTCDATE()
           ,'system'
           ,NULL
           ,NULL)

END
