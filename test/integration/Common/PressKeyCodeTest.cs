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

using System.Collections.Generic;
using Appium.Net.Integration.Tests.helpers;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android.Enums;

namespace Appium.Net.Integration.Tests.Common
{
    [TestFixture]
    public class PressKeyCodeTest
    {
        private FakeExecuteMethod _executeMethod;

        [SetUp]
        public void SetUp()
        {
            _executeMethod = new FakeExecuteMethod();
        }

        [Test]
        public void PressKeyCodeRequestsShortPress()
        {
            AppiumCommandExecutionHelper.PressKeyCode(_executeMethod, AndroidKeyCode.Home);

            AssertPressKeyArguments(new Dictionary<string, object>
            {
                ["keycode"] = AndroidKeyCode.Home,
                ["isLongPress"] = false
            });
        }

        [Test]
        public void LongPressKeyCodeRequestsLongPress()
        {
            AppiumCommandExecutionHelper.LongPressKeyCode(_executeMethod, AndroidKeyCode.Home);

            AssertPressKeyArguments(new Dictionary<string, object>
            {
                ["keycode"] = AndroidKeyCode.Home,
                ["isLongPress"] = true
            });
        }

        [Test]
        public void LongPressKeyCodeWithMetastateRequestsLongPress()
        {
            AppiumCommandExecutionHelper.LongPressKeyCode(_executeMethod, AndroidKeyCode.Space,
                AndroidKeyMetastate.Meta_Shift_On);

            AssertPressKeyArguments(new Dictionary<string, object>
            {
                ["keycode"] = AndroidKeyCode.Space,
                ["metastate"] = AndroidKeyMetastate.Meta_Shift_On,
                ["isLongPress"] = true
            });
        }

        private void AssertPressKeyArguments(Dictionary<string, object> expected)
        {
            Assert.That(_executeMethod.Calls, Has.Count.EqualTo(1));
            var call = _executeMethod.Calls[0];
            Assert.That(call.CommandName, Is.EqualTo(DriverCommand.ExecuteScript));
            Assert.That(call.Parameters["script"], Is.EqualTo("mobile:pressKey"));
            Assert.That(call.Parameters["args"], Is.EqualTo(new object[] { expected }));
        }
    }
}
