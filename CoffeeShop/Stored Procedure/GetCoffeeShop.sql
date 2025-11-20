CREATE PROCEDURE [dbo].[GetCoffeeShop]
	@ItemId NVARCHAR(10) = NULL
AS
BEGIN
	SELECT * FROM [dbo].[CoffeeShop] AS a WHERE a.[ItemId] = @ItemId;
END