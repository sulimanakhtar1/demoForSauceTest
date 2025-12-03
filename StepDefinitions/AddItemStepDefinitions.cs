using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Linq;
using TechTalk.SpecFlow;

namespace SauceDemoTest.Steps
{
    [Binding]
    public class SauceDemoSteps
    {
        private IWebDriver driver;
        private string highestItemName;

        public SauceDemoSteps()
        {
            driver = new ChromeDriver();
        }

        [Given(@"I navigate to the SauceDemo website")]
        public void GivenINavigateToTheSauceDemoWebsite()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
            driver.Manage().Window.Maximize();
        }

        [Given("I log in with valid credentials")]
        public void GivenILogInWithValidCredentials()
        {
            driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
            driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
            driver.FindElement(By.Id("login-button")).Click();
        }

        [When(@"I login with username ""(.*)"" and password ""(.*)""")]
        public void WhenILoginWithUsernameAndPassword(string username, string password)
        {
            driver.FindElement(By.Id("user-name")).SendKeys(username);
            driver.FindElement(By.Id("password")).SendKeys(password);
            driver.FindElement(By.Id("login-button")).Click();
        }

        [When(@"I select the highest priced item")]
        public void WhenISelectTheHighestPricedItem()
        {
            var inventoryItems = driver.FindElements(By.ClassName("inventory_item"));

            // Determine highest-price item
            decimal highestPrice = 0;
            IWebElement highestItemElement = null;

            foreach (var item in inventoryItems)
            {
                var priceText = item.FindElement(By.ClassName("inventory_item_price")).Text.Replace("$", "");
                decimal price = Convert.ToDecimal(priceText);

                if (price > highestPrice)
                {
                    highestPrice = price;
                    highestItemElement = item;
                }
            }

            // Store name for later validation
            highestItemName = highestItemElement.FindElement(By.ClassName("inventory_item_name")).Text;

            // Click Add to Cart on the highest-priced item
            highestItemElement.FindElement(By.XPath(".//button")).Click();
        }

        [Then(@"the highest priced item should be added to the cart")]
        public void ThenTheHighestPricedItemShouldBeAddedToTheCart()
        {
            // Go to cart
            driver.FindElement(By.ClassName("shopping_cart_link")).Click();

            // Validate item is present
            var cartItemName = driver.FindElement(By.ClassName("inventory_item_name")).Text;

            Assert.AreEqual(highestItemName, cartItemName, "Highest priced item was not added to the cart.");

            driver.Quit();
        }
    }
}
