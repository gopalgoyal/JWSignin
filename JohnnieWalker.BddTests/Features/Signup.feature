Feature: User sign up

  Scenario: Successful sign up with valid details
    Given I navigate to the Johnnie Walker UK website
    And I accept cookies if prompted
    And I confirm I am of legal drinking age
    When I navigate to the sign up page
    And I enter valid registration details
    And I submit the sign up form
    Then I should see a successful registration message or account page

  Scenario: Validation shown when mandatory fields are missing
    Given I navigate to the Johnnie Walker UK website
    When I navigate to the sign up page
    And I submit the sign up form without entering details
    Then validation messages should be displayed

  Scenario: Age gate blocks underage users
    Given I navigate to the Johnnie Walker UK website
    When I enter an underage date of birth
    Then access to the site should be denied
