using System.Collections.Generic;
using MarkApp.Common;
using MarkApp.Models.Aggregates.Transportation;
using MarkApp.Services;

namespace MarkApp.Repositories
{
    public interface ITransportationAggregateRepository : IService
    {
        Result<TransportationAggregate, Error> Get(PackageIdentifier id);
        Result<ICollection<TransportationAggregate>, Error> GetAll();
        Result<Error> Delete(PackageIdentifier id);
        Result<Error> Save(TransportationAggregate agregate);
    }
}
