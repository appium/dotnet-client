//Licensed under the Apache License, Version 2.0 (the "License");
//you may not use this file except in compliance with the License.
//See the NOTICE file distributed with this work for additional
//information regarding copyright ownership.
//You may obtain a copy of the License at
//
//   http://www.apache.org/licenses/LICENSE-2.0
//
//Unless required by applicable law or agreed to in writing, software
//distributed under the License is distributed on an "AS IS" BASIS,
//WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//See the License for the specific language governing permissions and
//limitations under the License.

using OpenQA.Selenium.Appium.Enums;
using OpenQA.Selenium.Appium.Interfaces;
using OpenQA.Selenium.Appium.Service;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Remote;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using OpenQA.Selenium.Appium.ImageComparison;

namespace OpenQA.Selenium.Appium
{
    public abstract class AppiumDriver : WebDriver,
        IHasSessionDetails,
        IHasLocation,
        IHidesKeyboard, IInteractsWithFiles, IFindsByFluentSelector<AppiumElement>,
        IInteractsWithApps, IRotatable, IContextAware, ICustomDriverCommandExecutor
    {
        private const string NativeApp = "NATIVE_APP";

        /// <summary>
        /// The default command timeout for HTTP requests in a AppiumDriver instance.
        /// </summary>
        protected static new readonly TimeSpan DefaultCommandTimeout = TimeSpan.FromSeconds(600.0);

        #region Constructors

        public AppiumDriver(ICommandExecutor commandExecutor, ICapabilities appiumOptions)
            : base(commandExecutor, appiumOptions)
        {
            AppiumCommand.Merge(commandExecutor);
            ElementFactory = CreateElementFactory();
        }

        public AppiumDriver(ICapabilities appiumOptions)
            : this(AppiumLocalService.BuildDefaultService(), appiumOptions)
        {
        }

        public AppiumDriver(ICapabilities appiumOptions, TimeSpan commandTimeout)
            : this(AppiumLocalService.BuildDefaultService(), appiumOptions, commandTimeout)
        {
        }

        public AppiumDriver(AppiumServiceBuilder builder, ICapabilities appiumOptions)
            : this(builder.Build(), appiumOptions)
        {
        }

        public AppiumDriver(AppiumServiceBuilder builder, ICapabilities appiumOptions, TimeSpan commandTimeout)
            : this(builder.Build(), appiumOptions, commandTimeout)
        {
        }

        public AppiumDriver(Uri remoteAddress, ICapabilities appiumOptions)
            : this(remoteAddress, appiumOptions, DefaultCommandTimeout)
        {
        }

        public AppiumDriver(AppiumLocalService service, ICapabilities appiumOptions)
            : this(service, appiumOptions, DefaultCommandTimeout)
        {
        }

        public AppiumDriver(Uri remoteAddress, ICapabilities appiumOptions, TimeSpan commandTimeout)
            : this(remoteAddress, appiumOptions, commandTimeout, AppiumClientConfig.DefaultConfig())
        {
        }

        public AppiumDriver(AppiumLocalService service, ICapabilities appiumOptions, TimeSpan commandTimeout)
            : this(service, appiumOptions, commandTimeout, AppiumClientConfig.DefaultConfig())
        {
        }


        public AppiumDriver(Uri remoteAddress, ICapabilities appiumOptions, AppiumClientConfig clientConfig)
            : this(new AppiumCommandExecutor(remoteAddress, DefaultCommandTimeout, clientConfig), appiumOptions)
        {
        }

        public AppiumDriver(AppiumLocalService service, ICapabilities appiumOptions, AppiumClientConfig clientConfig)
            : this(new AppiumCommandExecutor(service, DefaultCommandTimeout, clientConfig), appiumOptions)
        {
        }

        public AppiumDriver(Uri remoteAddress, ICapabilities appiumOptions, TimeSpan commandTimeout, AppiumClientConfig clientConfig)
            : this(new AppiumCommandExecutor(remoteAddress, commandTimeout, clientConfig), appiumOptions)
        {
        }

        public AppiumDriver(AppiumLocalService service, ICapabilities appiumOptions, TimeSpan commandTimeout, AppiumClientConfig clientConfig)
            : this(new AppiumCommandExecutor(service, commandTimeout, clientConfig), appiumOptions)
        {
        }

        #endregion Constructors        

        #region Public Methods

        protected override Response Execute(string driverCommandToExecute, Dictionary<string, object> parameters) =>
            base.Execute(driverCommandToExecute, parameters);

        Response IExecuteMethod.Execute(string commandName, Dictionary<string, object> parameters) =>
            base.Execute(commandName, parameters);


        #region Generic FindMethods

        public new AppiumElement FindElement(By by) =>
            (AppiumElement)base.FindElement(by);

        public new ReadOnlyCollection<AppiumElement> FindElements(By by) =>
            ConvertToExtendedWebElementCollection<AppiumElement>(base.FindElements(by));

        public new AppiumElement FindElement(string by, string value) => (AppiumElement)base.FindElement(by, value);

        public new IReadOnlyCollection<AppiumElement> FindElements(string selector, string value) =>
            ConvertToExtendedWebElementCollection<AppiumElement>(base.FindElements(selector, value));
        #endregion Generic FindMethods

        Response IExecuteMethod.Execute(string driverCommand) => Execute(driverCommand, null);

        #region MJsonMethod Members

        /// <summary>Install an app on the device.</summary>
        /// <param name="appPath">Full path to the app (.apk or .ipa) on the local filesystem.</param>
        public void InstallApp(string appPath) =>
            Execute(AppiumDriverCommand.InstallApp, AppiumCommandExecutionHelper.PrepareArgument("appPath", appPath));

        /// <summary> Remove an app from the device. </summary>
        /// <param name="appId"> The bundle identifier of the app (e.g., com.example.myapp). </param>
        public void RemoveApp(string appId) =>
            Execute(AppiumDriverCommand.RemoveApp, AppiumCommandExecutionHelper.PrepareArgument("appId", appId));

        /// <summary> Launch an app on the device. </summary>
        /// <param name="appId"> The bundle identifier of the app (e.g., com.example.myapp). </param>
        public void ActivateApp(string appId) =>
            Execute(AppiumDriverCommand.ActivateApp, AppiumCommandExecutionHelper.PrepareArgument("appId", appId));

        /// <summary> Launch an app on the device with a timeout. </summary>
        /// <param name="appId"> The bundle identifier of the app (e.g., com.example.myapp). </param>
        /// <param name="timeout">The timeout to wait for the app to launch.</param>
        public void ActivateApp(string appId, TimeSpan timeout) =>
            Execute(AppiumDriverCommand.ActivateApp,
                    AppiumCommandExecutionHelper.PrepareArguments(new string[] { "appId", "options" },
                        new object[]
                            {appId, new Dictionary<string, object>() {{"timeout", (long) timeout.TotalMilliseconds}}}));

        /// <summary> Register a custom command in the command executor. </summary>
        /// <param name="commandName"> The name of the command to register. </param>
        /// <param name="method"> The HTTP method of the command to register. </param>
        /// <param name="resourcePath">The resource path of the command to register.</param>
        public void RegisterCustomDriverCommand(string commandName, string method, string resourcePath)
        {
            if (this.CommandExecutor is HttpCommandExecutor httpExecutor)
            {
                httpExecutor.TryAddCommand(commandName, new HttpCommandInfo(method, resourcePath));
            }
            else if (this.CommandExecutor is AppiumCommandExecutor appiumExecutor)
            {
                appiumExecutor.TryAddCommand(commandName, new HttpCommandInfo(method, resourcePath));
            }
            else
            {
                throw new NotSupportedException("Custom commands can only be registered with HttpCommandExecutor or AppiumCommandExecutor.");
            }
        }
        
        /// <summary> Execute a custom command in the command executor. </summary>
        /// <param name="commandName"> The name of the command to execute. </param>
        /// <param name="parameters"> The parameters of the command to execute. </param>
        public new object ExecuteCustomDriverCommand(string commandName, Dictionary<string, object> parameters = null)
        {
            var response = Execute(commandName, parameters);
            return response?.Value;
        }

        public bool TerminateApp(string appId) =>
            Convert.ToBoolean(Execute(AppiumDriverCommand.TerminateApp,
                AppiumCommandExecutionHelper.PrepareArgument("appId", appId)).Value.ToString());

        public bool TerminateApp(string appId, TimeSpan timeout) =>
            Convert.ToBoolean(Execute(AppiumDriverCommand.TerminateApp,
                    AppiumCommandExecutionHelper.PrepareArguments(new string[] { "appId", "options" },
                        new object[]
                            {appId, new Dictionary<string, object>() {{"timeout", (long) timeout.TotalMilliseconds}}}))
                .Value.ToString());

        public bool IsAppInstalled(string bundleId) =>
            Convert.ToBoolean(Execute(AppiumDriverCommand.IsAppInstalled,
                AppiumCommandExecutionHelper.PrepareArgument("bundleId", bundleId)).Value.ToString());

        public byte[] PullFile(string pathOnDevice) =>
            Convert.FromBase64String(Execute(AppiumDriverCommand.PullFile,
                AppiumCommandExecutionHelper.PrepareArgument("path", pathOnDevice)).Value.ToString());

        public virtual byte[] PullFolder(string remotePath) =>
            Convert.FromBase64String(Execute(AppiumDriverCommand.PullFolder,
                AppiumCommandExecutionHelper.PrepareArgument("path", remotePath)).Value.ToString());

        public void PushFile(string pathOnDevice, string stringData) => AppiumCommandExecutionHelper.PushFile(this,
            pathOnDevice, Convert.FromBase64String(Convert.ToBase64String(Encoding.UTF8.GetBytes(stringData))));

        public void PushFile(string pathOnDevice, byte[] base64Data) =>
            AppiumCommandExecutionHelper.PushFile(this, pathOnDevice, base64Data);

        public void PushFile(string pathOnDevice, FileInfo file) =>
            AppiumCommandExecutionHelper.PushFile(this, pathOnDevice, file);

        public void FingerPrint(int fingerprintId) =>
            AppiumCommandExecutionHelper.FingerPrint(this, fingerprintId);

        public void BackgroundApp()
        {
            BackgroundApp(TimeSpan.FromSeconds(-1));
        }

        public void BackgroundApp(TimeSpan timeSpan)
        {
            Execute(DriverCommand.ExecuteScript, new Dictionary<string, object>
            {
                ["script"] = "mobile:backgroundApp",
                ["args"] = new object[] {
                    new Dictionary<string, object> {
                        ["seconds"] = timeSpan.TotalSeconds
                    }
                }
            });
        }

        /// <summary>
        /// Get all defined Strings from an app for the specified language and
        /// strings filename
        /// </summary>
        /// <returns>a dictionary with localized strings defined in the app.</returns>
        /// <param name="language">strings language code (optional)</param>
        /// <param name="stringFile">strings filename (optional)</param>
        public Dictionary<string, object> GetAppStringDictionary(string language = null, string stringFile = null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            if (language != null)
            {
                parameters.Add("language", language);
            }

            if (stringFile != null)
            {
                parameters.Add("stringFile", stringFile);
            }

            return Execute(DriverCommand.ExecuteScript, new Dictionary<string, object>
            {
                ["script"] = "mobile:getAppStrings",
                ["args"] = parameters.Count == 0 ? Array.Empty<object>() : new object[] { parameters }
            }).Value as Dictionary<string, object>;
        }

        /// <summary>
        /// Hides the device keyboard.
        /// </summary>
        public void HideKeyboard()
            => AppiumCommandExecutionHelper.HideKeyboard(this, null);

        /// <summary>
        /// Hides the device keyboard.
        /// </summary>
        /// <param name="key">The button pressed by the mobile driver to attempt hiding the keyboard.</param>
        public void HideKeyboard(string key)
            => AppiumCommandExecutionHelper.HideKeyboard(executeMethod: this, key: key);

        /// <summary>
        /// Whether or not the soft keyboard is shown.
        /// </summary>
        /// <returns>True if the keyboard is shown. (boolean)</returns>
        public bool IsKeyboardShown()
            => AppiumCommandExecutionHelper.IsKeyboardShown(executeMethod: this);

        /// <summary>
        /// GPS Location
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
        [Obsolete("Location is deprecated. Use ExecuteScript with driver-specific mobile commands (see the Location API documentation).")]
        public Location Location
        {
            get
            {
                var commandResponse = ((IExecuteMethod)this).Execute(AppiumDriverCommand.GetLocation);
                var location = new Location();
                if (commandResponse.Value is Dictionary<string, object> locationValues)
                {
                    if (locationValues.TryGetValue("altitude", out var altitude))
                    {
                        location.Altitude = TryConvertToDouble(altitude);
                    }
                    if (locationValues.TryGetValue("latitude", out var latitude))
                    {
                        location.Latitude = TryConvertToDouble(latitude);
                    }
                    if (locationValues.TryGetValue("longitude", out var longitude))
                    {
                        location.Longitude = TryConvertToDouble(longitude);
                    }
                }
                return location;
            }
            set
            {
                var location = value ?? new Location();
                Execute(AppiumDriverCommand.SetLocation, location.ToDictionary());
            }
        }

        private static double TryConvertToDouble(object value)
        {
            if (value == null) return 0.0;
            try
            {
                return Convert.ToDouble(value, CultureInfo.InvariantCulture);
            }
            catch (Exception e) when (e is FormatException || e is InvalidCastException || e is OverflowException)
            {
                return 0.0;
            }
        }

        #endregion MJsonMethod Members

        #region Context

        public virtual string Context
        {
            get
            {
                var commandResponse = ((IExecuteMethod)this).Execute(AppiumDriverCommand.GetContext);
                return commandResponse.Value as string;
            }
            set
            {
                var parameters = AppiumCommandExecutionHelper.PrepareArgument("name", value);
                Execute(AppiumDriverCommand.SetContext, parameters);
            }
        }

        public virtual ReadOnlyCollection<string> Contexts
        {
            get
            {
                var commandResponse = ((IExecuteMethod)this).Execute(AppiumDriverCommand.Contexts);
                var objects = commandResponse.Value as object[];

                if (objects == null || objects.Length == 0)
                {
                    return Array.AsReadOnly(Array.Empty<string>());
                }

                return Array.AsReadOnly(Array.ConvertAll(objects, o => o.ToString()));
            }
        }

        #endregion Context

        #region Orientation

        public ScreenOrientation Orientation
        {
            get
            {
                var commandResponse = ((IExecuteMethod)this).Execute(AppiumDriverCommand.GetOrientation);
                return (commandResponse.Value as string).ConvertToScreenOrientation();
            }
            set
            {
                var parameters =
                    AppiumCommandExecutionHelper.PrepareArgument("orientation", value.JSONWireProtocolString());
                Execute(AppiumDriverCommand.SetOrientation, parameters);
            }
        }

        #endregion Orientation

        #region Input Method (IME)

        /// <summary>
        /// Get a list of IME engines available on the device
        /// </summary>
        /// <returns>List of available </returns>
        public List<string> GetIMEAvailableEngines()
        {
            var commandResponse = ((IExecuteMethod)this).Execute(AppiumDriverCommand.GetAvailableEngines);
            var objectArr = commandResponse.Value as object[];

            if (objectArr == null)
            {
                return new List<string>();
            }

            var engines = new List<string>(objectArr.Length);
            foreach (var val in objectArr)
            {
                engines.Add(val.ToString());
            }

            return engines;
        }

        /// <summary>
        /// Get the currently active IME Engine on the device
        /// </summary>
        /// <returns>Active IME Engine</returns>
        public string GetIMEActiveEngine() =>
            ((IExecuteMethod)this).Execute(AppiumDriverCommand.GetActiveEngine).Value as string;

        /// <summary>
        /// Is the IME active on the device (NOTE: on Android, this is always true)
        /// </summary>
        /// <returns>true if IME is active, false otherwise</returns>
        public bool IsIMEActive() =>
            (bool)(((IExecuteMethod)this).Execute(AppiumDriverCommand.IsIMEActive).Value);

        /// <summary>
        /// Activate the given IME on Device
        /// </summary>
        /// <param name="imeEngine">IME to activate</param>
        public void ActivateIMEEngine(string imeEngine) =>
            Execute(AppiumDriverCommand.ActivateEngine,
                AppiumCommandExecutionHelper.PrepareArgument("engine", imeEngine));

        /// <summary>
        /// Deactivate the currently Active IME Engine on device
        /// </summary>
        public void DeactiveIMEEngine() =>
            ((IExecuteMethod)this).Execute(AppiumDriverCommand.DeactivateEngine);

        #endregion Input Method (IME)

        #region W3C Actions

        // Replace or hide the original RemoteWebElement.PerformActions base method so that it does not require
        // AppiumDriver to be fully compliant with W3CWireProtocol specification to execute W3C actions command.
        public new void PerformActions(IList<ActionSequence> actionSequenceList)
        {
            if (actionSequenceList == null)
            {
                throw new ArgumentNullException("actionSequenceList", "List of action sequences must not be null");
            }

            List<object> objectList = new List<object>();
            foreach (ActionSequence sequence in actionSequenceList)
            {
                objectList.Add(sequence.ToDictionary());
            }

            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters["actions"] = objectList;
            this.Execute(DriverCommand.Actions, parameters);
        }

        #endregion W3C Actions

        #region Device Time

        /// <summary>
        /// Gets device date and time for both iOS(Supports only real device) and Android devices
        /// </summary>
        /// <returns>A string which consists of date and time</returns>
        public string DeviceTime
        {
            get
            {
                return Execute(DriverCommand.ExecuteScript, new Dictionary<string, object>
                {
                    ["script"] = "mobile:getDeviceTime",
                    ["args"] = new object[] {}
                }).Value.ToString();
            }
        }

        #endregion Device Time

        #region Session Data

        private const string AppiumCapabilityPrefix = "appium:";
        private const string EventTimingsCapability = "eventTimings";
        private const string EventsSessionDetail = "events";

        private bool _legacySessionEndpointUnsupported;

        /// <summary>
        /// Gets the details of the current session as reported by the server.
        /// Uses the legacy <c>GET /session/:sessionId</c> endpoint where the server still has it, because drivers
        /// such as UiAutomator2 add live device data to that response (for example <c>lastScrollData</c>).
        /// Falls back to <c>GET /session/:sessionId/appium/capabilities</c> on servers that removed it (Appium 4).
        /// </summary>
        public IDictionary<string, object> SessionDetails
        {
            get
            {
                var session = GetServerSessionCapabilities() ?? new Dictionary<string, object>();
                return new ReadOnlyDictionary<string, object>(session.Where(entry =>
                {
                    var key = entry.Key;
                    var value = entry.Value;
                    return !string.IsNullOrEmpty(key) &&
                           value != null && !string.IsNullOrEmpty(Convert.ToString(value));
                }).ToDictionary(entry => entry.Key, entry => entry.Value));
            }
        }

        public object GetSessionDetail(string detail)
        {
            var details = SessionDetails;
            return details.ContainsKey(detail) ? details[detail] : null;
        }

        public string PlatformName => GetSessionCapability(MobileCapabilityType.PlatformName)
                                      ?? GetSessionCapability(CapabilityType.Platform);

        public string AutomationName => GetSessionCapability(MobileCapabilityType.AutomationName);

        public bool IsBrowser => GetSessionCapability(MobileCapabilityType.BrowserName) != null
                                 && Context.IndexOf(NativeApp, StringComparison.OrdinalIgnoreCase) < 0;

        private IDictionary<string, object> GetServerSessionCapabilities()
        {
            if (!_legacySessionEndpointUnsupported)
            {
                try
                {
                    return ((IExecuteMethod)this).Execute(AppiumDriverCommand.GetSession).Value
                        as IDictionary<string, object>;
                }
                catch (Exception e) when (e is NotImplementedException || e is UnknownMethodException)
                {
                    // Appium 4 removed GET /session/:sessionId. The server answers with "unknown method"
                    // (the URL still matches DELETE), which Selenium maps to UnknownMethodException;
                    // "unknown command" maps to NotImplementedException. Remember it so later calls
                    // go straight to /appium/capabilities.
                    _legacySessionEndpointUnsupported = true;
                }
            }

            var response = ((IExecuteMethod)this).Execute(AppiumDriverCommand.GetAppiumSessionCapabilities).Value
                as IDictionary<string, object>;
            var capabilities = response != null && response.TryGetValue("capabilities", out var value)
                ? value as IDictionary<string, object>
                : null;
            if (capabilities == null || !IsEventTimingsEnabled(capabilities))
            {
                return capabilities;
            }

            // The legacy endpoint also returned the event history when eventTimings was enabled.
            // /appium/capabilities does not, so add it from /appium/events to keep "events" available.
            return new Dictionary<string, object>(capabilities)
            {
                [EventsSessionDetail] = GetEvents()
            };
        }

        private static bool IsEventTimingsEnabled(IDictionary<string, object> capabilities)
        {
            foreach (var key in new[] { EventTimingsCapability, AppiumCapabilityPrefix + EventTimingsCapability })
            {
                if (capabilities.TryGetValue(key, out var value) && value != null &&
                    bool.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out var enabled) && enabled)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Reads a capability returned by the server when the session was created.
        /// Appium may report vendor capabilities with or without the "appium:" prefix,
        /// so both forms are checked.
        /// </summary>
        private string GetSessionCapability(string name)
        {
            var capabilities = Capabilities;
            if (capabilities == null)
            {
                return null;
            }

            var bareName = name.StartsWith(AppiumCapabilityPrefix, StringComparison.Ordinal)
                ? name.Substring(AppiumCapabilityPrefix.Length)
                : name;

            foreach (var key in new[] { bareName, AppiumCapabilityPrefix + bareName })
            {
                var value = Convert.ToString(capabilities.GetCapability(key), CultureInfo.InvariantCulture);
                if (!string.IsNullOrEmpty(value))
                {
                    return value;
                }
            }

            return null;
        }

        #endregion Session Data

        #region Recording Screen

        public virtual string StartRecordingScreen() =>
            ((IExecuteMethod)this).Execute(AppiumDriverCommand.StartRecordingScreen).Value?.ToString();

        public virtual string StartRecordingScreen(IScreenRecordingOptions options)
        {
            var parameters = AppiumCommandExecutionHelper.PrepareArgument("options", options.GetParameters());
            return Execute(AppiumDriverCommand.StartRecordingScreen, parameters).Value?.ToString();
        }

        public virtual string StopRecordingScreen() =>
            ((IExecuteMethod)this).Execute(AppiumDriverCommand.StopRecordingScreen).Value?.ToString();

        public virtual string StopRecordingScreen(IScreenRecordingOptions options)
        {
            var parameters = AppiumCommandExecutionHelper.PrepareArgument("options", options.GetParameters());
            return Execute(AppiumDriverCommand.StopRecordingScreen, parameters).Value?.ToString();
        }

        #endregion Recording Screen

        #region Compare Images

        /// <summary>
        /// Performs images matching by features. Read
        /// https://docs.opencv.org/3.0-beta/doc/py_tutorials/py_feature2d/py_matcher/py_matcher.html
        /// for more details on this topic.
        /// </summary>
        /// <param name="base64Image1">base64-encoded representation of the first image</param>
        /// <param name="base64Image2">base64-encoded representation of the second image</param>
        /// <param name="options">comparison options</param>
        /// <returns>The matching result. The configuration of fields in the result depends on comparison options</returns>
        public FeaturesMatchingResult MatchImageFeatures(string base64Image1, string base64Image2,
            FeaturesMatchingOptions options = null)
        {
            var parameters = new Dictionary<string, object>
            {
                {"mode", ComparisonMode.MatchFeatures},
                {"firstImage", base64Image1},
                {"secondImage", base64Image2}
            };

            if (options != null)
            {
                parameters.Add("options", options.GetParameters());
            }

            var result = Execute(AppiumDriverCommand.CompareImages, parameters);
            return new FeaturesMatchingResult(result.Value as Dictionary<string, object>);
        }

        /// <summary>
        /// Performs images matching by template to find possible occurrence of
        /// the partial image in the full image with default options. Read
        /// https://docs.opencv.org/2.4/doc/tutorials/imgproc/histograms/template_matching/template_matching.html
        /// for more details on this topic.
        /// </summary>
        /// <param name="fullImage">base64-encoded representation of the full image</param>
        /// <param name="partialImage">base64-encoded representation of the partial image</param>
        /// <param name="options">comparison options</param>
        /// <returns>The matching result. The configuration of fields in the result depends on comparison options.</returns>
        public OccurenceMatchingResult FindImageOccurence(string fullImage, string partialImage,
            OccurenceMatchingOptions options = null)
        {
            var parameters = new Dictionary<string, object>
            {
                {"mode", ComparisonMode.MatchTemplate},
                {"firstImage", fullImage},
                {"secondImage", partialImage}
            };

            if (options != null)
            {
                parameters.Add("options", options.GetParameters());
            }

            var result = Execute(AppiumDriverCommand.CompareImages, parameters);
            return new OccurenceMatchingResult(result.Value as Dictionary<string, object>);
        }

        /// <summary>
        /// Performs images matching to calculate the similarity score between them.
        /// The flow there is similar to the one used in
        /// <see cref="FindImageOccurence(string, string, OccurenceMatchingOptions)"/>
        /// but it is mandatory that both images are of equal size.
        /// </summary>
        /// <param name="base64Image1">base64-encoded representation of the first image</param>
        /// <param name="base64Image2">base64-encoded representation of the second image</param>
        /// <param name="options">comparison options</param>
        /// <returns>Matching result. The configuration of fields in the result depends on comparison options.</returns>
        public SimilarityMatchingResult GetImagesSimilarity(string base64Image1, string base64Image2,
            SimilarityMatchingOptions options = null)
        {
            var parameters = new Dictionary<string, object>()
            {
                {"mode", ComparisonMode.GetSimilarity},
                {"firstImage", base64Image1},
                {"secondImage", base64Image2},
            };

            if (options != null)
            {
                parameters.Add("options", options.GetParameters());
            }

            var result = Execute(AppiumDriverCommand.CompareImages, parameters);
            return new SimilarityMatchingResult(result.Value as Dictionary<string, object>);
        }

        #endregion Compare Images

        #region Event logs

        /// <summary>
        /// Retrieves events information from the current session.
        /// See https://appium.io/docs/en/latest/guides/event-timing/ also.
        /// </summary>
        /// <param name="type">key name to filter with. It can be empty, string or an array of keys. </param>
        /// <returns>A dictionary of events timing information containing the following entries</returns>
        public Dictionary<string, object> GetEvents(string type)
        {
            return this.GetEvents([type]);
        }

        public Dictionary<string, object> GetEvents(string[] type = null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            if (type != null)
            {
                parameters.Add("type", type);
            }
            return (Dictionary<string, object>)Execute(AppiumDriverCommand.GetEvents, parameters).Value;
        }

        /// <summary>
        /// Log a custom event on the Appium server.
        /// See https://appium.io/docs/en/latest/guides/event-timing/ also.
        /// </summary>
        /// <param name="vendorName">The vendor to log. </param>
        /// <param name="eventName">The event to log. </param>
        public void LogEvent(string vendorName, string eventName)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "vendor", vendorName },
                { "event", eventName }
            };
            Execute(AppiumDriverCommand.LogEvent, parameters);
        }

        #endregion Event logs

        #endregion Public Methods

        #region Support methods

        protected WebElementFactory CreateElementFactory() => new AppiumElementFactory(this);

        internal static ICapabilities SetPlatformToCapabilities(DriverOptions dc, string desiredPlatform)
        {
            dc.PlatformName = desiredPlatform;
            return dc.ToCapabilities();
        }

        internal static ReadOnlyCollection<T> ConvertToExtendedWebElementCollection<T>(IEnumerable collection)
            where T : IWebElement
        {
            return collection.Cast<T>().ToList().AsReadOnly();
        }

        #endregion
    }
}