using Project.Domain.Entities;
using Project.Domain.Exceptions.Category;
using Xunit;

namespace Project.Domain.UnitTests.Entities
{
    public class CategoryTests
    {
        #region HappyPath

        [Fact]
        public void ChangeName_WithValidValue_CorrectlyNewName()
        {
            Category category = new(name: "Books");

            string validValue = "Electronic";

            category.ChangeName(validValue);

            Assert.Equal(validValue, category.Name);
        }

        #endregion

        #region SadPath

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void ChangeName_WithInvalidValues_InvalidCategoryNameRequestException(string invalidValue)
        {
            Category category = new
                (
                    name: "Books"
                );

            var exception = Assert.Throws<InvalidCategoryNameRequestException>(() => category.ChangeName(invalidValue));
        }

        #endregion

        #region ConstructorTests

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void CreateCategory_WithInvalidValues_InvalidCategoryNameRequestException(string invalidValue)
        {

            var exception = Assert.Throws<InvalidCategoryNameRequestException>(() => new Category(name: invalidValue));
        }

        [Fact]
        public void CreateCategory_ValidValues_SetPropertiesCorrectly()
        {
            string validName = "Books";

            Category category = new(name: validName);

            Assert.Equal(validName, category.Name);
        }

        #endregion
    }
}
