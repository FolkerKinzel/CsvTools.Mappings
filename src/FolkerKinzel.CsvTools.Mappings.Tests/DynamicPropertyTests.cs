using FolkerKinzel.CsvTools.Mappings.Intls.DynamicProperties;
using FolkerKinzel.CsvTools.Mappings.Intls.TypeConverters;
using FolkerKinzel.CsvTools.Mappings.TypeConverters;

namespace FolkerKinzel.CsvTools.Mappings.Tests;

[TestClass()]
public class DynamicPropertyTests
{
    [TestMethod()]
    public void CsvPropertyTest1()
    {
        var prop = new ColumnNameProperty<string?>("Prop", ["Col1"], StringConverter.CreateNullable());
        Assert.IsNotNull(prop);
    }

    [TestMethod()]
    //[ExpectedException(typeof(ArgumentNullException))]
    public void CsvPropertyTest2() => _ = Assert.ThrowsExactly<ArgumentNullException>(
            () => _ = new ColumnNameProperty<string?>(null!, ["Col1"], StringConverter.CreateNullable()));

    [TestMethod()]
    //[ExpectedException(typeof(ArgumentNullException))]
    public void CsvPropertyTest3() => _ = Assert.ThrowsExactly<ArgumentNullException>(
            () => _ = new ColumnNameProperty<string?>("Prop", null!, StringConverter.CreateNullable()));

    [TestMethod()]
    //[ExpectedException(typeof(ArgumentNullException))]
    public void CsvPropertyTest4() => _ = Assert.ThrowsExactly<ArgumentNullException>(
            () => _ = new ColumnNameProperty<string?>("Prop", ["Col1"], null!));

    [TestMethod()]
    //[ExpectedException(typeof(ArgumentException))]
    public void CsvPropertyTest5()
        => _ = Assert.ThrowsExactly<ArgumentException>(
            () => _ = new ColumnNameProperty<string?>("Ähh", ["Col1"], StringConverter.CreateNullable()));

    [TestMethod()]
    public void CsvPropertyTest7()
        => _ = new ColumnNameProperty<string?>("Prop", ["Col1"], StringConverter.CreateNullable());

    [TestMethod()]
    public void CsvIndexPropertyTest9()
    {
        const string propertyName = "myProp";
        var prop = new IndexProperty<string?>(propertyName, 0, StringConverter.CreateNullable());

        Assert.IsNotNull(prop);
        Assert.AreEqual(propertyName, prop.PropertyName);
        Assert.IsInstanceOfType<StringConverterIntl>(((ITypedProperty<string?>)prop).Converter);
    }

    [TestMethod()]
    //[ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CsvPropertyTest10() => _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => _ = new IndexProperty<string?>("propertyName", -1, StringConverter.CreateNullable()));

    [TestMethod()]
    //[ExpectedException(typeof(ArgumentNullException))]
    public void CsvPropertyTest11() => _ = Assert.ThrowsExactly<ArgumentNullException>(
            () => _ = new IndexProperty<string?>(null!, 17, StringConverter.CreateNullable()));

    [TestMethod()]
    //[ExpectedException(typeof(ArgumentNullException))]
    public void CsvPropertyTest12() => _ = Assert.ThrowsExactly<ArgumentNullException>(
            () => _ = new IndexProperty<string?>("Prop", 17, null!));

    [TestMethod()]
    //[ExpectedException(typeof(ArgumentException))]
    public void CsvPropertyTest13() => _ = Assert.ThrowsExactly<ArgumentException>(
            () => _ = new IndexProperty<string?>("Ähh", 17, StringConverter.CreateNullable()));


    [TestMethod]
    public void ColumnNameTests1()
    {
        var conv = new Int32Converter();
        var mapping = CsvMappingBuilder
            .Create()
            .AddProperty("Prop1", conv)
            .AddProperty("Prop2", 1, conv)
            .Build();

        foreach (DynamicProperty property in mapping)
        {
            Assert.AreEqual(0, property.CsvColumnIndexes.Count());
            Assert.AreEqual(0, property.CsvColumnNames.Count());
        }
    }
}