
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FolkerKinzel.CsvTools.Mappings.TypeConverters.Tests;

[TestClass]
public class MultiColumnTypeConverterTests
{
    private sealed class MultiIntConverter : MultiColumnTypeConverter<int>
    {
        public override bool AcceptsNull => false;

        public MultiIntConverter(CsvMappingBuilder mapping, bool throwing) 
            : base(mapping, throwing, 0) { }
        
        public MultiIntConverter(MultiIntConverter other) : base(other) { }

        public override object Clone() => new MultiIntConverter(this);

        protected override void DoConvertToCsv(int value) => throw new NotImplementedException();

        protected override bool TryParse(out int result)
        {
            result = default;
            return false;
        }
    }

    [TestMethod]
    //[ExpectedException(typeof(ArgumentNullException))]
    public void CtorTest() => _ = Assert.ThrowsExactly<ArgumentNullException>(
            () => _ = new MultiIntConverter((CsvMappingBuilder?)null!, false));

    [TestMethod]
    //[ExpectedException(typeof(InvalidCastException))]
    public void ConvertToCsvTest1()
    {
        var conv = new MultiIntConverter(CsvMappingBuilder.Create(), false);
        _ = Assert.ThrowsExactly<InvalidCastException>(
            () => conv.ConvertToCsv(null));
    }

    [TestMethod]
    public void ParseTest1()
    {
        var conv = new MultiIntConverter(CsvMappingBuilder.Create(), false);
        Assert.AreEqual(0, conv.Parse());
    }

    [TestMethod]
    //[ExpectedException (typeof(FormatException))]
    public void ParseTest2()
    {
        var conv = new MultiIntConverter(CsvMappingBuilder.Create(), true);
        _ = Assert.ThrowsExactly<FormatException>(() => conv.Parse());
    }
}
