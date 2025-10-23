using InvoiceEF.Crud.Infrastructure.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VExam.Application.Contracts;
using VExam.Application.Dtos.Response;
using VExam.Domain.Entities;
using VExam.Domain.RepositoryContracts;
using VExam.XCutting;

namespace VExam.Application.Services.Implementations
{
    public class PassengerService(IPassengerRepository passengerRepository, IUnitOfWork unitOfWork) : IPassengerService
    {
        private readonly IPassengerRepository _passengerRepository = passengerRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<OperationResult<IEnumerable<PassengerEntity>>> GetPassengers(CancellationToken cancellationToken)
        {
            return await _passengerRepository.GetPassengers(cancellationToken);
        }

        public async Task<OperationResult<PassengerEntity?>> GetPassengerById(string id, CancellationToken cancellationToken)
        {
            return await _passengerRepository.GetPassengerById(id, cancellationToken);
        }

        public async Task<OperationResult<PassengerEntity>> AddPassenger(PassengerEntity passenger, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var addResult = await _passengerRepository.UpdatePassenger(passenger, cancellationToken);
                if (addResult.HasErrors)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return addResult;
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return addResult;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<OperationResult<PassengerEntity>> UpdatePassenger(PassengerEntity passenger, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var updateResult = await _passengerRepository.UpdatePassenger(passenger, cancellationToken);
                if (updateResult.HasErrors)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return updateResult;
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return updateResult;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<OperationResult<bool>> DeletePassenger(string id, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var deleteResult = await _passengerRepository.DeletePassenger(id, cancellationToken);
                if (deleteResult.HasErrors)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return deleteResult;
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return deleteResult;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}
