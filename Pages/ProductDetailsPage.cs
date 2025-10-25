using System;
using OpenQA.Selenium;

using AutomationTestStore.UI.Drivers;

namespace AutomationTestStore.UI.Pages
{
	public class ProductDetailsPage
	{
        private By btnAddToCart => By.XPath("//a[@class='cart']");
        private By cartSuccess => By.CssSelector(".success");

		private readonly SeleniumDriverUtility _seleniumDriverUtility;

		public ProductDetailsPage(SeleniumDriverUtility seleniumDriverUtility)
		{
			_seleniumDriverUtility = seleniumDriverUtility;
        }

		public void AddToCart()
		{
			_seleniumDriverUtility.WaitForElementClickable(btnAddToCart);
			_seleniumDriverUtility.ClickElement(btnAddToCart);
		}

		public bool IsAddedToCart()
		{
			try
			{
				return _seleniumDriverUtility.WaitForElementVisible(cartSuccess).Displayed;
			}
			catch (WebDriverTimeoutException)
			{
				return false;
			}
		}
			
	}
}

