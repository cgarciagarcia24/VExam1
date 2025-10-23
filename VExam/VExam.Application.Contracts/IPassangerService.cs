using VExam.Domain.Entities;
using VExam.XCutting;

namespace VExam.Application.Contracts
{
    public interface IPassengerService
    {
        Task<OperationResult<IEnumerable<PassengerEntity>>> GetPassengers(CancellationToken cancellationToken);
        Task<OperationResult<PassengerEntity?>> GetPassengerById(string id, CancellationToken cancellationToken);
        Task<OperationResult<PassengerEntity>> AddPassenger(PassengerEntity passenger, CancellationToken cancellationToken);
        Task<OperationResult<PassengerEntity>> UpdatePassenger(PassengerEntity passenger, CancellationToken cancellationToken);
        Task<OperationResult<bool>> DeletePassenger(string id, CancellationToken cancellationToken);
    }
}
