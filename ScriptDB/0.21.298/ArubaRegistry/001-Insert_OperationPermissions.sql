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
@OperatorPermission	    int =23
	
exec AddOperation 'Abuse', 'GetAbuseCloud', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseCloudIPs', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseCloudNotes', @FullControl, @OperatorPermission

exec AddOperation 'Abuse', 'PostAbuseCloud', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'PutAbuseCloud', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'PutAbuseCloud_IP', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'PutAbuseCloud_Note', @FullControl, @OperatorPermission

exec AddOperation 'Abuse', 'PostAbuseCloud_IP', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'DeleteAbuseCloud_IP', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'PostAbuseCloud_Note', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'DeleteAbuseCloud_Note', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'DeleteAbuseCloud', @FullControl, @OperatorPermission

exec AddOperation 'Abuse', 'SetUserSuspended', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'SendAbuseDetailMail', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'SetCloseGracefully', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'SetCloseNegative', @FullControl, @OperatorPermission

exec AddOperation 'Abuse', 'PostAskmeRequest', @FullControl, @OperatorPermission

exec AddOperation 'Abuse', 'GetAbuseTipiAttacco', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseStatiSegnalazioni', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseSettings', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseSettings', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'PostAskmeComment', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseTipiSegnalazione', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseCloudUserStatuses', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseSTD_Stati', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseCloudOperators', @FullControl, @OperatorPermission
exec AddOperation 'Abuse', 'GetAbuseCloudHistories', @FullControl, @OperatorPermission
go

commit
go