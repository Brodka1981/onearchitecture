<#@ template language="C#" inherits="Base" #>

<# foreach(var snippet in ViewModel.Snippets) { #>

PRINT ('/* == #12_Snippet# '<#= SQL(snippet.Name) #>' ========================================================== */');
SET @SnippetID = NULL;
SET @Deleted = NULL;
SELECT @SnippetID = [SnippetID], @Deleted = [Deleted] FROM [Snippets] WHERE [SnippetName] = <#= SQL(snippet.Name) #>;
IF(@SnippetID IS NULL)
BEGIN
	INSERT INTO [Snippets]
           ([SnippetName]
           ,[Description]
           ,[Snippet]
           ,[Deleted]
           ,[Note]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy]
		   ,[Parameters])
     VALUES
           (<#= SQL(snippet.Name) #> --<SnippetName, varchar(50),>
           ,<#= UnicodeData(SQL(snippet.Description)) #> --<Description, nvarchar(255),>
           ,<#= UnicodeData(SQL(snippet.Content)) #> --<Snippet, nvarchar(max),>
           ,0 --<Deleted, bit,>
           ,<#= UnicodeData(SQL(snippet.Note)) #> --<Note, nvarchar(250),>
           ,@Now --<CreatedOnUtc, datetime,>
           ,@UserName --<CreatedBy, nvarchar(50),>
           ,NULL --<ModifiedOnUtc, datetime,>
           ,NULL --<ModifiedBy, nvarchar(50),>
		   ,<#= snippet.Parameters #>); --,<Parameters, int,>

	SELECT @SnippetID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	IF(@Deleted = 1)
	BEGIN
		UPDATE [Snippets]
		   SET [SnippetName] = <#= SQL(snippet.Name) #>
			  ,[Description] = <#= UnicodeData(SQL(snippet.Description)) #>
			  ,[Snippet] = <#= UnicodeData(SQL(snippet.Content)) #>
			  ,[Deleted] = 0
			  ,[Note] = <#= UnicodeData(SQL(snippet.Note)) #>
			  ,[CreatedOnUtc] = @Now
			  ,[CreatedBy] = @UserName
			  ,[ModifiedOnUtc] = NULL
			  ,[ModifiedBy] = NULL
			  ,[Parameters] = <#= snippet.Parameters #>
		 WHERE [SnippetID] = @SnippetID;
	END
	ELSE
	BEGIN
		UPDATE [Snippets]
		   SET [SnippetName] = <#= SQL(snippet.Name) #>
			  ,[Description] = <#= UnicodeData(SQL(snippet.Description)) #>
			  ,[Snippet] = <#= UnicodeData(SQL(snippet.Content)) #>
			  ,[Deleted] = 0
			  ,[Note] = <#= UnicodeData(SQL(snippet.Note)) #>
			  ,[ModifiedOnUtc] = @Now
			  ,[ModifiedBy] = @UserName
			  ,[Parameters] = <#= snippet.Parameters #>
		 WHERE [SnippetID] = @SnippetID
		   AND (
			   [SnippetName] != <#= SQL(snippet.Name) #>
			OR [Description] != <#= UnicodeData(SQL(snippet.Description)) #>
			OR [Snippet] != <#= UnicodeData(SQL(snippet.Content)) #>
			OR [Note] != <#= UnicodeData(SQL(snippet.Note)) #>
			OR [Parameters] != <#= snippet.Parameters #>);
	END
END

<# } #>