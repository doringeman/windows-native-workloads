package main

import (
	"testing"
	"time"

	"golang.org/x/sys/windows"
)

func TestFormatUptime(t *testing.T) {
	tests := []struct {
		d    time.Duration
		want string
	}{
		{0, "0 minutes"},
		{90 * time.Second, "1 minute"},
		{2*time.Hour + 5*time.Minute, "2 hours, 5 minutes"},
		{24 * time.Hour, "1 day, 0 hours, 0 minutes"},
		{76*time.Hour + 12*time.Minute, "3 days, 4 hours, 12 minutes"},
	}
	for _, tt := range tests {
		if got := formatUptime(tt.d); got != tt.want {
			t.Errorf("formatUptime(%v) = %q, want %q", tt.d, got, tt.want)
		}
	}
}

func TestDurationSinceBoot(t *testing.T) {
	if d := windows.DurationSinceBoot(); d <= 0 {
		t.Fatalf("DurationSinceBoot() = %v, want more than 0", d)
	}
}

func TestWindowsVersion(t *testing.T) {
	v := windows.RtlGetVersion()
	if v.MajorVersion < 10 || v.BuildNumber == 0 {
		t.Fatalf("RtlGetVersion() = %d.%d.%d, want Windows 10 or later", v.MajorVersion, v.MinorVersion, v.BuildNumber)
	}
}
