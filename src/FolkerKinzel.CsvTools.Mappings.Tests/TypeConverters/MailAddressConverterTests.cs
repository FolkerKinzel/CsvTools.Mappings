using System.Net.Mail;

namespace FolkerKinzel.CsvTools.Mappings.TypeConverters.Tests;

[TestClass]
public class MailAddressConverterTests
{
    [TestMethod]
    public void CreateNonNullableTest1()
    {
        TypeConverter<MailAddress> conv = MailAddressConverter.CreateNonNullable(new MailAddress("Folker Kinzel <folker@internet.com>"));
        Assert.IsNotNull(conv);
        Assert.IsInstanceOfType<MailAddress>(conv.DefaultValue);
        Assert.IsTrue(conv.AcceptsNull);
    }

    [TestMethod]
    //[ExpectedException(typeof(ArgumentNullException))]
    public void CreateNonNullableTest3() => _ = Assert.ThrowsExactly<ArgumentNullException>(
            () => _ = UriConverter.CreateNonNullable(null!));

    [TestMethod]
    public void CreateNullableTest1()
    {
        TypeConverter<MailAddress?> conv = MailAddressConverter.CreateNullable();
        Assert.IsNotNull(conv);
        Assert.IsNull(conv.DefaultValue);
        Assert.IsTrue(conv.AcceptsNull);
        Assert.IsNull(conv.ConvertToString(null));
        string absoluteUriString = "\"Folker Kinzel\" <folker@internet.com>";
        Assert.AreEqual(absoluteUriString, conv.ConvertToString(new MailAddress(absoluteUriString)));
    }

    [TestMethod]
    public void TryParseTest1()
    {
        TypeConverter<MailAddress?> conv = MailAddressConverter.CreateNullable();
        Assert.IsTrue(conv.TryParse("\"Folker Kinzel\" <folker@internet.com>".AsSpan(), out _));
        Assert.IsFalse(conv.TryParse("blabla".AsSpan(), out _));
    }
}
