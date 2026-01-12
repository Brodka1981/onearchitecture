SET XACT_ABORT ON
BEGIN TRAN

DELETE FROM [dbo].[ValidationRules]
WHERE ValidationRuleID in (1833,1835)

DELETE FROM [dbo].[ErrorCodes]
WHERE ErrorCodeID in (1028,1029)

SET IDENTITY_INSERT [dbo].[ErrorCodes] ON 

INSERT [dbo].[ErrorCodes] ([ErrorCodeID], [ErrorCodeFamilyID], [ErrorCode], [Description]) VALUES (1028, 1, N'1028', N'The IPv4 Address is not valid')
INSERT [dbo].[ErrorCodes] ([ErrorCodeID], [ErrorCodeFamilyID], [ErrorCode], [Description]) VALUES (1029, 1, N'1029', N'The HostName is not valid')

SET IDENTITY_INSERT [dbo].[ErrorCodes] OFF

SET IDENTITY_INSERT [dbo].[ValidationRules] ON 

INSERT [dbo].[ValidationRules] ([ValidationRuleID], [EntityName], [PropertyName], [CompanyID], [ProductFamilyID], [ProductID], [IsMandatory], [ValidationRegex], [ErrorCodeID], [MinValue], [MaxValue], [ReferencePropertyValidationRuleID], [Description], [CustomValidationKey], [IsReadonly]) VALUES (1833, N'Aruba.Business.DTO.AuthoritativeDNS', N'IPv4', NULL, NULL, NULL, 0, N'\b(?:\d{1,3}\.){3}\d{1,3}\b', 1028, NULL, NULL, NULL, NULL, NULL, 0)
INSERT [dbo].[ValidationRules] ([ValidationRuleID], [EntityName], [PropertyName], [CompanyID], [ProductFamilyID], [ProductID], [IsMandatory], [ValidationRegex], [ErrorCodeID], [MinValue], [MaxValue], [ReferencePropertyValidationRuleID], [Description], [CustomValidationKey], [IsReadonly]) VALUES (1835, N'Aruba.Business.DTO.AuthoritativeDNS', N'Host', NULL, NULL, NULL, 0, N'^(([a-zA-Z0-9]|[a-zA-Z0-9][a-zA-Z0-9\-]*[a-zA-Z0-9])\.)*([A-Za-z0-9]|[A-Za-z0-9][A-Za-z0-9\-]*[A-Za-z0-9])$', 1029, NULL, NULL, NULL, NULL, NULL, 0)

SET IDENTITY_INSERT [dbo].[ValidationRules] OFF

COMMIT