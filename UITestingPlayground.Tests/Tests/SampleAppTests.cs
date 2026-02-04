using OpenQA.Selenium;
using UITestingPlayground.Tests.Core;
using UITestingPlayground.Tests.Pages;

namespace UITestingPlayground.Tests.TestSuites
{
    [TestFixture]
    public class SampleAppTests : BaseTest
    {
        [TestCase(TestName = "TC002_1 - Sample App - Verification of the sample app page")]
        public void SampleApp_PageVerification_Test()
        {
            var page = new SampleAppPage(Driver);
            page.OpenPage();

            Assert.That(page.GetStatusMessage(), Does.Contain("")); // ensure page loaded
            Assert.That(Driver.FindElement(By.Name("UserName")).Displayed, Is.True);
            Assert.That(Driver.FindElement(By.Name("Password")).Displayed, Is.True);
            Assert.That(Driver.FindElement(By.Id("login")).Displayed, Is.True);
        }

        [TestCase(TestName = "TC002_2 - Sample App - Verification of a successful login")]
        public void SampleApp_SuccessfulLogin_Test()
        {
            var page = new SampleAppPage(Driver);
            page.OpenPage();

            page.Login("admin", "pwd"); // valid login
            Assert.That(page.GetStatusMessage(), Does.Contain("Welcome"));
        }

        [TestCase(TestName = "TC002_3 - Sample App - Verification of an unsuccessful login")]
        public void SampleApp_UnsuccessfulLogin_Test()
        {
            var page = new SampleAppPage(Driver);
            page.OpenPage();

            page.Login("admin", "wrongpassword"); // invalid login
            Assert.That(page.GetStatusMessage(), Does.Contain("Invalid username/password"));
        }
    }
}
