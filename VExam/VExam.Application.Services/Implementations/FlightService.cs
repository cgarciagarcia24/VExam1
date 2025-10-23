using InvoiceEF.Crud.Infrastructure.Base.Contracts;
using VExam.Application.Contracts;
using VExam.Application.Dtos.Response;
using VExam.Domain.Entities;
using VExam.Domain.RepositoryContracts;
using VExam.XCutting;

namespace VExam.Application.Services.Implementations
{
    public class FlightService(IFlightRepository flightRepository, IUnitOfWork unitOfWork) : IFlightService
    {
        private readonly IFlightRepository _flightRepository = flightRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<OperationResult<IEnumerable<FlightEntity>>> GetFlights(CancellationToken cancellationToken)
        {
            return await _flightRepository.GetFlights(cancellationToken);
        }

        public async Task<OperationResult<FlightEntity?>> GetFlightById(string id, CancellationToken cancellationToken)
        {
            return await _flightRepository.GetFlightById(id, cancellationToken);
        }

        public async Task<OperationResult<FlightEntity>> AddFlight(FlightEntity flight, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var addResult = await _flightRepository.UpdateFlight(flight, cancellationToken);
                if (addResult.HasErrors)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return addResult;
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return addResult;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<OperationResult<FlightEntity>> UpdateFlight(FlightEntity flight, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var updateResult = await _flightRepository.UpdateFlight(flight, cancellationToken);
                if (updateResult.HasErrors)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return updateResult;
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return updateResult;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<OperationResult<bool>> DeleteFlight(string id, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var deleteResult = await _flightRepository.DeleteFlight(id, cancellationToken);
                if (deleteResult.HasErrors)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return deleteResult;
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return deleteResult;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<OperationResult<List<PassengerHandbagDto>>> GetPassengersByFlightAsync(string flightId, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<PassengerHandbagDto>>();

            var flightResult = await _flightRepository.GetFlightWithPassengersAsync(flightId, cancellationToken);
            if (flightResult.HasErrors) return operation.AddErrors(flightResult.Errors);

            var flight = flightResult.Result;
            if (flight == null || flight.Passengers == null)
                return operation.AddResult(new List<PassengerHandbagDto>());

            var result = flight.Passengers.Select(p => new PassengerHandbagDto
            {
                PassengerId = p.PassengerId,
                FlightId = flight.FlightId,
                Name = p.Name,
                Surname = p.Surname,
                HaveHandBag = p.Baggages?.Any(b => b.Weight <= 10m) ?? false
            }).ToList();

            return operation.AddResult(result);
        }




        public async Task<OperationResult<List<PassengerHandbagDto>>> GetPassengersWithHandBagAsync(string flightId, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<PassengerHandbagDto>>();

            // Get flight with passengers
            var flightResult = await _flightRepository.GetFlightWithPassengersAsync(flightId, cancellationToken);
            if (flightResult.HasErrors)
                return operation.AddErrors(flightResult.Errors);

            var flight = flightResult.Result;
            if (flight == null || flight.Passengers == null)
                return operation.AddResult(new List<PassengerHandbagDto>());

            // Map passengers to Handbag DTO
            var result = flight.Passengers
                .Select(p => new PassengerHandbagDto
                {
                    PassengerId = p.PassengerId,
                    FlightId = flight.FlightId,
                    Name = p.Name,
                    Surname = p.Surname,
                    Weight = p.Weight,
                    HaveHandBag = p.Baggages?.Any(b => b.Weight <= 10m) ?? false
                })
                .ToList();

            return operation.AddResult(result);
        }

        public async Task<OperationResult<List<FlightTotalsDto>>> GetTotalsPerFlightAsync(CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<FlightTotalsDto>>();

            // Call repository
            var flightsResult = await _flightRepository.GetAllWithPassengersAsync(cancellationToken);
            if (flightsResult.HasErrors)
                return operation.AddErrors(flightsResult.Errors);

            var flights = flightsResult.Result;
            if (flights == null)
                flights = Enumerable.Empty<FlightEntity>();

            var result = flights.Select(f =>
            {
                var passengers = f.Passengers ?? Enumerable.Empty<PassengerEntity>();
                var totalBaggages = passengers.Sum(p => p.Baggages?.Count ?? 0);

                return new FlightTotalsDto
                {
                    FlightId = f.FlightId,
                    FlightDate = f.FlightDate,
                    TotalPassengers = passengers.Count(),
                    TotalBaggages = totalBaggages
                };
            }).ToList();

            return operation.AddResult(result);
        }

        public async Task<OperationResult<List<FlightWeightDto>>> GetAverageWeightPerFlightAsync(CancellationToken cancellationToken)
        {
            var operation = new OperationResult<List<FlightWeightDto>>();

            // Get all flights with passengers and baggage
            var flightsResult = await _flightRepository.GetAllWithPassengersAsync(cancellationToken);
            if (flightsResult.HasErrors) return operation.AddErrors(flightsResult.Errors);

            var flights = flightsResult.Result ?? Enumerable.Empty<FlightEntity>();

            var result = flights.Select(f =>
            {
                var passengers = f.Passengers ?? Enumerable.Empty<PassengerEntity>();

                // Total weight = sum of passenger weight + sum of all baggage weight
                var totalWeight = passengers.Sum(p => p.Weight + (p.Baggages?.Sum(b => b.Weight) ?? 0));

                // Average weight = total weight / number of passengers (if >0)
                var averageWeight = passengers.Any() ? totalWeight / passengers.Count() : 0;

                return new FlightWeightDto
                {
                    FlightId = f.FlightId,
                    TotalWeight = Math.Round(averageWeight, 2)
                };
            }).ToList();

            return operation.AddResult(result);
        }
    }
}
