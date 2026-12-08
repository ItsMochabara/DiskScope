using DiskScope.Core.Interfaces;
using DiskScope.Core.Models.Drives;

namespace DiskScope.App.Components.Pages;

public partial class Drives
{
    private readonly IDriveService _driveService;

    public List<Drive> DrivesList { get; set; } = new();

    public bool IsScanning { get; set; }

    public Drives(IDriveService driveService)
    {
        _driveService = driveService;
    }

    protected override async Task OnInitializedAsync()
    {
        await ScanDrives();
    }

    public async Task ScanDrives()
    {
        if (IsScanning)
            return;

        IsScanning = true;

        try
        {
            DrivesList = await _driveService.GetDrivesAsync();
        }
        finally
        {
            IsScanning = false;
        }
    }
}