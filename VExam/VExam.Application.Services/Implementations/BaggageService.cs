using InvoiceEF.Crud.Infrastructure.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VExam.Application.Contracts;
using VExam.Domain.Entities;
using VExam.Domain.RepositoryContracts;
using VExam.XCutting;

namespace VExam.Application.Services.Implementations
{
    public class BaggageService(IBaggageRepository baggageRepository, IUnitOfWork unitOfWork) : IBaggageService
    {
        private readonly IBaggageRepository _baggageRepository = baggageRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<OperationResult<IEnumerable<BaggageEntity>>> GetBaggages(CancellationToken cancellationToken)
        {
            return await _baggageRepository.GetBaggages(cancellationToken);
        }

        public async Task<OperationResult<BaggageEntity?>> GetBaggageById(string id, CancellationToken cancellationToken)
        {
            return await _baggageRepository.GetBaggageById(id, cancellationToken);
        }

        public async Task<OperationResult<BaggageEntity>> AddBaggage(BaggageEntity baggage, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var addResult = await _baggageRepository.UpdateBaggage(baggage, cancellationToken);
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

        public async Task<OperationResult<BaggageEntity>> UpdateBaggage(BaggageEntity baggage, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var updateResult = await _baggageRepository.UpdateBaggage(baggage, cancellationToken);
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

        public async Task<OperationResult<bool>> DeleteBaggage(string id, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var deleteResult = await _baggageRepository.DeleteBaggage(id, cancellationToken);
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
