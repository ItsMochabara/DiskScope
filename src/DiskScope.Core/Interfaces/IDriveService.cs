using DiskScope.Core.Models.Drives;

namespace DiskScope.Core.Interfaces;

public interface IDriveService
{
    public Task<List<Drive>> GetDrivesAsync();
}
