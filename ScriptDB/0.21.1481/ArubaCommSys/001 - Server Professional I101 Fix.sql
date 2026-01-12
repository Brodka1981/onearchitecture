  use ArubaCommSys
  
  begin transaction 
  
  declare @FWProductCode varchar(50) = 'FW7_22C'
  declare @SRVPROFProductCode varchar(50) = 'PRI101_22D'
  declare @FWProductId int = NULL
  declare @SRVPROFProductId int = NULL

  select @FWProductId = ProductId from COMM_Products where ProductCode= @FWProductCode
  select @SRVPROFProductId = ProductId from COMM_Products where ProductCode= @SRVPROFProductCode

  if @FWProductId is not null and @SRVPROFProductId is not null 
  begin
  
	  if exists(select 1 from COMM_CatalogRules where ProductAID = @FWProductId and ProductBID = @SRVPROFProductId and CatalogRuleTypeID = 3)
	  begin
		delete from COMM_CatalogRules where ProductAId = @FWProductId and ProductBID = @SRVPROFProductId and CatalogRuleTypeID = 3
		print 'Incompatibilità tra il firewall pfSense Netgate e il server dedicato PR-I101 rimossa'
	  end
	  else
	  begin
		print 'nessuna operazione eseguita'
	  end
  end

  commit