using System;
using AutomationTestStore.UI.Drivers;
using AutomationTestStore.UI.Pages;
using AutomationTestStore.UI.Utilities;

namespace AutomationTestStore.UI.Tests
{
    [TestFixture]
    public class CartTests : BaseTest
    {
        [Test]
        public void AddTShirtToCart_ShouldSucceed()
        {
            _homePage.NavigateToTShirtGallery();
            string productName = _tshirtGalleryPage.NavigateToAvailableTShirtPDP();

            _productDetailsPage.AddToCart();
            bool isProductInCart = _cartPage.IsProductInCart(productName);

            Assert.IsTrue(isProductInCart, $"{productName} should be added to cart.");
        }

        [Test]
        public void RemoveItemFromCart_ShouldBeEmpty()
        {
            _homePage.NavigateToTShirtGallery();
            string productName = _tshirtGalleryPage.NavigateToAvailableTShirtPDP();

            _productDetailsPage.AddToCart();
            _cartPage.IsProductInCart(productName);
            _cartPage.RemoveFirstItem();

            Assert.IsTrue(_cartPage.IsCartEmpty(), "Cart should be empty after removing item.");
        }
    }
}

