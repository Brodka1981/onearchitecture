USE [ArubaCommSys]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_TMP_InsertBlackListItem')
	DROP PROCEDURE dbo.[_TMP_InsertBlackListItem];
GO

CREATE procedure [dbo].[_TMP_InsertBlackListItem]
	@Item nvarchar(255),
	@ItemTypeID int,
	@CreatedBy nvarchar(64),
    @Description nvarchar(1024)
As
BEGIN
	
    IF NOT EXISTS(SELECT * FROM [dbo].[CUST_BlackListItems] WHERE [Item] = @Item AND [ItemTypeID] = @ItemTypeID)
	BEGIN
		EXECUTE [dbo].[CreateBlackListItem] @Item, @ItemTypeID, @CreatedBy, @Description;
	END
	ELSE
	BEGIN
		PRINT 'Item ''' + @Item + ''' already exists';
	END
END
GO

DECLARE @DefaultCreatedBy nvarchar(64) = 'Cloud';
DECLARE @DefaultDescription nvarchar(1024) = 'Production - Cloud Store';

-- ItemTypeID
-- 1: PhoneNumber
-- 2: EMail
-- 3: IPAddress
-- 4: Domain

--
-- Domains
--
EXECUTE [dbo].[_TMP_InsertBlackListItem] '0815.ru0clickemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '0wnd.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '0wnd.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '10minutemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '20minutemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '2prong.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '3d-painting.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '4warding.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '4warding.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '4warding.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '9ox.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'a-bc.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'amilegit.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'anonbox.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'anonymbox.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'antichef.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'antichef.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'antispam.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'baxomale.ht.cx', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'beefmilk.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'binkmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'bio-muesli.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'bobmail.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'bodhi.lawlita.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'bofthew.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'brefmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'bsnow.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'bugmenot.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'bumpymail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'casualdx.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'chogmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'cool.fr.nf', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'correo.blogos.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'cosmorph.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'courriel.fr.nf', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'courrieltemporaire.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'curryworld.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'cust.in', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dacoolest.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dandikmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'deadaddress.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'despam.it', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'devnullmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dfgh.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'digitalsanctuary.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'discardmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'discardmail.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'disposableaddress.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'disposemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dispostable.com', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dm.w3internet.co.uk example.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dodgeit.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dodgit.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dodgit.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dontreg.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dontsendmespam.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dump-email.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dumpyemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'e4ward.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'email60.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'emailias.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'emailinfive.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'emailmiser.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'emailtemporario.com.br', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'emailwarden.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'ephemail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'explodemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'fakeinbox.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'fakeinformation.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'fastacura.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'filzmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'fizmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'frapmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'garliclife.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'get1mail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'getonemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'getonemail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'girlsundertheinfluence.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'gishpuppy.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'great-host.in', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'gsrv.co.uk', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerillamail.biz', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerillamail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerillamail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerillamail.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerrillamail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerrillamailblock.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'haltospam.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'hotpop.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'ieatspam.eu', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'ieatspam.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'ihateyoualot.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'imails.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'inboxclean.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'inboxclean.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'incognitomail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'incognitomail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'ipoo.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'irish2me.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'jetable.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'jetable.fr.nf', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'jetable.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'jetable.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'junk1e.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'kaspop.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'kulturbetrieb.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'kurzepost.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'lifebyfood.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'link2mail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'litedrop.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'lookugly.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'lopl.co.cc', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'lr78.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'maboard.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mail.by', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mail.mezimages.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mail4trash.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailbidon.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailcatch.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'maileater.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailexpire.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailin8r.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailinator.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailinator.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailinator2.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailincubator.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailme.lv', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailnator.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailnull.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailzilla.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mbx.cc', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mega.zik.dj', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'meltmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mierdamail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mintemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'moncourrier.fr.nf', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'monemail.fr.nf', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'monmail.fr.nf', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mt2009.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mx0.wwwnew.eu', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mycleaninbox.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mytrashmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'neverbox.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'nobulk.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'noclickemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'nogmailspam.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'nomail.xl.cx', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'nomail2me.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'no-spam.ws', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'nospam.ze.tc', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'nospam4.us', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'nospamfor.us', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'nowmymail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'objectmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'obobbo.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'onewaymail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'ordinaryamerican.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'owlpic.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'pookmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'proxymail.eu', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'punkass.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'putthisinyourspamdatabase.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'quickinbox.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'rcpt.at', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'recode.me', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'recursor.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'regbypass.comsafe-mail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'safetymail.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'sandelf.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'saynotospams.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'selfdestructingmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'sendspamhere.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'shiftmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] '****mail.me', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'skeefmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'slopsbox.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'smellfear.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'snakemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'sneakemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'sofort-mail.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'sogetthis.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'soodonims.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spam.la', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamavert.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spambob.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spambob.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spambog.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spambog.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spambog.ru', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spambox.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spambox.us', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamcannon.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamcannon.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamcero.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamcorptastic.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamcowboy.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamcowboy.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamcowboy.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamday.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamex.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamfree24.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamfree24.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamfree24.eu', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamfree24.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamfree24.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamfree24.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamgourmet.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamgourmet.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamgourmet.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamherelots.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamhereplease.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamhole.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamify.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spaminator.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamkill.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spaml.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spaml.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spammotel.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamobox.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamspot.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamthis.co.uk', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamthisplease.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'speed.1s.fr', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'suremail.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempalias.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempemail.biz', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempe-mail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempemail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempinbox.co.uk', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempinbox.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempomail.fr', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'temporaryemail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'temporaryinbox.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'thankyou2010.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'thisisnotmyrealemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'throwawayemailaddress.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tilien.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tmailinator.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tradermail.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trash2009.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trash-amil.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trashmail.at', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trash-mail.at', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trashmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trash-mail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trash-mail.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trashmail.me', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trashmail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trashymail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trashymail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tyldd.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'uggsrock.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'wegwerfmail.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'wegwerfmail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'wegwerfmail.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'wh4f.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'whyspam.me', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'willselfdestruct.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'winemaven.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'wronghead.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'wuzupmail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'xoxy.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'yogamaven.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'yopmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'yopmail.fr', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'yopmail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'yuurok.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'zippymail.info', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'jnxjn.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trashmailer.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'klzlk.com', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'nospamforus', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'jetable', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'link2mail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'meltmail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'anonymbox', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'courrieltemporaire', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'sofimail', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] '0-mail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'moburl.com', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'get2mail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'yopmail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] '10minutemail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailinator', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dispostable', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spambog', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mail-temporaire', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'filzmail', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'sharklasers.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerrillamail.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerrillamail.biz', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerrillamail.org', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'guerrillamail.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailmetrash.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'trillianpro.com', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'junk.', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'joliekemulder', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'lifebeginsatconception', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'beerolympics', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'smaakt.naar.gravel', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'q00.', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'dispostable', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamavert', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mintemail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempemail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamfree24', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spammotel', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spam', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailnull', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'e4ward', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamgourmet', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mytempemail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'incognitomail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamobox', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamfree.eu', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'kasmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'greensloth.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mjukglass.nu', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'slushmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'disposeamail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'enterto.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'goemailgo.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'hidzz.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mailmoat.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'myspamless.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mytempemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'netmails.net', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'odaymail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'shieldedmail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempymail.com', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'zoemail.com', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'deadaddress', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'soodo', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'tempmail', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'uroid', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'spamevader', 4, @DefaultCreatedBy, @DefaultDescription;
--EXECUTE [dbo].[_TMP_InsertBlackListItem] 'gishpuppy', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'privymail.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'fansworldwide.de', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'mobi.web.id', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'ag.us.to', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'gelitik.in', 4, @DefaultCreatedBy, @DefaultDescription;
EXECUTE [dbo].[_TMP_InsertBlackListItem] 'fixmail.tk', 4, @DefaultCreatedBy, @DefaultDescription;


--
-- Finalize
--
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = '_TMP_InsertBlackListItem')
	DROP PROCEDURE dbo.[_TMP_InsertBlackListItem];
GO


