using VExam.Application.Dtos.Response;
using VExam.Domain.Entities;
using VExam.XCutting;

namespace VExam.Application.Contracts
{
    public interface IFlightService
    {
        // Basic CRUD
        Task<OperationResult<IEnumerable<FlightEntity>>> GetFlights(CancellationToken cancellationToken);
        Task<OperationResult<FlightEntity?>> GetFlightById(string id, CancellationToken cancellationToken);
        Task<OperationResult<FlightEntity>> AddFlight(FlightEntity flight, CancellationToken cancellationToken);
        Task<OperationResult<FlightEntity>> UpdateFlight(FlightEntity flight, CancellationToken cancellationToken);
        Task<OperationResult<bool>> DeleteFlight(string id, CancellationToken cancellationToken);

        // Custom Endpoints
        Task<OperationResult<List<PassengerHandbagDto>>> GetPassengersByFlightAsync(string flightId, CancellationToken cancellationToken);
        Task<OperationResult<List<PassengerHandbagDto>>> GetPassengersWithHandBagAsync(string flightId, CancellationToken cancellationToken);
        Task<OperationResult<List<FlightTotalsDto>>> GetTotalsPerFlightAsync(CancellationToken cancellationToken);
        Task<OperationResult<List<FlightWeightDto>>> GetAverageWeightPerFlightAsync(CancellationToken cancellationToken);
    }
}

