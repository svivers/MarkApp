using System.Collections.Generic;
using MarkApp.Common;
using MarkApp.Models.Mark;
using MarkApp.Services;

namespace MarkApp.Repositories
{
    public interface IMarkRepository : IService
    {
        Result<ICollection<MarkingCode>, Error> GetAll();
        Result<MarkingCode, Error> Get(MarkIdentifier id);
        Result<Error> Delete(MarkIdentifier id);
        Result<Error> Save(MarkingCode mark);
    }
}
