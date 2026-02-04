using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;


namespace UITestingPlayground.Tests.Pages
{
    public class ClientSideDelayPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        // Locators
        private By ClientSideDelayLink => By.PartialLinkText("Client Side Delay");
        private By Button => By.Id("ajaxButton");
        private By Message => By.ClassName("bg-success");

        public ClientSideDelayPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public void OpenPage()
        {
            var link = _wait.Until(ExpectedConditions.ElementToBeClickable(ClientSideDelayLink));
            link.Click();
        }

        public void ClickButton()
        {
            var btn = _wait.Until(ExpectedConditions.ElementToBeClickable(Button));
            btn.Click();
            System.Threading.Thread.Sleep(500);
        }

        public string GetMessage()
        {
            var msg = _wait.Until(ExpectedConditions.ElementIsVisible(Message));
            return msg.Text;
        }
    }
}

