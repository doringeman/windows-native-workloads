# Hardware: windows-thinkpad

Collected on Windows 11 Pro (10.0.26200) with PowerShell CIM queries
(`Win32_Processor`, `Win32_VideoController`, `Win32_PhysicalMemory`, `Win32_ComputerSystem`)
and the display-adapter registry class key.

**System:** LENOVO 21QT0069UK

## CPU

| Property | Value |
|---|---|
| Model | Intel(R) Core(TM) Ultra 7 265H |
| Physical cores | 16 |
| Logical processors | 16 |
| Base clock | 2.2 GHz (`MaxClockSpeed` = 2200 MHz) |

Notes:
- Cores and logical processors are both 16, so no SMT/Hyper-Threading is reported.
- Windows does not report boost clocks through this API, so the maximum turbo frequency is not covered here.
- `MaxClockSpeed` is the nominal figure and may not match the actual maximum boost.

## GPUs

Two adapters are present.

| # | Name | VRAM | Driver version | Driver date |
|---|---|---|---|---|
| 1 | Intel(R) Arc(TM) Pro 140T GPU (32GB) (integrated) | Shared system memory; see note | 32.0.101.8804 | 2026-06-01 |
| 2 | NVIDIA RTX PRO 1000 Blackwell Generation Laptop GPU (discrete) | ~8 GB (8,546,942,976 bytes) | 32.0.15.9734 | 2026-10-25 |

Notes:
- **`AdapterRAM` is unreliable here.** `Win32_VideoController.AdapterRAM` is a 32-bit value. It reported
  ~2 GB for the Intel GPU and ~4 GB for the NVIDIA GPU. Those are the 32-bit cap, not the real sizes.
- **NVIDIA VRAM:** the figure above comes from the registry value `HardwareInformation.qwMemorySize` (a 64-bit value).
- **Intel VRAM:** I could not determine a dedicated VRAM size. The registry value was empty. The "(32GB)" in the
  adapter name is the driver's label. I did not verify it. It most likely refers to the memory the iGPU can
  address from shared system RAM.

## RAM

| Property | Value |
|---|---|
| Total | 68,103,761,920 bytes (reported by `Win32_ComputerSystem`) |
| Installed capacity | 64 GB (2 × 32 GB) |
| Modules | 2 (Controller0-ChannelA-DIMM0, Controller1-ChannelA-DIMM0) |
| Manufacturer | Samsung |
| Speed | 5600 MT/s (configured speed also 5600) |
| Type | SMBIOS memory type 34 (DDR5) |

Notes:
- The OS-visible total is about 63.4 GiB, so the system reserves a small share of the 64 GB installed.
- I did not query form factor (SODIMM or soldered). The module and channel locators are as reported by SMBIOS.
