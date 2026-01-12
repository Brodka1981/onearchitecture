/*
USE [ArubaNotification]
GO

DECLARE @IDTypeRenewIdentity INT, @IDTypeRenewOTP INT, @IDTypeRenewL3 INT, -- Id Type Notification
		@IDRenewIdentity INT, @IDRenewOTP INT, @IDRenewL3 INT, -- ID Notification
		@ParamTypeString INT , @ParamTypeInt INT  , @ParamTypeDate INT, -- Id Type Parameter
		@ServiceTypeID INT, @BrandID INT, @Company INT, -- Retrieved from DB
		@DefaultSender VARCHAR(250) =  'Aruba Pec <comunicazioni@staff.aruba.it>',
		@CreatedBy VARCHAR(50) = 'system',		
		@DescriptionIdentity VARCHAR(250) = 'ESecurity Spid Identity Renew Order Confirmation Mail',
		@DescriptionOTP VARCHAR(250) = 'ESecurity Spid OTP Renew Order Confirmation Mail',
		@DescriptionL3 VARCHAR(250) = 'ESecurity Spid L3 Renew Order Confirmation Mail',
		@UTCNOW DATETIME = GETUTCDATE()

		-- Get Brand ID
		SELECT @BrandID = [BrandID]
		  FROM [ArubaCommSys].[dbo].[COMM_Brands]
		 WHERE [BrandCode] = 'Aruba'

		IF @BrandID IS NULL
		BEGIN
			RAISERROR(N'BrandID not found from [ArubaCommSys].[dbo].[COMM_Brands]!',1,1)
		END

		-- Get Company ID
		SELECT @Company = [SubjectId]
		  FROM [ArubaCommSys].[dbo].[CUST_Subjects]
		 WHERE [BrandCode] = 'ARUBA'

		IF @BrandID IS NULL
		BEGIN
			RAISERROR(N'BrandID not found from [ArubaCommSys].[dbo].[CUST_Subjects]!',1,1)
		END

		-- Get SPID's ID Service 
		SELECT @ServiceTypeID = [ServiceTypeID]
		  FROM [dbo].[ServiceTypes]
		 WHERE [ServiceTypeName] = 'SPID'

		IF @ServiceTypeID IS NULL
		BEGIN
			RAISERROR(N'ServiceTypeID not found from [ServiceTypes]!',1,1)
		END

		-- Get ID of type 'string'
		SELECT @ParamTypeString = [ParameterTypeID]		
		  FROM [dbo].[ParameterTypes]
		 WHERE [Description] = 'string'
		IF @ParamTypeString IS NULL
		BEGIN
			RAISERROR(N'ParamTypeString not found from [ParameterTypes]!',1,1)
		END

		-- Get ID of type 'int'
		SELECT @ParamTypeInt = [ParameterTypeID]		
		  FROM [ArubaNotification].[dbo].[ParameterTypes]
		 WHERE [Description] = 'int'
		IF @ParamTypeInt IS NULL
		BEGIN
			RAISERROR(N'ParamTypeInt not found from [ParameterTypes]!',1,1)
		END

		-- Get ID of type 'datetime'
		SELECT @ParamTypeDate = [ParameterTypeID]		
		  FROM [ArubaNotification].[dbo].[ParameterTypes]
		 WHERE [Description] = 'datetime'
		IF @ParamTypeDate IS NULL
		BEGIN
			RAISERROR(N'ParamTypeDate not found from [ParameterTypes]!',1,1)
		END

BEGIN TRY

    BEGIN TRANSACTION InsertNotifyType

        INSERT INTO [dbo].[NotificationTypes] ([NotificationTypeDescription]) VALUES (@DescriptionIdentity)
		SELECT @IDTypeRenewIdentity = IDENT_CURRENT('NotificationTypes')
		IF @IDTypeRenewIdentity IS NULL
		BEGIN
			RAISERROR(N'IDTypeRenewIdentity not recovered!',1,1)
		END

		INSERT INTO [dbo].[NotificationTypes] ([NotificationTypeDescription]) VALUES (@DescriptionOTP)
		SELECT @IDTypeRenewOTP = IDENT_CURRENT('NotificationTypes')
		IF @IDTypeRenewOTP IS NULL
		BEGIN
			RAISERROR(N'IDTypeRenewOTP not recovered!',1,1)
		END
		
		INSERT INTO [dbo].[NotificationTypes] ([NotificationTypeDescription]) VALUES (@DescriptionL3)
		SELECT @IDTypeRenewL3 = IDENT_CURRENT('NotificationTypes')
		IF @IDTypeRenewL3 IS NULL
		BEGIN
			RAISERROR(N'IDTypeRenewL3 not recovered!',1,1)
		END

    COMMIT TRANSACTION  InsertNotifyType

	BEGIN TRANSACTION InserNotify

		INSERT INTO [dbo].[Notification]
			   ([CompanyID], [CreatedOnUtc], [CreatedBy], [ServiceTypeID], [BrandID], [DefaultSender], [NotificationTypeID], [Description])
		 VALUES
			   (@Company, @UTCNOW, @CreatedBy, @ServiceTypeID, @BrandID, @DefaultSender, @IDTypeRenewIdentity, @DescriptionIdentity)
		SELECT @IDRenewIdentity = IDENT_CURRENT('Notification')
		IF @IDRenewIdentity IS NULL
		BEGIN
			RAISERROR(N'IDRenewIdentity not recovered!',1,1)
		END

		INSERT INTO [dbo].[Notification]
			   ([CompanyID], [CreatedOnUtc], [CreatedBy], [ServiceTypeID], [BrandID], [DefaultSender], [NotificationTypeID], [Description])
		 VALUES
			   (@Company, @UTCNOW, @CreatedBy, @ServiceTypeID, @BrandID, @DefaultSender, @IDTypeRenewOTP, @DescriptionOTP)
		SELECT @IDRenewOTP = IDENT_CURRENT('Notification')
		IF @IDRenewOTP IS NULL
		BEGIN
			RAISERROR(N'IDRenewOTP not recovered!',1,1)
		END
		
		INSERT INTO [dbo].[Notification]
			   ([CompanyID], [CreatedOnUtc], [CreatedBy], [ServiceTypeID], [BrandID], [DefaultSender], [NotificationTypeID], [Description])
		 VALUES
			   (@Company, @UTCNOW, @CreatedBy, @ServiceTypeID, @BrandID, @DefaultSender, @IDTypeRenewL3, @DescriptionL3)
		SELECT @IDRenewL3 = IDENT_CURRENT('Notification')
		IF @IDRenewL3 IS NULL
		BEGIN
			RAISERROR(N'IDRenewL3 not recovered!',1,1)
		END

	COMMIT TRANSACTION InsertNotify

	BEGIN TRANSACTION InserNotifyParameters

		 INSERT INTO [dbo].[Parameters]
		            ([ParameterName], [ParameterTypeID], [IsMandatory], [NotificationID], [CreatedOnUtc], [CreatedBy])
		  VALUES	-- FOR RenewIdentity
					(<ParameterName, nvarchar(50),>, @ParamTypeString, <IsMandatory, bit,>, @IDRenewIdentity, @UTCNOW, @CreatedBy),
					(<ParameterName, nvarchar(50),>, @ParamTypeInt,    <IsMandatory, bit,>, @IDRenewIdentity, @UTCNOW, @CreatedBy),
					(<ParameterName, nvarchar(50),>, @ParamTypeDate,   <IsMandatory, bit,>, @IDRenewIdentity, @UTCNOW, @CreatedBy),
					-- FOR RenewOTP
					(<ParameterName, nvarchar(50),>, @ParamTypeString, <IsMandatory, bit,>, @IDRenewOTP, @UTCNOW, @CreatedBy),
					(<ParameterName, nvarchar(50),>, @ParamTypeInt,    <IsMandatory, bit,>, @IDRenewOTP, @UTCNOW, @CreatedBy),
					(<ParameterName, nvarchar(50),>, @ParamTypeDate,   <IsMandatory, bit,>, @IDRenewOTP, @UTCNOW, @CreatedBy),
					--FOR RenewL3
					(<ParameterName, nvarchar(50),>, @ParamTypeString, <IsMandatory, bit,>, @IDRenewL3, @UTCNOW, @CreatedBy),
					(<ParameterName, nvarchar(50),>, @ParamTypeInt,    <IsMandatory, bit,>, @IDRenewL3, @UTCNOW, @CreatedBy),
					(<ParameterName, nvarchar(50),>, @ParamTypeDate,   <IsMandatory, bit,>, @IDRenewL3, @UTCNOW, @CreatedBy)

    COMMIT TRANSACTION InserNotifyParameters

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK
END CATCH
GO
*/

