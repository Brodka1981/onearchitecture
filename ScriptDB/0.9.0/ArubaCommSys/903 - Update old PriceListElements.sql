USE [ArubaCommSys]
GO
update COMM_PriceListElements	
   set ValidityEndUtc = CAST('2014-12-31' AS DATETIME)
 where PriceListElementID in (
		select PriceListElementID  
		  from COMM_PriceListElements 
		 where ProductID in 	
		      (select ProductID  
		 	 from COMM_Products 
			where (ProductCategoryID in (select ProductCategoryID 
			 			      from COMM_ProductCategories 
						     where ( (ProductCategoryCode in ('FLASH','IP','FW','SW'))
			   		             ))
			   or (ProductCode like 'PSK%')
			   or (ProductCode like 'CR%'))
		       )	
		   and PriceListId = (select PriceListID 
					from COMM_PriceLists 
				       where BrandID=2 
				         and Name='Default')
      )	
   and (ValidityBeginUtc is null or ValidityBeginUtc < CAST('2014-12-31' AS DATETIME))
GO
if not exists( select *
		 from COMM_PriceListElements 
	        where ProductID in 	
		       (select ProductID  
  			  from COMM_Products 
			 where (ProductCategoryID in (select ProductCategoryID 
	 						from COMM_ProductCategories 
						       where ( (ProductCategoryCode in ('FLASH','IP','FW','SW'))
	   					       ))
			    or (ProductCode like 'PSK%')
			    or (ProductCode like 'CR%'))
			)	
		   and PriceListId = (select PriceListID 
					from COMM_PriceLists 
				       where BrandID=2 
					 and Name='Default')
		   and ValidityBeginUtc is not null )
insert into COMM_PriceListElements 
([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],
 [ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],
 [ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc]) 
select [Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],
       (select PriceListID 
	  from COMM_PriceLists 
         where BrandID=2 
           and Name='Default') [PriceListID],
       [CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],
       CAST('2015-01-01' AS DATETIME) [ValidityBeginUtc],null [ValidityEndUtc] 
  from COMM_PriceListElements 
 where ProductID in 	
       (select ProductID  
  	  from COMM_Products 
	 where (ProductCategoryID in (select ProductCategoryID 
	 			        from COMM_ProductCategories 
				       where ( (ProductCategoryCode in ('FLASH','IP','FW','SW'))
	   		               ))
	    or (ProductCode like 'PSK%')
	    or (ProductCode like 'CR%'))
        )	
   and PriceListId = (select PriceListID 
			from COMM_PriceLists 
		       where BrandID=2 
		         and Name='Default2015')
GO		   
