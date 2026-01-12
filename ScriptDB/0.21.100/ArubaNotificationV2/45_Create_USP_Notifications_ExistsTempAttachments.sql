SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_ExistsTempAttachments')
	DROP PROCEDURE [dbo].[USP_Notifications_ExistsTempAttachments]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_ExistsTempAttachments]
	@FilePaths XML
AS
BEGIN

	/* 
	Parsing @FilePaths 
	(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev3/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/AttachmentsCollection.cs)
	*/
	DECLARE @tmpAtt TABLE([FilePath] NVARCHAR(1000));
	INSERT INTO @tmpAtt ([FilePath])
	(SELECT
		x.v.value('(Path/text())[1]', 'varchar(50)') [FilePath]
	FROM @FilePaths.nodes('//AttachmentsCollection/Items/Attachment') x(v))


	SELECT  inp.[FilePath]
		   ,  (CASE WHEN a.[TempAttachmentID] IS NULL 
					THEN CAST(1 AS BIT)
					ELSE CAST(0 AS BIT)
			   END) [ToDelete]
	  FROM      @tmpAtt inp
 LEFT JOIN      [TemporaryAttachments] a
		ON    a.[FilePath] = inp.[FilePath]

END
GO

COMMIT TRAN
GO
