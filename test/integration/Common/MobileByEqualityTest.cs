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

using System;
using System.Collections.Generic;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;

namespace Appium.Net.Integration.Tests.Common
{
    public class MobileByEqualityTest
    {
        private static readonly Func<string, By>[] Factories =
        {
            MobileBy.AccessibilityId,
            MobileBy.AndroidUIAutomator,
            MobileBy.AndroidDataMatcher,
            MobileBy.AndroidViewMatcher,
            MobileBy.AndroidPredicateString,
            MobileBy.AndroidClassChain,
            MobileBy.AndroidText,
            MobileBy.AndroidViewTag,
            MobileBy.WindowsAutomation,
            MobileBy.TizenAutomation,
            MobileBy.IosNSPredicate,
            MobileBy.IosClassChain,
            MobileBy.Image,
            MobileBy.Name,
            MobileBy.Id,
            MobileBy.ClassName,
            MobileBy.TagName,
        };

        private static IEnumerable<TestCaseData> AllFactories()
        {
            foreach (var factory in Factories)
            {
                yield return new TestCaseData(factory).SetArgDisplayNames(factory("x").GetType().Name);
            }
        }

        [TestCaseSource(nameof(AllFactories))]
        public void SameStrategyAndSelectorAreEqual(Func<string, By> factory)
        {
            By first = factory("selector");
            By second = factory("selector");

            Assert.That(first, Is.EqualTo(second));
            Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
        }

        [TestCaseSource(nameof(AllFactories))]
        public void DifferentSelectorsAreNotEqual(Func<string, By> factory)
        {
            Assert.That(factory("first"), Is.Not.EqualTo(factory("second")));
        }

        [Test]
        public void DifferentStrategiesWithTheSameSelectorAreNotEqual()
        {
            var locators = new HashSet<By>();
            foreach (var factory in Factories)
            {
                locators.Add(factory("selector"));
            }

            Assert.That(locators, Has.Count.EqualTo(Factories.Length));
        }

        [Test]
        public void EqualityDoesNotChangeToString()
        {
            Assert.That(MobileBy.AndroidText("Settings").ToString(), Is.EqualTo("ByAndroidText(Settings)"));
            Assert.That(MobileBy.Id("submit").ToString(), Is.EqualTo("ById(submit)"));
        }
    }
}
