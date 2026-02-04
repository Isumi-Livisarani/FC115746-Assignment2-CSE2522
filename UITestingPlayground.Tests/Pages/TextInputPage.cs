using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UITestingPlayground.Tests.Pages;

public class TextInputPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    // Locators 
    private By Header => By.CssSelector("h3");
    private By Input => By.Id("newButtonName");
    private By Button => By.Id("updatingButton");

    public TextInputPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public void WaitUntilLoaded()
    {
        _wait.Until(d => d.FindElement(Header).Text.Contains("Text Input"));
    }

    public bool IsInputDisplayed() => _driver.FindElement(Input).Displayed;

    public bool IsButtonDisplayed() => _driver.FindElement(Button).Displayed;

    public void EnterText(string text)
    {
        var el = _driver.FindElement(Input);
        el.Clear();
        el.SendKeys(text);
    }

    public void ClickButton() => _driver.FindElement(Button).Click();

    public string GetButtonText() => _driver.FindElement(Button).Text;
}

