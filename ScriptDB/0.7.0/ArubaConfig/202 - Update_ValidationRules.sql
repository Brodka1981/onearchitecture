USE [ArubaConfig]
GO
SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS(SELECT 1 AS X FROM [dbo].[ValidationRules] WHERE [ValidationRuleID] = 230)
BEGIN
	INSERT [dbo].[ValidationRules] ([ValidationRuleID], [EntityName], [PropertyName], [CompanyID], [ProductFamilyID], [ProductID], [IsMandatory], [ValidationRegex], [ErrorCodeID], [MinValue], [MaxValue], [ReferencePropertyValidationRuleID], [Description], [CustomValidationKey], [IsReadonly])
		VALUES (230, N'Aruba.Business.DTO.ChangePasswordDetails', N'NewPassword', NULL, NULL, NULL, 1, N'^(?=.*\d)(?=.*[a-z])[^A-Z]{8,13}$', 17, NULL, NULL, NULL, NULL, NULL, 0)
END
ELSE
BEGIN
	UPDATE [dbo].[ValidationRules] 
	SET [ValidationRegex] = N'^(?=.*\d)(?=.*[a-z])[^A-Z]{8,13}$'
	WHERE [ValidationRuleID] = 230
END

GO

COMMIT
GO
