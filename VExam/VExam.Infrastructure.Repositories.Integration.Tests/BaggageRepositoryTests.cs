using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VExam.Domain.Entities;
using VExam.Infrastructure.Context.Implementations;
using VExam.Infrastructure.Repositories.Implementations;
using VExam.Infrastructure.Datamodels.Mappers;
using Microsoft.EntityFrameworkCore.InMemory;

namespace VExam.Infrastructure.Repositories.Integration.Tests
{

    [TestClass]
    public sealed class BaggageRepositoryIntegrationTests
    {
        private AppDbContext _dbContext = null!;
        private BaggageRepository _repository = null!;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: $"BaggageTestDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new AppDbContext(options);
            _repository = new BaggageRepository(_dbContext, new BaggageMapper());
        }

        [TestMethod]
        public async Task AddAndGetBaggage_Success()
        {
            // Arrange
            var baggage = new BaggageEntity
            {
                BaggageId = Guid.NewGuid().ToString(),
                PassengerId = Guid.NewGuid().ToString(),
                Weight = 15.5m,
                Type = "Cabin"
            };

            // Act
            var addResult = await _repository.AddBaggage(baggage, CancellationToken.None);
            var getResult = await _repository.GetBaggageById(baggage.BaggageId, CancellationToken.None);

            // Assert
            Assert.IsFalse(addResult.HasErrors, "AddBaggage should not have errors");
            Assert.IsNotNull(addResult.Result, "AddBaggage result should not be null");
            Assert.IsNotNull(getResult.Result, "GetBaggageById result should not be null");
            Assert.AreEqual(baggage.BaggageId, getResult.Result!.BaggageId, "BaggageId should match");
            Assert.AreEqual(15.5m, getResult.Result.Weight, "Weight should match");
            Assert.AreEqual("Cabin", getResult.Result.Type, "Type should match");
        }
}
}
