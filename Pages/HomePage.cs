using System;
using AutomationTestStore.UI.Drivers;
using OpenQA.Selenium;

namespace AutomationTestStore.UI.Pages
{
	public class HomePage
	{
		private By loginOrRegisterLink => By.LinkText("Login or register");
		private By logoutLink => By.LinkText("Logoff");
		private By tshirtsLink => By.LinkText("T-shirts");
		private By tabApparelAccessories => By.XPath("(//a[contains(text(),'Apparel & accessories')])[2]");
		private By tshirtPageHeader => By.XPath("//span[@class='maintext']");

		private readonly SeleniumDriverUtility _seleniumDriverUtility;

		public HomePage(SeleniumDriverUtility seleniumDriverUtility)
		{
			_seleniumDriverUtility = seleniumDriverUtility;
		}

		public void NavigateToLoginOrRegisterPage()
		{
			_seleniumDriverUtility.WaitForElementVisible(loginOrRegisterLink);
			_seleniumDriverUtility.ClickElement(loginOrRegisterLink);
		}

		public void NavigateToTShirtGallery()
		{
			_seleniumDriverUtility.ClickElement(tabApparelAccessories);
			_seleniumDriverUtility.ClickElement(tshirtsLink);
			_seleniumDriverUtility.WaitForElementVisible(tshirtPageHeader);
		}

		public void Logout()
		{
			_seleniumDriverUtility.WaitForElementVisible(logoutLink);
			_seleniumDriverUtility.ClickElement(logoutLink);
		}

		public bool IsLoggedOut() => _seleniumDriverUtility.Driver.Url.Contains("account/logout");

		public bool IsLoggedIn() => _seleniumDriverUtility.WaitForElementVisible(logoutLink).Displayed;
	}
}