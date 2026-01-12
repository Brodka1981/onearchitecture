USE [ArubaCommSys]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_TMP_InsertBlackListItem')
	DROP PROCEDURE dbo.[_TMP_InsertBlackListItem];
GO

CREATE procedure [dbo].[_TMP_InsertBlackListItem]
	@Item nvarchar(255),
	@ItemTypeID int,
	@CreatedBy nvarchar(64),
    @Description nvarchar(1024)
As
BEGIN
	
    IF NOT EXISTS(SELECT * FROM [dbo].[CUST_BlackListItems] WHERE [Item] = @Item AND [ItemTypeID] = @ItemTypeID)
	BEGIN
		EXECUTE [dbo].[CreateBlackListItem] @Item, @ItemTypeID, @CreatedBy, @Description;
	END
	ELSE
	BEGIN
		PRINT 'Item ''' + @Item + ''' already exists';
	END
END
GO

DECLARE @DefaultCreatedBy nvarchar(64) = 'Cloud';
DECLARE @DefaultDescription nvarchar(1024) = 'Production - Cloud French';

-- ItemTypeID
-- 1: PhoneNumber
-- 2: EMail
-- 3: IPAddress
-- 4: Domain

--
-- Domains
--
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trash-mail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 're-gister.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trash-me.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'you-spam.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'fake-box.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'opentrash.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'shitmail.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'temp-mail.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spybox.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempmail.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'fakeinbox.com', 4, @DefaultCreatedBy, @DefaultDescription;

--
-- Finalize
--
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_TMP_InsertBlackListItem')
	DROP PROCEDURE dbo.[_TMP_InsertBlackListItem];
GO


