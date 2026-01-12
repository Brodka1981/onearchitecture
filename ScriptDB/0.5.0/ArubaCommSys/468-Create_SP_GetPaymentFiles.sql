SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPaymentFiles')
    DROP PROCEDURE dbo.[GetPaymentFiles]
GO

CREATE PROCEDURE [dbo].[GetPaymentFiles]
	@PaymentFileStatusID as int = null,
	@PaymentFileTypeID as int = null,
	@UploadedSinceUTC as datetime = null,

	@CurrentPage int,
	@PageSize int,
	@PaymentFileID int,
	@TotRec INT = NULL OUTPUT
	
AS

BEGIN
	SELECT @TotRec=COUNT(*)
	  FROM [dbo].[COMM_PaymentFile] PF
	  inner join [dbo].[COMM_PaymentFileStatus] PFS on PF.[PaymentFileStatusID] = PFS.[PaymentFileStatusID]
	  inner join [dbo].[COMM_PaymentFileType] PFT on PFT.[PaymentFileTypeID] = PF.[PaymentFileTypeID]
	  inner join dbo.CUST_Subjects comp on  comp.SubjectID = PF.CompanyID and comp.SubjectTypeId=2
	  WHERE
			(@PaymentFileStatusID is null or PF.PaymentFileStatusID=@PaymentFileStatusID)
		AND (@PaymentFileTypeID is null or PF.PaymentFileTypeID=@PaymentFileTypeID)
		AND (@UploadedSinceUTC is null or @UploadedSinceUTC <= PF.CreatedOnUtc)
		AND (@PaymentFileID is null or PF.PaymentFileID = @PaymentFileID)


	  SELECT A.*
	  FROM (
			SELECT
				PF.[PaymentFileID],
				comp.SubjectCode as CompanyCode,
				PF.[PaymentFileTypeID],
				PF.[Filename],
				PF.[Size],	
				PF.PaymentFileStatusID	,
				PF.[TotalAmount],
				PF.[CreatedOnUtc] as UploadedOnUtc,	
				(case when PF.PaymentFileStatusID in (1,2) then PF.ModifiedOnUct else null end) as ProcessedOnUtc,
				ROW_NUMBER() OVER(ORDER BY PF.[PaymentFileID] ASC) AS RowNum
							
				FROM [dbo].[COMM_PaymentFile] PF
				inner join [dbo].[COMM_PaymentFileStatus] PFS on PF.[PaymentFileStatusID] = PFS.[PaymentFileStatusID]
				inner join [dbo].[COMM_PaymentFileType] PFT on PFT.[PaymentFileTypeID] = PF.[PaymentFileTypeID]
				inner join dbo.CUST_Subjects comp on  comp.SubjectID = PF.CompanyID and comp.SubjectTypeId=2
				WHERE
					(@PaymentFileStatusID is null or PF.PaymentFileStatusID=@PaymentFileStatusID)
				AND (@PaymentFileTypeID is null or PF.PaymentFileTypeID=@PaymentFileTypeID)
				AND (@UploadedSinceUTC is null or @UploadedSinceUTC <= PF.CreatedOnUtc)
				AND (@PaymentFileID is null or PF.PaymentFileID = @PaymentFileID)

				)A

		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
		  AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
	     
END
GO

COMMIT
GO