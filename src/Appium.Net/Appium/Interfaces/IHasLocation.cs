/*
 * CHANGE LOG - keep only last 5 threads
 * 
 * on-line resources
 */
namespace OpenQA.Selenium.Appium.Interfaces
{
    /// <summary>
    /// Describes a contract by which you can get or set a GPS location on a mobile device.
    /// </summary>
    public interface IHasLocation
    {
        /// <summary>
        /// Gets or sets the GPS location of this mobile device.
        /// </summary>
        /// <remarks>
        /// Use ExecuteScript for the location commands supported by your driver.
        /// For Android (UiAutomator2), the getter returns device coordinates and altitude is optional when setting.
        /// <code>
        /// androidDriver.ExecuteScript("mobile: setGeolocation", new Dictionary&lt;string, object&gt;
        /// {
        ///     { "latitude", 37.422 }, { "longitude", -122.084 }
        /// });
        /// var location = androidDriver.ExecuteScript("mobile: getGeolocation");
        /// </code>
        /// For iOS (XCUITest 4.18+, iOS 16.4+, Xcode 14.3+), the getter returns only simulated
        /// coordinates, with null latitude and longitude if none are set. Reset the simulation
        /// during test cleanup; otherwise it persists until the device restarts.
        /// <code>
        /// try
        /// {
        ///     iosDriver.ExecuteScript("mobile: setSimulatedLocation", new Dictionary&lt;string, object&gt;
        ///     {
        ///         { "latitude", 37.422 }, { "longitude", -122.084 }
        ///     });
        ///     var simulatedLocation = iosDriver.ExecuteScript("mobile: getSimulatedLocation");
        /// }
        /// finally
        /// {
        ///     iosDriver.ExecuteScript("mobile: resetSimulatedLocation");
        /// }
        /// </code>
        /// See the <see href="https://appium.github.io/appium-uiautomator2-driver/latest/reference/execute-methods/#mobile-getgeolocation">UiAutomator2</see>
        /// and <see href="https://appium.github.io/appium-xcuitest-driver/latest/reference/execute-methods/#mobile-getsimulatedlocation">XCUITest</see> driver documentation.
        /// </remarks>
        [System.Obsolete("Location is deprecated. Use ExecuteScript with driver-specific mobile commands (see the Location API documentation).")]
        Location Location { get; set; }
    }
}
