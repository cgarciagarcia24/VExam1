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
    public interface IPassengerRepository : IBaseRepository<PassengerEntity>
    {
        Task<OperationResult<IEnumerable<PassengerEntity>>> GetPassengers(CancellationToken cancellationToken);
        Task<OperationResult<PassengerEntity?>> GetPassengerById(string id, CancellationToken cancellationToken);
        Task<OperationResult<PassengerEntity>> AddPassenger(PassengerEntity passenger, CancellationToken cancellationToken);
        Task<OperationResult<PassengerEntity>> UpdatePassenger(PassengerEntity passenger, CancellationToken cancellationToken);
        Task<OperationResult<bool>> DeletePassenger(string id, CancellationToken cancellationToken);
    }
}
