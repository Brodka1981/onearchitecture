USE ArubaVoucher
GO
/****** Object:  StoredProcedure USP_Delete_Template  Script Date: 12/10/2015 09:39:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Delete_Template')
   exec('CREATE PROCEDURE USP_Delete_Template AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Delete_Template
	@TemplateID INT,
	@By VARCHAR(100),
	@OnUtc DATETIME
AS 
  BEGIN   
	UPDATE VoucherTemplate
	SET DeletedOnUtc = @OnUtc, DeletedBy = @By, Deleted = 1
	WHERE ID = @TemplateID	
  END
