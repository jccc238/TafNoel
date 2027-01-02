using Pubs.Domain.Entities;
namespace Pubs.Tests
{
    public class TitleTests
    {
        [Fact]
        public void Create_WithValidData_ShouldCreateTitle()
        {
            // Arrange (Je prépare) & Act (J'agis)
            Title title = Title.Create("BU1032", "The Busy Executive's Database Guide", "business", 19.99m, new DateTime(1991, 6, 12));

            // Assert (Je vérifie)
            Assert.Equal("BU1032", title.Id);
            Assert.Equal("The Busy Executive's Database Guide", title.Name);
            Assert.Equal("business", title.Type);
            Assert.Equal(19.99m, title.Price);
            Assert.Equal(new DateTime(1991, 6, 12), title.PublishedOn);
        }

        [Fact]
        public void Create_WithEmptyName_ShouldThrowArgumentException()
        {
            // Arrange & Act & Assert : je vérifie que Title.Create plante bien avec ArgumentException
            Assert.Throws<ArgumentException>(() => Title.Create("BU1032", "   ", "business", 19.99m, new DateTime(1991, 6, 12)));
        }
    }
}
