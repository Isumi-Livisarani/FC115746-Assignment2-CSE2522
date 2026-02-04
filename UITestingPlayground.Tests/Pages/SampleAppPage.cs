using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace UITestingPlayground.Tests.Pages
{
    public class SampleAppPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        // Locators
        private By SampleAppLink => By.PartialLinkText("Sample App");
        private By UsernameInput => By.Name("UserName");
        private By PasswordInput => By.Name("Password");
        private By LoginButton => By.Id("login");
        private By StatusLabel => By.Id("loginstatus");

        public SampleAppPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void OpenPage()
        {
            var link = _wait.Until(ExpectedConditions.ElementToBeClickable(SampleAppLink));
            link.Click();
        }

        public void Login(string username, string password)
        {
            var userField = _wait.Until(ExpectedConditions.ElementIsVisible(UsernameInput));
            userField.Clear();
            userField.SendKeys(username);

            var passField = _driver.FindElement(PasswordInput);
            passField.Clear();
            passField.SendKeys(password);

            var loginBtn = _driver.FindElement(LoginButton);
            loginBtn.Click();
            Thread.Sleep(1500);
        }

        public string GetStatusMessage()
        {
            var label = _wait.Until(ExpectedConditions.ElementIsVisible(StatusLabel));
            return label.Text;
        }
    }
}
