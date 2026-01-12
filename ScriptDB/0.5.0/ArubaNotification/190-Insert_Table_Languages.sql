USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 1, 'it', 'Italian'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 1)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 2, 'en'	, 'English'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 2)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 3, 'es'	, 'Spanish'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 3)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 4, 'de'	, 'German'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 4)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 5, 'fr'	, 'French'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 5)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 6, 'cs'	, 'Czech'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 6)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 7, 'pl'	, 'Polish'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 7)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 8, 'hu'	, 'Hungarian'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 8)
GO

INSERT INTO [ArubaNotification].[dbo].[Languages] ([LanguageID],[IsoCode] ,[Name])
select 9, 'sk'	, 'Slovak'
where not exists 
(select 1 from [ArubaNotification].[dbo].[Languages] where [ArubaNotification].[dbo].[Languages].[LanguageID] = 9)
GO

SET ANSI_PADDING OFF
GO


