# windows-native-workloads

Small workloads that only build and run on Windows.

| Folder | Workload | Needs |
| --- | --- | --- |
| `dotnet-framework` | A .NET Framework 4.8 console app that prints the Windows release, with MSTest tests | [.NET SDK](https://dotnet.microsoft.com/download) 8 or later |
| `go` | A Go program that prints the Windows build and how long Windows has been up, with tests | [Go](https://go.dev/dl/) 1.26 or later |
| `powershell` | A Windows PowerShell script that lists the fixed drives and their free space | Nothing; it ships with Windows |

From the repository root, in a Windows terminal:

```powershell
dotnet run --project dotnet-framework\WinInfo.Tests
dotnet run --project dotnet-framework\WinInfo
go -C go test ./...
go -C go run .
powershell -NoProfile -ExecutionPolicy Bypass -File powershell\Get-DiskSpace.ps1
```

The tests use MSTest's built-in runner, so `dotnet run` runs them.
