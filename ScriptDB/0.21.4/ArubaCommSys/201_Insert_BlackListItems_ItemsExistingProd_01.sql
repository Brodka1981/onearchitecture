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
DECLARE @DefaultDescription nvarchar(1024) = 'Production - Cloud Store';

-- ItemTypeID
-- 1: PhoneNumber
-- 2: EMail
-- 3: IPAddress
-- 4: Domain

--
-- Domains
--
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'yopmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'jourrapide.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'crazespaces.pw', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'armyspy.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'cuvox.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dayrep.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'einrot.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'fleckens.hu', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'gustr.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'jourrapide.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'rhyta.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'superrito.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'teleworm.us', 4, @DefaultCreatedBy, @DefaultDescription;

--
-- Phones
--
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+40 728515514', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+66 956561172', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+91 8527825088', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 8574008599', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+372 55912774', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+91 8527829571', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+34 697379985', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+66 973212562', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+49 15175631446', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+7 9052383674', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 753728764', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3512050420', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7554950048', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 4155793079', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+52 5549998563', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 4403164339', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 5795000744', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 5874103558', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+49 15735982502', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 5876000390', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 5876000406', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 5878030744', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 5878031134', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 6476940488', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 8455766055', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+32 460200971', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+32 460201144', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+370 66841226', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+358 4573963673', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7903524281', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7903560272', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7903569267', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+46 769438490', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+46 769438850', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+46 769439083', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+46 769439309', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+48 732483560', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+48 732483659', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+852 64522804', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 5878050315', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 2898043681', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 4188003660', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 2894320292', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 2102390602', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 2409494046', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 5205829938', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 7787262301', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 2894330303', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+49 1771789264', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+46 766920004', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+46 766920045', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+46 766920093', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+46 766920094', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7441906845', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7441906544', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7441907786', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 6203817412', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 2542365082', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 6062681452', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 9102906772', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 03384548292', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 782828659', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 783525706', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 0650045657', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 762319855', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 1138680848', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 752194779', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3512050374', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+40 725084630', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+66 973212554', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+91 7042424706', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 6174639307', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+49 1759760790', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+359 897249571', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+7 9602214983', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 6306968544', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+34 674908428', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+91 7042424697', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 753336591', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3512170743', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7539474727', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 4159644341', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 625897597', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 754132943', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3498145451', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3454683435', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 663242804', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3465270077', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 391431311', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 751097311', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 9704260140', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3512170617', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3801778241', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3635344232', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3936663512', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3885764594', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3891159205', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 782971811', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 3362334240', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3485427707', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 0625897597', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 33782971811', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 62334240', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 2035990836', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3246502150', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3425214854', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+32 465958219', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 959859494', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 3048674248', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3309556556', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+40 758795320', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 674736587', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+32 465202247', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7440064678', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+31 626424151', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 0753416602', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 755156370', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 6039202010', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 681591082', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 752983785', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 594030303', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 693930202', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 698492375', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 660193292', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3315827648', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3405486017', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3512337318', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 648465481', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 676906750', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+49 1771789261', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 678542158', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 674736257', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 751399687', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 751460811', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3784462562', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7967886735', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3392746674', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 782807186', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 686901231', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+32 489688682', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 647613255', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3635344211', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7481439219', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 698492375', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 698351216', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 669941340', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 781690011', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 628933379', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 783400817', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+32 465316168', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 365425344', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7596857313', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 698492370', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 684525733', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3826833836', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+49 15216112149', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 658412565', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+1 6133192836', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3281138971', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3864655746', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+31 613811895', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 789806402', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3764755847', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+40 758794273', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+32 466243654', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3875744645', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+420 775947248', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3826744635', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3926844836', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 698473877', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 671673721', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3896896196', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+55 99992120115', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3874755845', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+49 17668110702', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 673555671', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3925844735', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 687540258', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+44 7482926770', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+33 798492375', 1, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '+39 3764755743', 1, @DefaultCreatedBy, @DefaultDescription;

--
-- Finalize
--
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_TMP_InsertBlackListItem')
	DROP PROCEDURE dbo.[_TMP_InsertBlackListItem];
GO


