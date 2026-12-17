namespace CSharpCatalog.Test.Utilities.Extensions;

using CSharpCatalog.Utilities.Extensions;
using Shouldly;

[TestClass]
public class DirectoryInfoExtensionsTest
{
    [TestMethod]
    [DataRow(SearchOption.TopDirectoryOnly, "file3.tmp")]
    [DataRow(SearchOption.AllDirectories, "file6.tmp")]
    public void GetLatestModifiedFile_ReturnsExpected(SearchOption searchOption, string expected)
    {
        var directoryInfo = CreateTempDirectory();
        try
        {
            var baseTime = DateTime.UtcNow;
            var subdirectoryInfo = directoryInfo.CreateSubdirectory("subdirectory");
            for (int i = 1; i <= 6; i++)
            {
                var directory = i <= 3 ? directoryInfo : subdirectoryInfo;
                var filePath = Path.Combine(directory.FullName, $"file{i}.tmp");

                File.Create(filePath).Close();
                File.SetLastWriteTimeUtc(filePath, baseTime.AddSeconds(i));
            }

            var file = directoryInfo.GetLatestModifiedFile(searchOption);
            file.ShouldNotBeNull();
            file.Name.ShouldBe(expected);
        }
        finally
        {
            directoryInfo.Delete(true);
        }
    }

    [TestMethod]
    public void GetLatestModifiedFile_NoFiles_ReturnsNull()
    {
        var directoryInfo = CreateTempDirectory();
        try
        {
            var file = directoryInfo.GetLatestModifiedFile(SearchOption.AllDirectories);
            file.ShouldBeNull();
        }
        finally
        {
            directoryInfo.Delete(true);
        }
    }

    [TestMethod]
    public void GetLatestModifiedFile_NoDirectory_ThrowsDirectoryNotFoundException()
    {
        var directoryInfo = CreateTempDirectory();
        directoryInfo.Delete(true);

        Should.Throw<DirectoryNotFoundException>(() =>
            directoryInfo.GetLatestModifiedFile(SearchOption.AllDirectories));
    }

    private static DirectoryInfo CreateTempDirectory()
    {
        while (true)
        {
            var directoryPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            if (!Directory.Exists(directoryPath))
            {
                return Directory.CreateDirectory(directoryPath);
            }
        }
    }
}
