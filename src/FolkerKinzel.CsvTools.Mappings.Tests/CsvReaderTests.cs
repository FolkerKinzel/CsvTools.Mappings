using System.Collections;

namespace FolkerKinzel.CsvTools.Mappings.Tests;

[TestClass]
public class CsvReaderTests
{
    [TestMethod]
    public void ResetTest()
    {
        using var stringReader = new StringReader("");
        using CsvReader<dynamic> objectReader =
            CsvConverter.OpenRead(stringReader, CsvMappingBuilder.Create().Build(), dyn => dyn);
        _ = Assert.ThrowsExactly<NotSupportedException>(
            () => ((IEnumerator)objectReader).Reset());
    }

    [TestMethod]
    public void IEnumerableTest()
    {
        using var stringReader = new StringReader("Hi");
        using CsvReader<dynamic> objectReader = CsvConverter.OpenRead(stringReader,
                                                                      CsvMappingBuilder.Create().Build(),
                                                                      dyn => dyn,
                                                                      isHeaderPresent: false);
        Assert.HasCount(1, objectReader.AsWeakEnumerable());
    }

    [TestMethod]
    public void CsvReaderTest1()
    {
        using var stringReader = new StringReader("Hi");
        using CsvReader csvReader = Csv.OpenRead(stringReader, isHeaderPresent: false);
        using var reader = new CsvReader<string>(csvReader, CsvMappingBuilder.Create().Build(), dyn => "Hi");

        Assert.IsNotNull(reader);
    }
}
