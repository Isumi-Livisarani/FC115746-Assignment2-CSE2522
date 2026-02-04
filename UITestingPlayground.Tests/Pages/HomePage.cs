using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers; 


namespace UITestingPlayground.Tests.Pages;

public class HomePage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    // multiple locator strategies for the Text Input link
    private By TextInputLink => By.PartialLinkText("Text Input");
    private By SampleAppLink => By.PartialLinkText("Sample App");
    private By ClientSideDelayLink => By.PartialLinkText("Client Side Delay");
    private By AlertsLink => By.PartialLinkText("Alerts");

    public HomePage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public TextInputPage ClickTextInput()
    {
        var link = _wait.Until(d => d.FindElement(TextInputLink));
        link.Click();
        return new TextInputPage(_driver);
    }

    public SampleAppPage ClickSampleApp()
    {
        var link = _wait.Until(ExpectedConditions.ElementToBeClickable(SampleAppLink));
        link.Click();
        return new SampleAppPage(_driver);
    }

    public ClientSideDelayPage ClickClientSideDelay()
    {
        var link = _wait.Until(ExpectedConditions.ElementToBeClickable(ClientSideDelayLink));
        link.Click();
        return new ClientSideDelayPage(_driver);
    }

    public AlertsPage ClickAlerts()
    {
        var link = _wait.Until(ExpectedConditions.ElementToBeClickable(AlertsLink));
        link.Click();
        return new AlertsPage(_driver);
    }


}

