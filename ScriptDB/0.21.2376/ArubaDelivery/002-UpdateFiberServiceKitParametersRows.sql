USE ArubaDelivery

UPDATE FiberServiceKitParameters SET PrimaryNasIdentifier = 'IT4-ETRB-BNG-1', SecondaryNasIdentifier = 'IT4-ETRY-BNG-1', UserPort = '0/0/102' WHERE Kit = 'ARU_RM_001'
UPDATE FiberServiceKitParameters SET PrimaryNasIdentifier = 'IT3-DCA-MDAB-BNG-2', SecondaryNasIdentifier = 'IT3-DCA-MDAY-BNG-2', UserPort = '0/0/105' WHERE Kit = 'ARU_AR_001'