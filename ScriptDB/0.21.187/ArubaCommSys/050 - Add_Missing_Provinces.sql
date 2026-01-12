USE [ArubaCommSys]

IF NOT EXISTS (SELECT * FROM [dbo].[CUST_Provinces] WHERE Code = 'FU')
	INSERT [dbo].[CUST_Provinces]([CountryID], [Code], [NameEnglish]) VALUES (260, 'FU', 'Fiume') 
IF NOT EXISTS (SELECT * FROM [dbo].[CUST_Provinces] WHERE Code = 'PL')
	INSERT [dbo].[CUST_Provinces]([CountryID], [Code], [NameEnglish]) VALUES (260, 'PL', 'Pola')
IF NOT EXISTS (SELECT * FROM [dbo].[CUST_Provinces] WHERE Code = 'ZA')
	INSERT [dbo].[CUST_Provinces]([CountryID], [Code], [NameEnglish]) VALUES (260, 'ZA', 'Zara')

UPDATE [dbo].[CUST_Provinces]
SET NameEnglish = 'Monza e Brianza'
WHERE Code = 'MB'

GO