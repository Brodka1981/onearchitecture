USE [ArubaConfig]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

BEGIN TRANSACTION

BEGIN TRY
    
    UPDATE [ArubaConfig].[dbo].[CacheManager]
        SET [CacheDate] = GETDATE()
        WHERE [CacheName] = 'GetCatalog'
        AND [CompanyCode] = 'ARUBA'
        AND [BrandCode] IS NULL
    
    COMMIT TRANSACTION

END TRY

BEGIN CATCH
    /* Something went wrong, rollback and raise exception */
    ROLLBACK TRANSACTION

    DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
    SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

END CATCH
