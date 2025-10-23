using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VExam.Infrastructure.Proxies.Dtos;
using VExam.XCutting;

namespace VExam.Infrastructure.Proxies.Contracts
{
    public interface IVuelingProxy
    {
        Task<OperationResult<IEnumerable<VuelingFlightDto>>> GetFlightsAsync(CancellationToken cancellationToken);
        Task<OperationResult<IEnumerable<VuelingPassengerDto>>> GetPassengersAsync(CancellationToken cancellationToken);
        Task<OperationResult<IEnumerable<VuelingBaggageDto>>> GetBaggagesAsync(CancellationToken cancellationToken);
    }
}
