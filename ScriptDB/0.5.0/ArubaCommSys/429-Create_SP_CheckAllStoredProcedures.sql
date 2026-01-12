SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CheckAllStoredProcedures')
    DROP PROCEDURE dbo.[CheckAllStoredProcedures]
GO

create proc CheckAllStoredProcedures as

select	object_name(referencing_id) AS referencing_entity_name,
	referenced_entity_name,
	case when object_id(referenced_entity_name) is null then 1 else 0 end IsInvalid,
	case when sql_expression_dependencies.referenced_database_name is not null then 1 else 0 end HasDatabaseRef
from	sys.sql_expression_dependencies sql_expression_dependencies
--where	is_ambiguous = 0
--and	object_id(referenced_entity_name) is null
--and	referenced_entity_name not in (select name from sys.types where is_user_defined = 1)
--order by object_name(referencing_id), referenced_entity_name

where	(object_id(referenced_entity_name) is null or sql_expression_dependencies.referenced_database_name is not null)
order by object_name(referencing_id)

-----------------------
SET NOCOUNT ON;

DECLARE
        @RowIndex AS SMALLINT = 1
        , @ObjectName AS NVARCHAR(128)
        , @Sql AS NVARCHAR(MAX)
        

-- Get list of objects (stored procedures, functions) to be refreshed
DECLARE @ObjectsTable AS Table (RowIndex SMALLINT IDENTITY(1,1), ObjectType nvarchar(60), ObjectName NVARCHAR(128), IsRefreshed BIT, Error NVARCHAR(MAX))
INSERT INTO @ObjectsTable (ObjectType, ObjectName, IsRefreshed)
SELECT O.type_desc, SCHEMA_NAME(O.schema_id) + '.' + O.name, 1
FROM
        sys.sql_modules M
        INNER JOIN sys.objects O ON O.object_id = M.object_id
WHERE
        O.is_ms_shipped = 0 
        AND O.type_desc NOT IN ('VIEW')
ORDER BY O.type_desc, O.name

-- For each function/sp...
WHILE @RowIndex <= (SELECT COUNT(*) FROM @ObjectsTable)
BEGIN   
        SELECT @ObjectName = ObjectName         
        FROM @ObjectsTable
        WHERE RowIndex = @RowIndex
        
        SET @Sql = 'EXEC sp_refreshsqlmodule ''' + @ObjectName + ''''
        BEGIN TRY
                EXEC sp_executesql @Sql
        END TRY
        BEGIN CATCH
                UPDATE @ObjectsTable
                SET
                        IsRefreshed = 0, 
                        Error = ERROR_MESSAGE()
                WHERE RowIndex = @RowIndex
                
                IF @@TRANCOUNT > 0
                        ROLLBACK TRAN
        END CATCH
                                                                
        -- Process next object
        SET @RowIndex = @RowIndex + 1
END

-- List all objects not refreshed
SELECT ObjectType, ObjectName, IsRefreshed, Error
FROM @ObjectsTable
WHERE IsRefreshed = 0


GO
COMMIT
GO
