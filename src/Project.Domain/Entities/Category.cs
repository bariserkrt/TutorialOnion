using Project.Domain.Exceptions.Category;

namespace Project.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; private set; }

        protected Category() { }
       
        public Category(string name)
        {
            Name = ValidateName(name);
        }

        public void ChangeName(string newName)
        {
            this.Name = ValidateName(newName);
        }

        private static string ValidateName(string name)
        {
            if (String.IsNullOrWhiteSpace(name))
                throw new InvalidCategoryNameRequestException();

            return name;
        }
    }
}
