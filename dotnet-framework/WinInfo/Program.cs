using System;
using System.Runtime.InteropServices;

namespace WinInfo
{
    internal static class Program
    {
        private static void Main()
        {
            Console.WriteLine("Windows:      " + WindowsRelease.Current().Describe());
            Console.WriteLine("Runtime:      " + RuntimeInformation.FrameworkDescription);
            Console.WriteLine("Architecture: " + RuntimeInformation.OSArchitecture);
        }
    }
}
