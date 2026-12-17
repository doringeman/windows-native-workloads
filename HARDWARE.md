# Hardware summary: windows-thinkpad

Queried from the live machine (PowerShell CIM, `nvidia-smi`).

**System:** LENOVO 21QT0069UK

## CPU

| | |
|---|---|
| Model | Intel(R) Core(TM) Ultra 7 265H |
| Physical cores | 16 |
| Logical processors | 16 |
| Max clock (reported) | 2200 MHz |

## RAM

| | |
|---|---|
| Total physical memory | 63.4 GiB (68,103,761,920 bytes, about 68.1 GB) |

## GPU

| GPU | VRAM | Driver version |
|---|---|---|
| Intel(R) Arc(TM) Pro 140T GPU (32GB) | not reported reliably (integrated; the name lists 32GB) | 32.0.101.8804 |
| NVIDIA RTX PRO 1000 Blackwell Generation Laptop GPU | 8151 MiB (from `nvidia-smi`) | 32.0.15.9734 (Windows driver), 597.34 (NVIDIA) |

> Note: `Win32_VideoController.AdapterRAM` is a 32-bit field and caps near 4 GB, so it is not used for VRAM here.
