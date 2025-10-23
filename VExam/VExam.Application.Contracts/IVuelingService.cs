using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VExam.Domain.Entities;
using VExam.XCutting;

namespace VExam.Application.Contracts
{
    public interface IVuelingService
    {
        Task<OperationResult<IEnumerable<FlightEntity>>> GetFlightsAsync(CancellationToken cancellationToken);
        Task<OperationResult<IEnumerable<PassengerEntity>>> GetPassengersAsync(CancellationToken cancellationToken);
        Task<OperationResult<IEnumerable<BaggageEntity>>> GetBaggagesAsync(CancellationToken cancellationToken);
        Task<OperationResult<bool>> SeedAllAsync(CancellationToken cancellationToken);
    }
}
