using VExam.Domain.Entities;
using VExam.XCutting;

namespace VExam.Application.Contracts
{
    public interface IBaggageService
    {
        Task<OperationResult<IEnumerable<BaggageEntity>>> GetBaggages(CancellationToken cancellationToken);
        Task<OperationResult<BaggageEntity?>> GetBaggageById(string id, CancellationToken cancellationToken);
        Task<OperationResult<BaggageEntity>> AddBaggage(BaggageEntity baggage, CancellationToken cancellationToken);
        Task<OperationResult<BaggageEntity>> UpdateBaggage(BaggageEntity baggage, CancellationToken cancellationToken);
        Task<OperationResult<bool>> DeleteBaggage(string id, CancellationToken cancellationToken);
    }
}
