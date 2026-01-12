USE ArubaCommSys

BEGIN TRANSACTION 

UPDATE COMM_Products
SET [Name] = 'Noleggio Router (Standard)',
	DisplayName = 'Noleggio Router'
WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530' -- Router FritzBox 7530

UPDATE COMM_Products
SET [Name] = 'Noleggio Router (Fibra Aruba Extra)',
	DisplayName = 'Noleggio Router'
WHERE ProductCode = 'FIBER_ROUTER_FRITZ_7530_EXT' -- Router FritzBox 7530 (ext)

UPDATE COMM_Products
SET [Name] = 'Noleggio Router (2.5 Gb)',
	DisplayName = 'Noleggio Router Premium'
WHERE ProductCode = 'FIBER_ROUTER_FRITZ_5530' -- Router FritzBox 5530 Fiber

UPDATE COMM_Products
SET [Name] = 'Router 10 Gb',
	DisplayName = 'Router 10 Gb'
WHERE ProductCode = 'FIBER_ROUTER_ADB_AX3600' -- Router ADB Thunder AX3600

COMMIT
