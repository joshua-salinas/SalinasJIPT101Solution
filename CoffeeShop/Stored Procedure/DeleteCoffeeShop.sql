CREATE PROCEDURE [dbo].[DeleteCoffeeShop]
	@ItemId NVARCHAR(10) = NULL
AS
BEGIN
	DELETE FROM [dbo].[CoffeeShop] WHERE ItemId = @ItemId
end
