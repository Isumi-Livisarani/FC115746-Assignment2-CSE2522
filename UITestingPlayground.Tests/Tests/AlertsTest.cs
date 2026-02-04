using UITestingPlayground.Tests.Core;
using UITestingPlayground.Tests.Pages;

namespace UITestingPlayground.Tests.TestSuites
{
    [TestFixture]
    public class AlertsTests : BaseTest
    {
        // Order
        [TestCase(TestName = "TC004_1 - Alerts - Verification of the Alerts page")]
        [Order(1)]
        public void Alerts_PageVerification_Test()
        {
            var home = new HomePage(Driver);
            var alertsPage = home.ClickAlerts();

            Assert.That(alertsPage.IsAlertButtonDisplayed(), Is.True);
            Assert.That(alertsPage.IsConfirmButtonDisplayed(), Is.True);
            Assert.That(alertsPage.IsPromptButtonDisplayed(), Is.True);
        }

        [TestCase(TestName = "TC004_2 - Alerts - Verification of the Alert text")]
        [Order(2)]
        public void Alerts_AlertText_Test()
        {
            var alertsPage = new AlertsPage(Driver);
            alertsPage.OpenPage();

            string alertText = alertsPage.TriggerAlertAndGetText();
            Assert.That(alertText, Is.EqualTo("Today is a working day.\r\nOr less likely a holiday."));
        }

        [TestCase(TestName = "TC004_3 - Alerts - Verification of the Confirm alert")]
        [Order(3)]
        public void Alerts_ConfirmAlert_Test()
        {
            var alertsPage = new AlertsPage(Driver);
            alertsPage.OpenPage();

            // Accept scenario
            alertsPage.ClickConfirmButton();
            string confirmText = alertsPage.GetAlertText();
            Assert.That(confirmText, Is.EqualTo("Today is Friday.\r\nDo you agree?"));
            alertsPage.AcceptAlert();

            string secondAlertText = alertsPage.GetAlertText();
            Assert.That(secondAlertText, Is.EqualTo("Yes"));
            alertsPage.AcceptAlert();

            // Dismiss scenario
            alertsPage.ClickConfirmButton();
            string confirmText2 = alertsPage.GetAlertText();
            Assert.That(confirmText2, Is.EqualTo("Today is Friday.\r\nDo you agree?"));
            alertsPage.DismissAlert();

            string thirdAlertText = alertsPage.GetAlertText();
            Assert.That(thirdAlertText, Is.EqualTo("No"));
            alertsPage.AcceptAlert();
        }

        [TestCase(TestName = "TC004_4 - Alerts - Verification of the Prompt alert")]
        [Order(4)]
        public void Alerts_PromptAlert_Test()
        {
            var alertsPage = new AlertsPage(Driver);
            alertsPage.OpenPage();

            // Enter text scenario
            string testInput = "TestValue";
            alertsPage.ClickPromptButton();
            alertsPage.SendTextToAlert(testInput);
            alertsPage.AcceptAlert();

            string alertText = alertsPage.GetAlertText();
            Assert.That(alertText, Is.EqualTo($"User value: {testInput}"));
            alertsPage.AcceptAlert();

            // Dismiss scenario
            alertsPage.ClickPromptButton();
            alertsPage.DismissAlert();

            string alertText2 = alertsPage.GetAlertText();
            Assert.That(alertText2, Is.EqualTo("User value: no answer"));
            alertsPage.AcceptAlert();
        }
    }
}