using System;
using AutomationTestStore.UI.Drivers;
using AutomationTestStore.UI.Pages;
using AutomationTestStore.UI.Utilities;

namespace AutomationTestStore.UI.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public void Login_WithValidCredentials_ShouldSucceed1()
        {
            _homePage.NavigateToLoginOrRegisterPage();
            _loginPage.Login(Config.ValidUsername, Config.ValidPassword);

            Thread.Sleep(3000);
            Assert.IsTrue(_loginPage.IsLoggedIn(), "User should log in successfully.");
        }

        [Test]
        public void Login_WithInvalidCredentials_ShouldFail()
        {
            _homePage.NavigateToLoginOrRegisterPage();
            _loginPage.Login(Config.InvalidUsername, Config.InvalidPassword);
             
            Assert.IsTrue(_loginPage.GetErrorMessage().Contains("Error"), "Login should fail with invalid credentials.");
        }

        [Test]
        public void NavigateTo_ResetPasswordPage_ShouldLoadSuccessfully()
        {
            _homePage.NavigateToLoginOrRegisterPage();
            _loginPage.GoToResetPasswordPage();

            _resetPasswordPage.ResetPassword(Config.ValidUsername, "automationTest@gmail.com");
            Assert.IsTrue(_resetPasswordPage.IsSuccess(), "Reset password confirmation not shown");
        }

        [Test]
        public void Logout_ShouldSucceed()
        {
            _homePage.NavigateToLoginOrRegisterPage();
            _loginPage.Login(Config.ValidUsername, Config.ValidPassword);

            _homePage.Logout();
            Assert.IsTrue(_homePage.IsLoggedOut(), "User should log out successfully.");
        }

    }
}