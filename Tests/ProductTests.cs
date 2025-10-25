using System;
using AutomationTestStore.UI.Drivers;
using AutomationTestStore.UI.Pages;
using AutomationTestStore.UI.Utilities;

namespace AutomationTestStore.UI.Tests
{
    [TestFixture]
    public class ProductTests : BaseTest
    {
        [Test]
        public void NavigateTo_TShirtGallery_ShouldDisplayProducts()
        {
            _homePage.NavigateToTShirtGallery();

            bool isDisplayed = _tshirtGalleryPage.IsProductsListDisplayed();
            Assert.IsTrue(isDisplayed, "Products should be displayed on the T-Shirt gallery page.");
        }

        [Test]
        public void OpenFirstTShirtPDP_ShouldOpen()
        {
            _homePage.NavigateToTShirtGallery();
            _tshirtGalleryPage.NavigateToAvailableTShirtPDP();

            Assert.IsTrue(_seleniumDriverUtility.Driver.Url.Contains("product_id"));
        }

    }
}

