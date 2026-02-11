using Microsoft.Extensions.Options;
using RPL.Api.Configuration;
using RPL.Api.Search;

namespace RPL.Api.Tests.TestHelpers;

public static class TestIndexFactory
{
    public static (MedicinalProductIndex Index, string TempPath) Create()
    {
        var tempPath = Path.Combine(Path.GetTempPath(), "RPL_Test_" + Guid.NewGuid());
        Directory.CreateDirectory(tempPath);
        var options = Options.Create(new LuceneOptions { IndexPath = tempPath });
        var index = new MedicinalProductIndex(options);
        return (index, tempPath);
    }

    public static void Cleanup(string tempPath)
    {
        try
        {
            if (Directory.Exists(tempPath))
                Directory.Delete(tempPath, recursive: true);
        }
        catch
        {
            // Best effort cleanup
        }
    }
}
