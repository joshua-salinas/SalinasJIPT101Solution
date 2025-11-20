CREATE PROCEDURE [dbo].[UpdateCoffeeShop]
    @IdItem NVARCHAR(10) = NULL,
	@ItemName NVARCHAR(10) = NULL,
	@Quantity INT = NULL,
	@Price INT = NULL,
	@Total INT = NULL

	AS
	BEGIN
	UPDATE [dbo].[CoffeeShop]
	SET 
	[ItemName] = @ItemName,
	[Quantity] = @Quantity,
	[Price] = @Price,
	[Total] = @Total

	WHERE [ItemId] = @IdItem

	END