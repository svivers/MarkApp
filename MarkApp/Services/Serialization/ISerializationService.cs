using MarkApp.Common;

namespace MarkApp.Services.Serialization
{
    public interface ISerializationService<TData, TObject> : IService
    {
        Result<TObject, Error> Deserialize(TData data);
        Result<TData, Error> Serialize(TObject obj);
    }
}
