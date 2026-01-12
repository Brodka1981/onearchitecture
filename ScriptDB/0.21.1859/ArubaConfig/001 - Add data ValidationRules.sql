USE ArubaConfig
GO


IF NOT EXISTS (SELECT 1 FROM ValidationRules WHERE EntityName = '*' AND PropertyName = 'ContactData.CountryCode' AND ValidationRegex = '^((?!IT).)*$' AND ReferencePropertyValidationRuleID IS NULL)
BEGIN

    INSERT ValidationRules (
        EntityName,
        PropertyName,
        CompanyID,
        ProductFamilyID,
        ProductID,
        IsMandatory,
        ValidationRegex,
        ErrorCodeID,
        MinValue,
        MaxValue,
        ReferencePropertyValidationRuleID,
        [Description],
        CustomValidationKey,
        IsReadonly
    )
    VALUES (
        '*',
        'ContactData.CountryCode',
        NULL,
        NULL,
        NULL,
        0,
        '^((?!IT).)*$',
        2,
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        0
    )

END