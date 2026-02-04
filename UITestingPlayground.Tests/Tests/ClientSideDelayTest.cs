using UITestingPlayground.Tests.Core;
using UITestingPlayground.Tests.Pages;

namespace UITestingPlayground.Tests.TestSuites
{
    [TestFixture]
    public class ClientSideDelayTests : BaseTest
    {
        [TestCase(TestName = "TC003_1 - Client Side Delay - Message Display")]
        public void ClientSideDelay_Test()
        {
            var home = new HomePage(Driver);
            var delayPage = home.ClickClientSideDelay();
            delayPage.ClickButton();

            Assert.That(delayPage.GetMessage(), Does.Contain("Data calculated"));
        }
    }
}
