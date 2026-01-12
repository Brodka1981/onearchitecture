 USE [ArubaRegistry]
GO

DECLARE @RC int
DECLARE @ServiceName varchar(64)
DECLARE @OperationName varchar(64)
DECLARE @PermissionID1 int
DECLARE @PermissionID2 int
DECLARE @PermissionID3 int
DECLARE @PermissionID4 int
DECLARE @PermissionID5 int
declare @FullControl int = (select PermissionID from Permissions where Description = 'FullControl')
declare @ReadCustomer int = (select PermissionID from Permissions where Description = 'ReadCustomer')
declare @OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission')
set @ServiceName ='Common'
set @OperationName ='CheckUserEnabledToConvention'
set @PermissionID1 = @FullControl
set @PermissionID2 = @ReadCustomer
set @PermissionID3 = @OperatorPermission

EXECUTE @RC = [dbo].[AddOperation] 
   @ServiceName
  ,@OperationName
  ,@PermissionID1
  ,@PermissionID2
  ,@PermissionID3
  ,@PermissionID4
  ,@PermissionID5
GO


