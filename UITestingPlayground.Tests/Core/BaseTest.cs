using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;


namespace UITestingPlayground.Tests.Core;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;

    protected const string BaseUrl = "https://uitestingplayground.com/";

    [SetUp]
    public void SetUp()
    { 
        
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-blink-features=AutomationControlled");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--no-sandbox");

        // SSL & Certificate bypass
        options.AddArgument("--ignore-certificate-errors");
        options.AcceptInsecureCertificates = true;
        options.AddUserProfilePreference("profile.default_content_setting_values.notifications", 2);

        
        Driver = new ChromeDriver(options);

        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        Driver.Navigate().GoToUrl(BaseUrl);

        // SSL manual bypass 
        try
        {
            if (Driver.Title.ToLower().Contains("privacy") || Driver.PageSource.Contains("proceed-link"))
            {
                Driver.FindElement(By.Id("details-button")).Click();
                Thread.Sleep(1000);
                Driver.FindElement(By.Id("proceed-link")).Click();
            }
        }
        catch { /* Ignore if elements aren't there */ }
    }


    [TearDown]
    public void TearDown()
    {
        
        Thread.Sleep(3000);
        
        try
        {
            Driver?.Quit();
        }
        finally
        {
            Driver?.Dispose();
        }
    }
}

