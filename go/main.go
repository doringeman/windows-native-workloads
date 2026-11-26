// Command uptime prints the Windows build and how long Windows has been running.
package main

import (
	"fmt"

	"golang.org/x/sys/windows"
)

func main() {
	v := windows.RtlGetVersion()
	fmt.Printf("Windows build: %d.%d.%d\n", v.MajorVersion, v.MinorVersion, v.BuildNumber)
	fmt.Printf("Up for:        %s\n", formatUptime(windows.DurationSinceBoot()))
}
