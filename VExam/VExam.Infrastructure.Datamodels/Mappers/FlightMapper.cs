using VExam.Domain.Entities;
using VExam.Infrastructure.Datamodels;

namespace VExam.Infrastructure.Datamodels.Mappers
{
    public class FlightMapper : IMapper<FlightEntity, Flight>
    {
        private readonly PassengerMapper _passengerMapper = new();

        public FlightEntity MapToDomain(Flight dataModel)
        {
            return new FlightEntity
            {
                FlightId = dataModel.FlightId,
                Departure = dataModel.Departure,
                Arrival = dataModel.Arrival,
                FlightDate = dataModel.FlightDate,
                Passengers = dataModel.Passengers?
                        .Select(p => _passengerMapper.MapToDomain(p))
                        .ToList() ?? []
            };
        }

        public Flight MapToDataModel(FlightEntity domainEntity)
        {
            return new Flight
            {
                FlightId = domainEntity.FlightId,
                Departure = domainEntity.Departure,
                Arrival = domainEntity.Arrival,
                FlightDate = domainEntity.FlightDate,
                Passengers = domainEntity.Passengers?
                        .Select(p => _passengerMapper.MapToDataModel(p))
                        .ToList() ?? []
            };
        }
    }
}