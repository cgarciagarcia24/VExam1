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
    public interface IBaggageRepository : IBaseRepository<BaggageEntity>
    {
        Task<OperationResult<IEnumerable<BaggageEntity>>> GetBaggages(CancellationToken cancellationToken);
        Task<OperationResult<BaggageEntity?>> GetBaggageById(string id, CancellationToken cancellationToken);
        Task<OperationResult<BaggageEntity>> AddBaggage(BaggageEntity baggage, CancellationToken cancellationToken);
        Task<OperationResult<BaggageEntity>> UpdateBaggage(BaggageEntity baggage, CancellationToken cancellationToken);
        Task<OperationResult<bool>> DeleteBaggage(string id, CancellationToken cancellationToken);
    }
}
