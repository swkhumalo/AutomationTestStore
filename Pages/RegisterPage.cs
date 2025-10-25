using System;
using AutomationTestStore.UI.Drivers;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Communication;
using OpenQA.Selenium.Support.UI;

namespace AutomationTestStore.UI.Pages
{
	public class RegisterPage
	{
        private By txtFirstName => By.Id("AccountFrm_firstname");
        private By txtLastName => By.Id("AccountFrm_lastname");
        private By txtEmail => By.Id("AccountFrm_email");

        private By txtCompany => By.Id("AccountFrm_company");
        private By txtAddress1 => By.Id("AccountFrm_address_1");
        private By txtCity => By.Id("AccountFrm_city");
        private By drpdwnRegion => By.Id("AccountFrm_zone_id");
        private By txtZipCode => By.Id("AccountFrm_postcode");
        private By drpdwnCountry => By.XPath("//select[@id='AccountFrm_country_id']");

        private By txtLoginName => By.Id("AccountFrm_loginname");
        private By txtPassword => By.Id("AccountFrm_password");
        private By txtConfirmPassword => By.Id("AccountFrm_confirm");

        private By rdbtnNewsletterYes => By.XPath("//input[@name='newsletter' and @value='1']");
        private By rdbtnNewsletterNo => By.XPath("//input[@name='newsletter' and @value='0']");

        private By chkbxPrivacyPolicy => By.Name("agree");
        private By btnContinue => By.XPath("//button[@title='Continue']");
        private By errorMessage => By.XPath("//div[@class='alert alert-error alert-danger']");
        private By successMessage => By.XPath("//span[@class='maintext']");

        private readonly SeleniumDriverUtility _seleniumDriverUtility;

        public RegisterPage(SeleniumDriverUtility seleniumDriverUtility)
		{
            _seleniumDriverUtility = seleniumDriverUtility;
        }

        public void SelectCountry(string countryName)
        {
            var countryDropdown = _seleniumDriverUtility.Driver.FindElement(drpdwnCountry);
            var select = new SelectElement(countryDropdown);
            select.SelectByText(countryName);

            //Wait for region dropdown to reload
            var wait = new WebDriverWait(_seleniumDriverUtility.Driver, TimeSpan.FromSeconds(5));
            wait.Until(d => new SelectElement(d.FindElement(drpdwnRegion)).Options.Count > 1);
        }

        public void SelectRegion(string regionName)
        {
            var regionDropdown = _seleniumDriverUtility.Driver.FindElement(drpdwnRegion);
            var select = new SelectElement(regionDropdown);
            select.SelectByText(regionName);
        }

        public void EnterPersonalDetails(string firstName, string lastName, string email)
        {
            _seleniumDriverUtility.EnterTextByLocator(txtFirstName, firstName);
            _seleniumDriverUtility.EnterTextByLocator(txtLastName, lastName);
            _seleniumDriverUtility.EnterTextByLocator(txtEmail, email);
        }

        public void EnterAddress(string company, string address1, string city, string countryName, string region, string zipCode)
        {
            _seleniumDriverUtility.EnterTextByLocator(txtCompany, company);
            _seleniumDriverUtility.EnterTextByLocator(txtAddress1, address1);
            _seleniumDriverUtility.EnterTextByLocator(txtCity, city);
            _seleniumDriverUtility.EnterTextByLocator(txtZipCode, zipCode);

            SelectCountry(countryName);
            SelectRegion(region);
        }

        public void EnterLoginDetails(string loginName, string password)
        {
            _seleniumDriverUtility.EnterTextByLocator(txtLoginName, loginName);
            _seleniumDriverUtility.EnterTextByLocator(txtPassword, password);
            _seleniumDriverUtility.EnterTextByLocator(txtConfirmPassword, password);
        }

        public void SetNewsletterSubscription(bool subscribe)
        {
            var option = subscribe ? rdbtnNewsletterYes : rdbtnNewsletterNo;
            _seleniumDriverUtility.Driver.FindElement(option).Click();
        }

        public void AgreeToPrivacyPolicy()
        {
            var checkbox = _seleniumDriverUtility.Driver.FindElement(chkbxPrivacyPolicy);
            if (!checkbox.Selected)
                checkbox.Click();
        }

        public void Submit() => _seleniumDriverUtility.ClickElement(btnContinue);
        public bool IsSuccess() => _seleniumDriverUtility.Driver.Url.Contains("account/success");
        public string IsSuccessMessage() => _seleniumDriverUtility.WaitForElementVisible(successMessage).Text;
        public string GetError() => _seleniumDriverUtility.WaitForElementVisible(errorMessage).Text;
	}
}