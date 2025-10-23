using InvoiceEF.Crud.Infrastructure.Base.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using VExam.Application.Contracts;
using VExam.Domain.Entities;
using VExam.Domain.RepositoryContracts;
using VExam.Infrastructure.Proxies.Contracts;
using VExam.Infrastructure.Proxies.Dtos;
using VExam.XCutting;

namespace VExam.Application.Services.Implementations
{
    public class VuelingService(
        ILogger<VuelingService> logger,
        IVuelingProxy vuelingProxy,
        IFlightRepository flightRepository,
        IPassengerRepository passengerRepository,
        IBaggageRepository baggageRepository,
        IUnitOfWork unitOfWork,
        ICacheService cache
    ) : IVuelingService
    {
        private readonly ILogger<VuelingService> _logger = logger;
        private readonly IVuelingProxy _vuelingProxy = vuelingProxy;
        private readonly IFlightRepository _flightRepository = flightRepository;
        private readonly IPassengerRepository _passengerRepository = passengerRepository;
        private readonly IBaggageRepository _baggageRepository = baggageRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ICacheService _cache = cache;

        private const string CacheKey_Flights = "vueling_flights";
        private const string CacheKey_Passengers = "vueling_passengers";
        private const string CacheKey_Baggages = "vueling_baggages";

        public async Task<OperationResult<IEnumerable<FlightEntity>>> GetFlightsAsync(CancellationToken cancellationToken)
        {
            var operation = new OperationResult<IEnumerable<FlightEntity>>();

            // Try cache first
            var cached = await _cache.GetAsync<string>(CacheKey_Flights);
            if (!string.IsNullOrEmpty(cached))
            {
                var list = JsonSerializer.Deserialize<IEnumerable<FlightEntity>>(cached);
                if (list != null) return operation.AddResult(list);
            }

            // Fetch from proxy
            var proxyResult = await _vuelingProxy.GetFlightsAsync(cancellationToken);
            if (proxyResult.HasErrors || proxyResult.Result == null)
                return operation.AddErrors(proxyResult.Errors).AddException(proxyResult.Exception!);

            // Map DTOs to entities
            var entities = proxyResult.Result.Select(dto => new FlightEntity
            {
                FlightId = dto.FlightId,
                Departure = dto.Departure,
                Arrival = dto.Arrival,
                FlightDate = dto.FlightDate
            }).ToList();

            // Save to cache
            await _cache.SetAsync(CacheKey_Flights, JsonSerializer.Serialize(entities), TimeSpan.FromMinutes(30));

            return operation.AddResult(entities);
        }

        public async Task<OperationResult<IEnumerable<PassengerEntity>>> GetPassengersAsync(CancellationToken cancellationToken)
        {
            var operation = new OperationResult<IEnumerable<PassengerEntity>>();

            var cached = await _cache.GetAsync<string>(CacheKey_Passengers);
            if (!string.IsNullOrEmpty(cached))
            {
                var list = JsonSerializer.Deserialize<IEnumerable<PassengerEntity>>(cached);
                if (list != null) return operation.AddResult(list);
            }

            var proxyResult = await _vuelingProxy.GetPassengersAsync(cancellationToken);
            if (proxyResult.HasErrors || proxyResult.Result == null)
                return operation.AddErrors(proxyResult.Errors).AddException(proxyResult.Exception!);

            var entities = proxyResult.Result.Select(dto => new PassengerEntity
            {
                PassengerId = dto.PassengerId,
                Name = dto.Name,
                Surname = dto.Surname,
                FlightId = dto.FlightId,
                Weight = (decimal)(dto.Weight ?? 0)
            }).ToList();

            await _cache.SetAsync(CacheKey_Passengers, JsonSerializer.Serialize(entities), TimeSpan.FromMinutes(30));

            return operation.AddResult(entities);
        }

        public async Task<OperationResult<IEnumerable<BaggageEntity>>> GetBaggagesAsync(CancellationToken cancellationToken)
        {
            var operation = new OperationResult<IEnumerable<BaggageEntity>>();

            // Try to get from cache
            var cached = await _cache.GetAsync<string>(CacheKey_Baggages);
            if (!string.IsNullOrWhiteSpace(cached))
            {
                if (JsonSerializer.Deserialize<IEnumerable<BaggageEntity>>(cached) is { } cachedList)
                    return operation.AddResult(cachedList);
            }

            // Fetch from proxy
            var proxyResult = await _vuelingProxy.GetBaggagesAsync(cancellationToken);
            if (proxyResult.HasErrors || proxyResult.Result == null)
                return operation.AddErrors(proxyResult.Errors)
                                .AddException(proxyResult.Exception!);

            // Map DTOs to entities
            var entities = proxyResult.Result
                .Select(dto => new BaggageEntity
                {
                    BaggageId = dto.BaggageId,
                    PassengerId = dto.PassengerId,
                    Weight = dto.Weight,
                    Type = dto.Type
                })
                .ToList();

            // Save to cache
            await _cache.SetAsync(
                CacheKey_Baggages,
                JsonSerializer.Serialize(entities),
                TimeSpan.FromMinutes(30)
            );

            return operation.AddResult(entities);
        }

        public async Task<OperationResult<bool>> SeedAllAsync(CancellationToken cancellationToken)
        {
            var operation = new OperationResult<bool>();

            try
            {
                var flightsResult = await GetFlightsAsync(cancellationToken);
                var passengersResult = await GetPassengersAsync(cancellationToken);
                var baggagesResult = await GetBaggagesAsync(cancellationToken);

                if (flightsResult.HasErrors || passengersResult.HasErrors || baggagesResult.HasErrors)
                {
                    operation.AddErrors(flightsResult.Errors)
                             .AddErrors(passengersResult.Errors)
                             .AddErrors(baggagesResult.Errors);
                    return operation;
                }

                // Use execution strategy for SQL Server retry
                var strategy = _unitOfWork.CreateExecutionStrategy();

                await strategy.ExecuteAsync(async () =>
                {
                    await _unitOfWork.BeginTransactionAsync(cancellationToken);

                    // Delete old data
                    await _baggageRepository.DeleteAllAsync(cancellationToken);
                    await _passengerRepository.DeleteAllAsync(cancellationToken);
                    await _flightRepository.DeleteAllAsync(cancellationToken);

                    // Create dictionary to avoid duplicate passenger tracking
                    var passengerLookup = passengersResult.Result!
                        .GroupBy(p => p.PassengerId)
                        .Select(g => g.First())
                        .ToDictionary(p => p.PassengerId);

                    // Attach baggages to existing passengers
                    foreach (var baggageDto in baggagesResult.Result!)
                    {
                        if (passengerLookup.TryGetValue(baggageDto.PassengerId, out var passenger))
                        {
                            if (passenger.Baggages == null)
                                passenger.Baggages = new List<BaggageEntity>();

                            passenger.Baggages.Add(new BaggageEntity
                            {
                                BaggageId = baggageDto.BaggageId,
                                PassengerId = baggageDto.PassengerId,
                                Weight = baggageDto.Weight,
                                Type = baggageDto.Type
                            });
                        }
                    }

                    // Attach passengers to flights
                    var flightLookup = flightsResult.Result!.ToDictionary(f => f.FlightId);
                    foreach (var passenger in passengerLookup.Values)
                    {
                        if (flightLookup.TryGetValue(passenger.FlightId, out var flight))
                        {
                            if (flight.Passengers == null)
                                flight.Passengers = new List<PassengerEntity>();

                            flight.Passengers.Add(passenger);
                        }
                    }

                    // Insert flights (passengers and baggages are automatically tracked)
                    foreach (var flight in flightLookup.Values)
                    {
                        await _flightRepository.AddAsync(flight, cancellationToken);
                    }

                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    await _unitOfWork.CommitTransactionAsync(cancellationToken);
                });

                return operation.AddResult(true);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error seeding Vueling data");
                return operation.AddException(ex);
            }
        }

    }
}
