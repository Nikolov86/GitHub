using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace _1WorkingwithHTMLElements
{
    public class InputTests
    {
        WebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Url = "http://practice.bpbonline.com/";
        }

        [Test]
        public void FillInputForm()
        {
            // Click to My Account button
            driver.FindElements(By.XPath("//span [@class='ui-button-text']"))[2].Click();

            //Click continue button to register

            driver.FindElement(By.LinkText("Continue")).Click();

            //click male button
            driver.FindElements(By.XPath("//input[@type='radio'][@value='m']"))[0].Click();

            //Enter First Name
            driver.FindElements(By.XPath("//input[@type='text'][@name='firstname']"))[0].SendKeys("John");

            //Enter Last Name
            driver.FindElements(By.XPath("//input[@type='text'][@name='lastname']"))[0].SendKeys("Wick");

            //Enter Date of Birth
            driver.FindElements(By.XPath("//input[@type='text'][@name='dob']"))[0].SendKeys("01/01/1970");

            //random email

            Random random = new Random();
            int randomNumber = random.Next(1000, 9999);
            string email = "johnwick" + randomNumber.ToString() + "@test.bg";

            //Enter Email

            driver.FindElement(By.Name("email_address")).SendKeys(email);

            //Enter Company Name

            driver.FindElement(By.Name("company")).SendKeys("TestCompany");

            //fill address 
            driver.FindElement(By.Name("street_address")).SendKeys("Test Street 1");

            //fill suburb
            driver.FindElement(By.Name("suburb")).SendKeys("TestSuburb");

            //fill postcode
            driver.FindElement(By.Name("postcode")).SendKeys("1000");

            //fill city
            driver.FindElement(By.Name("city")).SendKeys("TestCity");

            //fill state
            driver.FindElement(By.Name("state")).SendKeys("TestState");

            //select country

            new SelectElement(driver.FindElement(By.Name("country"))).SelectByText("Bulgaria");

            //fill telephone
            driver.FindElement(By.Name("telephone")).SendKeys("0123456789");

            //fill fax
            driver.FindElement(By.Name("fax")).SendKeys("9876543210");

            //fill Newsletter

            driver.FindElement(By.Name("newsletter")).Click();

            //fill password
            driver.FindElement(By.Name("password")).SendKeys("Test1234");

            //confirm password
            driver.FindElement(By.Name("confirmation")).SendKeys("Test1234");


            //click continue sibling
            driver.FindElements(By.XPath("//span[@class='ui-button-icon-primary ui-icon ui-icon-person']//following-sibling::span"))[1].Click();

            //Assert registration is successful
            Assert.That(driver.FindElement(By.XPath("//h1")).Text, Is.EqualTo("Your Account Has Been Created!"));

            //logout
            driver.FindElement(By.LinkText("Log Off")).Click();

            //click continue after logout
            driver.FindElement(By.LinkText("Continue")).Click();

            //User created Successfully

            Console.WriteLine("User Created Successfully");

        }


        [TearDown]
        public void TearDown()
        {  
            driver.Quit();
            driver.Dispose(); 
        } 
        
    }
}
