set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaRegistry
go

declare 
@FullControl			int =1,
@Common					int =2,
@WriteAuthentication	int =3,
@ReadGeneric			int =4,
@ReadContract			int =5,
@WriteContract			int =6,
@ReadCustomer			int =7,
@WriteCustomer			int =8,
@InsertCustomer			int =9,
@CustomerHints			int =10,
@ReadNotification		int =11,
@WriteNotification		int =12,
@Payment				int =13,
@ReadProduct			int =14,
@WriteProduct			int =15,
@WriteOrder				int =16,
@ReadOrder				int =17,
@ReadServiceContract	int =18,
@ReadDedicatedServer	int =19,
@Pec					int =20,
@ReadTermsConditions	int =21,
@WriteTermsConditions	int =22,
@OperatorPermission	    int =23,
@ConnectivityOFDeliveryNoticeSending	    int = (SELECT PermissionID FROM [Permissions] WHERE [Description] = 'ConnectivityOFDeliveryNoticeSending'),
@NotificationsDeliveryDataViewerPermission	int = (SELECT PermissionID FROM [Permissions] WHERE [Description] = 'NotificationsDeliveryDataViewerPermission')

exec AddOperation 'Order', 'PostOrderConnectivity', @WriteCustomer
exec AddOperation 'Connectivity', 'GetCities', @FullControl
exec AddOperation 'Connectivity', 'GetAddresses', @FullControl
exec AddOperation 'Connectivity', 'GetAddressNumbers', @FullControl
exec AddOperation 'Connectivity', 'GetExactAddressNumber', @FullControl
exec AddOperation 'Connectivity', 'GetExactAddress', @FullControl
exec AddOperation 'Connectivity', 'GetAddressAvailability', @FullControl
exec AddOperation 'Connectivity', 'GetConnectivityServiceDetail', @WriteCustomer,@ReadCustomer
exec AddOperation 'Connectivity', 'ImportConnectivityAddresses', @FullControl
exec AddOperation 'Connectivity', 'GetAddressByBuildingId', @FullControl

exec AddOperation 'Connectivity', 'GetAddressNumberAvailability', @FullControl

exec AddOperation 'CustomerAreaConnectivity', 'SetLineActivation', @WriteCustomer
exec AddOperation 'CustomerAreaConnectivity', 'GetServices', @ReadCustomer
exec AddOperation 'CustomerAreaConnectivity', 'GetService', @ReadCustomer
exec AddOperation 'AutoRenew', 'SetConnectivityAutoRenew', @Common, @WriteCustomer

-- ConnectivityOFDeliveryNoticeSending
exec AddOperation 'OpenFiberDeliveryNotice', 'PostCompletionOrder', @ConnectivityOFDeliveryNoticeSending
exec AddOperation 'OpenFiberDeliveryNotice', 'PostReschedule', @ConnectivityOFDeliveryNoticeSending
exec AddOperation 'OpenFiberDeliveryNotice', 'PostStatusUpdate', @ConnectivityOFDeliveryNoticeSending

-- NotificationsDeliveryDataViewer
exec AddOperation 'NotificationsLookup', 'GetLanguages', @NotificationsDeliveryDataViewerPermission
exec AddOperation 'ServiceTypes', 'GetServiceTypesBase', @NotificationsDeliveryDataViewerPermission
exec AddOperation 'Notifications', 'GetNotificationTypesBase', @NotificationsDeliveryDataViewerPermission
exec AddOperation 'Notifications', 'GetParameterTypes', @NotificationsDeliveryDataViewerPermission
exec AddOperation 'DeliveryData', 'GetDeliveryData', @NotificationsDeliveryDataViewerPermission
exec AddOperation 'DeliveryData', 'GetDeliveryDataDetails', @NotificationsDeliveryDataViewerPermission
exec AddOperation 'DeliveryData', 'GetDeliveryDataByReferenceID', @NotificationsDeliveryDataViewerPermission

exec AddOperation 'FiberService', 'GetOrders', @FullControl
exec AddOperation 'FiberService', 'GetWorkOrders', @FullControl
exec AddOperation 'FiberService', 'GetActiveWorkOrder', @FullControl
exec AddOperation 'FiberService', 'GetOperations', @FullControl
exec AddOperation 'FiberService', 'GetOperationPayloads', @FullControl
exec AddOperation 'FiberService', 'GetService', @FullControl
exec AddOperation 'FiberService', 'StartNewActivation', @FullControl
exec AddOperation 'FiberService', 'ResumeActivation', @FullControl
exec AddOperation 'FiberService', 'CancelActivation', @FullControl
exec AddOperation 'FiberService', 'ChangeActivationAppointmentDate', @FullControl
exec AddOperation 'FiberService', 'StartModification', @FullControl
exec AddOperation 'FiberService', 'StartDeactivation', @FullControl

exec AddOperation 'ServiceNote', 'GetNotes', @FullControl
exec AddOperation 'ServiceNote', 'PostNote', @FullControl

go

commit
go