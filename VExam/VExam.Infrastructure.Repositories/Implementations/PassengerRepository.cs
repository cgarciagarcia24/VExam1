using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VExam.Domain.Entities;
using VExam.Domain.RepositoryContracts;
using VExam.Infrastructure.Bases.Implementations;
using VExam.Infrastructure.Context.Implementations;
using VExam.Infrastructure.Datamodels;
using VExam.Infrastructure.Datamodels.Mappers;
using VExam.XCutting;

namespace VExam.Infrastructure.Repositories.Implementations
{
    public class PassengerRepository(AppDbContext context, IMapper<PassengerEntity, Passenger> mapper) : BaseRepository<PassengerEntity, Passenger>(context, mapper), IPassengerRepository
    {
        public Task<OperationResult<IEnumerable<PassengerEntity>>> GetPassengers(CancellationToken cancellationToken = default)
            => GetAllAsync(cancellationToken);

        public Task<OperationResult<PassengerEntity?>> GetPassengerById(string id, CancellationToken cancellationToken = default)
            => GetByIdAsync(id, cancellationToken);

        public Task<OperationResult<PassengerEntity>> AddPassenger(PassengerEntity passengerEntity, CancellationToken cancellationToken = default)
            => AddAsync(passengerEntity, cancellationToken);

        public Task<OperationResult<PassengerEntity>> UpdatePassenger(PassengerEntity passengerEntity, CancellationToken cancellationToken = default)
            => UpdateAsync(passengerEntity, cancellationToken);

        public Task<OperationResult<bool>> DeletePassenger(string id, CancellationToken cancellationToken = default)
            => DeleteAsync(id, cancellationToken);

        protected override void UpdateEntity(Passenger model, PassengerEntity domainEntity)
        {
            model.PassengerId = domainEntity.PassengerId;
            model.Name = domainEntity.Name;
            model.Surname = domainEntity.Surname;
            model.Weight = domainEntity.Weight;
            model.Baggages = domainEntity.Baggages
                .Select(b => new Baggage
                {
                    BaggageId = b.BaggageId,
                    PassengerId = b.PassengerId,
                    Type = b.Type,
                    Weight = b.Weight
                })
                .ToList();
        }

        protected override string GetId(PassengerEntity domainEntity)
        {
            return domainEntity.PassengerId;
        }
    }
}
