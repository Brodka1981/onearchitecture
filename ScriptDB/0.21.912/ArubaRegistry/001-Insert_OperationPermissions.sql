SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 

@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission')

EXEC AddOperation 'ChangeDataNoAuth', 'CreateOrUpdateRequestDraft', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'DeleteRequestAttachment', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'SubmitRequest', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'GetRequestAttachment', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'GetRequests', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'GetRequestDetails', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'TakeOverRequest', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'InsertNote', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'SetEscalationFlag', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'AcceptRequestAuto', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'AcceptRequestManual', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'RejectRequest', @FullControl, @OperatorPermission
EXEC AddOperation 'ChangeDataNoAuth', 'AddRequestAttachment', @FullControl, @OperatorPermission

EXEC AddOperation 'Otp', 'PostSendOtp', @FullControl, @OperatorPermission
EXEC AddOperation 'Otp', 'PostCheckOtp', @FullControl, @OperatorPermission

GO

COMMIT