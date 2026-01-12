
DECLARE @userID int
DECLARE @userID2 int
DECLARE @UserName nvarchar(50) = 'admin-intranet@aruba.it'

BEGIN

	SELECT @UserId = UserId 
	FROM [ArubaRegistry].[dbo].[Users]
	WHERE Username = @UserName

	IF @UserId is NULL
	BEGIN
		BEGIN TRAN [Tran1]
		BEGIN TRY	
	
		insert into [ArubaRegistry].[dbo].[Users]
		(       
			 [Username]
			,[SubjectId]
			,[StatusId]
			,[CompanyId]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[ModifyOnUtc]
			,[ModifiedBy]
		)
		values (@UserName,1,1,1,GETDATE(),'System',GETDATE(),'System')

		SELECT @UserId = SCOPE_IDENTITY()
	   
		INSERT INTO [ArubaRegistry].[dbo].[UserRoles] 
			([UserName],
			 [RoleID],
			 [UserId])
		VALUES (@UserName, 3, @UserId)
		
		COMMIT TRAN [Tran1]
	
		END TRY
	
		BEGIN CATCH
			ROLLBACK TRAN [Tran1]
		END CATCH  
	
	END
		
	SELECT @userID2 = UserId 
	FROM [ArubaCommSys].[dbo].[Users]
	WHERE Username = @UserName
		
	IF @userID2 is NULL	
	BEGIN
		
		insert into [ArubaCommSys].[dbo].[Users]
		(
			 [UserId]
			,[Username]
			,[SubjectId]
			,[StatusId]
			,[CompanyId]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[ModifyOnUtc]
			,[ModifiedBy]
		)
		values
		(	
			@UserId,
			@UserName,
			1,
			1,
			1,
			GETDATE(),
			'System',
			GETDATE(),
			'System'
		)



	END

END