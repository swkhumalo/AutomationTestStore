# KlipBoard Automation Test

## Overview

This project contains UI automation tests for [Automation Test Store](https://automationteststore.com/) using **Selenium WebDriver** with **C#** and **NUnit**, following the **Page Object Model (POM)** pattern.

The tests cover the following scenarios:

### User Registration & Login
1. Create a user
2. Create a user with an existing username
3. Login with valid credentials
4. Login with invalid credentials
5. Navigate to Reset Password page
6. Logout

### Product & Cart
7. Navigate to the T-Shirt Gallery
8. Open a T-Shirt Product Detail Page (PDP)
9. Add a T-Shirt to the cart
10. Remove an item from the cart

---

## Project Structure
AutomationTestStore/
│
├── UI/
│ ├── Drivers/ # SeleniumDriverUtility
│ ├── Pages/ # Page Object Model classes
│ └── Tests/ # Test classes
| |___
│
├── appsettings.json # Optional configuration
└── README.md


---

## Prerequisites

- .NET 6+ SDK installed
- Chrome browser installed
- ChromeDriver in project directory (or PATH)
- Visual Studio or VS Code
- NuGet packages:
  - Selenium.WebDriver
  - Selenium.Support
  - NUnit
  - NUnit3TestAdapter
  - Microsoft.NET.Test.Sdk

---

## Running the Tests

1. Clone the repository:

```bash
git clone <your-repo-url>
cd AutomationTestStore
