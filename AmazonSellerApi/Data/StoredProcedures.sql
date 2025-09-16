-- Get SKUs with all related details
CREATE OR ALTER PROCEDURE GetSKUsWithDetails
AS
BEGIN
    SELECT 
        s.SKUId, s.SKUCode, s.ComponentCost, s.ShippingFee, 
        s.SellingPrice, s.AmazonFee, s.TotalCost, s.ASINNumber,
        s.PTitle, s.MainImageUrl, s.SellerKey,
        bt.BundleTypeName,
        c.ComponentName, c.Cost as ComponentCost,
        cat.CategoryName,
        sd.Qty
    FROM SKU s
    LEFT JOIN BundleType bt ON s.BundleTypeId = bt.BundleTypeId
    LEFT JOIN SKUDetail sd ON s.SKUId = sd.SKUId
    LEFT JOIN Component c ON sd.ComponentId = c.ComponentId
    LEFT JOIN Category cat ON c.CategoryId = cat.CategoryId
END
GO

-- Calculate SKU Profit
CREATE OR ALTER PROCEDURE CalculateSKUProfit
    @SKUId INT,
    @Profit DECIMAL(18,2) OUTPUT
AS
BEGIN
    SELECT @Profit = (SellingPrice - TotalCost - AmazonFee)
    FROM SKU
    WHERE SKUId = @SKUId
END
GO

-- Update SKU Prices
CREATE OR ALTER PROCEDURE UpdateSKUPrices
    @SKUId INT,
    @SellingPrice DECIMAL(18,2),
    @AmazonFee DECIMAL(18,2)
AS
BEGIN
    UPDATE SKU
    SET 
        SellingPrice = @SellingPrice,
        AmazonFee = @AmazonFee,
        TotalCost = ComponentCost + ShippingFee
    WHERE SKUId = @SKUId

    SELECT @@ROWCOUNT
END