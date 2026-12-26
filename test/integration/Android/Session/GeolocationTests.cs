using Appium.Net.Integration.Tests.helpers;
using NUnit.Framework;
using OpenQA.Selenium.Appium.Android;

namespace Appium.Net.Integration.Tests.Android.Session.Geolocation
{
    [TestFixture]
    internal class GeolocationTests
    {
        private AndroidDriver _driver;

        [SetUp]
        public void BeforeAll()
        {
            var capabilities = Env.ServerIsRemote()
                ? Caps.GetAndroidUIAutomatorCaps(Apps.Get("androidApiDemos"))
                : Caps.GetAndroidUIAutomatorCaps(Apps.Get("androidApiDemos"));
            var serverUri = Env.ServerIsRemote() ? AppiumServers.RemoteServerUri : AppiumServers.LocalServiceUri;
            _driver = new AndroidDriver(serverUri, capabilities, Env.InitTimeoutSec);
            _driver.Manage().Timeouts().ImplicitWait = Env.ImplicitTimeoutSec;
        }

        [TearDown]
        public void AfterEach()
        {
            _driver?.Quit();
            if (!Env.ServerIsRemote())
            {
                AppiumServers.StopLocalService();
            }
        }

        [Test]
        public void GetLocationTest()
        {
            // Unstable against an emulator
            if (Env.IsCiEnvironment())
            {
                Assert.Ignore("Skipping GetLocationTest test in CI environment");
            }
            var location = _driver.GetGeolocation();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(location.ToDictionary(), Is.Not.Null);
                Assert.That(location.Altitude, Is.Not.EqualTo(0));
                Assert.That(location.Longitude, Is.Not.EqualTo(0));
                Assert.That(location.Latitude, Is.Not.EqualTo(0));
            }
        }

        [Test]
        public void SetLocationTest()
        {
            // Unstable against an emulator
            if (Env.IsCiEnvironment())
            {
                Assert.Ignore("Skipping SetLocationTest test in CI environment");
            }
            _driver.SetGeolocation(latitude: 10, longitude: 10, altitude: 10);
            var location = _driver.GetGeolocation();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(location.ToDictionary(), Is.Not.Null);
                Assert.That(location.Altitude, Is.Not.EqualTo(0));
                Assert.That(location.Longitude, Is.Not.EqualTo(0));
                Assert.That(location.Latitude, Is.Not.EqualTo(0));
            }
        }
    }
}
