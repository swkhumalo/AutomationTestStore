using System;
using OpenQA.Selenium;
using AutomationTestStore.UI.Drivers;

namespace AutomationTestStore.UI.Pages
{
    public class LoginPage
    {
        private By txtLoginName => By.Id("loginFrm_loginname");
        private By txtPassword => By.Id("loginFrm_password");
        private By btnLogin => By.XPath("//button[@title='Login']");
        private By forgotPasswordLink => By.LinkText("Forgot your password?");
        private By errorMessage => By.XPath("//div[contains(@class,'alert-danger')]");

        private readonly SeleniumDriverUtility _seleniumDriverUtility;

        public LoginPage(SeleniumDriverUtility seleniumDriverUtility)
        {
            _seleniumDriverUtility = seleniumDriverUtility;
        }

        public void Login(string username, string password)
        {
            _seleniumDriverUtility.WaitForElementVisible(txtLoginName);
            _seleniumDriverUtility.EnterTextByLocator(txtLoginName, username);
            _seleniumDriverUtility.EnterTextByLocator(txtPassword, password);
            _seleniumDriverUtility.ClickElement(btnLogin);
        }

        public bool IsLoggedIn() => _seleniumDriverUtility.Driver.Url.Contains("account/account");
        
        public string GetErrorMessage() => _seleniumDriverUtility.WaitForElementVisible(errorMessage).Text;
        
        public void GoToResetPasswordPage() => _seleniumDriverUtility.ClickElement(forgotPasswordLink);
        
    }
}