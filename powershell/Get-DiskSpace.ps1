# Lists the size and free space of this computer's fixed drives.
$ErrorActionPreference = 'Stop'
[System.IO.DriveInfo]::GetDrives() |
    Where-Object { $_.DriveType -eq 'Fixed' -and $_.IsReady } |
    Select-Object @{ Name = 'Drive'; Expression = { $_.Name } },
        @{ Name = 'Label'; Expression = { $_.VolumeLabel } },
        @{ Name = 'Format'; Expression = { $_.DriveFormat } },
        @{ Name = 'Size (GB)'; Expression = { [math]::Round($_.TotalSize / 1GB, 1) } },
        @{ Name = 'Free (GB)'; Expression = { [math]::Round($_.TotalFreeSpace / 1GB, 1) } },
        @{ Name = 'Free (%)'; Expression = { [math]::Round(100 * $_.TotalFreeSpace / $_.TotalSize) } } |
    Format-Table -AutoSize
