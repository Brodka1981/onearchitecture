USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocuments')
    DROP PROCEDURE [dbo].[GetCustomerDocuments]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocuments]
(
	@LoginId INT = NULL,
    @StatusIds VARCHAR(MAX) = NULL,
    @ConservationStatusIds VARCHAR(MAX) = NULL,
    @MISEStatusIds VARCHAR(MAX) = NULL,
    @SortBy VARCHAR(50) = NULL,
	@SortMode VARCHAR(50) = NULL,
	@CurrentPage INT = NULL,
	@PageSize INT = NULL,
    @TotalRecord INT = NULL OUTPUT
)
AS
BEGIN
  
     IF 1 = 2
    BEGIN
		SELECT
            CAST(NULL AS INT) AS ServiceCustomerDocumentId,
            CAST(NULL AS INT) AS ServiceCustomerDocumentStatusId,
			CAST(NULL AS INT) AS ServiceCustomerDocumentTypeId,
            CAST(NULL AS INT) AS ServiceCustomerDocumentConservationStatusId,
            CAST(NULL AS INT) AS ServiceCustomerDocumentMISEStatusId,
			CAST(NULL AS NVARCHAR(150)) AS Username,
            CAST(NULL AS NVARCHAR(100)) AS Name,
            CAST(NULL AS NVARCHAR(255)) AS Surname,
            CAST(NULL AS DATETIME) AS UploadDate,
            CAST(NULL AS DATETIME) AS ExpirationDateOnUtc,
            CAST(NULL AS DATETIME) AS ValidationDateOnUtc,
            CAST(NULL AS NVARCHAR(50)) AS RejectionCode,
            CAST(NULL AS INT) AS RejectionId,
			CAST(NULL AS NVARCHAR(150)) AS IdentityDocumentNumber,
			CAST(NULL AS NVARCHAR(max)) AS LastChangeStatusNote
        END   

    DECLARE @DocumentsStatuses TABLE
    (
      StatusId INT
    )
    INSERT INTO @DocumentsStatuses (StatusId) (SELECT * FROM [dbo].[fn_SplitString](@StatusIds, ','))

    DECLARE @DocumentsConservationStatuses TABLE
    (
      ConservationStatusId INT
    )
    INSERT INTO @DocumentsConservationStatuses (ConservationStatusId) (SELECT * FROM [dbo].[fn_SplitString](@ConservationStatusIds, ','))

    DECLARE @DocumentsMISEStatuses TABLE
    (
      MISEStatusId INT
    )
    INSERT INTO @DocumentsMISEStatuses (MISEStatusId) (SELECT * FROM [dbo].[fn_SplitString](@MISEStatusIds, ','))

    SELECT
		@TotalRecord = COUNT(1)
	FROM 
		(SELECT
		    scd.ServiceCustomerDocumentId
        FROM ServiceCustomerDocuments scd
        WHERE
           (@StatusIds IS NULL OR scd.ServiceCustomerDocumentStatusId IN (SELECT StatusId FROM @DocumentsStatuses))
           AND (@ConservationStatusIds IS NULL OR scd.ServiceCustomerDocumentConservationStatusId IN (SELECT ConservationStatusId FROM @DocumentsConservationStatuses))
           AND (@MISEStatusIds IS NULL OR scd.ServiceCustomerDocumentMISEStatusId IN (SELECT MISEStatusId FROM @DocumentsMISEStatuses))
           AND (@LoginId is null OR @LoginId = scd.LoginId)         
		) AS T

    SELECT
        T.ServiceCustomerDocumentId,
        T.ServiceCustomerDocumentStatusId,
		T.ServiceCustomerDocumentTypeId,
        T.ServiceCustomerDocumentConservationStatusId,
        T.ServiceCustomerDocumentMISEStatusId,
		T.Username,
        T.Name,
        T.Surname,
        T.UploadDate,
        T.ExpirationDateOnUtc,
        T.ValidationDateOnUtc,
        T.RejectionCode,
        T.RejectionId,
		T.IdentityDocumentNumber,
		T.LastChangeStatusNote
	FROM 
		(SELECT
            T1.ServiceCustomerDocumentId,
            T1.ServiceCustomerDocumentStatusId,
			T1.ServiceCustomerDocumentTypeId,
            T1.ServiceCustomerDocumentConservationStatusId,
            T1.ServiceCustomerDocumentMISEStatusId,
			T1.Username,
            T1.Name,
            T1.Surname,
        	T1.UploadDate,
            T1.ExpirationDateOnUtc,
            T1.ValidationDateOnUtc,
            T1.RejectionCode,
            T1.RejectionId,
			T1.IdentityDocumentNumber,
			T1.LastChangeStatusNote,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN T1.ServiceCustomerDocumentId END ASC,
                    CASE WHEN @SortBy = 'StatusId' AND @SortMode ='ASC' THEN T1.ServiceCustomerDocumentStatusId END ASC,
                    CASE WHEN @SortBy = 'StatusId' AND @SortMode = 'DESC' THEN T1.ServiceCustomerDocumentStatusId END DESC,
                    CASE WHEN @SortBy = 'UploadDate' AND @SortMode ='ASC' THEN T1.UploadDate END ASC,
                    CASE WHEN @SortBy = 'UploadDate' AND @SortMode = 'DESC' THEN T1.UploadDate END DESC
            ) AS RowNum	
        FROM 
		(
			SELECT
            scd.ServiceCustomerDocumentId,
            scd.ServiceCustomerDocumentStatusId,
			scd.ServiceCustomerDocumentTypeId,
            scd.ServiceCustomerDocumentConservationStatusId,
            scd.ServiceCustomerDocumentMISEStatusId,
			(SELECT TOP 1 Username FROM ServiceCustomerDocumentLogs WHERE ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND ServiceCustomerDocumentLogEventTypeId = 1 ORDER BY ServiceCustomerDocumentLogId DESC) as Username,
            scd.Name,
            scd.Surname,
            (SELECT TOP 1 EventDateOnUtc FROM ServiceCustomerDocumentLogs WHERE ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND ServiceCustomerDocumentLogEventTypeId = 1 ORDER BY ServiceCustomerDocumentLogId DESC) as UploadDate,
            scd.ExpirationDateOnUtc,
            (SELECT TOP 1 EventDateOnUtc FROM ServiceCustomerDocumentLogs WHERE ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND ServiceCustomerDocumentLogEventTypeId = 5 ORDER BY ServiceCustomerDocumentLogId DESC) as ValidationDateOnUtc,
            scdvr.Name as RejectionCode,
            scd.RejectionId as RejectionId,
			scd.IdentityDocumentNumber,
			(SELECT TOP 1 scdl.Note FROM ServiceCustomerDocumentLogs scdl WHERE scdl.ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND scdl.ServiceCustomerDocumentLogEventTypeId = 5 ORDER BY scdl.ServiceCustomerDocumentLogId DESC) as LastChangeStatusNote	
			FROM ServiceCustomerDocuments scd
			LEFT JOIN ServiceCustomerDocumentValidationRejections scdvr on scd.RejectionId = scdvr.ServiceCustomerDocumentValidationRejectionId
			WHERE   
            (@StatusIds IS NULL OR scd.ServiceCustomerDocumentStatusId IN (SELECT StatusId FROM @DocumentsStatuses))
            AND (@ConservationStatusIds IS NULL OR scd.ServiceCustomerDocumentConservationStatusId IN (SELECT ConservationStatusId FROM @DocumentsConservationStatuses))
            AND (@MISEStatusIds IS NULL OR scd.ServiceCustomerDocumentMISEStatusId IN (SELECT MISEStatusId FROM @DocumentsMISEStatuses))
            AND (@LoginId is null OR @LoginId = scd.LoginId)              
		) AS T1		          
       ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC
END