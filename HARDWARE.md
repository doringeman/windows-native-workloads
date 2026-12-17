# Hardware: windows-thinkpad

Values below are as reported by the system (Win32_Processor, Win32_ComputerSystem,
Win32_PhysicalMemory, Win32_VideoController, nvidia-smi).

## CPU
- Model: Intel(R) Core(TM) Ultra 7 265H
- Cores: 16
- Threads (logical processors): 16

## RAM
- Total: 68,103,761,920 bytes (about 63.4 GiB, 64 GB installed)
- Modules: 2 x 32 GB, SMBIOS type 34 (DDR5), 5600 MT/s

## GPU
| GPU | VRAM |
| --- | --- |
| NVIDIA RTX PRO 1000 Blackwell Generation Laptop GPU | 8151 MiB (nvidia-smi; about 8 GB) |
| Intel(R) Arc(TM) Pro 140T GPU (32GB) | Not reported as dedicated VRAM; the device name says "32GB" (integrated GPU) |

Note: Win32_VideoController's `AdapterRAM` is a 32-bit field and under-reports
(NVIDIA: ~4 GB, Intel: ~2 GB), so it is not used above.
