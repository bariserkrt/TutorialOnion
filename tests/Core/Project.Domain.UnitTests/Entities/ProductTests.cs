using Project.Domain.Entities;
using Project.Domain.Exceptions.Product;
using Xunit;

namespace Project.Domain.UnitTests.Entities
{
    public class ProductTests
    {

        #region HappyPath

        [Fact]
        public void ChangeName_WithValidName_UpdateName()
        {
            Product product = CreateValidProduct();
            string validName = "Kozmos";

            product.ChangeName(validName);

            Assert.Equal(validName, product.Name);
        }


        [Fact]
        public void SetPrice_WithValidPrice_NewPrice()
        {
            Product product = CreateValidProduct();
            decimal newValidPrice = 3400;

            product.SetPrice(newValidPrice);

            Assert.Equal(newValidPrice, product.Price);
        }

        [Fact]
        public void DecreaseStock_WithValidStock_StockDecreasing()
        {
            Product product = CreateValidProduct();
            int decreaseStockAmount = 4;

            product.DecreaseStock(decreaseStockAmount);

            Assert.Equal(1, product.Stock);
        }

        [Fact]
        public void DecreaseStock_WithValidStock_ShouldSetStockToZero()
        {
            var product = CreateValidProduct();

            product.DecreaseStock(5);

            Assert.Equal(0, product.Stock);
        }

        [Fact]
        public void IncreaseStock_WithValidStock_StockIncreasing()
        {
            Product product = CreateValidProduct();
            int increaseStockAmount = 4;

            product.IncreaseStock(increaseStockAmount);

            Assert.Equal(9, product.Stock);
        }

        [Fact]
        public void ChangeCategory_WithValidCategory_ChangedCategory()
        {
            Product product = CreateValidProduct();
            int newCategoryId = 4;

            product.ChangeCategory(newCategoryId);

            Assert.Equal(newCategoryId, product.CategoryId);
        }

        [Fact]
        public void ChangeCategory_WithNull_ShouldClearCategory()
        {
            var product = CreateValidProduct();

            product.ChangeCategory(5);
            product.ChangeCategory(null);

            Assert.Null(product.CategoryId);
        }

        #endregion

        #region SadPath

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ChangeName_WithInvalidValues_InvalidProductNameException(string invalidName)
        {
            Product product = CreateValidProduct();

            var exception = Assert.Throws<InvalidProductNameRequestException>(() => product.ChangeName(invalidName));
        }

        [Theory]
        [InlineData("e")]
        [InlineData("qqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqq")]
        public void ChangeName_WithInvalidValues_InvalidProductNameLengthException(string invalidLengthName)
        {
            Product product = CreateValidProduct();

            var exception = Assert.Throws<InvalidProductNameLengthException>(() => product.ChangeName(invalidLengthName));
        }


        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void SetPrice_WithInvalidValues_InvalidPriceException(int invalidPrice)
        {
            Product product = CreateValidProduct();

            var exception = Assert.Throws<InvalidPriceRequestException>(() => product.SetPrice(invalidPrice));
        }

      
        [Theory]
        [InlineData(-5)]
        public void SetStock_WithInvalidValues_InvalidStockRequestException(int invalidStock)
        {
            Product product = CreateValidProduct();

            var exception = Assert.Throws<InvalidStockRequestException>(() => product.SetStock(invalidStock));
        }

        
        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void IncreaseStock_WithInvalidValues_InvalidStockIncreaseRequestException(int invalidIncreaseStock)
        {
            Product product = CreateValidProduct();

            var exception = Assert.Throws<InvalidStockIncreaseRequestException>(() => product.IncreaseStock(invalidIncreaseStock));
        }


        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void DecreaseStock_WithInvalidValues_InvalidStockDecreaseRequestException(int invalidDecreaseStock)
        {
            Product product = CreateValidProduct();

            var exception = Assert.Throws<InvalidStockDecreaseRequestException>(() => product.DecreaseStock(invalidDecreaseStock));
        }

        [Fact]
        public void DecreaseStock_WithAmountBiggerThanStock_InvalidStockDecreaseRequestException()
        {
            Product product = CreateValidProduct();
            int invalidDecreaseStock = 6;

            var exception = Assert.Throws<InvalidDecreaseStockRequestBiggerThanCurrentStock>(() => product.DecreaseStock(invalidDecreaseStock));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void ChangeCategory_WithInvalidValues_InvalidCategoryIdRequestException(int invalidCategoryId)
        {
            Product product = CreateValidProduct();

            var exception = Assert.Throws<InvalidCategoryIdRequestException>(() => product.ChangeCategory(invalidCategoryId));
        }

        #endregion

        #region ConstructorTests

        [Fact]
        public void CreateProduct_WithValidValues_SetPropertiesCorrectly()
        {
            int stock = 5;
            decimal price = 432;
            string name = "Sokratesin Savunması";

            Product product = new(stock,name,price);

            Assert.Equal(stock, product.Stock);
            Assert.Equal(price, product.Price);
            Assert.Equal(name, product.Name);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void CreateProduct_WithInvalidValues_InvalidProductNameRequestException(string invalidValue)
        {
            var exception = Assert.Throws<InvalidProductNameRequestException>(() => new Product(stock: 5,name: invalidValue,price: 4550));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void CreateProduct_WithInvalidValues_InvalidPriceRequestException(decimal invalidValue)
        {
            var exception = Assert.Throws<InvalidPriceRequestException>(() => new Product(stock: 5, name: "Sokratesin savunması", price: invalidValue));
        }

        [Fact]
        public void CreateProduct_WithInvalidValues_InvalidStockRequestException()
        {
            var exception = Assert.Throws<InvalidStockRequestException>(() => new Product(stock: -5, name: "Sokratesin savunması", price: 5500));
        }
        #endregion

        private static Product CreateValidProduct() => new Product(5, "Sokratesin savunması", 4550); 
    }
}
