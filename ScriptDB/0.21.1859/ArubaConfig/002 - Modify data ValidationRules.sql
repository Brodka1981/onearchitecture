USE ArubaConfig
GO


SET XACT_ABORT ON

BEGIN TRAN

    UPDATE ValidationRules
    SET ValidationRegex = '^[a-zA-Z0-9àáâäãå\u0105\u010D\u0107\u0119èéêë\u0117\u012Fìíîï\u0142\u0144òóôöõøùúûü\u0173\u016Bÿý\u017C\u017Añç\u010DšžÀÁÂÄÃÅ\u0104\u0106\u010C\u0116\u0118ÈÉÊËÌÍÎÏ\u012E\u0141\u0143ÒÓÔÖÕØÙÚÛÜ\u0172\u016AŸÝ\u017B\u0179ÑßÇŒÆ\u010CŠŽ\u2202ð ,.''`-]{1,50}$'
    WHERE EntityName IN ('Aruba.Business.DTO.Customer') AND PropertyName LIKE '%.City'
    
    UPDATE ValidationRules
    SET ValidationRegex = '^[a-zA-Z0-9àáâäãå\u0105\u010D\u0107\u0119èéêë\u0117\u012Fìíîï\u0142\u0144òóôöõøùúûü\u0173\u016Bÿý\u017C\u017Añç\u010DšžÀÁÂÄÃÅ\u0104\u0106\u010C\u0116\u0118ÈÉÊËÌÍÎÏ\u012E\u0141\u0143ÒÓÔÖÕØÙÚÛÜ\u0172\u016AŸÝ\u017B\u0179ÑßÇŒÆ\u010CŠŽ\u2202ð ,.''`-]{1,50}$',
        ReferencePropertyValidationRuleID = (SELECT ValidationRuleID FROM ValidationRules WHERE EntityName = '*' AND PropertyName = 'ContactData.CountryCode' AND ValidationRegex = '^((?!IT).)*$' AND ReferencePropertyValidationRuleID IS NULL)
    WHERE EntityName IN ('Aruba.Business.DTO.ModifiedCustomer') AND PropertyName LIKE '%.City'

    UPDATE ValidationRules
    SET ValidationRegex = '^[^%*<>{}]{0,100}$'
    WHERE EntityName IN ('Aruba.Business.DTO.Customer') AND PropertyName LIKE '%.StreetAddress'

    UPDATE ValidationRules
    SET ValidationRegex = '^[^%*<>{}]{0,100}$',
        ReferencePropertyValidationRuleID = NULL
    WHERE EntityName IN ('Aruba.Business.DTO.ModifiedCustomer') AND PropertyName LIKE '%.StreetAddress'

    UPDATE ValidationRules
    SET PropertyName = 'ContactData.PhoneNumber.Number'
    WHERE EntityName IN ('Aruba.Business.DTO.Customer', 'Aruba.Business.DTO.ModifiedCustomer') AND PropertyName = 'ContactData.PhoneNumber'

    UPDATE ValidationRules
    SET ValidationRegex = '^[0-9]{6,17}$|^$'
    WHERE EntityName IN ('Aruba.Business.DTO.Customer') AND PropertyName = 'ContactData.PhoneNumber.Number'

    UPDATE ValidationRules
    SET ValidationRegex = '^[0-9]{6,17}$|^$',
        ReferencePropertyValidationRuleID = NULL
    WHERE EntityName IN ('Aruba.Business.DTO.ModifiedCustomer') AND PropertyName = 'ContactData.PhoneNumber.Number'

    UPDATE ValidationRules
    SET PropertyName = 'LegaleRepresentative.PhoneNumber.Number'
    WHERE EntityName IN ('Aruba.Business.DTO.Customer', 'Aruba.Business.DTO.ModifiedCustomer') AND PropertyName = 'LegaleRepresentative.PhoneNumber'

    UPDATE ValidationRules
    SET ValidationRegex = '^[0-9]{6,17}$'
    WHERE EntityName IN ('Aruba.Business.DTO.Customer', 'Aruba.Business.DTO.ModifiedCustomer') AND PropertyName = 'LegaleRepresentative.PhoneNumber.Number'

    UPDATE ValidationRules
    SET PropertyName = 'ContactData.MobilePhoneNumber.Number'
    WHERE EntityName IN ('Aruba.Business.DTO.Customer', 'Aruba.Business.DTO.ModifiedCustomer') AND PropertyName = 'ContactData.MobilePhoneNumber'

    UPDATE ValidationRules
    SET PropertyName = 'LegaleRepresentative.MobilePhoneNumber.Number'
    WHERE EntityName IN ('Aruba.Business.DTO.Customer', 'Aruba.Business.DTO.ModifiedCustomer') AND PropertyName = 'LegaleRepresentative.MobilePhoneNumber'

    UPDATE ValidationRules
    SET ValidationRegex = '^[0-9]{6,17}$|^$'
    WHERE EntityName IN ('Aruba.Business.DTO.Customer') AND PropertyName LIKE '%.MobilePhoneNumber.Number'

    UPDATE ValidationRules
    SET ValidationRegex = '^[0-9]{6,17}$|^$',
        ReferencePropertyValidationRuleID = NULL
    WHERE EntityName IN ('Aruba.Business.DTO.ModifiedCustomer') AND PropertyName LIKE '%.MobilePhoneNumber.Number'

COMMIT