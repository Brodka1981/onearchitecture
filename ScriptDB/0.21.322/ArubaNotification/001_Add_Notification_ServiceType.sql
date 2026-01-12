USE [ArubaNotification]
GO
		   
   IF NOT EXISTS (SELECT * FROM ServiceTypes WHERE ServiceTypeName = 'SSL DV Certificate')
   BEGIN
       INSERT INTO ServiceTypes
           (ServiceTypeID
		   ,ServiceTypeName
           ,CreatedOnUtc
           ,CreatedBy
           ,ModifiedOnUtc
           ,ModifiedBy)
     VALUES
           ((SELECT MAX(ServiceTypeID) + 1 FROM ServiceTypes)
		   ,'SSL DV Certificate'
           ,GETUTCDATE()
           ,'system'
           ,NULL
           ,NULL)
   END
GO


