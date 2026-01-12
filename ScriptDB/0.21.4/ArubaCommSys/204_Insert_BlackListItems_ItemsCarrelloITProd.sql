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

DECLARE @DefaultCreatedBy nvarchar(64) = 'CarrelloIT';
DECLARE @DefaultDescription nvarchar(1024) = 'Production - CarrelloIT';

-- ItemTypeID
-- 1: PhoneNumber
-- 2: EMail
-- 3: IPAddress
-- 4: Domain

--
-- Phones
--
-- ​Ticket ID: WAMRJM-96303 - cellulari blacklist
-- TQ 4673
--
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 625769882', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7481337249', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 671548850', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+212 612556340', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3826744635', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7482926770', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3475585354', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3726733923', 1, @DefaultCreatedBy, @DefaultDescription;

--
-- Phones
--
-- ​Ticket ID: GJELWL-96612 - blacklist cellulari
-- TQ 4715
--
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3826733923', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 4696172070', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3645638984', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3512571941', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 674533544', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+34 674533544', 1, @DefaultCreatedBy, @DefaultDescription;

--
-- Phones
--
-- ​Ticket ID: ONHHUB-96872 - blacklist cellulari - ForbiddenMobilePhones
-- TQ 4757
--
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3512337318', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3512170617', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+40 758794171', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+212 607866021', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+212 60786621', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 664109', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 786966450', 1, @DefaultCreatedBy, @DefaultDescription;

--
-- Finalize
--
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_TMP_InsertBlackListItem')
	DROP PROCEDURE dbo.[_TMP_InsertBlackListItem];
GO


