Use ArubaCommSys

Declare @ProductId int

Select @ProductId = ProductId from COMM_Products where ProductCode = 'OS22_22D'

update COMM_Products set Name = 'AI FRAMEWORK (Ollama + WebUI) on Ubuntu 22.04', DisplayName = 'AI FRAMEWORK (Ollama + WebUI) on Ubuntu 22.04' where ProductId = @ProductId

Select @ProductId = ProductId from COMM_Products where ProductCode = 'OS23_22D'

update COMM_Products set Name = 'AI FRAMEWORK (Ollama + WebUI) on Ubuntu 24.04', DisplayName = 'AI FRAMEWORK (Ollama + WebUI) on Ubuntu 24.04' where ProductId = @ProductId