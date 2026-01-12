USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertImportLogFileDetail')
DROP PROCEDURE InsertImportLogFileDetail
GO

CREATE PROCEDURE [dbo].[InsertImportLogFileDetail]
	@ImportLogID int,
	@FileName nvarchar(255),
	@FileLastWriteDate datetime,
	@ImportLogFileDetailId INT = NULL OUTPUT
AS
BEGIN
	
	insert into ImportLogFileDetails (ImportLogId,FileName,FileLastWriteDate)
	values(@ImportLogID,@FileName,@FileLastWriteDate)

	SET @ImportLogFileDetailId = SCOPE_IDENTITY()		

END
GO


