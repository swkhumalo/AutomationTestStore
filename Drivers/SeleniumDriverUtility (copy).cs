using System;
using System.IO;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using AutomationTestStore.UI.Utilities;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.IE;
using OpenQA.Selenium.Safari;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AutomationTestStore.UI.Drivers
{
	public class SeleniumDriverUtilityCopy
	{
		private bool _isDriverRunning;
        private readonly BrowserType _browserType;
        private readonly bool _isHeadless;

        public IWebDriver Driver { get; private set; }

        public SeleniumDriverUtilityCopy(BrowserType browserType, bool isHeadless = false)
        {
            if (!Enum.IsDefined(typeof(BrowserType), browserType))
                throw new ArgumentException($"Invalid browser type: {browserType}");

            _isDriverRunning = false;
            _browserType = browserType;
            _isHeadless = isHeadless;

            SetupDriverPaths();
        }

        public static SeleniumDriverUtility CreateFromConfig()
        {
            BrowserType browserType = Config.Browser switch
            {
                "Chrome" => BrowserType.Chrome,
                "Firefox" => BrowserType.FireFox,
                "Edge" => BrowserType.Edge,
                "IE" => BrowserType.IE,
                "Safari" => BrowserType.Safari,
                _ => BrowserType.Chrome
            };

            return new SeleniumDriverUtility(browserType);
        }

        private void SetupDriverPaths()
        {
            string operatingSystem = System.Runtime.InteropServices.RuntimeInformation.OSDescription.ToLower();

            try
            {
                if (operatingSystem.Contains("mac"))
                {
                    Environment.SetEnvironmentVariable("webdriver.chrome.driver", "chromedriver");
                    Environment.SetEnvironmentVariable("webdriver.gecko.driver", "geckodriver");
                    Environment.SetEnvironmentVariable("webdriver.edge.driver", "MicrosoftWebDriver");
                }
                else
                {
                    Environment.SetEnvironmentVariable("webdriver.chrome.driver", "chromedriver.exe");
                    Environment.SetEnvironmentVariable("webdriver.gecko.driver", "geckodriver.exe");
                    Environment.SetEnvironmentVariable("webdriver.edge.driver", "MicrosoftWebDriver.exe");
                    Environment.SetEnvironmentVariable("webdriver.ie.driver", "IEDriverServer.exe");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Driver setup failed: {ex.Message}");
            }

        }

        public bool IsDriverRunning() => _isDriverRunning;

        public void StartDriver()
        {
            if (_isDriverRunning)
                throw new InvalidOperationException("Driver is already running.");

            try
            {
                Driver = _browserType switch
                {
                    BrowserType.Edge => new EdgeDriver(),
                    BrowserType.IE => new InternetExplorerDriver(),
                    BrowserType.FireFox => new FirefoxDriver(),
                    BrowserType.Chrome => new ChromeDriver(),
                    BrowserType.Safari => new SafariDriver(),
                    _ => throw new NotSupportedException($"Unsupported browser type: {_browserType}")
                };

                Driver.Manage().Window.Maximize();
                Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
                _isDriverRunning = true;
            }
            catch (WebDriverException ex)
            {
                throw new InvalidOperationException($"Failed to start browser '{_browserType}': {ex.Message}");
            }
        }
        
        public bool NavigateTo(string url)
        {
            if (!_isDriverRunning)
                throw new InvalidOperationException("Cannnot navigate - WebDriver is not running.");

            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("Invalid Url provided");
           
            try
            {
                Driver.Navigate().GoToUrl(url);
                Console.WriteLine($"Navigated to: {url}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Navigation failed: {ex.Message}");
                return false;
            }
        }

        public void StopDriver()
        {
            if (!_isDriverRunning)
            {
                Console.WriteLine("No active Webdriver instance to stop.");
                return;
            }

            try
            {
                Driver?.Quit();
                _isDriverRunning = false;
                Console.WriteLine("Webdriver stopped successfully.");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing driver: {ex.Message}");
            }
        }


        // ReUsable Methods
        public IWebElement WaitForElementVisible(By locator)
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(30));
            return wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }

        public IWebElement WaitForElementClickable(By locator)
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(30));
            return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
        }

        public bool WaitForElementInvisible(By locator)
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(30));
            return wait.Until(ExpectedConditions.InvisibilityOfElementLocated(locator));
        }

        // Common Actions
        public void ClickElement(By locator)
        {
            WaitForElementClickable(locator).Click();
        }

        public void EnterTextByLocator(By locator, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException($"Input text for element '{locator}' cannot be null or empty.");

            var element = WaitForElementVisible(locator);
            element.Clear();
            element.SendKeys(text);
        }

        public void HoverOverElement(By locator)
        {
            var element = WaitForElementVisible(locator);
            var actions = new OpenQA.Selenium.Interactions.Actions(Driver);
            actions.MoveToElement(element).Perform();
        }


    }
}