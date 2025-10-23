using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VExam.Application.Dtos.Response;
using VExam.Domain.Entities;
using VExam.Domain.RepositoryContracts;
using VExam.Infrastructure.Bases.Implementations;
using VExam.Infrastructure.Context.Implementations;
using VExam.Infrastructure.Datamodels;
using VExam.Infrastructure.Datamodels.Mappers;
using VExam.XCutting;

namespace VExam.Infrastructure.Repositories.Implementations
{
    public class FlightRepository(AppDbContext context, IMapper<FlightEntity, Flight> mapper) : BaseRepository<FlightEntity, Flight>(context, mapper), IFlightRepository
    {
        public Task<OperationResult<IEnumerable<FlightEntity>>> GetFlights(CancellationToken cancellationToken = default)
            => GetAllAsync(cancellationToken);

        public Task<OperationResult<FlightEntity?>> GetFlightById(string id, CancellationToken cancellationToken = default)
            => GetByIdAsync(id, cancellationToken);

        public Task<OperationResult<FlightEntity>> AddFlight(FlightEntity flightEntity, CancellationToken cancellationToken = default)
            => AddAsync(flightEntity, cancellationToken);

        public Task<OperationResult<FlightEntity>> UpdateFlight(FlightEntity flightEntity, CancellationToken cancellationToken = default)
            => UpdateAsync(flightEntity, cancellationToken);

        public Task<OperationResult<bool>> DeleteFlight(string id, CancellationToken cancellationToken = default)
            => DeleteAsync(id, cancellationToken);

        public async Task<OperationResult<FlightEntity?>> GetFlightWithPassengersAsync(string id, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<FlightEntity?>();

            var flight = await _context.Flights
                .Include(f => f.Passengers)
                    .ThenInclude(p => p.Baggages)
                .FirstOrDefaultAsync(f => f.FlightId == id, cancellationToken);

            var result = flight != null ? _mapper.MapToDomain(flight) : null;
            return operation.AddResult<FlightEntity?>(result);
        }

        public async Task<OperationResult<IEnumerable<FlightEntity>>> GetAllWithPassengersAsync(CancellationToken cancellationToken)
        {
            var operation = new OperationResult<IEnumerable<FlightEntity>>();

            // Load flights with passengers and their baggages
            var flights = await _context.Flights
                .Include(f => f.Passengers)          
                    .ThenInclude(p => p.Baggages)   
                .ToListAsync(cancellationToken);

            if (flights == null || !flights.Any())
                return operation.AddResult(Enumerable.Empty<FlightEntity>());

            // Map each flight individually
            var mappedFlights = flights.Select(f => _mapper.MapToDomain(f)).ToList();

            return operation.AddResult(mappedFlights);
        }


        protected override void UpdateEntity(Flight model, FlightEntity domainEntity)
        {
            model.FlightId = domainEntity.FlightId;
            model.Departure = domainEntity.Departure;
            model.Arrival = domainEntity.Arrival;
            model.FlightDate = domainEntity.FlightDate;
            model.Passengers = domainEntity.Passengers != null
                ? domainEntity.Passengers
                    .Select(p => new Passenger
                    {
                        PassengerId = p.PassengerId,
                        Name = p.Name,
                        Surname = p.Surname,
                        Baggages = p.Baggages != null
                            ? p.Baggages.Select(b => new Baggage
                            {
                                BaggageId = b.BaggageId,
                                Weight = b.Weight,
                                Type = b.Type
                            }).ToList()
                            : new List<Baggage>()
                    }).ToList()
                : new List<Passenger>();
        }

        protected override string GetId(FlightEntity domainEntity)
        {
            return domainEntity.FlightId;
        }
    }
    
}
