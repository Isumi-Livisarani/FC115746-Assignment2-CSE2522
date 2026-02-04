using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;


namespace UITestingPlayground.Tests.Pages
{
    public class AlertsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        // Locators
        private By AlertsLink => By.PartialLinkText("Alerts");
        private By AlertButton => By.Id("alertButton");
        private By ConfirmButton => By.Id("confirmButton");
        private By PromptButton => By.Id("promptButton");

        public AlertsPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void OpenPage()
        {
            var link = _wait.Until(ExpectedConditions.ElementToBeClickable(AlertsLink));
            link.Click();
        }

        // Check visibility of buttons
        public bool IsAlertButtonDisplayed() => _driver.FindElement(AlertButton).Displayed;
        public bool IsConfirmButtonDisplayed() => _driver.FindElement(ConfirmButton).Displayed;
        public bool IsPromptButtonDisplayed() => _driver.FindElement(PromptButton).Displayed;

        // Trigger simple alert
        public string TriggerAlertAndGetText()
        {
            _driver.FindElement(AlertButton).Click();
            System.Threading.Thread.Sleep(1500); 
            var alert = WaitForAlert();
            string text = alert.Text!;
            alert.Accept();
            return text;
        }


        // Confirm alert
        public void ClickConfirmButton()
        {
            _driver.FindElement(ConfirmButton).Click();
            System.Threading.Thread.Sleep(1500);
        }

        // Prompt alert
        public void ClickPromptButton()
        {
            _driver.FindElement(PromptButton).Click();
            System.Threading.Thread.Sleep(1500);
        }

        // Alert helpers
        public IAlert WaitForAlert()
        {
            return _wait.Until(d =>
            {
                try { return d.SwitchTo().Alert(); }
                catch (NoAlertPresentException) { return null; }
            });
        }

        public string GetAlertText()
        {
            var alert = WaitForAlert();
            System.Threading.Thread.Sleep(1500);
            return alert.Text!;
            
        }

        public void AcceptAlert()
        {
            var alert = WaitForAlert();
            alert.Accept();
            System.Threading.Thread.Sleep(1500);
        }

        public void DismissAlert()
        {
            var alert = WaitForAlert();
            alert.Dismiss();
            System.Threading.Thread.Sleep(1500);
        }

        public void SendTextToAlert(string text)
        {
            var alert = WaitForAlert();
            alert.SendKeys(text);
            System.Threading.Thread.Sleep(1500);

        }
    }
}
