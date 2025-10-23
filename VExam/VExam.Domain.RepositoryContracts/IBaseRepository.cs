using VExam.XCutting;

namespace VExam.Domain.RepositoryContracts
{
    public interface IBaseRepository<TEntity>
    {
        Task<OperationResult<IEnumerable<TEntity>>> GetAllAsync(CancellationToken cancellationToken);
        Task<OperationResult<TEntity?>> GetByIdAsync(string id, CancellationToken cancellationToken);
        Task<OperationResult<TEntity>> AddAsync(TEntity entity, CancellationToken cancellationToken);
        Task<OperationResult<bool>> DeleteAsync(string id, CancellationToken cancellationToken);
        Task<OperationResult<bool>> DeleteAllAsync(CancellationToken cancellationToken);
    }
}
