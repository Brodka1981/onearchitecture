<#@ template language="C#" inherits="Base" #>

INSERT INTO [ReleaseNotifications]
         ([ReleaseID]
         ,[ServiceTypeCode]
         ,[NotificationTypeCode]
         ,[CreatedOnUtc]
         ,[CreatedBy])
  SELECT  @ReleaseID
         ,[ServiceTypeCode]
         ,[NotificationTypeCode]
         ,@Now
         ,@UserName
	FROM  @ReleaseNotifications rn
   WHERE  NOT EXISTS (
			SELECT 1 
			  FROM [ReleaseNotifications]
			 WHERE [ReleaseID] = @ReleaseID
			   AND [ServiceTypeCode] = rn.[ServiceTypeCode]
			   AND [NotificationTypeCode] = rn.[NotificationTypeCode]
		  );

DELETE [ReleaseNotifications]
 WHERE [ReleaseID] = @ReleaseID
   AND NOT EXISTS (
			SELECT 1
			  FROM @ReleaseNotifications rn
			 WHERE [ServiceTypeCode] = rn.[ServiceTypeCode]
			   AND [NotificationTypeCode] = rn.[NotificationTypeCode]
	   );
