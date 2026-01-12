SET XACT_ABORT ON
BEGIN TRAN

DELETE FROM [dbo].[ValidationRules]
WHERE ValidationRuleID in (1840)

DELETE FROM [dbo].[ErrorCodes]
WHERE ErrorCodeID in (1030)

SET IDENTITY_INSERT [dbo].[ErrorCodes] ON 

INSERT [dbo].[ErrorCodes] ([ErrorCodeID], [ErrorCodeFamilyID], [ErrorCode], [Description]) VALUES (1030, 1, N'1030', N'The email Address is not valid')

SET IDENTITY_INSERT [dbo].[ErrorCodes] OFF

SET IDENTITY_INSERT [dbo].[ValidationRules] ON 

INSERT [dbo].[ValidationRules] ([ValidationRuleID], [EntityName], [PropertyName], [CompanyID], [ProductFamilyID], [ProductID], [IsMandatory], [ValidationRegex], [ErrorCodeID], [MinValue], [MaxValue], [ReferencePropertyValidationRuleID], [Description], [CustomValidationKey], [IsReadonly]) VALUES (1840, N'Aruba.Business.DTO.Mailbox', N'MailboxName', NULL, NULL, NULL, 0, N'\A(?:[a-z0-9!#$%&''*+/=?^_''{|}~-]+(?:\.[a-z0-9!#$%&''*+/=?^_''{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z', 1030, NULL, NULL, NULL, NULL, NULL, 0)

SET IDENTITY_INSERT [dbo].[ValidationRules] OFF

COMMIT