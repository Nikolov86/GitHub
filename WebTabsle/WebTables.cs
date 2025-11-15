using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Collections.ObjectModel;

namespace WebTabsle
{
    public class Tests

    {
        WebDriver driver;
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
        public void WebTablesElements()
        {
            // Navigate to Web Tables page
            IWebElement webTables = driver.FindElement(By.XPath("//div[@class='contentText']//table"));

            // Get all rows in the table body
            ReadOnlyCollection<IWebElement> tableRows = webTables.FindElements(By.XPath("//tbody/tr"));

            // Path to save the CSV file

            string path = System.IO.Directory.GetCurrentDirectory() + "/WebTableData.csv";
            // Create or overwrite the CSV file
            
            if (File.Exists(path)) // Check if file exists
            {
                File.Delete(path); // Delete existing file
            }

            // Loop through each row

            foreach (IWebElement tRow in tableRows)
            {
                ReadOnlyCollection<IWebElement> tableCols = tRow.FindElements(By.XPath(".//td")); // Get all cells in the current row
                foreach (IWebElement tCol in tableCols)
                {
                    //extract prduct name and price
                    string data = tCol.Text;
                    string[] productInfo = data.Split("\n"); // Split the text to get product name and price
                    string printProductInfo = productInfo[0].Trim() + "," + productInfo[1].Trim() + "\n"; // Format as CSV line 

                    // Append the product info to the CSV file
                    File.AppendAllText(path, printProductInfo);
                }

            }

            // Verify that the CSV file has been created and contains data
            Assert.That(File.Exists(path), Is.True, "CSV file was not created."); // Check if file exists
            Assert.That(new FileInfo(path).Length, Is.GreaterThan(0), "CSV file is empty."); // Check if file is not empty

        }
    }
}
