using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using AutomationTestStore.UI.Drivers;

namespace AutomationTestStore.UI.Pages
{
    public class TShirtGalleryPage
    {
        private By pageHeader => By.XPath("//span[@class='maintext']");
        private By productCards => By.CssSelector(".thumbnails.grid.row.list-inline > .col-md-3");
        private By productLink => By.CssSelector(".fixed a.prdocutname");
        private By outOfStockLabel => By.CssSelector(".nostock");
        private By btnAddToCart => By.XPath("//a[@class='cart']");

        private readonly SeleniumDriverUtility _seleniumDriverUtility;

        public TShirtGalleryPage(SeleniumDriverUtility seleniumDriverUtility)
        {
            _seleniumDriverUtility = seleniumDriverUtility;
        }

        public bool IsProductsListDisplayed()
        {
            try
            {
                var wait = new WebDriverWait(_seleniumDriverUtility.Driver, TimeSpan.FromSeconds(10));
                wait.Until(ExpectedConditions.ElementIsVisible(pageHeader));
                wait.Until(ExpectedConditions.ElementExists(productCards));

                var products = _seleniumDriverUtility.Driver.FindElements(productCards);
                Console.WriteLine($"Found {products.Count} product(s) on the T-Shirt gallery page.");

                return products.Count > 0;
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Timed out waiting for T-Shirt products to load.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while checking product list: {ex.Message}");
                return false;
            }
        }

        public string NavigateToAvailableTShirtPDP()
        {
            var wait = new WebDriverWait(_seleniumDriverUtility.Driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.ElementExists(productCards));

            var products = _seleniumDriverUtility.Driver.FindElements(productCards);

            if (!products.Any())
                throw new Exception("No products found on the T-Shirt Gallery page.");

            foreach (var product in products)
            {
                bool outOfStock = product.FindElements(outOfStockLabel).Any();

                if (!outOfStock)
                {
                    var productLinkElement = product.FindElement(productLink);
                    string productName = productLinkElement.Text;

                    ((IJavaScriptExecutor)_seleniumDriverUtility.Driver).ExecuteScript("arguments[0].scrollIntoView(true);", productLinkElement);
                    productLinkElement.Click();

                    return productName; 
                }
            }

            throw new Exception("No available T-shirts found.");
        }


        private void ValidatePDPPage()
        {
            try
            {
                _seleniumDriverUtility.WaitForElementVisible(btnAddToCart);
            }
            catch (WebDriverTimeoutException)
            {
                throw new Exception("Failed to navigate to the Product Detail Page.");
            }
        }
    }
}
