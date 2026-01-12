USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceKitParameters)
BEGIN
	INSERT INTO FiberServiceKitParameters
		(Kit, PrimaryNasIdentifier, SecondaryNasIdentifier, UserPort, ProvisioningPort)
	VALUES 
		('ARU_AR_001', 'IT1-DH01-BNG-1', 'IT1-ETRB-BNG-1', '0/0/101', '101'),
		('ARU_BG_002', 'IT3-DCA-MDAB-BNG-1', 'IT3-DCA-MDAY-BNG-1', '0/0/101', '101'),
		('ARU_BG_013', 'IT3-DCA-MDAB-BNG-2', 'IT3-DCA-MDAY-BNG-2', '0/0/103', '103'),
		('ARU_RM_001', 'IT1-DH01-BNG-1', 'IT1-ETRB-BNG-1', '0/0/102', '102'),
		('FWS9060116/b060/1/43', 'IT3-DCA-MDAB-BNG-1', 'IT3-DCA-MDAY-BNG-1', '0/0/201', '201'),
		('FWS9022307/b030/1/75', 'IT1-DH01-BNG-1', 'IT1-ETRB-BNG-1', '0/0/202', '202'),
		('ARU_RM_011', 'IT4-ETRB-BNG-1', 'IT4-ETRY-BNG-1', '0/0/104', '104')
END
