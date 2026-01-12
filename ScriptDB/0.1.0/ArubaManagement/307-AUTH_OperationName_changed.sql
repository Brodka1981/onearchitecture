UPDATE 
	[dbo].[AUTH_Operations] 
SET OperationName='GetContractSignatures' 
WHERE 
	ServiceName='Contract' 
	AND OperationName='Get'