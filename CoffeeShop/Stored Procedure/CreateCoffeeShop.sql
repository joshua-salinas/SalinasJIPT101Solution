CREATE PROCEDURE [dbo].[CreateCoffeeShop]
	@ItemId NVARCHAR (10) = NULL,
    @ItemName NVARCHAR(10) = NULL, 
    @Price INT = NULL, 
    @Quantity INT = NULL,
    @Total INT NULL
    AS
 BEGIN 
    INSERT INTO CoffeeShop (ItemId, ItemName, Quantity, Price, Total)
      Values(@ItemId, @ItemName, @Quantity, @Price, @Total);
End