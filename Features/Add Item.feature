Feature: SauceDemo Add Highest Price Item
  As a user of SauceDemo
  I want to automatically select the highest priced item
  So that I can add it to my cart

  Scenario: Login and add highest price item to cart
    Given I navigate to the SauceDemo website
    And I log in with valid credentials
    When I select the highest priced item
    Then the highest priced item should be added to the cart