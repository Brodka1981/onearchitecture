For manually generate script of Release:

1 - Modify first row of "generate.bat" with correct Release Name and Output File path:

		call Executable\NotificationsV2.ScriptGenerator.exe <ReleaseName> <OutputFile>


		for eg:

		call Executable\NotificationsV2.ScriptGenerator.exe NotificationsV2_Rev4 "..\ScriptDB\0.21.168\ArubaNotificationV2\99_ScriptGenerator.sql"
		

2 - Call "generate.bat"
