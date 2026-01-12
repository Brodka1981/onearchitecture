SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNextNumber')
    DROP PROCEDURE dbo.[GetNextNumber]
GO

CREATE  PROCEDURE dbo.GetNextNumber
(
@CompanyId INT,                   
@BrandId INT,                   
@NumeratorCode VARCHAR (50),
@ReturnCode varchar(64) OUTPUT
)
AS
BEGIN

/*
call like this to get a new number in the @NewNumber variable
declare @NewNumber varchar(32)
exec GetNextNumber 1,null,'ORDERS',@ReturnCode = @NewNumber output
*/

set @ReturnCode =''

-- Select the Numerator to use
declare @NumeratorId int
select @NumeratorId = NumeratorId from SYST_Numerators 
	where 
	CompanyID = @CompanyID 
	and NumeratorCode = @NumeratorCode 
	and BrandId = @BrandID 
	and IsEnabled =1

if(@NumeratorId is null)
begin
--if a numerator is not available for the brand, try to get it by company alone.
	select @NumeratorId = NumeratorId from SYST_Numerators 
	where 
	CompanyID = @CompanyID
	and brandid is null
	and NumeratorCode = @NumeratorCode 
	and IsEnabled =1
end

if(@NumeratorId is null)
begin
--if a numerator is not available for the company, try to get one for platform
	select @NumeratorId = NumeratorId from SYST_Numerators 
	where 
	CompanyID is null
	and brandid is null 
	and NumeratorCode = @NumeratorCode 
	and IsEnabled =1
end


--SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
	
BEGIN TRANSACTION
BEGIN TRY


	if (@NumeratorID is not null)
	begin		
	
		declare @temp int
		select @temp = numeratorid from syst_numerators
		with(updlock) where numeratorid = @NumeratorID					
	
		--UPDATE all BOOKED Sqeuence Number that has not been used for 20 seconds, as available ones
		update SYST_NumeratorSequences 
		set State = 0 -- available
		where 
		GenerationDate < dateadd(second,-20,getdate()) 
		and (state =1) --booked
		and NumeratorID = @NumeratorID

		-- UPDATE all available sequence numbers that should not be used (related to expired YEARLY or MONTHLY sequence)
		-- to IN USE status, so that the'll not be used anymore. It is in fact wrong to assign a previously numerator if one of his counters 
		-- has expired... you may risk to give a 2013 sequence number to a 2014 item, for instance.
		update SYST_NumeratorSequences
		set state = 2
		from SYST_NumeratorSequences where
		(-- contains a MONTHLY sequence and has been generated in a different month
			exists (select * from SYST_NumeratorComponents  where ResetSequenceBy ='MONTH' and NumeratorId = SYST_NumeratorSequences.NumeratorId)
			and ((month(GenerationDate) < month(getdate()) and year(GenerationDate) = year(getdate()))or (year(GenerationDate) < year(getdate()))))
		or(-- contains an YEARLY sequence and has been generated in a different year
			exists (select * from SYST_NumeratorComponents  where ResetSequenceBy ='YEAR' and NumeratorId = SYST_NumeratorSequences.NumeratorId) and year(GenerationDate) < year(getdate()))
		and NumeratorId = @NumeratorID
		and State in (0) --available

		--CHECK if there is already an  available sequence number. if so, set it as USED, and return it.
		declare @avlNumber varchar(64)
		select top 1 @avlNumber=Number from SYST_NumeratorSequences where state=0 and NumeratorID = @NumeratorID order by GenerationDate, Number

		if(@avlNumber is not null)
			begin
				-- if there is an available Sequencenumber, I set it as In use and return it
				update SYST_NumeratorSequences 
					set state = 2 -- in use
				where 
					state=0 and --available
					Number = @avlNumber and 
					NumeratorID = @NumeratorID 

				set @ReturnCode =  @avlNumber
			end
		else
		begin
			--generates a new code
			--variables to store cursor data
			declare @Sql varchar(500)
			declare @Text varchar(500)
			declare @PaddingString varchar(100) -- eg: 000000
			declare @NumeratorComponentId int

			--get all the components for this code
			DECLARE cc_cursor CURSOR LOCAL FOR  
				SELECT Sql, Text, PaddingString,NumeratorComponentId from 
				SYST_NumeratorComponents nc WITH (nolock) 
				where nc.NumeratorId = @NumeratorId
				order by nc.SortIndex
		
			OPEN cc_cursor   
			FETCH NEXT FROM cc_cursor INTO @Sql, @Text, @PaddingString, @NumeratorComponentId 

			WHILE @@FETCH_STATUS = 0   
			BEGIN  
					-- main logic code generator
					declare @NumeratorValue varchar(32)
					set @NumeratorValue =''
		
					if(@sql is not null)
					begin
						--exec the sql into @ComponentValue
						declare @SqlCode nvarchar(500)
						set @sqlcode = 'select @out_param='+@sql
						exec sp_executesql @sqlcode, N'@out_param varchar(100) OUTPUT',@out_param=@NumeratorValue OUTPUT
					end
					else if(@text is not null)
					begin
						-- contatenates the text into @ComponentValue
						set @NumeratorValue = @Text
					end
					else 
					begin
							-- if it's no SQL and no TEXT assumes it's a Sequence.
							declare @SequenceNumber int

							-- otherwise I get the next sequence number
							update SYST_NumeratorComponents 
							set 
							@SequenceNumber = [SequenceNumber] = 
							CASE 
								WHEN ResetSequenceBy is not null THEN 
									CASE 
										WHEN (ResetSequenceBy = 'YEAR' and year(LastDateUsed) < year(getdate())) THEN 1 --reset if year changed
										--WHEN (ResetSequenceBy = 'MONTH' and year(LastDateUsed) < month(getdate()) e controllo anche su anno.) THEN 1 --reset if month changed
									ELSE SequenceNumber +1 END --sum 1 else
								ELSE SequenceNumber +1 --sum 1 else
							END,
							AbsoluteSequenceNumber = AbsoluteSequenceNumber+1, 
							LastDateUsed=getdate() 
							where NumeratorComponentId = @NumeratorComponentId

							set @NumeratorValue = @SequenceNumber

					end

					-- if needed, pad the @@NumeratorValue with the paddingstring (only if padding string had lenght > of the len of the value.
					if((@PaddingString is not null) and (len(@PaddingString) > len(@NumeratorValue)))
					begin
						select @NumeratorValue =  right(@PaddingString+ rtrim(@NumeratorValue), len(@PaddingString))
					end

					--concatenate it to @Compositecode
					set @ReturnCode = @ReturnCode + @NumeratorValue
					FETCH NEXT FROM cc_cursor INTO @Sql, @Text, @PaddingString, @NumeratorComponentId 
			END   

			CLOSE cc_cursor   
			DEALLOCATE cc_cursor
	
			--and insert the generated value in the SYST_NumeratorSequences table, as booked
			-- 0 available, 1 booked, 2 used
			insert into SYST_NumeratorSequences 
			(NumeratorId,Number,State,GenerationDate) values
			(@NumeratorId,@ReturnCode,2/*Used*/,getdate())							
		end
	end

	
COMMIT TRANSACTION
END TRY
BEGIN CATCH
	--print ERROR_MESSAGE()
	ROLLBACK TRANSACTION
END CATCH

if(@ReturnCode ='') 
begin
	set @ReturnCode = null
end

END



GO
COMMIT
GO
