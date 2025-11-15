using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace DropDown
{
    public class DropDown
    {
        WebDriver driver;
        private object manufNames;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Url = "http://practice.bpbonline.com/";
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10); // Implicit Wait of 10 seconds
        }
        [TearDown]
        public void Teardown()
        {
            driver.Quit();
            driver.Dispose();
        }
        [Test]
        public void ExtractInformationOnDropDownOption()
        {
            string path = System.IO.Directory.GetCurrentDirectory() + "/manufacturers.txt"; // File path to save the manufacturers

            if (File.Exists(path))
            {
                File.Delete(path); // Delete the file if it already exists
            }

            SelectElement manufDropdown = new SelectElement(driver.FindElement(By.Name("manufacturers_id"))); // Locate the dropdown element

            IList<IWebElement> allManufOptions = manufDropdown.Options; // Get all options in the dropdown

            List<string> manufNames = new List<string>(); // List to store manufacturer names
            foreach (IWebElement option in allManufOptions)
            {
                manufNames.Add(option.Text); // Add each manufacturer name to the list
            }
            manufNames.RemoveAt(0); // Remove the first option (usually a placeholder)

            foreach (var option in manufNames)
            {
                manufDropdown.SelectByText(option);

                if (driver.PageSource.Contains("There are no products available in this category."))
                {
                    File.AppendAllText(path, $"The manufacturer '{option}' has no product");
                }
                else
                {
                    IWebElement productsTable = driver.FindElement(By.ClassName("productListingData")); // Locate the products table

                    File.AppendAllText(path, $"\n\n The manufacture {option} product are listed below -- \n");
                }

                IReadOnlyCollection<IWebElement> tableRows = driver.FindElements(By.ClassName("productListingData")); // Get all products

                foreach (IWebElement row in tableRows)
                {
                    string productName = row.FindElement(By.ClassName("productName")).Text; // Extract product name
                    File.AppendAllText(path, productName + "\n"); // Write product name to file
                }
            }
        }
        }
    }
