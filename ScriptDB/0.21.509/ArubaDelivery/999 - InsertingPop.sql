USE [ArubaDelivery]
GO

DECLARE @pop VARCHAR(10) = 'FI_03'
DECLARE @kit VARCHAR(10) = 'WEL_GE_002'
DECLARE @svlan INT = 101
DECLARE @priority INT = 10

BEGIN TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = @Pop)
		EXEC [AddFiberServicePop] @Pop = @pop
	
	IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = @Pop AND Kit = @Kit)
		EXEC [AddFiberServiceKit] @Pop = @pop, @Kit = @kit

	IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = @Pop AND Kit = @Kit AND Svlan = @Svlan)
		EXEC [AddFiberServiceSvlan] @Pop = @pop, @Kit = @kit, @Svlan = @svlan, @Priority = @priority

COMMIT