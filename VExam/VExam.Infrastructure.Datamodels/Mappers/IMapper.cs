namespace VExam.Infrastructure.Datamodels.Mappers
{
    public interface IMapper<TDomain, TModel>
    {
        TDomain MapToDomain(TModel model);
        TModel MapToDataModel(TDomain domainEntity);
    }
}
