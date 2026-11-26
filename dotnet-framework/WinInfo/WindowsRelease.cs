using Microsoft.Win32;

namespace WinInfo
{
    public sealed class WindowsRelease
    {
        public WindowsRelease(int build, int revision, string version)
        {
            Build = build;
            Revision = revision;
            Version = version;
        }

        public int Build { get; }

        public int Revision { get; }

        // The release name, such as 25H2. Releases before Windows 10 20H2 have none.
        public string Version { get; }

        public static WindowsRelease Current()
        {
            using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
            {
                return new WindowsRelease(
                    int.Parse((string)key.GetValue("CurrentBuildNumber")),
                    (int)key.GetValue("UBR", 0),
                    key.GetValue("DisplayVersion") as string);
            }
        }

        public string Describe()
        {
            var name = Build >= 22000 ? "Windows 11" : "Windows 10";
            var version = string.IsNullOrEmpty(Version) ? "" : ", version " + Version;
            return name + version + " (build " + Build + "." + Revision + ")";
        }
    }
}
