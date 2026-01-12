USE [ArubaMessageBroker]
GO
 
 DECLARE @ExpiryDate DATETIME = DATEADD(MONTH, -1, CAST(CAST(GETDATE() AS DATE) AS DATETIME)),
        @NextDate DATETIME = DATEADD(YEAR, 100, CAST(CAST(GETDATE() AS DATE) AS DATETIME)),
        @UM CHAR(2) = 'YY',
        @NextQuantity INT = 100,
        @Enabled BIT = 0;

 UPDATE Scheduler 
    SET NextDate = @NextDate,
        ExpiryDate = @ExpiryDate,
        UM = @UM,
        NextQuantity = @NextQuantity,       
        Enabled = @Enabled
    WHERE Name IN 
    (
        'SMS_SEND_ACTIVATIONCODE',
        'SMS_ACTIVATIONCODEREMINDER',
        'SMS_SYNCTRENDOO',
        'SMS_SEND_INTERNAL_PAYMENT_NOTIFICATION',
        'SMS_ENCRYPTTRENDOOPASSWORDS',
        'SMS_SET_FIRST_ORDERS_TO_BE_PROVISIONED',
        'SMS_CHECK_MOBYT_PROFILE_STATUS',
        'SMS_SET_CLEAR_EXPIRED_CREDIT',
        'SMS_SEND_EXPIRATION_ALERT',
        'SMS_CheckAdminSmsTrendoo',
        'SMS_UPDATESUBACCOUNTID',
        'SMS_IMMIGRATION_TRENDOO_PASSWORDS_TO_CERBERO',
        'SMS_DISABLE_AUTORENEW_FOR_PF' 
    )

