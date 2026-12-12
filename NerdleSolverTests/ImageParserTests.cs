using NerdleSolverApp;
using System.Collections;

namespace NerdleSolverTests;

[TestFixture]
internal class ImageParserTests
{
    private readonly string ImagesDirectory = Path.Combine(TestContext.CurrentContext.TestDirectory, "Images");

    public static IEnumerable ImageParseTestCases()
    {
        yield return new TestCaseData("001.jpg", "14789+/=", "23560-*", "[^7][^4][^=][^1]\\/[^8][^9][^+]");
        yield return new TestCaseData("002.jpg", "14789+/=", "23560-*", "[^7][^4][^=][^1]\\/[^8][^9][^+]");
        yield return new TestCaseData("003.jpg", "24578-/=", "13690+*", "[^8][^=][^-][^5][^2]4[^/][^7]");
        yield return new TestCaseData("004.jpg", "2670=", "134589+*/", "[^16][^28][^+/][^39][^5*][^=0]=7");
        yield return new TestCaseData("005.jpg", "125/=", "3467890+*", "[^16][^28][^+/][^39]5=[^4=][^70]");
        yield return new TestCaseData("006.jpg", "16789-/=", "23450+*", "[^7][^/]1[^9][^8][^6][^-][^=]");
        yield return new TestCaseData("007.jpg", "2469+=", "135780*/", "6[^28][^+/][^39][^5*]=[^4=][^70]");
        yield return new TestCaseData("008.jpg", "15678-/=", "23490+*", "[^8][^/][^7][^1][^-][^=][^6]5");
        yield return new TestCaseData("009.jpg", "35789+*=", "12460-/", "[^+][^7][^=][^3]9[^8][^5][^*]");
        yield return new TestCaseData("010.jpg", "34567+*=", "12890-/", "6[^28][^+/][^39][^5*]=4[^70]");
        yield return new TestCaseData("011.jpg", "34578-/=", "12690+*", "[^5][^/][^-][^4][^=][^3][^7]8");
        yield return new TestCaseData("012.jpg", "12349+/=", "56780-*", "[^/][^4]2[^3][^+][^=][^9][^1]");
        yield return new TestCaseData("013.jpg", "1238+=", "456790*", "[^13][^95][^+6][^28][^8*][^=0]=[^70]");
        yield return new TestCaseData("014.jpg", "12390+=", "45678*/", "[^16][^28][^+/][^39][^5*][^=0]=[^70]");
        yield return new TestCaseData("015.jpg", "12350+=", "46789*/", "[^16][^28][^+/][^39][^5*]=[^4=]0");
        yield return new TestCaseData("016.jpg", "1238+=", "456790*", "[^13][^95][^+6][^28][^8*][^=0]=[^70]");
        yield return new TestCaseData("017.jpg", "12346+/=", "57890-*", "[^/][^3][^6]4[^2][^1][^+][^=]");
        yield return new TestCaseData("018.jpg", "124568*=", "3790+-/", "6[^*][^4][^5][^2][^8][^=][^1]");
        yield return new TestCaseData("019.jpg", "235679*=", "1480+-/", "[^*][^2][^9]6[^5][^=][^3][^7]");
        yield return new TestCaseData("020.jpg", "12450/=", "36789+*", "[^16][^28][^+/][^39][^5*][^=0]=[^70]");
        yield return new TestCaseData("021.jpg", "1789*=", "234560+/", "[^16][^28][^+/][^39][^5*]=[^4=][^70]");
        yield return new TestCaseData("022.jpg", "23468-*=", "15790+/", "[^*][^6][^2]4[^3][^8][^-][^=]");
        yield return new TestCaseData("023.jpg", "2569+*=", "134780/", "[^16][^28][^+/][^39][^5*]=[^4=][^70]");
    }

    [TestCaseSource(nameof(ImageParseTestCases))]
    public void ImageParser_ReadsData_Correct(string fileName, string expected, string forbidden, string pattern)
    {
        // Arrange
        var fileStream = File.OpenRead(Path.Combine(ImagesDirectory, fileName));
        var parser = new ImageParser(fileStream);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.expected, Is.EqualTo(expected), "<Expected> doesn't match expected value");
            Assert.That(result.unexpected, Is.EqualTo(forbidden), "<Unexpected> doesn't match expected value");
            Assert.That(result.pattern, Is.EqualTo(pattern), "<Pattern> doesn't match expected value");
        });
    }
}
