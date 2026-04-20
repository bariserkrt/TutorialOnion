using Project.Domain.Constants.Product;
using Project.Domain.Exceptions.Product;

namespace Project.Domain.Entities
{
    public class Product : BaseEntity
    {
        public int Stock { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int? CategoryId { get; private set; }
        public Category Category { get; private set; }

        protected Product()
        {
            
        }

        public Product(int stock, string name, decimal price)
        {
            Stock = ValidateStock(stock);
            Name = ValidateName(name);
            Price = ValidatePrice(price);
        }

        public void SetPrice(decimal newPrice)
        {
            Price = ValidatePrice(newPrice);
        }

        public void ChangeCategory(int? categoryId)
        {
            if (categoryId is null)
            {
                this.CategoryId = null; 
                return;
            }
            if (categoryId <= 0)
                throw new InvalidCategoryIdRequestException();
            if (this.CategoryId == categoryId) 
                return;

            this.CategoryId = categoryId.Value;
        }

        public void ChangeName(string newName)
        {
            this.Name = ValidateName(newName);
        }

        public void DecreaseStock(int decreaseStock)
        {
            if (decreaseStock <= 0)
                throw new InvalidStockDecreaseRequestException();
            if (decreaseStock > this.Stock)
                throw new InvalidDecreaseStockRequestBiggerThanCurrentStock();

            this.Stock -= decreaseStock;
        }

        public void IncreaseStock(int increaseStock)
        {
            if (increaseStock <= 0)
                throw new InvalidStockIncreaseRequestException();
            
            this.Stock += increaseStock;
        }

        public void SetStock(int stock)
        {
            Stock = ValidateStock(stock);
        }

        private static string ValidateName(string name)
        {
            if (String.IsNullOrWhiteSpace(name))
                throw new InvalidProductNameRequestException();
            if (name.Length > ProductConstants.ProductNameMaxLength || name.Length < ProductConstants.ProductNameMinLegth)
                throw new InvalidProductNameLengthException();

            return name;
        }

        private static int ValidateStock(int stock)
        {
            if (stock < 0)
                throw new InvalidStockRequestException();
    
            return stock;
        }

        private static decimal ValidatePrice(decimal price) 
        {
            if (price <= 0)
                throw new InvalidPriceRequestException();
            
            return price;
        }
    }
}
