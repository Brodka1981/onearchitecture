<#@ template language="C#" inherits="Base" #>

<# foreach (var masterTemplate in ViewModel.GetUniqueMasterTemplates()) { #>

PRINT ('/* == #10_MasterTemplate# '<#= SQL(masterTemplate.Name) #>' ======================================================================= */');
SET @MasterTemplateID = NULL;
SET @CurrentStatusID = NULL;
SELECT @MasterTemplateID = [MasterTemplateID], @CurrentStatusID = [StatusID] FROM [MasterTemplates] WHERE [MasterTemplateName] = <#= SQL(masterTemplate.Name) #>;
IF(@MasterTemplateID IS NULL)
BEGIN
	INSERT INTO [MasterTemplates]
           ([MasterTemplateName]
           ,[Description]
           ,[StatusID]
           ,[TemplateContent]
           ,[Note]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy])
     VALUES
           (<#= SQL(masterTemplate.Name) #> --<MasterTemplateName, varchar(50),>
           ,<#= UnicodeData(SQL(masterTemplate.Description)) #> --<Description, nvarchar(255),>
           ,1 --Active <StatusID, int,>
           ,<#= UnicodeData(SQL(masterTemplate.Content)) #> --<TemplateContent, nvarchar(max),>
           ,<#= UnicodeData(SQL(masterTemplate.Note)) #> --<Note, nvarchar(250),>
           ,@Now --<CreatedOnUtc, datetime,>
           ,@UserName --<CreatedBy, nvarchar(50),>
           ,NULL --<ModifiedOnUtc, datetime,>
           ,NULL); --<ModifiedBy, nvarchar(50),>)

	SELECT @MasterTemplateID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	IF(@CurrentStatusID = 4 /* Deleted */)
	BEGIN
		UPDATE [MasterTemplates]
		   SET [MasterTemplateName] = <#= SQL(masterTemplate.Name) #>
			  ,[Description] = <#= UnicodeData(SQL(masterTemplate.Description)) #>
			  ,[StatusID] = 1 /* Active */
			  ,[TemplateContent] = <#= UnicodeData(SQL(masterTemplate.Content)) #>
			  ,[Note] = <#= UnicodeData(SQL(masterTemplate.Note)) #>
			  ,[CreatedOnUtc] = @Now
			  ,[CreatedBy] = @UserName
			  ,[ModifiedOnUtc] = NULL
			  ,[ModifiedBy] = NULL
		 WHERE [MasterTemplateID] = @MasterTemplateID;
	END
	ELSE
	BEGIN
		UPDATE [MasterTemplates]
		   SET [MasterTemplateName] = <#= SQL(masterTemplate.Name) #>
			  ,[Description] = <#= UnicodeData(SQL(masterTemplate.Description)) #>
			  ,[StatusID] = 1 /* Active */
			  ,[TemplateContent] = <#= UnicodeData(SQL(masterTemplate.Content)) #>
			  ,[Note] = <#= UnicodeData(SQL(masterTemplate.Note)) #>
			  ,[ModifiedOnUtc] = @Now
			  ,[ModifiedBy] = @UserName
		 WHERE [MasterTemplateID] = @MasterTemplateID
		   AND (
			   [MasterTemplateName] != <#= SQL(masterTemplate.Name) #>
			OR [Description] != <#= UnicodeData(SQL(masterTemplate.Description)) #>
			OR [TemplateContent] != <#= UnicodeData(SQL(masterTemplate.Content)) #>
			OR [Note] != <#= UnicodeData(SQL(masterTemplate.Note)) #>);
	END
END

PRINT ('/* == #MasterTemplateUsedResources# '<#= SQL(masterTemplate.Name) #>' ======================================================================= */');
DELETE FROM [MasterTemplateUsedResources] WHERE [MasterTemplateID] = @MasterTemplateID;

<# foreach (var resource in masterTemplate.Resources) { #>

INSERT INTO  [MasterTemplateUsedResources] ([MasterTemplateID],[ResourceName])
     VALUES (@MasterTemplateID, <#= SQL(resource.Name) #>);

<# } #>


PRINT ('/* == #MasterTemplateUsedSnippets# '<#= SQL(masterTemplate.Name) #>' ======================================================================= */');
DELETE FROM [MasterTemplateUsedSnippets] WHERE [MasterTemplateID] = @MasterTemplateID;

<# foreach (var snippet in masterTemplate.Snippets) { #>

INSERT INTO  [MasterTemplateUsedSnippets] ([MasterTemplateID],[SnippetName],[Parameters])
     VALUES (@MasterTemplateID, <#= SQL(snippet.Name) #>, <#= snippet.Parameters #>);

<# } #>

<# } #>