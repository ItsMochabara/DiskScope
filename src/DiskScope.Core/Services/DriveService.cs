using DiskScope.Core.Interfaces;
using DiskScope.Core.Models.Drives;
using System;
using System.Collections.Generic;
using System.Text;

namespace DiskScope.Core.Services;

public class DriveService : IDriveService
{
    public DriveService() { }

    public async Task<List<Drive>> GetDrivesAsync()
    {
        List<Drive> result = new List<Drive>();

        DriveInfo[] drives = DriveInfo.GetDrives();

        foreach (DriveInfo drive in drives)
        {
            result.Add(new Drive()
            {
                Label = drive.VolumeLabel,
                Letter = drive.Name,
                Capacity = drive.TotalSize,
                Used = drive.TotalSize - drive.TotalFreeSpace
            });
        }

        return result;
    }
}
