USE [ArubaMessageBroker]
GO

SET QUOTED_IDENTIFIER ON;

DECLARE @Controller VARCHAR(50);
DECLARE @Action VARCHAR(50);
DECLARE @WorkflowClassAssembly VARCHAR(250);
DECLARE @WorkflowClassName VARCHAR(250);

BEGIN
	SET @Controller = 'DocFly'
	SET @Action = 'GetMigrationStatus'
	SET @WorkflowClassAssembly = 'Aruba.Workflow.ESecurity'
	SET @WorkflowClassName = 'Aruba.Workflow.ESecurity.DocFly.WFGetMigrationStatus'

	BEGIN TRAN

	-- GetMigrationStatus
	IF NOT EXISTS (
			SELECT *
			FROM dbo.MapperWebApiWorkflow
			WHERE Controller = @Controller
				AND Action = 'GetMigrationStatus'
				AND CompanyID = 1
			)
	BEGIN
		INSERT INTO dbo.MapperWebApiWorkflow (
			Controller
			,Action
			,CompanyID
			,WorkflowClassAssembly
			,WorkflowClassName
			)
		VALUES (
			@Controller
			,@Action
			,1
			,@WorkflowClassAssembly
			,@WorkflowClassName
			);

		IF (@@ERROR <> 0)
		BEGIN
			ROLLBACK TRAN

			RETURN
		END
	END

	-- GetDocFlyPanelUrl
	SET @Controller = 'SubConservation'
	SET @Action = 'GetDocFlyPanelUrl'

	IF NOT EXISTS (
			SELECT *
			FROM dbo.MapperWebApiWorkflow
			WHERE Controller = @Controller
				AND Action = @Action
				AND CompanyID = 1
			)
	BEGIN
		INSERT INTO dbo.MapperWebApiWorkflow (
			Controller
			,Action
			,CompanyID
			,WorkflowClassAssembly
			,WorkflowClassName
			)
		VALUES (
			@Controller
			,@Action
			,1
			,@WorkflowClassAssembly
			,@WorkflowClassName
			);

		IF (@@ERROR <> 0)
		BEGIN
			ROLLBACK TRAN

			RETURN
		END
	END

	COMMIT TRAN
END
