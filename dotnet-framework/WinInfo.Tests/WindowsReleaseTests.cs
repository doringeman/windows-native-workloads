using System.Runtime.InteropServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace WinInfo.Tests
{
    [TestClass]
    public class WindowsReleaseTests
    {
        [TestMethod]
        [DataRow(26200, 9711, "25H2", "Windows 11, version 25H2 (build 26200.9711)")]
        [DataRow(22000, 194, "21H2", "Windows 11, version 21H2 (build 22000.194)")]
        [DataRow(19045, 6456, "22H2", "Windows 10, version 22H2 (build 19045.6456)")]
        [DataRow(17763, 1, null, "Windows 10 (build 17763.1)")]
        public void DescribesTheRelease(int build, int revision, string version, string expected)
        {
            Assert.AreEqual(expected, new WindowsRelease(build, revision, version).Describe());
        }

        [TestMethod]
        public void ReadsTheCurrentRelease()
        {
            Assert.IsTrue(WindowsRelease.Current().Build >= 10240);
        }

        [TestMethod]
        public void RunsOnDotNetFramework()
        {
            var runtime = RuntimeInformation.FrameworkDescription;
            Assert.IsTrue(runtime.StartsWith(".NET Framework"), runtime);
        }
    }
}
