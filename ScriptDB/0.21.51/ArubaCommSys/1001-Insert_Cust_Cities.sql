USE ArubaCommSys 

--Inserisce 74 comuni non presenti su ArubaCommSys
--numero iniziale 8312 (select count(*) from [CUST_Cities])
--umero finale 8312+74 = 8386
--numero effettivo istat 7999
--Ci sono 310 comuni con stessa provincia e stesso codice ma nomi differenti a causa di accenti o spazi
--SELECT CityCode,com.[Denominazione in italiano] ,t2.NameEnglish FROM [ArubaCommSys_PriceListConfig].[dbo].[elenco-comuni-italiani] com
--       inner join
--		( select pro.code as ProvinceCode,c.code as CityCode, c.nameenglish from [ArubaCommSys].[dbo].[CUST_Cities] c 
--		inner join   [ArubaCommSys].[dbo].[CUST_Provinces] pro on  c.ProvinceID = pro.ProvinceID) t2
--		on com.[codice catastale del comune] = t2.CityCode and com.[sigla automobilistica] = t2.ProvinceCode
--	where com.[Denominazione in italiano] <> t2.NameEnglish


CREATE TABLE #Temp(ProvinceCode varchar(50), CityCode  varchar(50), NameEnglish varchar(50))


INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('RE','B825','Carpineti')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('VB','D099','Cossogno')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('AO','E369','Issime')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('SA','F618','Monte San Giacomo')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PI','F661','Monteverdi Marittimo')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('VI','F662','Monteviale')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('FM','F664','Monte Vidon Combatte')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('FM','F665','Monte Vidon Corrado')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('CN','F666','Montezemolo')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('OT','F667','Monti')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('FC','F668','Montiano')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('CN','F669','Monticello d''Alba')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PV','F670','Monticelli Pavese')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PC','F671','Monticelli d''Ongina')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PD','G850','Pontelongo')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('MC','I156','San Severino Marche')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('UD','L421','Tricesimo')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BI','M304','Mosso')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('UD','M311','Campolongo Tapogliano')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BS','M312','Lonato del Garda')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M313','Ledro')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('CO','M315','Gravedona ed Uniti')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('UD','M317','Rivignano Teor')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('AN','M318','Trecastelli')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('LU','M319','Fabbriche di Vergemoli')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BO','M320','Valsamoggia')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('FI','M321','Figline e Incisa Valdarno')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('AR','M322','Castelfranco Piandisco''')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('FE','M323','Fiscaglia')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('RN','M324','Poggio Torriana')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PR','M325','Sissa Trecasali')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('FI','M326','Scarperia e San Piero')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PI','M327','Casciana Terme Lari')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PI','M328','Crespina Lorenzana')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('AR','M329','Pratovecchio Stia')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('AV','M330','Montoro')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PU','M331','Vallefoglia')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BL','M332','Quero Vas')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BG','M334','Val Brembilla')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('CO','M336','Colverde')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('LC','M337','Verderio')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PV','M338','Cornale e Bastida')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('VA','M339','Maccagno con Pino e Veddasca')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('MN','M340','Borgo Virgilio')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M343','Valdaone')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M344','Predaia')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M345','San Lorenzo Dorsino')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PN','M346','Valvasone Arzene')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('LU','M347','Sillano Giuncugnano')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('LC','M348','La Valletta Brianza')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M349','Altavalle')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M350','Altopiano della Vigolana')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M351','Amblar-Don')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M352','Borgo Chiese')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M353','Borgo Lares')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M354','Castel Ivano')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M355','Cembra Lisignago')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M356','Cont''')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M358','Porte di Rendena')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M359','Primiero San Martino di Castrozza')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M360','Sella Giudicarie')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M361','Tre Ville')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M362','Vallelaghi')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M363','Ville d''Anaunia')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('RE','M364','Ventasso')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M365','Pieve di Bono-Prezzo')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M366','Dimaro Folgarida')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PR','M367','Polesine Zibello')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('RN','M368','Montescudo - Monte Colombo')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BO','M369','Alto Reno Terme')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('VB','M370','Borgomezzavalle')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('PV','M372','Corteolona e Genzone')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BL','M374','Val di Zoldo')
INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BL','M375','Alpago')

--Stesso nome ma codici diversi,(comuni accorpati)
-- non li inserisco perchè il codice belfiore usato per validazione cf vorrà il vecchio 
----CO	M335	Bellagio		CO	A744	Bellagio
----BI	M373	Campiglia Cervo		BI	B508	Campiglia Cervo
----BI	M371	Lessona	BI		E552	Lessona
----BL	M342	Longarone		BL	E672	Longarone
----AT	M302	Montiglio Monferrato	AT	F678	Montiglio Monferrato
----TN	M303	Ronzo-Chienis		TN	G313	Ronzo-Chienis
----BG	M333	Sant'Omobono Terme	BG	I349	Sant'Omobono Terme
----TN	M357	Madruzzo		TN	E797	Madruzzo
----CO	M341	Tremezzina		CO	L370	Tremezzina
----INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('CO','M335','Bellagio')
----INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BI','M373','Campiglia Cervo')
----INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BI','M371','Lessona')
----INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BL','M342','Longarone')
----INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('AT','M302','Montiglio Monferrato')
----INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M303','Ronzo-Chienis')
----INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('BG','M333','Sant''Omobono Terme')
----INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('TN','M357','Madruzzo')
----INSERT INTO #Temp (ProvinceCode,CityCode,NameEnglish) VALUES ('CO','M341','Tremezzina')


BEGIN TRAN

declare @CountryID int
select @CountryID=CountryID from [CUST_Countries] where [NameEnglish]='Italia'



INSERT INTO [dbo].[CUST_Cities]
		([ProvinceID]
		,[CountryID]
		,[Code]
		,[NameEnglish])
	
		SELECT p.ProvinceID, @CountryID, t.CityCode, t.NameEnglish
		from #temp t inner join CUST_Provinces p on p.code=t.ProvinceCode
		where t.CityCode not in (select code from CUST_Cities) 
	

go


COMMIT TRAN


DROP TABLE #temp


