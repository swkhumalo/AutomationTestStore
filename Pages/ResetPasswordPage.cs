using System;
using OpenQA.Selenium;

using AutomationTestStore.UI.Drivers;

namespace AutomationTestStore.UI.Pages
{
	public class ResetPasswordPage
	{
        private By txtLoginName => By.Id("forgottenFrm_loginname");
        private By txtEmail => By.Id("forgottenFrm_email");
        private By btnContinue => By.XPath("//button[@title='Continue']");
        private By alertConfirmationMessage => By.XPath("//div[contains(@class,'alert-success')]");

        private readonly SeleniumDriverUtility _seleniumDriverUtility;

        public ResetPasswordPage(SeleniumDriverUtility seleniumDriverUtility)
        {
            _seleniumDriverUtility = seleniumDriverUtility;
        }

        public void ResetPassword(string loginName, string email)
        {
            _seleniumDriverUtility.EnterTextByLocator(txtLoginName, loginName);
            _seleniumDriverUtility.EnterTextByLocator(txtEmail, email);
            _seleniumDriverUtility.ClickElement(btnContinue);
        }

        public bool IsSuccess() => _seleniumDriverUtility.WaitForElementVisible(alertConfirmationMessage) != null;
	}
}

