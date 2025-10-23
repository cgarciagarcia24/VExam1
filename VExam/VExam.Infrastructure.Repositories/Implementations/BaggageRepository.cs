using VExam.Domain.Entities;
using VExam.Domain.RepositoryContracts;
using VExam.Infrastructure.Bases.Implementations;
using VExam.Infrastructure.Context.Implementations;
using VExam.Infrastructure.Datamodels;
using VExam.Infrastructure.Datamodels.Mappers;
using VExam.XCutting;

namespace VExam.Infrastructure.Repositories.Implementations
{
    public class BaggageRepository(AppDbContext context, IMapper<BaggageEntity, Baggage> mapper) : BaseRepository<BaggageEntity, Baggage>(context, mapper), IBaggageRepository
    {

        public Task<OperationResult<IEnumerable<BaggageEntity>>> GetBaggages(CancellationToken cancellationToken = default)
            => GetAllAsync(cancellationToken);

        public Task<OperationResult<BaggageEntity?>> GetBaggageById(string id, CancellationToken cancellationToken = default)
            => GetByIdAsync(id, cancellationToken);

        public Task<OperationResult<BaggageEntity>> AddBaggage(BaggageEntity clientEntity, CancellationToken cancellationToken = default)
            => AddAsync(clientEntity, cancellationToken);

        public Task<OperationResult<BaggageEntity>> UpdateBaggage(BaggageEntity clientEntity, CancellationToken cancellationToken = default)
            => UpdateAsync(clientEntity, cancellationToken);

        public Task<OperationResult<bool>> DeleteBaggage(string id, CancellationToken cancellationToken = default)
            => DeleteAsync(id, cancellationToken);

        protected override void UpdateEntity(Baggage model, BaggageEntity domainEntity)
        {
            model.BaggageId = domainEntity.BaggageId;
            model.PassengerId = domainEntity.PassengerId;
            model.Weight = domainEntity.Weight;
            model.Type = domainEntity.Type;
        }

        protected override string GetId(BaggageEntity domainEntity)
        {
            return domainEntity.BaggageId;
        }
    }
}
