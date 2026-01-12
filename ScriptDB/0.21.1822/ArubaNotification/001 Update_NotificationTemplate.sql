use ArubaNotification
begin TRANSACTION
	update NotificationTemplate set TemplateContent = '
	Gentile Cliente,
	<BR>
	la presente a conferma dell’ordine Nr° @ORDERID@ effettuato in data @ORDERDATE@.
	<BR>
	<BR>
	RIEPILOGO ORDINE
	<BR>
	@ORDERDETAILS@
	<BR>
	<BR>
	<BR>
	IMPORTO TOTALE: @TOTALWITHVAT@ Euro
	<BR>
	<BR>
	ATTIVAZIONE
	<BR>
	La conferma di rinnovo sarà inviata all''indirizzo e-mail di riferimento, a seguito della registrazione del pagamento da parte di Aruba.
	<BR>
	<BR>
	Cordiali saluti
	<BR>_____________________________________________
	<BR>Customer Care Aruba S.p.A.
	<BR>
	<BR>
	<a href=''http://www.aruba.it''>www.aruba.it</a><BR>
	<a href=''http://assistenza.aruba.it''>assistenza.aruba.it</a><BR>
	_____________________________________________
	'
	where NotificationID = (	
		SELECT NotificationID  from Notification n
		join ServiceTypes st on n.serviceTypeId = st.serviceTypeId
		where n.Description = 'Office365 Renew Order Saved'
		and st.ServiceTypeName = 'Office365'
	)
------------------------------------------------------------------------
	--	modification for template 'Office365 Order Saved'
------------------------------------------------------------------------
	update NotificationTemplate set TemplateContent = 'Gentile Cliente,
	la presente a conferma dell’ordine Nr° @ORDERID@ effettuato in data @DATE@.

	RIEPILOGO ORDINE
	@ORDERDETAILS@

	IMPORTO TOTALE: @TOTALWITHVAT@ Euro


	PAGAMENTO
	Ti ricordiamo che, se non hai ancora effettuato il pagamento, puoi farlo accedendo con i tuoi dati su customerarea.aruba.it e cliccando su “Paga” in corrispondenza dell’ordine. Il pagamento è necessario per avviare l’attivazione del servizio.

	SCELTA DOMINIO
	Per completare l’attivazione e usare Microsoft 365 è necessario indicare il dominio al quale vuoi associare la tua licenza. Su customerarea.aruba.it puoi scegliere se attivarlo su un dominio di secondo livello già registrato o su un dominio di terzo livello tra quelli disponibili.

	ATTIVAZIONE
	La conferma di attivazione sarà inviata all''indirizzo e-mail di riferimento, a seguito della indicazione del dominio scelto.


	Pagando con Carta di Credito o Pay Pal, verrà attivato il rinnovo automatico dei servizi ordinati alla loro scadenza, con la frequenza di rinnovo indicata nell’ordine stesso. Potrai modificare in ogni momento le opzioni di rinnovo dalla tua Area Clienti all''indirizzo https://customerarea.aruba.it.

	Cordiali Saluti 
	_______________________
	Customer Care Aruba S.p.A.
	http://www.aruba.it
	http://assistenza.aruba.it
	_______________________'
		where NotificationID = (	
			SELECT NotificationID  from Notification n
			join ServiceTypes st on n.serviceTypeId = st.serviceTypeId
			where n.Description = 'Office365 Order Saved'
			and st.ServiceTypeName = 'Office365'
		)
------------------------------------------------------------------------
	--	modification for template 'Office365 Upgrade Order Saved'
------------------------------------------------------------------------
	update NotificationTemplate set TemplateContent = '
Gentile Cliente,
<BR>
la presente a conferma dell’ordine Nr° @ORDERID@ effettuato in data @ORDERDATE@.
<BR>
<BR>
RIEPILOGO ORDINE
<BR>
@ORDERDETAILS@
<BR>
<BR>
<BR>
IMPORTO TOTALE @TOTALWITHVAT@ Euro
<BR>
<BR>
ATTIVAZIONE
<BR>
La conferma di rinnovo sarà inviata all''indirizzo e-mail di riferimento, a seguito della registrazione del pagamento da parte di Aruba.
<BR>
<BR>
Cordiali saluti
<BR>_____________________________________________
<BR>Customer Care Aruba S.p.A.
<BR>
<BR>
<a href=''http://www.aruba.it''>www.aruba.it</a><BR>
<a href=''http://assistenza.aruba.it''>assistenza.aruba.it</a><BR>
_____________________________________________
'
		where NotificationID = (	
			SELECT NotificationID  from Notification n
			join ServiceTypes st on n.serviceTypeId = st.serviceTypeId
			where n.Description = 'Office365 Upgrade Order Saved'
			and st.ServiceTypeName = 'Office365'
		)
------------------------------------------------------------------------
	--	modification for template 'Office365 First Purchase Order Saved'
------------------------------------------------------------------------
	update NotificationTemplate set TemplateContent = 'Gentile Cliente,  <br />  la presente a conferma dell’ordine Nr° @ORDERID@ effettuato in data @ORDERDATE@.  <br />  <br />  RIEPILOGO ORDINE  <br />  @ORDERDETAILS@  <br />  <br />  <br />  IMPORTO TOTALE : @TOTALWITHVAT@ Euro  <br />  <br />  PAGAMENTO<br />  Ti ricordiamo che, se non hai ancora effettuato il pagamento, puoi farlo accedendo con i tuoi dati su customerarea.aruba.it e cliccando su “Paga” in corrispondenza dell’ordine. Il pagamento è necessario per avviare l’attivazione del servizio.  <br />  <br />  SCELTA DOMINIO<br />  Per completare l’attivazione e usare Microsoft 365 è necessario indicare il dominio al quale vuoi associare la tua licenza. Su <a href="https://customerarea.aruba.it">customerarea.aruba.it</a> puoi scegliere se attivarlo su un dominio di secondo livello già registrato o su un dominio di terzo livello tra quelli disponibili.  <br />  <br />  ATTIVAZIONE<br />  La conferma di attivazione sarà inviata all''indirizzo e-mail di riferimento, a seguito della indicazione del dominio scelto.  <br />  <br />  <p>  Pagando con Carta di Credito o Pay Pal, verr&agrave; attivato il rinnovo automatico dei servizi ordinati alla loro scadenza, con la frequenza di rinnovo indicata nell’ordine stesso. Potrai modificare in ogni momento le opzioni di rinnovo dalla tua <a href="https://customerarea.aruba.it" target="_blank">Area Clienti</a>.  </p>  Cordiali saluti  <br />_____________________________________________  <br />Customer Care Aruba S.p.A.  <br />  <br />  <a href="http://www.aruba.it">www.aruba.it</a><br />  <a href="http://assistenza.aruba.it">assistenza.aruba.it</a><br />  _____________________________________________  '
		where NotificationID = (	
			SELECT NotificationID  from Notification n
			join ServiceTypes st on n.serviceTypeId = st.serviceTypeId
			where n.Description = 'Office365 First Purchase Order Saved'
			and st.ServiceTypeName = 'Office365'
		)			
COMMIT TRANSACTION