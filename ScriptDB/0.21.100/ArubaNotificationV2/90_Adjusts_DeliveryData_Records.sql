/* Update Old DeliveryData records according to new SentAttachmentsCollection entity */
DECLARE @update TABLE ([DeliveryDataID] INT, [Attachments] NVARCHAR(MAX))

DECLARE @id INT, @attachs NVARCHAR(MAX), @xml XML, @result NVARCHAR(MAX)
DECLARE deliverydata_cursor CURSOR FOR
		SELECT [DeliveryDataID], [Attachments] FROM [DeliveryData];
  
OPEN deliverydata_cursor;
  
FETCH NEXT FROM deliverydata_cursor INTO @id, @attachs;
  
WHILE @@FETCH_STATUS = 0
BEGIN
	
	BEGIN TRY

		IF (@attachs like '<AttachmentsCollection>%')
		BEGIN
			
			SET @xml = @attachs;

			SELECT @result = (
				SELECT TOP 1 (
					SELECT  [SentAttachmentType]
						   ,[FilePath]
						   ,[FileName]
					  FROM (
							SELECT
								 0 AS [SentAttachmentType] /* 0 = Stored */
								,x.v.value('(Path/text())[1]', 'nvarchar(1000)') [FilePath]
								,'' AS [FileName]
							FROM @xml.nodes('//AttachmentsCollection/Items/Attachment') x(v)
						   ) AS attachs
					FOR XML PATH('SentAttachment'), TYPE
				) FOR XML PATH('Items'), ROOT('SentAttachmentsCollection')
			);

			INSERT INTO @update ([DeliveryDataID], [Attachments]) VALUES (@id, @result)
		END

	END TRY
	BEGIN CATCH
	END CATCH

	FETCH NEXT FROM deliverydata_cursor INTO @id, @attachs;
END
CLOSE deliverydata_cursor;
DEALLOCATE deliverydata_cursor;


		/* Update DeliveryData with new serialized entity */
		UPDATE d
		   SET d.[Attachments] = u.[Attachments]
		  FROM [DeliveryData] D
	INNER JOIN @update u ON u.[DeliveryDataID] = d.[DeliveryDataID]
