USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE  type = 'P' AND NAME = 'USP_GetCustomerAreaServiceIdListByIdLogin')
  DROP PROCEDURE [dbo].[USP_GetCustomerAreaServiceIdListByIdLogin]
GO

CREATE PROCEDURE [dbo].[USP_GetCustomerAreaServiceIdListByIdLogin] 
(
  @LoginIds VARCHAR(MAX)
)
AS
  BEGIN
      IF RIGHT(@LoginIds, 1) = ','
        BEGIN
            SET @LoginIds = LEFT(@LoginIds, Len(@LoginIds) - 1)
        END

      ;WITH CTE_LoginIds(IdLogin)
           AS (SELECT Item
               FROM   Fn_splitstring(@LoginIds, ','))
      
      SELECT ClassesOfService.Description ServiceType,Serviceid,[CustomerID] IDAnagrafica
      FROM   [ArubaDelivery].[dbo].[Services]
             INNER JOIN ClassesOfService
                     ON ClassesOfService.ClassOfServiceID = [Services].ClassOfServiceID
             INNER JOIN ServiceStatuses
                     ON ServiceStatuses.ServiceStatusID = [Services].ServiceStatusID
       WHERE   [Services].LoginID IN (SELECT * FROM CTE_LoginIds)
	  AND (( ClassesOfService.Description LIKE 'Microsoft365%'  AND ServiceStatuses.NAME = 'Active')
              OR (ClassesOfService.Description = 'Fiber' AND ServiceStatuses.NAME <> 'Deactivated'))
              
             
  END 