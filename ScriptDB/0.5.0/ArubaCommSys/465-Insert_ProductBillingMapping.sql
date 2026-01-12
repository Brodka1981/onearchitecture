/*
set xact_abort on
begin tran

use ArubaCommSys


IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 334 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,334,'WS-HOST-BASIC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 335 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,335,'WS-HOST-PRO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 336 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,336,'WS-HOST-BASIC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 337 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,337,'WS-HOST-PRO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 344 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,344,'WS-REG-IT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 346 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,346,'WS-EMAIL-1GB')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 347 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,347,'CERT-PEC-EST')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 348 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,348,'PECCERTDOM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 349 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,349,'PECCERTCAS')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 350 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,350,'PEC-PRO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 351 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,351,'PEC-PREMIUM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 637 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,637,'WS-REG-BIZ')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 639 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,639,'WS-REG-INFO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 642 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,642,'WS-REG-NAME')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 643 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,643,'WS-REG-ORG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1066 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1066,'WS-REG-COM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1068 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1068,'WS-REG-NET')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1209 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1209,'WS-REG-AC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1210 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1210,'WS-REG-AF')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1211 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1211,'WS-REG-AG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1212 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1212,'WS-REG-AM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1213 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1213,'WS-REG-AS')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1214 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1214,'WS-REG-BZ')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1215 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1215,'WS-REG-CD')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1216 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1216,'WS-REG-CH')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1217 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1217,'WS-REG-CL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1218 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1218,'WS-REG-CM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1219 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1219,'WS-REG-CN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1220 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1220,'WS-REG-CO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1221 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1221,'WS-REG-CO.AG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1222 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1222,'WS-REG-CO.CM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1223 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1223,'WS-REG-CO.GG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1224 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1224,'WS-REG-CO.GL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1225 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1225,'WS-REG-CO.GY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1226 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1226,'WS-REG-CO.HU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1227 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1227,'WS-REG-CO.IL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1228 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1228,'WS-REG-CO.IM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1229 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1229,'WS-REG-CO.IN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1230 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1230,'WS-REG-CO.JE')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1231 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1231,'WS-REG-CO.KR')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1232 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1232,'WS-REG-CO.LC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1233 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1233,'WS-REG-CO.MA')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1234 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1234,'WS-REG-CO.UK')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1235 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1235,'WS-REG-CO.VE')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1236 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1236,'WS-REG-CO.ZA')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1237 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1237,'WS-REG-COM.AF')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1238 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1238,'WS-REG-COM.AG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1239 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1239,'WS-REG-COM.AI')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1240 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1240,'WS-REG-COM.AR')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1241 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1241,'WS-REG-COM.AU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1242 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1242,'WS-REG-COM.BR')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1243 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1243,'WS-REG-COM.CM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1244 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1244,'WS-REG-COM.CO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1245 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1245,'WS-REG-COM.EC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1246 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1246,'WS-REG-COM.GL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1247 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1247,'WS-REG-COM.GY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1248 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1248,'WS-REG-COM.HN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1249 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1249,'WS-REG-COM.HR')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1250 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1250,'WS-REG-COM.HT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1251 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1251,'WS-REG-COM.IM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1252 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1252,'WS-REG-COM.LC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1253 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1253,'WS-REG-COM.LV')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1254 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1254,'WS-REG-COM.LY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1255 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1255,'WS-REG-COM.MY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1256 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1256,'WS-REG-COM.PE')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1257 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1257,'WS-REG-COM.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1258 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1258,'WS-REG-COM.PT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1259 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1259,'WS-REG-COM.RO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1260 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1260,'WS-REG-COM.RU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1261 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1261,'WS-REG-COM.SB')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1262 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1262,'WS-REG-COM.SC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1263 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1263,'WS-REG-COM.SO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1264 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1264,'WS-REG-COM.TW')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1265 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1265,'WS-REG-COM.UA')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1266 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1266,'WS-REG-COM.UY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1267 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1267,'WS-REG-COM.VE')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1268 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1268,'WS-REG-CX')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1269 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1269,'WS-REG-CZ')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1270 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1270,'WS-REG-EC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1271 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1271,'WS-REG-EDU.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1272 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1272,'WS-REG-EDU.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1273 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1273,'WS-REG-FI')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1274 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1274,'WS-REG-FIN.EC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1275 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1275,'WS-REG-FIRM.IN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1276 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1276,'WS-REG-FM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1277 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1277,'WS-REG-GD')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1278 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1278,'WS-REG-GEN.IN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1279 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1279,'WS-REG-GG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1280 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1280,'WS-REG-GL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1281 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1281,'WS-REG-GS')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1282 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1282,'WS-REG-GY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1283 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1283,'WS-REG-HK')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1284 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1284,'WS-REG-HM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1285 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1285,'WS-REG-HN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1286 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1286,'WS-REG-HT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1287 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1287,'WS-REG-HU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1288 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1288,'WS-REG-ID.AU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1289 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1289,'WS-REG-IDV.TW')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1290 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1290,'WS-REG-IM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1291 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1291,'WS-REG-IN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1292 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1292,'WS-REG-IND.IN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1293 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1293,'WS-REG-INFO.EC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1294 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1294,'WS-REG-INFO.HT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1295 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1295,'WS-REG-INFO.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1296 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1296,'WS-REG-IO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1297 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1297,'WS-REG-IS')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1298 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1298,'WS-REG-JE')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1299 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1299,'WS-REG-JP')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1300 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1300,'WS-REG-KG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1301 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1301,'WS-REG-KR')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1302 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1302,'WS-REG-LA')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1303 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1303,'WS-REG-LC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1304 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1304,'WS-REG-LI')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1305 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1305,'WS-REG-LT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1306 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1306,'WS-REG-LTD.UK')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1307 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1307,'WS-REG-LU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1308 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1308,'WS-REG-LV')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1309 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1309,'WS-REG-LY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1310 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1310,'WS-REG-MA')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1311 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1311,'WS-REG-MD')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1312 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1312,'WS-REG-MED.EC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1313 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1313,'WS-REG-MN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1314 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1314,'WS-REG-MS')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1315 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1315,'WS-REG-MU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1316 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1316,'WS-REG-MX')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1317 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1317,'WS-REG-MY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1318 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1318,'WS-REG-NET.AF')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1319 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1319,'WS-REG-NET.AG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1320 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1320,'WS-REG-NET.AI')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1321 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1321,'WS-REG-NET.AU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1322 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1322,'WS-REG-NET.CM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1323 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1323,'WS-REG-NET.CO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1324 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1324,'WS-REG-NET.EC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1325 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1325,'WS-REG-NET.GG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1326 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1326,'WS-REG-NET.GL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1327 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1327,'WS-REG-NET.GY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1328 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1328,'WS-REG-NET.HN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1329 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1329,'WS-REG-NET.HT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1330 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1330,'WS-REG-NET.IM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1331 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1331,'WS-REG-NET.IN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1332 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1332,'WS-REG-NET.LC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1333 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1333,'WS-REG-AERO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1334 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1334,'WS-REG-COOP')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1335 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1335,'WS-REG-JOBS')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1336 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1336,'WS-REG-MOBI')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1337 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1337,'WS-REG-PRO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1338 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1338,'WS-REG-XXX')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1339 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1339,'WS-REG-ASIA')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1408 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1408,'WS-REG-NL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1409 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1409,'WS-REG-SK')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1410 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1410,'WS-REG-YT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1411 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1411,'WS-REG-WS')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1413 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1413,'WS-REG-VG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1414 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1414,'WS-REG-US')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1415 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1415,'WS-REG-TW')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1416 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1416,'WS-REG-TO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1417 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1417,'WS-REG-TM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1418 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1418,'WS-REG-TL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1419 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1419,'WS-REG-TK')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1420 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1420,'WS-REG-TF')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1421 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1421,'WS-REG-TC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1422 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1422,'WS-REG-ST')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1423 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1423,'WS-REG-SR')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1424 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1424,'WS-REG-SO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1425 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1425,'WS-REG-SM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1426 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1426,'WS-REG-SI')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1428 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1428,'WS-REG-SH')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1429 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1429,'WS-REG-SG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1430 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1430,'WS-REG-SE')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1431 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1431,'WS-REG-RU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1432 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1432,'WS-REG-RE')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1433 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1433,'WS-REG-QA')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1434 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1434,'WS-REG-PT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1436 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1436,'WS-REG-PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1437 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1437,'WS-REG-PE')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1438 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1438,'WS-REG-ORG.TW')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1439 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1439,'WS-REG-ORG.SO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1440 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1440,'WS-REG-ORG.SC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1441 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1441,'WS-REG-ORG.SB')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1442 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1442,'WS-REG-ORG.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1443 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1443,'WS-REG-ORG.NZ')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1444 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1444,'WS-REG-ORG.MY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1445 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1445,'WS-REG-ORG.LC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1446 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1446,'WS-REG-ORG.IN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1447 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1447,'WS-REG-ORG.IM')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1448 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1448,'WS-REG-ORG.HT')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1449 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1449,'WS-REG-ORG.HN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1450 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1450,'WS-REG-ORG.GL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1451 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1451,'WS-REG-ORG.GG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1452 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1452,'WS-REG-ORG.AU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1453 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1453,'WS-REG-ORG.AI')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1454 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1454,'WS-REG-ORG.AG')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1455 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1455,'WS-REG-ORG.AF')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1456 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1456,'WS-REG-ORG.AI')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1457 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1457,'WS-REG-NU')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1458 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1458,'WS-REG-NOM.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1459 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1459,'WS-REG-NOM.CO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1460 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1460,'WS-REG-NO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1461 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1461,'WS-REG-NET.UK')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1462 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1462,'WS-REG-NET.SO')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1463 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1463,'WS-REG-NET.SC')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1464 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1464,'WS-REG-NET.SB')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1465 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1465,'WS-REG-NET.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1466 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1466,'WS-REG-NET.PE')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1467 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1467,'WS-REG-NET.NZ')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1468 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1468,'WS-REG-NET.MY')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1469 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1469,'WS-REG-BIZ.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1470 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1470,'WS-REG-COM.PR')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1473 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1473,'WS-REG-PLC.UK')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1474 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1474,'WS-REG-SHOP.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1475 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1475,'WS-REG-WAW.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1564 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,2,1564,'WS-REG-WAW.PL')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 334 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,334,'WS-HOST-BASIC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 335 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,335,'WS-HOST-PRO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 336 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,336,'WS-HOST-BASIC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 337 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,337,'WS-HOST-PRO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 344 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,344,'WS-REG-IT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 346 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,346,'WS-EMAIL-1GB-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 347 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,347,'CERT-PEC-EST-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 348 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,348,'PECCERTDOM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 349 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,349,'PECCERTCAS-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 350 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,350,'PEC-PRO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 351 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,351,'PEC-PREMIUM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 637 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,637,'WS-REG-BIZ-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 639 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,639,'WS-REG-INFO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 642 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,642,'WS-REG-NAME-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 643 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,643,'WS-REG-ORG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1066 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1066,'WS-REG-COM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1068 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1068,'WS-REG-NET-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1209 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1209,'WS-REG-AC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1210 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1210,'WS-REG-AF-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1211 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1211,'WS-REG-AG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1212 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1212,'WS-REG-AM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1213 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1213,'WS-REG-AS-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1214 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1214,'WS-REG-BZ-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1215 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1215,'WS-REG-CD-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1216 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1216,'WS-REG-CH-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1217 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1217,'WS-REG-CL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1218 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1218,'WS-REG-CM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1219 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1219,'WS-REG-CN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1220 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1220,'WS-REG-CO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1221 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1221,'WS-REG-CO.AG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1222 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1222,'WS-REG-CO.CM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1223 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1223,'WS-REG-CO.GG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1224 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1224,'WS-REG-CO.GL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1225 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1225,'WS-REG-CO.GY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1226 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1226,'WS-REG-CO.HU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1227 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1227,'WS-REG-CO.IL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1228 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1228,'WS-REG-CO.IM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1229 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1229,'WS-REG-CO.IN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1230 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1230,'WS-REG-CO.JE-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1231 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1231,'WS-REG-CO.KR-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1232 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1232,'WS-REG-CO.LC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1233 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1233,'WS-REG-CO.MA-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1234 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1234,'WS-REG-CO.UK-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1235 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1235,'WS-REG-CO.VE-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1236 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1236,'WS-REG-CO.ZA-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1237 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1237,'WS-REG-COM.AF-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1238 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1238,'WS-REG-COM.AG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1239 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1239,'WS-REG-COM.AI-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1240 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1240,'WS-REG-COM.AR-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1241 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1241,'WS-REG-COM.AU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1242 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1242,'WS-REG-COM.BR-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1243 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1243,'WS-REG-COM.CM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1244 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1244,'WS-REG-COM.CO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1245 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1245,'WS-REG-COM.EC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1246 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1246,'WS-REG-COM.GL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1247 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1247,'WS-REG-COM.GY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1248 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1248,'WS-REG-COM.HN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1249 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1249,'WS-REG-COM.HR-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1250 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1250,'WS-REG-COM.HT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1251 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1251,'WS-REG-COM.IM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1252 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1252,'WS-REG-COM.LC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1253 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1253,'WS-REG-COM.LV-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1254 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1254,'WS-REG-COM.LY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1255 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1255,'WS-REG-COM.MY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1256 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1256,'WS-REG-COM.PE-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1257 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1257,'WS-REG-COM.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1258 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1258,'WS-REG-COM.PT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1259 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1259,'WS-REG-COM.RO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1260 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1260,'WS-REG-COM.RU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1261 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1261,'WS-REG-COM.SB-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1262 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1262,'WS-REG-COM.SC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1263 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1263,'WS-REG-COM.SO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1264 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1264,'WS-REG-COM.TW-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1265 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1265,'WS-REG-COM.UA-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1266 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1266,'WS-REG-COM.UY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1267 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1267,'WS-REG-COM.VE-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1268 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1268,'WS-REG-CX-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1269 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1269,'WS-REG-CZ-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1270 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1270,'WS-REG-EC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1271 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1271,'WS-REG-EDU.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1272 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1272,'WS-REG-EDU.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1273 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1273,'WS-REG-FI-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1274 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1274,'WS-REG-FIN.EC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1275 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1275,'WS-REG-FIRM.IN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1276 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1276,'WS-REG-FM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1277 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1277,'WS-REG-GD-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1278 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1278,'WS-REG-GEN.IN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1279 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1279,'WS-REG-GG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1280 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1280,'WS-REG-GL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1281 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1281,'WS-REG-GS-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1282 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1282,'WS-REG-GY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1283 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1283,'WS-REG-HK-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1284 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1284,'WS-REG-HM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1285 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1285,'WS-REG-HN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1286 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1286,'WS-REG-HT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1287 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1287,'WS-REG-HU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1288 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1288,'WS-REG-ID.AU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1289 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1289,'WS-REG-IDV.TW-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1290 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1290,'WS-REG-IM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1291 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1291,'WS-REG-IN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1292 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1292,'WS-REG-IND.IN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1293 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1293,'WS-REG-INFO.EC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1294 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1294,'WS-REG-INFO.HT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1295 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1295,'WS-REG-INFO.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1296 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1296,'WS-REG-IO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1297 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1297,'WS-REG-IS-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1298 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1298,'WS-REG-JE-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1299 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1299,'WS-REG-JP-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1300 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1300,'WS-REG-KG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1301 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1301,'WS-REG-KR-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1302 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1302,'WS-REG-LA-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1303 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1303,'WS-REG-LC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1304 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1304,'WS-REG-LI-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1305 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1305,'WS-REG-LT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1306 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1306,'WS-REG-LTD.UK-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1307 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1307,'WS-REG-LU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1308 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1308,'WS-REG-LV-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1309 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1309,'WS-REG-LY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1310 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1310,'WS-REG-MA-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1311 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1311,'WS-REG-MD-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1312 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1312,'WS-REG-MED.EC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1313 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1313,'WS-REG-MN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1314 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1314,'WS-REG-MS-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1315 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1315,'WS-REG-MU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1316 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1316,'WS-REG-MX-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1317 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1317,'WS-REG-MY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1318 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1318,'WS-REG-NET.AF-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1319 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1319,'WS-REG-NET.AG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1320 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1320,'WS-REG-NET.AI-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1321 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1321,'WS-REG-NET.AU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1322 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1322,'WS-REG-NET.CM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1323 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1323,'WS-REG-NET.CO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1324 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1324,'WS-REG-NET.EC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1325 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1325,'WS-REG-NET.GG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1326 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1326,'WS-REG-NET.GL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1327 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1327,'WS-REG-NET.GY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1328 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1328,'WS-REG-NET.HN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1329 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1329,'WS-REG-NET.HT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1330 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1330,'WS-REG-NET.IM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1331 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1331,'WS-REG-NET.IN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1332 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1332,'WS-REG-NET.LC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1333 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1333,'WS-REG-AERO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1334 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1334,'WS-REG-COOP-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1335 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1335,'WS-REG-JOBS-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1336 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1336,'WS-REG-MOBI-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1337 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1337,'WS-REG-PRO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1338 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1338,'WS-REG-XXX-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1339 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1339,'WS-REG-ASIA-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1408 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1408,'WS-REG-NL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1409 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1409,'WS-REG-SK-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1410 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1410,'WS-REG-YT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1411 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1411,'WS-REG-WS-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1413 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1413,'WS-REG-VG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1414 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1414,'WS-REG-US-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1415 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1415,'WS-REG-TW-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1416 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1416,'WS-REG-TO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1417 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1417,'WS-REG-TM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1418 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1418,'WS-REG-TL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1419 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1419,'WS-REG-TK-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1420 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1420,'WS-REG-TF-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1421 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1421,'WS-REG-TC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1422 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1422,'WS-REG-ST-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1423 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1423,'WS-REG-SR-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1424 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1424,'WS-REG-SO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1425 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1425,'WS-REG-SM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1426 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1426,'WS-REG-SI-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1428 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1428,'WS-REG-SH-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1429 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1429,'WS-REG-SG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1430 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1430,'WS-REG-SE-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1431 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1431,'WS-REG-RU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1432 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1432,'WS-REG-RE-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1433 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1433,'WS-REG-QA-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1434 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1434,'WS-REG-PT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1436 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1436,'WS-REG-PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1437 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1437,'WS-REG-PE-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1438 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1438,'WS-REG-ORG.TW-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1439 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1439,'WS-REG-ORG.SO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1440 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1440,'WS-REG-ORG.SC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1441 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1441,'WS-REG-ORG.SB-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1442 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1442,'WS-REG-ORG.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1443 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1443,'WS-REG-ORG.NZ-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1444 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1444,'WS-REG-ORG.MY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1445 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1445,'WS-REG-ORG.LC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1446 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1446,'WS-REG-ORG.IN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1447 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1447,'WS-REG-ORG.IM-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1448 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1448,'WS-REG-ORG.HT-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1449 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1449,'WS-REG-ORG.HN-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1450 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1450,'WS-REG-ORG.GL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1451 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1451,'WS-REG-ORG.GG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1452 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1452,'WS-REG-ORG.AU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1453 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1453,'WS-REG-ORG.AI-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1454 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1454,'WS-REG-ORG.AG-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1455 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1455,'WS-REG-ORG.AF-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1456 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1456,'WS-REG-ORG.AI-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1457 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1457,'WS-REG-NU-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1458 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1458,'WS-REG-NOM.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1459 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1459,'WS-REG-NOM.CO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1460 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1460,'WS-REG-NO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1461 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1461,'WS-REG-NET.UK-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1462 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1462,'WS-REG-NET.SO-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1463 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1463,'WS-REG-NET.SC-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1464 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1464,'WS-REG-NET.SB-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1465 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1465,'WS-REG-NET.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1466 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1466,'WS-REG-NET.PE-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1467 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1467,'WS-REG-NET.NZ-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1468 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1468,'WS-REG-NET.MY-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1469 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1469,'WS-REG-BIZ.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1470 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1470,'WS-REG-COM.PR-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1473 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1473,'WS-REG-PLC.UK-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1474 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1474,'WS-REG-SHOP.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1475 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1475,'WS-REG-WAW.PL-RIN')

IF NOT EXISTS (
	SELECT * FROM [dbo].[COMM_ProductBillingMapping] WHERE [CompanyID] = 4 and [PricingTypeID] = 1 and [ProductID] = 1564 
) INSERT INTO [dbo].[COMM_ProductBillingMapping] (
	[CompanyID], [PricingTypeID], [ProductID], [ProductCode]
) VALUES (4,3,1564,'WS-REG-WAW.PL-RIN')


commit
*/