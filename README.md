KlipBoard Tech Test – Selenium UI Automation

Automated UI testing project for [Automation Test Store](https://automationteststore.com/)  
Built with C#, Selenium WebDriver, and NUnit, following the Page Object Model (POM) design pattern.

Project Overview
This automation suite validates key e-commerce user workflows including registration, login, cart operations, and product browsing.

Test Coverage
1. Create a new user  
2. Attempt to register with an existing username  
3. Login with valid credentials  
4. Login with invalid credentials  
5. Navigate to Reset Password page  
6. Logout successfully  
7. View T-Shirt Gallery  
8. Open T-Shirt Product Details Page (PDP)  
9. Add a T-shirt to the cart  
10. Remove an item from the cart  

Tech Stack
- Language: C# (.NET 8)
- Framework: NUnit  
- Automation Tool: Selenium WebDriver  
- Design Pattern: Page Object Model (POM)  
- Dependencies:  
  - Selenium.Support / WebDriver / ChromeDriver  
  - NUnit / NUnit3TestAdapter / Microsoft.NET.Test.Sdk  
  - Microsoft.Extensions.Configuration  
  - DotNetSeleniumExtras.WaitHelpers  
  - WebDriverManager  

## 📁 Folder Structure
AutomationTestStore.UI/
│
├── Drivers/
│ └── SeleniumDriverUtility.cs
│
├── Pages/
│ ├── HomePage.cs
│ ├── LoginPage.cs
│ ├── RegisterPage.cs
│ ├── TShirtGalleryPage.cs
│ ├── ProductDetailsPage.cs
│ ├── CartPage.cs
│ └── ResetPasswordPage.cs
│
├── Tests/
│ ├── BaseTest.cs
│ ├── RegisterTests.cs
│ ├── LoginTests.cs
│ ├── ProductTests.cs
│ └── CartTests.cs
│
├── Utilities/
│ ├── BrowserType.cs
│ ├── Config.cs
│ └── appsettings.json
│
└── README.md

Features
- Dynamic WebDriver setup for Chrome, Firefox, Edge, IE, and Safari  
- Implicit and explicit waits  
- Reusable utilities for element actions  
- Configurable base URL and credentials via `appsettings.json`  
- Smart handling for out-of-stock T-shirts  

How to Run Tests
1. Open the solution in **Visual Studio** or **Rider**
2. Restore NuGet packages  
3. Update credentials in `appsettings.json`  
4. Run tests via **Test Explorer** or command line:

to run a test please run: **dotnet test**
