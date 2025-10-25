using System;
using AutomationTestStore.UI.Drivers;
using AutomationTestStore.UI.Pages;
using AutomationTestStore.UI.Utilities;

namespace AutomationTestStore.UI.Tests
{
	public class BaseTest
	{
        protected SeleniumDriverUtility _seleniumDriverUtility;
        protected HomePage _homePage;
        protected RegisterPage _registerPage;
        protected LoginPage _loginPage;
        protected TShirtGalleryPage _tshirtGalleryPage;
        protected ProductDetailsPage _productDetailsPage;
        protected CartPage _cartPage;
        protected ResetPasswordPage _resetPasswordPage;

        [SetUp]
        public void Setup()
        {
            _seleniumDriverUtility = SeleniumDriverUtility.CreateFromConfig();
            _seleniumDriverUtility.StartDriver();
            _seleniumDriverUtility.NavigateTo(Config.BaseUrl);

            _homePage = new HomePage(_seleniumDriverUtility);
            _registerPage = new RegisterPage(_seleniumDriverUtility);
            _loginPage = new LoginPage(_seleniumDriverUtility);
            _tshirtGalleryPage = new TShirtGalleryPage(_seleniumDriverUtility);
            _productDetailsPage = new ProductDetailsPage(_seleniumDriverUtility);
            _cartPage = new CartPage(_seleniumDriverUtility);
            _resetPasswordPage = new ResetPasswordPage(_seleniumDriverUtility);
        }

        [TearDown]
        public void TearDown()
        {
            _seleniumDriverUtility.StopDriver();
        }
    }
}

