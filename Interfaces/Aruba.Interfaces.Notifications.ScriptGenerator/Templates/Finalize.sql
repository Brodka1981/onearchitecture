<#@ template language="C#" inherits="Base" #>

COMMIT TRANSACTION

END TRY
BEGIN CATCH
		
	ROLLBACK TRANSACTION

	DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
	SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
	RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

END CATCH
