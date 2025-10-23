using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VExam.Domain.Entities;
using VExam.Infrastructure.Context.Implementations;
using VExam.Infrastructure.Datamodels;
using VExam.Infrastructure.Datamodels.Mappers;
using VExam.Infrastructure.Repositories.Implementations;
using Microsoft.EntityFrameworkCore.InMemory;

namespace VExam.Infrastructure.Repositories.Integration.Tests
{
    [TestClass]
    public sealed class FlightRepositoryIntegrationTests
    {
        private AppDbContext _dbContext = null!;
        private FlightRepository _repository = null!;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _dbContext = new AppDbContext(options);
            _repository = new FlightRepository(_dbContext, new FlightMapper());
        }

        [TestMethod]
        public async Task AddAndGetFlight_Success()
        {
            // Arrange
            var flight = new FlightEntity
            {
                FlightId = Guid.NewGuid().ToString(),
                Departure = "BCN",
                Arrival = "MAD",
                FlightDate = DateTime.UtcNow,
                Passengers =
                [
                    new PassengerEntity
                    {
                        PassengerId = Guid.NewGuid().ToString(),
                        Name = "John",
                        Surname = "Doe",
                        Baggages = new List<BaggageEntity>
                        {
                            new BaggageEntity
                            {
                                BaggageId = Guid.NewGuid().ToString(),
                                Weight = 20,
                                Type = "Checked"
                            }
                        }
                    }
                ]
            };

            // Act
            var addResult = await _repository.AddFlight(flight, CancellationToken.None);
            var getResult = await _repository.GetFlightById(flight.FlightId, CancellationToken.None);

            // Assert
            Assert.IsFalse(addResult.HasErrors, "AddFlight should not have errors");
            Assert.IsNotNull(addResult.Result, "AddFlight result should not be null");
            Assert.IsNotNull(getResult.Result, "GetFlightById result should not be null");
            Assert.AreEqual(flight.FlightId, getResult.Result!.FlightId, "FlightId should match");
            Assert.AreEqual("BCN", getResult.Result.Departure);
            Assert.AreEqual("MAD", getResult.Result.Arrival);
            Assert.AreEqual(1, getResult.Result.Passengers.Count, "Should have one passenger");
            Assert.AreEqual(1, getResult.Result.Passengers[0].Baggages.Count, "Passenger should have one baggage");
        }

        [TestMethod]
        public async Task DeleteFlight_RemovesFlight()
        {
            // Arrange
            var flight = new FlightEntity
            {
                FlightId = Guid.NewGuid().ToString(),
                Departure = "LHR",
                Arrival = "JFK",
                FlightDate = DateTime.UtcNow
            };

            await _repository.AddFlight(flight, CancellationToken.None);

            // Act
            var deleteResult = await _repository.DeleteFlight(flight.FlightId, CancellationToken.None);
            var getResult = await _repository.GetFlightById(flight.FlightId, CancellationToken.None);

            // Assert
            Assert.IsFalse(deleteResult.HasErrors, "DeleteFlight should not have errors");
            Assert.IsTrue(deleteResult.Result, "DeleteFlight result should be true");
            Assert.IsNull(getResult.Result, "Flight should be deleted");
        }
    }
}


