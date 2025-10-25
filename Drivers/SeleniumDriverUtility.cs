using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.IE;
using OpenQA.Selenium.Safari;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using AutomationTestStore.UI.Utilities;

namespace AutomationTestStore.UI.Drivers
{
    public class SeleniumDriverUtility
    {
        private bool _isDriverRunning;
        private readonly BrowserType _browserType;
        private readonly bool _isHeadless;

        public IWebDriver Driver { get; private set; }

        public SeleniumDriverUtility(BrowserType browserType, bool isHeadless = false)
        {
            if (!Enum.IsDefined(typeof(BrowserType), browserType))
                throw new ArgumentException($"Invalid browser type: {browserType}");

            _isDriverRunning = false;
            _browserType = browserType;
            _isHeadless = isHeadless;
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

            bool headless = Config.Headless;
            return new SeleniumDriverUtility(browserType, headless);
        }

        public bool IsDriverRunning() => _isDriverRunning;

        public void StartDriver()
        {
            if (_isDriverRunning)
                throw new InvalidOperationException("Driver is already running.");

            try
            {
                switch (_browserType)
                {
                    case BrowserType.Chrome:
                        new DriverManager().SetUpDriver(new ChromeConfig());
                        var chromeOptions = new ChromeOptions();
                        if (_isHeadless)
                        {
                            chromeOptions.AddArgument("--headless=new");
                            chromeOptions.AddArgument("--window-size=1920,1080");
                        }
                        chromeOptions.AddArgument("--start-maximized");
                        chromeOptions.AddArgument("--disable-notifications");
                        chromeOptions.AddArgument("--no-sandbox");
                        chromeOptions.AddArgument("--disable-dev-shm-usage");
                        Driver = new ChromeDriver(chromeOptions);
                        break;

                    case BrowserType.FireFox:
                        new DriverManager().SetUpDriver(new FirefoxConfig());
                        var firefoxOptions = new FirefoxOptions();
                        if (_isHeadless) firefoxOptions.AddArgument("--headless");
                        Driver = new FirefoxDriver(firefoxOptions);
                        break;

                    case BrowserType.Edge:
                        new DriverManager().SetUpDriver(new EdgeConfig());
                        Driver = new EdgeDriver();
                        break;

                    case BrowserType.IE:
                        Driver = new InternetExplorerDriver();
                        break;

                    case BrowserType.Safari:
                        Driver = new SafariDriver();
                        break;

                    default:
                        throw new NotSupportedException($"Unsupported browser type: {_browserType}");
                }

                Driver.Manage().Window.Maximize();
                Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
                _isDriverRunning = true;

                Console.WriteLine($"[{DateTime.Now}] Started {_browserType} WebDriver (Headless={_isHeadless})");
            }
            catch (WebDriverException ex)
            {
                throw new InvalidOperationException($"Failed to start browser '{_browserType}': {ex.Message}");
            }
        }

        public bool NavigateTo(string url)
        {
            if (!_isDriverRunning)
                throw new InvalidOperationException("Cannot navigate - WebDriver is not running.");

            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("Invalid URL provided.");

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
                Console.WriteLine("No active WebDriver instance to stop.");
                return;
            }

            try
            {
                Driver?.Quit();
                _isDriverRunning = false;
                Console.WriteLine("WebDriver stopped successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing driver: {ex.Message}");
            }
        }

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
