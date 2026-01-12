SET XACT_ABORT ON
BEGIN TRANSACTION
go

USE ArubaRegistry
go


IF EXISTS (SELECT 1 FROM Operations WHERE OperationName = 'CheckCloudFreeTrialCouponConstraints')
	DECLARE @OperationIdToDelete INT 
	SELECT @OperationIdToDelete = OperationID FROM Operations WHERE OperationName = 'CheckCloudFreeTrialCouponConstraints'
	
	DELETE FROM OperationPermissions WHERE OperationID = @OperationIdToDelete
	DELETE FROM Operations WHERE OperationID = @OperationIdToDelete
	
	PRINT ('DELETED CheckCloudFreeTrialCouponConstraints permissions')
GO


DECLARE @FullControl          INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'FullControl'),
        @Common               INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'Common'),
        @WriteAuthentication  INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'WriteAuthentication'),
        @ReadGeneric          INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'ReadGeneric'),
        @ReadContract         INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'ReadContract'),
        @WriteContract        INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'WriteContract'),
        @ReadCustomer         INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'ReadCustomer'),
        @WriteCustomer        INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'WriteCustomer'),
        @InsertCustomer       INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'InsertCustomer'),
        @CustomerHints        INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'CustomerHints'),
        @ReadNotification     INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'ReadNotification'),
        @WriteNotification    INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'WriteNotification'),
        @Payment              INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'Payment'),
        @ReadProduct          INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'ReadProduct'),
        @WriteProduct         INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'WriteProduct'),
        @WriteOrder           INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'WriteOrder'),
        @ReadOrder            INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'ReadOrder'),
        @ReadServiceContract  INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'ReadServiceContract'),
        @ReadDedicatedServer  INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'ReadDedicatedServer'),
        @Pec                  INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'Pec'),
        @ReadTermsConditions  INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'ReadTermsConditions'),
        @WriteTermsConditions INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'WriteTermsConditions'),
        @OperatorPermission   INT = (SELECT PermissionID FROM   Permissions WHERE  Description = 'OperatorPermission')

EXEC Addoperation 'Coupons', 'GetFreeTrialCloudCoupon', @FullControl, @Common
go

COMMIT
go 
