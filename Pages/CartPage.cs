using System;
using System.Linq;
using OpenQA.Selenium;
using AutomationTestStore.UI.Drivers;

namespace AutomationTestStore.UI.Pages
{
    public class CartPage
    {
        private By cartProductRows => By.CssSelector(".cart-info.product-list table tbody tr:not(:first-child)");
        private By btnRemoveItem => By.CssSelector(".cart-info.product-list a.btn.btn-sm.btn-default");
        private By emptyCartMessage => By.XPath("//div[@class='contentpanel']");
        private By btnCheckout => By.Id("cart_checkout1");

        private readonly SeleniumDriverUtility _seleniumDriverUtility;

        public CartPage(SeleniumDriverUtility seleniumDriverUtility)
        {
            _seleniumDriverUtility = seleniumDriverUtility;
        }

        public int GetCartItemCount()
        {
            var rows = _seleniumDriverUtility.Driver.FindElements(cartProductRows);
            Console.WriteLine($"Cart contains {rows.Count} item(s).");
            return rows.Count;
        }

        public bool IsProductInCart(string productName)
        {
            var rows = _seleniumDriverUtility.Driver.FindElements(cartProductRows);
            if (rows.Count == 0)
            {
                Console.WriteLine("No product rows found in the cart table.");
                return false;
            }

            foreach (var row in rows)
            {
                try
                {
                    var nameCell = row.FindElement(By.CssSelector("td.align_left a"));
                    string nameText = nameCell.Text.Trim();

                    if (nameText.Contains(productName, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Product '{productName}' found in cart.");
                        return true;
                    }
                }
                catch (NoSuchElementException)
                {
                    continue;
                }
            }

            Console.WriteLine($"Product '{productName}' not found in cart.");
            return false;
        }

        public void RemoveFirstItem()
        {
            try
            {
                _seleniumDriverUtility.ClickElement(btnRemoveItem);
                _seleniumDriverUtility.WaitForElementInvisible(btnRemoveItem);
                Console.WriteLine("Removed first item from the cart.");
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("No remove button found in cart.");
            }
        }

        public bool IsCartEmpty()
        {
            try
            {
                var messageElement = _seleniumDriverUtility.Driver.FindElement(emptyCartMessage);
                string message = messageElement.Text.Trim();
                bool isEmpty = message.Contains("Your shopping cart is empty", StringComparison.OrdinalIgnoreCase);

                Console.WriteLine(isEmpty ? "Cart is empty." : "Cart still contains items.");
                return isEmpty;
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("No empty cart message found; assuming cart not empty.");
                return false;
            }
        }

        public void ProceedToCheckout()
        {
            _seleniumDriverUtility.ClickElement(btnCheckout);
            Console.WriteLine("Navigating to checkout page...");
        }
    }
}
