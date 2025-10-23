using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VExam.Domain.Entities;
using VExam.Infrastructure.Datamodels;
using VExam.XCutting;

namespace VExam.Domain.RepositoryContracts
{
    public interface IFlightRepository : IBaseRepository<FlightEntity>
    {
        Task<OperationResult<IEnumerable<FlightEntity>>> GetFlights(CancellationToken cancellationToken);
        Task<OperationResult<FlightEntity?>> GetFlightById(string id, CancellationToken cancellationToken);
        Task<OperationResult<FlightEntity>> AddFlight(FlightEntity flight, CancellationToken cancellationToken);
        Task<OperationResult<FlightEntity>> UpdateFlight(FlightEntity flight, CancellationToken cancellationToken);
        Task<OperationResult<bool>> DeleteFlight(string id, CancellationToken cancellationToken);
        Task<OperationResult<FlightEntity?>> GetFlightWithPassengersAsync(string id, CancellationToken cancellationToken);
        Task<OperationResult<IEnumerable<FlightEntity>>> GetAllWithPassengersAsync(CancellationToken cancellationToken);
    }
}
