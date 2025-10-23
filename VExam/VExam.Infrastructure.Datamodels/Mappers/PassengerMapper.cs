using VExam.Domain.Entities;
using VExam.Infrastructure.Datamodels;
using VExam.Infrastructure.Datamodels.Mappers;

public class PassengerMapper : IMapper<PassengerEntity, Passenger>
{
    private readonly BaggageMapper _baggageMapper = new();

    public PassengerEntity MapToDomain(Passenger dataModel)
    {
        return new PassengerEntity
        {
            Name = dataModel.Name,
            Surname = dataModel.Surname,
            FlightId = dataModel.FlightId,
            PassengerId = dataModel.PassengerId,
            Weight = dataModel.Weight,
            Baggages = dataModel.Baggages?
                .Select(b => _baggageMapper.MapToDomain(b))
                .ToList() ?? new List<BaggageEntity>()
        };
    }

    public Passenger MapToDataModel(PassengerEntity domainEntity)
    {
        return new Passenger
        {
            Name = domainEntity.Name,
            Surname = domainEntity.Surname,
            FlightId = domainEntity.FlightId,
            PassengerId = domainEntity.PassengerId,
            Weight = domainEntity.Weight,
            Flight = null, // avoid recursion
            Baggages = domainEntity.Baggages?
                .Select(b => _baggageMapper.MapToDataModel(b))
                .ToList() ?? new List<Baggage>()
        };
    }
}
