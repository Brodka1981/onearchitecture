<#@ template language="C#" inherits="Base" #>

PRINT ('/* == #01_Globals_DeclareVariables# ============================================================ */');
DECLARE @Now DATETIME = GETUTCDATE(),
		@UserName NVARCHAR(50) = <#= UnicodeData(SQL(ViewModel.UserName)) #>,
		@ReleaseCreatorUserName NVARCHAR(50) = <#= UnicodeData(SQL(ViewModel.ReleaseCreatorUserName)) #>,
		@ServiceTypeID INT,
		@NotificationTypeID INT,
		@NotificationID INT,
		@NotificationSenderID INT,
		@CurrentStatusID INT,
		@HistoryInsert BIT,
		@ResourceID INT,
		@ReleaseID INT,
		@ScriptVersion INT = <#= ViewModel.ScriptVersion #>,
		@ReleaseName VARCHAR(100) = <#= SQL(ViewModel.Name) #>,
		@ReleaseStatusID INT = NULL,
		@CurrentScriptVersion INT = NULL,
		@MasterTemplateID INT,
		@SnippetID INT,
		@Deleted BIT,
		@IsDev BIT;

DECLARE @Attachments TABLE ([Path] NVARCHAR(1000));
DECLARE @ReleaseNotifications TABLE ([ServiceTypeCode] VARCHAR(50), [NotificationTypeCode] VARCHAR(50));

SELECT @IsDev = CASE [Value] WHEN 'DEV' THEN 1 ELSE 0 END FROM [Settings] WHERE [Key] = 'Environment';

IF (@IsDev = 1)
BEGIN
	SELECT @ReleaseStatusID = [StatusID], @CurrentScriptVersion = [ScriptVersion] FROM [Releases] WHERE [ReleaseName] = @ReleaseName;
	IF(@ReleaseStatusID IS NOT NULL)
	BEGIN
		IF(@ReleaseStatusID = 1 /* Developing */)
		BEGIN
			RAISERROR('ATTENZIONE: la Release è ancora in fase di sviluppo!!!', 16, 1);
			RETURN;
		END
		IF(@ReleaseStatusID = 4 /* Released */)
		BEGIN
			PRINT('Release già rilasciata.');
			RETURN;
		END
		IF(@ReleaseStatusID = 5 /* Aborted */)
		BEGIN
			RAISERROR('ATTENZIONE: la Release è stata annullata!', 16, 1);
			RETURN;
		END
		IF(@ScriptVersion < @CurrentScriptVersion)
		BEGIN
			RAISERROR('ATTENZIONE: stai cercando di pubblicare una versione vecchia dello script.', 16, 1);
			RETURN;
		END

		PRINT('Riallineamento da Prod già eseguito.');
		RETURN;
	END
END


BEGIN TRANSACTION

BEGIN TRY

