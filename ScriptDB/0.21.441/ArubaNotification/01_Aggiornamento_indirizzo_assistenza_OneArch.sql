/*
	DB OneArchitecture
	Aggiornamento url assistenza OneArch
*/

USE ArubaNotification

DECLARE @Debug INT = 0
DECLARE @ToFind VARCHAR(MAX)='assistenza.aruba.it'
DECLARE @ToReplace VARCHAR(MAX)='assistenza.aruba.it/it'
DECLARE @CheckCount INT = 0
DECLARE @SummaryOfChanges TABLE(Change VARCHAR(20));

BEGIN TRANSACTION

	DECLARE @TMPTAB TABLE
	(
		NotificationID INT NOT NULL,
		LanguageID INT NOT NULL,
		ChannelID INT NOT NULL,
		NotificationTypeID INT NOT NULL,
		IsoCode VARCHAR(8) NOT NULL,
		TemplateContent NVARCHAR(MAX) NULL,
		TemplateContentNew NVARCHAR(MAX) NULL
	)

	INSERT INTO @TMPTAB (NotificationID, LanguageID, ChannelID, NotificationTypeID, TemplateContent, IsoCode, TemplateContentNew)
	SELECT nt.NotificationID, nt.LanguageID, nt.ChannelID, n.NotificationTypeID, nt.TemplateContent, l.IsoCode, NULL
	FROM NotificationTemplate AS nt
	INNER JOIN Notification AS n on n.NotificationID=nt.NotificationID
	INNER JOIN Languages AS l ON l.LanguageID=nt.LanguageID
	WHERE n.NotificationTypeID in (61,62,63)
	and nt.TemplateContent not like '%'+@ToReplace+'%'
	
	UPDATE @TMPTAB
	SET TemplateContentNew=REPLACE(TemplateContent, @ToFind, @ToReplace)
	WHERE IsoCode IN ('it', 'default')

	SET @CheckCount = (SELECT COUNT(*) FROM @TMPTAB);

	IF(@Debug=1)
	BEGIN
		SELECT * FROM @TMPTAB

		SELECT *
		FROM [dbo].NotificationTemplate AS nt
		INNER JOIN @TMPTAB AS tmp on tmp.NotificationID=NT.NotificationID AND tmp.LanguageID=nt.LanguageID AND tmp.ChannelID=nt.ChannelID
		WHERE nt.TemplateContent<>tmp.TemplateContentNew
	END

	MERGE [dbo].NotificationTemplate AS D
	USING (	SELECT NotificationID, LanguageID, ChannelID, TemplateContentNew 
			FROM @TMPTAB
			WHERE TemplateContentNew IS NOT NULL) AS S
	ON D.NotificationID = S.NotificationID
	AND D.LanguageID = S.LanguageID
	AND D.ChannelID = S.ChannelID
	WHEN MATCHED THEN
		UPDATE SET D.TemplateContent=S.TemplateContentNew
	OUTPUT $action INTO @SummaryOfChanges;

	IF(@Debug=1)
	BEGIN
		SELECT Change, COUNT(*) AS CountPerChange
		FROM @SummaryOfChanges
		GROUP BY Change;

		SELECT *
		FROM [dbo].NotificationTemplate AS nt
		INNER JOIN @TMPTAB AS tmp on tmp.NotificationID=NT.NotificationID AND tmp.LanguageID=nt.LanguageID AND tmp.ChannelID=nt.ChannelID
		WHERE nt.TemplateContent<>tmp.TemplateContentNew
	END

	DECLARE @CheckMerged INT = (SELECT CountPerChange FROM (
									SELECT Change, COUNT(*) AS CountPerChange
									FROM @SummaryOfChanges
									GROUP BY Change) AS chk
								WHERE Change='UPDATE');
	
	IF(@DEBUG=1)
	BEGIN
		PRINT '@CheckMerged: ' + CONVERT(VARCHAR(MAX), @CheckMerged);
		PRINT '@CheckCount: ' + CONVERT(VARCHAR(MAX), @CheckCount);
	END

	IF (@CheckMerged <> @CheckCount)
	BEGIN
		ROLLBACK TRANSACTION
		DECLARE @msg NVARCHAR(2048) = 'Merged row number error ('+CONVERT(VARCHAR, @CheckMerged)+' instead '+CONVERT(VARCHAR, @CheckCount)+')';
		RAISERROR (15600,-1,-1, @msg);
	END

	SET @CheckCount = (select --l.*, nt.*, n.NotificationTypeID
	count(*)
	from NotificationTemplate as nt
	inner join Languages as l on l.LanguageID=nt.LanguageID
	inner join Notification as n on n.NotificationID=nt.NotificationID
	where nt.NotificationID in (
	select distinct nt.NotificationID
	from NotificationTemplate as nt
	inner join Notification as n on n.NotificationID=nt.NotificationID
	WHERE n.Description LIKE 'Cloud%'
	AND 
	(
		(nt.TemplateContent like '%support.aruba.it%'
		or nt.TemplateContent like '%assistance.aruba.it%'
		or nt.TemplateContent like '%asistencia.aruba.it%'
		or nt.TemplateContent like '%assistenza.aruba.it%')
		AND nt.TemplateContent NOT LIKE '%'+@ToReplace+'%'
	)
	) and l.IsoCode in ('it', 'fr', 'es', 'en', 'default'))

	IF (@DEBUG=1)
	BEGIN
		PRINT '@CheckCount: ' + CONVERT(VARCHAR(MAX), @CheckCount);
	END

	if (@CheckCount<>0)
	BEGIN
		ROLLBACK TRANSACTION
		DECLARE @msg2 NVARCHAR(2048) = 'Record not yet fixed ('+CONVERT(VARCHAR, @CheckCount)+')!';
		RAISERROR (15600,-1,-1, @msg2);
	END

IF (@Debug=0)
	--ROLLBACK TRANSACTION
	COMMIT TRANSACTION
ELSE
	ROLLBACK TRANSACTION
