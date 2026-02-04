using UITestingPlayground.Tests.Core;
using UITestingPlayground.Tests.Pages;

namespace UITestingPlayground.Tests.TestSuites;

[TestFixture]
public class TextInputTests : BaseTest
{
    [TestCase("Isumi123@", TestName = "TC001_1 - Text Input - Verificaiton of the page")]
    public void TC001_1_TextInput_VerificationOfThePage(string textToType)
    {
        var home = new HomePage(Driver);

        var textInput = home.ClickTextInput();
        textInput.WaitUntilLoaded();

        Assert.That(textInput.IsInputDisplayed(), Is.True, "Text box is not displayed.");
        Assert.That(textInput.IsButtonDisplayed(), Is.True, "Button is not displayed.");

        textInput.EnterText(textToType);
        textInput.ClickButton();

        Assert.That(textInput.GetButtonText(), Is.EqualTo(textToType),
            "Button text did not change to the entered text.");
    }
}

