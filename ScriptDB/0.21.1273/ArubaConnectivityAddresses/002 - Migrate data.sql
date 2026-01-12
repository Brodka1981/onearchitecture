USE [ArubaConnectivityAddresses]
GO

-- CoverageTypes

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ConnectionTypesPriority')
BEGIN
    EXEC sp_executesql N'
    INSERT INTO CoverageTypes (Id, Code, [Name], [Priority], [Enabled], CoverageNotificationEnabled)
    SELECT CTP.Id, CTP.Code, CTP.[Name], CTP.[Priority], CTP.[Enabled], CTP.CoverageNotificationEnabled
    FROM ConnectionTypesPriority CTP
    WHERE NOT EXISTS (SELECT 1 FROM CoverageTypes CT WHERE CTP.Code = CT.Code)'
END