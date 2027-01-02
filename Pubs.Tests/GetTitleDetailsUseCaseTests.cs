using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Application.Titles;
using Pubs.Domain.Entities;
using Pubs.Domain.Exceptions;

namespace Pubs.Tests
{
    public class GetTitleDetailsUseCaseTests
    {
        [Fact]
        public async Task ExecuteAsync_WhenTitleExists_ShouldReturnTitleDto()
        {
            // Arrange : je prépare un faux magasinier avec 1 seul livre en mémoire
            Title fakeBook = Title.Create("BU1032", "Clean Code", "tech", 29.99m, new DateTime(2020, 1, 1));
            FakeTitleRepository fakeRepo = new FakeTitleRepository(fakeBook);
            GetTitleDetailsUseCase useCase = new GetTitleDetailsUseCase(fakeRepo);

            // Act : j'exécute le Use Case
            TitleDto result = await useCase.ExecuteAsync("BU1032", CancellationToken.None);

            // Assert : je vérifie le résultat
            Assert.Equal("BU1032", result.Id);
            Assert.Equal("Clean Code", result.Name);
        }

        [Fact]
        public async Task ExecuteAsync_WhenTitleDoesNotExist_ShouldThrowTitleNotFoundException()
        {
            // Arrange : faux magasinier vide (aucun livre)
            FakeTitleRepository emptyRepo = new FakeTitleRepository(null);
            GetTitleDetailsUseCase useCase = new GetTitleDetailsUseCase(emptyRepo);

            // Act & Assert : je vérifie que TitleNotFoundException est bien lancée
            await Assert.ThrowsAsync<TitleNotFoundException>(() =>
                useCase.ExecuteAsync("INCONNU", CancellationToken.None));
        }

    }
}
