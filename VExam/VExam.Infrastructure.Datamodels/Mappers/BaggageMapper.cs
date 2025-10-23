using VExam.Domain.Entities;
using VExam.Infrastructure.Datamodels;
using VExam.Infrastructure.Datamodels.Mappers;

public class BaggageMapper : IMapper<BaggageEntity, Baggage>
{
    public BaggageEntity MapToDomain(Baggage dataModel)
    {
        return new BaggageEntity
        {
            BaggageId = dataModel.BaggageId,
            PassengerId = dataModel.PassengerId,
            Weight = dataModel.Weight,
            Type = dataModel.Type,
            Passenger = null // only store reference ID
        };
    }

    public Baggage MapToDataModel(BaggageEntity domainEntity)
    {
        return new Baggage
        {
            BaggageId = domainEntity.BaggageId,
            PassengerId = domainEntity.PassengerId,
            Weight = domainEntity.Weight,
            Type = domainEntity.Type,
            Passenger = null // only store reference ID
        };
    }
}
