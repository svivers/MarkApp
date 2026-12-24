using System;

namespace MarkApp.Services.Camera
{
    public interface ICameraReadService : IService
    {
        event Action<string> OnRead;
        event Action OnNoRead;
    }
}
