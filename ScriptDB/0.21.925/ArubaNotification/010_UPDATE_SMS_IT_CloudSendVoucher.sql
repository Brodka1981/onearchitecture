
use [ArubaNotification]

set xact_abort on
set nocount on
set transaction isolation level read uncommitted

begin try
	begin transaction 
	
		declare @Debug int = 0


		create table #Notifications
		(
			NotificationID		int,
			SmsTemplateTitle	nvarchar(200),
			SmsTemplateContent	nvarchar(max),
			Language			varchar(2),
			ChannelID			int
		)

		insert into #Notifications (NotificationID, SmsTemplateTitle, SmsTemplateContent, Language, ChannelID)
		values(	 82
				,N'Invio sms voucher cloud normale' 
				,N'Grazie per aver scelto il Cloud di Aruba, ti confermiamo l''assegnazione di un credito di Euro @VOUCHERVALUE@, CODICE: @VOUCHERCODE@ attivalo su https://cart.cloud.it'
				,'it'
				,2
				);
		
		if(@Debug = 1)
		 select * from #Notifications

		merge NotificationTemplate n
		using (select t.NotificationID, t.SmsTemplateTitle, t.SmsTemplateContent, l.LanguageID, t.ChannelID
				from #Notifications t 
				inner join Languages l on l.IsoCode = t.Language) tn
		on (tn.NotificationID = n.NotificationID and tn.LanguageID = n.LanguageID and tn.ChannelID = n.ChannelID)
		when not matched by target then
		insert([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent])
		values(tn.NotificationID, tn.LanguageID, tn.ChannelID,'PlainText',tn.SmsTemplateTitle, tn.SmsTemplateContent )
		when  matched then
		update set 
			TemplateContent = tn.SmsTemplateContent,
		    TemplateTitle	= tn.SmsTemplateTitle,
			MailFormat		= 'PlainText';

		drop table #Notifications

		if(@Debug = 0)
			commit transaction
		else
			rollback transaction
 end try
	begin catch
		rollback transaction
		declare @ErrorMessage nvarchar(4000);
		declare @ErrorSeverity int;
		declare @ErrorState int;
    
		select
			@ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
        
		raiserror(@ErrorMessage,
				  @ErrorSeverity,
				  @ErrorState)
		return
	end catch



