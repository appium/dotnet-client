# appium-dotnet-client

[![Nuget (with prereleases)](https://img.shields.io/nuget/vpre/Appium.WebDriver)](https://www.nuget.org/packages/Appium.WebDriver/absoluteLatest)
[![Build and deploy NuGet package](https://github.com/appium/dotnet-client/actions/workflows/release-nuget.yml/badge.svg)](https://github.com/appium/dotnet-client/actions/workflows/release-nuget.yml)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Appium.Webdriver.svg)](https://www.nuget.org/packages/Appium.Webdriver)

----

[![Functional Tests](https://github.com/appium/dotnet-client/actions/workflows/functional-test.yml/badge.svg)](https://github.com/appium/dotnet-client/actions/workflows/functional-test.yml)
[![Unit Tests](https://github.com/appium/dotnet-client/actions/workflows/unit-test.yml/badge.svg)](https://github.com/appium/dotnet-client/actions/workflows/unit-test.yml)

----

[![Help Wanted](https://img.shields.io/github/issues-raw/appium/dotnet-client/HelpWanted?style=plastic&logo=github&logoColor=blue&label=Help%20Wanted%20issues&color=red
)](https://github.com/appium/dotnet-client/issues?q=is%3Aopen+is%3Aissue+label%3AHelpWanted)

[![License](https://img.shields.io/badge/License-Apache_2.0-lightblue.svg)](https://opensource.org/licenses/Apache-2.0)

This driver is an extension of the [Selenium](http://docs.seleniumhq.org/) C# client. It has
all the functionalities of the regular driver, but add Appium-specific methods on top of this.

## Compatibility Matrix

The Appium .NET Client depends on [Selenium .NET binding](https://www.nuget.org/packages/Selenium.WebDriver), thus the Selenium .NET binding update might affect the Appium .NET Client behavior.
For example, some changes in the Selenium binding could break the Appium client.

|Appium .NET Client| Selenium Binding	| .NET Version |
|----|----|----|
|`9.1.0` |`4.50.0` |.NET Standard 2.0 |
|`9.0.0` |`4.46.0` |.NET Standard 2.0 |
|`8.3.0` |`4.44.0` |.NET Standard 2.0 |
|`8.2.0` |`4.36.0` |.NET Standard 2.0 |
|`7.2.0` |`4.29.0` |.NET Standard 2.0 |
|`7.1.0` |`4.28.0` |.NET Standard 2.0 |
|`7.0.0` |`4.27.0` |.NET Standard 2.0 |
|`6.0.1` |`4.26.1` |.NET Standard 2.0 |
|`6.0.0` |`4.25.0` |.NET Standard 2.0 |
|`5.2.0` |`4.24.0` |.NET 6.0, .NET Framework 4.8 |
|`5.1.0` |`4.23.0` |.NET 6.0, .NET Framework 4.8 |
|`5.0.0` |`4.0.0` - `4.22.0` | .NET 6.0, .NET Framework 4.8 |

> [!Note]
> We only raise the minimum required Selenium.WebDriver version when a newer Selenium release introduces changes that require updates in the Appium .NET Client.
> If you need deterministic builds, we recommend pinning the Selenium.WebDriver version in your own project.


## v9

Starting with `9.0.0`, the `Appium.Net` assembly shipped by the `Appium.WebDriver` package is strong-name signed with public key token `8b7475dcfe6734d4`, so it can be referenced by strongly-signed .NET assemblies. This aligns with [Selenium 4.44.0](https://github.com/SeleniumHQ/selenium/releases/tag/selenium-4.44.0), which introduced the same change to its own .NET client. See [#1066](https://github.com/appium/dotnet-client/issues/1066) and [#1118](https://github.com/appium/dotnet-client/pull/1118) for background.

> [!IMPORTANT]
> Strong naming changes the assembly identity from the previously unsigned `Appium.Net` assembly. Consumers compiled against an unsigned release, especially .NET Framework applications, should rebuild after upgrading to `9.0.0`.
> The signing key is intentionally public — it provides a stable assembly identity, not a trust or tamper-evidence guarantee.

## v8
To keep compatibility with Appium v3, most deprecated endpoint method calls have been replaced with compatible [extension command](https://appium.io/docs/en/latest/guides/execute-methods/) with [this PR](https://github.com/appium/dotnet-client/pull/939). Old drivers which still haven't implemented extension commands might not have proper implementation. Then, you will need to update Appium driver versions first.

| Removed Method | Note |
|---------------------------|------|
| `ToggleAirplaneMode()`    | Change with `airplaneMode` parameter in [mobile:setConnectivity](https://appium.github.io/appium-uiautomator2-driver/latest/reference/execute-methods/#mobile-setconnectivity) |
| `ToggleData()`            | Change with `data` parameter in [mobile:setConnectivity](https://appium.github.io/appium-uiautomator2-driver/latest/reference/execute-methods/#mobile-setconnectivity) |
| `ToggleWifi()`            | Change with `wifi` parameter in [mobile:setConnectivity](https://appium.github.io/appium-uiautomator2-driver/latest/reference/execute-methods/#mobile-setconnectivity) |
| `SetConnectionType()`     | Change connection type with [mobile:setConnectivity](https://appium.github.io/appium-uiautomator2-driver/latest/reference/execute-methods/#mobile-setconnectivity) |
| `GetConnectionType()`     | Get connection state with [mobile:getConnectivity](https://appium.github.io/appium-uiautomator2-driver/latest/reference/execute-methods/#mobile-getconnectivity) |
| `EndTestCoverage()`       | Already deprecated. |
| `StartActivityWithIntent()`, `StartActivity()` | Use [mobile:startActivity](https://appium.github.io/appium-uiautomator2-driver/latest/reference/execute-methods/#mobile-startactivity) to start an expected activity |

- Removed `strategy` argument in `HideKeyboard` because the argument was only for outdated [old ios driver](https://github.com/appium-boneyard/appium-ios-driver)

## v5

### Appium server compatibility for v5.x

> [!IMPORTANT]
> In case you are using the latest beta client v5.x please be aware you will either have to upgrade your appium server to 2.x or add the base-path argument:
> `appium --base-path=/wd/hub`, due to a breaking change on the default server base path. <br/>
> Regardless, moving to appium 2.x is highly recommended since appium 1.x is no longer maintained. <br/>
> For more details about how to migrate to 2.x, see the following link : [appium 2.x migrating](https://appium.github.io/appium/docs/en/2.0/guides/migrating-1-to-2/)

#### Additional Information
W3C Actions: https://www.selenium.dev/documentation/webdriver/actions_api  <br/>
App management: Please read [issue #15807](https://github.com/appium/appium/issues/15807) for more details

### Migration Guide to W3C actions
```csharp
  using OpenQA.Selenium.Interactions;

  var touch = new PointerInputDevice(PointerKind.Touch, "finger");
  var sequence = new ActionSequence(touch);
  var move = touch.CreatePointerMove(elementToTouch, elementToTouch.Location.X, elementToTouch.Location.Y,TimeSpan.FromSeconds(1));
  var actionPress = touch.CreatePointerDown(MouseButton.Touch);
  var pause = touch.CreatePause(TimeSpan.FromMilliseconds(250));
  var actionRelease = touch.CreatePointerUp(MouseButton.Touch);

  sequence.AddAction(move);
  sequence.AddAction(actionPress);
  sequence.AddAction(pause);
  sequence.AddAction(actionRelease);

  var actions_seq = new List<ActionSequence>
  {
      sequence
  };

  _driver.PerformActions(actions_seq);
 ```

### Device location

The legacy `Location` property is deprecated but remains available for backwards compatibility.
Use `ExecuteScript` with the location commands supported by your Appium driver.

**Android (UiAutomator2)**

```csharp
// using System.Collections.Generic;
androidDriver.ExecuteScript("mobile: setGeolocation", new Dictionary<string, object>
{
    { "latitude", 37.422 },
    { "longitude", -122.084 },
    { "altitude", 10.0 } // optional
});
var location = androidDriver.ExecuteScript("mobile: getGeolocation");
```

The getter returns the device coordinates. See the
[UiAutomator2 geolocation commands](https://appium.github.io/appium-uiautomator2-driver/latest/reference/execute-methods/#mobile-getgeolocation)
for supported parameters and reset behavior.

**iOS (XCUITest)**

```csharp
// using System.Collections.Generic;
try
{
    iosDriver.ExecuteScript("mobile: setSimulatedLocation", new Dictionary<string, object>
    {
        { "latitude", 37.422 },
        { "longitude", -122.084 }
    });
    var simulatedLocation = iosDriver.ExecuteScript("mobile: getSimulatedLocation");
}
finally
{
    iosDriver.ExecuteScript("mobile: resetSimulatedLocation");
}
```

These commands require XCUITest driver 4.18 or later, iOS 16.4 or later, and Xcode 14.3 or later.
`getSimulatedLocation` returns a map containing only simulated coordinates, with null latitude
and longitude when simulation has not been set or has been reset. It does not read real GPS
coordinates. Reset the simulated location during test cleanup; otherwise it persists until
the device restarts. See the
[XCUITest simulated location commands](https://appium.github.io/appium-xcuitest-driver/latest/reference/execute-methods/#mobile-getsimulatedlocation).

## Windows Application Testing

> [!WARNING]
> The original [WinAppDriver](https://github.com/microsoft/WinAppDriver) server has not been maintained by Microsoft for years and does not support the W3C WebDriver protocol. Direct communication between modern Appium .NET Client versions and standalone WinAppDriver is not supported.
> 
> To automate Windows applications:
> - Use `WincoreDriver` with [appium-wincore-driver](https://github.com/appium/appium-wincore-driver) (`appium driver install wincore`), which operates directly via UI Automation without WinAppDriver.
> - Legacy `WindowsDriver` with [appium-windows-driver](https://github.com/appium/appium-windows-driver) (`appium driver install windows`) is deprecated and not supported since Appium 4.
> 
> Examples of running Windows applications with the .NET client can be found in the [Windows Integration Tests](test/integration/Windows).

## NuGet

[NuGet Package](http://www.nuget.org/packages/Appium.WebDriver/)

Dependencies:

- [Selenium.WebDriver](http://www.nuget.org/packages/Selenium.WebDriver/)
- [System.Drawing.Common](https://www.nuget.org/packages/System.Drawing.Common/)

> [!NOTE]
> Starting with `9.0.0`, this assembly is strong-name signed — see [v9](#v9) above.

## Usage

### basics

- You need to add the following namespace line: `using OpenQA.Selenium.Appium;`.
- Use the `AppiumDriver` class/subclass to construct the driver. It works the same as the Selenium Webdriver, except that
 the ports default to Appium values, and the driver does not know how to start the Appium independently.
- To use the Appium methods on Element, specify the parameter of `AppiumDriver` or its subclasses.

[Read Wiki](https://github.com/appium/appium-dotnet-driver/wiki)

[See samples here](https://github.com/appium/sample-code/tree/master/sample-code/examples/dotnet/AppiumDotNetSample)


## Dev Build+Test

Xamarin/Mono
- Open with [Xamarin](http://xamarin.com/)
- `Rebuild all`
- `Run tests in test/specs`

JetBrains Rider
- Open with [Rider](https://www.jetbrains.com/rider/)
- From the menu `Build -> Rebuild Solution`
- Run tests in Appium.Net.Integration.Tests

Visual Studio

- Open with [Visual Studio](https://www.visualstudio.com/)
- build solution

## Nuget Deployment (for maintainers)

### To Setup Nuget
- Download [Nuget exe](http://nuget.org/nuget.exe).
- Setup the Api Key ([see here](http://docs.nuget.org/docs/creating-packages/creating-and-publishing-a-package#api-key)).
- `alias NuGet='mono <Nuget Path>/NuGet.exe'`

### To Release a New Version
- update assemblyInfo.cs, RELEASE_NOTES.md, and appium-dotnet-driver.nuspec with the new version number and release details, then check it in
- pull new code
- `Rebuild All` with `Release` target.
- `NuGet pack appium-dotnet-driver.nuspec`
- `NuGet push Appium.WebDriver.<version>.nupkg`
