using OpenQA.Selenium;

namespace ParaBankTests.Pages
{
    public class AccountOverviewPage : BasePage
    {
        private By accountsOverviewHeader = By.XPath("//h1[contains(text(),'Accounts Overview')]");
        private By logoutLink = By.LinkText("Log Out");
        private By transferFundsLink = By.LinkText("Transfer Funds");
        private By billPayLink = By.LinkText("Bill Pay");
        private By openAccountLink = By.LinkText("Open New Account");
        private By findTransactionsLink = By.LinkText("Find Transactions");
        private By accountsOverviewLink = By.LinkText("Accounts Overview");

        // Locators cho bảng tài khoản (Account Table)
        private By accountRows = By.XPath("//table[@id='accountTable']//tr[td[a[contains(@href, 'activity.htm')]]]");
        private By firstAccountLink = By.XPath("(//table[@id='accountTable']//a[contains(@href, 'activity.htm')])[1]");
        private By totalBalance = By.XPath("//td[contains(., 'Total') or contains(., 'total')]/following-sibling::td[contains(., '$')]");

        public AccountOverviewPage(IWebDriver driver) : base(driver) { }

        public bool IsAtAccountOverview() => IsDisplayed(accountsOverviewHeader);
        public bool IsLogoutVisible() => IsDisplayed(logoutLink);

        public void Logout() => Click(logoutLink);
        public void GoToTransferFunds() => Click(transferFundsLink);
        public void GoToBillPay() => Click(billPayLink);
        public void GoToOpenAccount() => Click(openAccountLink);
        public void GoToFindTransactions() => Click(findTransactionsLink);
        public void GoToAccountOverview() => Click(accountsOverviewLink);

        public bool IsTransferFundsLinkDisplayed() => IsDisplayed(transferFundsLink);
        public bool IsBillPayLinkDisplayed() => IsDisplayed(billPayLink);
        public bool IsOpenAccountLinkDisplayed() => IsDisplayed(openAccountLink);

        // Các hàm hỗ trợ Test Case Account Overview
        public int GetAccountRowsCount() 
        {
            WaitForElementVisible(firstAccountLink);
            return driver.FindElements(accountRows).Count;
        }

        public string GetTotalBalance() 
        {
            return GetText(totalBalance);
        }

        public void ClickFirstAccount() 
        {
            Click(firstAccountLink);
        }

        public string GetFirstAccountId()
        {
            WaitForElementVisible(firstAccountLink);
            return driver.FindElement(firstAccountLink).Text;
        }

        public bool IsAccountInList(string accountId)
        {
            WaitForElementVisible(firstAccountLink);
            var rows = driver.FindElements(accountRows);
            foreach(var row in rows)
            {
                if(row.Text.Contains(accountId)) return true;
            }
            return false;
        }

        public string GetBalanceForAccount(string accountId)
        {
            WaitForElementVisible(firstAccountLink);
            var rows = driver.FindElements(accountRows);
            foreach(var row in rows)
            {
                if(row.Text.Contains(accountId))
                {
                    var cols = row.FindElements(By.TagName("td"));
                    if(cols.Count >= 2) return cols[1].Text;
                }
            }
            return null;
        }
    }
}
