USE ArubaNotification
GO

IF NOT EXISTS (SELECT * FROM ServiceTypes WHERE ServiceTypeName = 'SPID')
BEGIN
	
	INSERT INTO ServiceTypes
           (ServiceTypeID
           ,ServiceTypeName
           ,CreatedOnUtc
           ,CreatedBy
           ,ModifiedOnUtc
           ,ModifiedBy)
     VALUES
           (34
           ,'SPID'
           ,GETUTCDATE()
           ,'system'
           ,NULL
           ,NULL)

END
