using System;
using NUnit.Framework;
using AutomationTestStore.UI.Drivers;
using AutomationTestStore.UI.Pages;
using AutomationTestStore.UI.Utilities;

namespace AutomationTestStore.UI.Tests
{
	[TestFixture]
	public class RegisterTests : BaseTest
	{
        [Test]
		public void CreateUser_ShouldSucceed()
		{
			_homePage.NavigateToLoginOrRegisterPage();
            _registerPage.Submit();

            string uniqueUsername = "user" + Guid.NewGuid().ToString("N").Substring(0, 6);
			
            _registerPage.EnterPersonalDetails("John", "Doe", $"{uniqueUsername}@gmail.com");
            _registerPage.EnterAddress("Company", "123 Street", "Johannesburg", "South Africa", "Gauteng", "2000");
            _registerPage.EnterLoginDetails(uniqueUsername, "Password123");
            _registerPage.SetNewsletterSubscription(true);
            _registerPage.AgreeToPrivacyPolicy();
            _registerPage.Submit();

            Assert.IsTrue(_registerPage.IsSuccess(), "User should be created successfully.");
            Assert.That(_registerPage.IsSuccessMessage(), Does.Contain("Your Account Has Been Created").IgnoreCase);

        }

        [Test]
        public void CreateUser_WithExistingUsername_ShouldFail()
        {
            _homePage.NavigateToLoginOrRegisterPage();
            _registerPage.Submit();

            _registerPage.EnterPersonalDetails("Jane", "Doe", $"jane{Guid.NewGuid()}@mail.com");
            _registerPage.EnterAddress("Company", "123 Street", "City", "South Africa", "Gauteng", "2000");
            _registerPage.EnterLoginDetails(Config.ValidUsername, "Password123");
            _registerPage.SetNewsletterSubscription(true);
            _registerPage.AgreeToPrivacyPolicy();
            _registerPage.Submit();

            Assert.That(_registerPage.GetError(), Does.Contain("login name is not available").IgnoreCase, "Should display error for used username.");
        }
    }
}