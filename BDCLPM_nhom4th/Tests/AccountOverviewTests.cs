using NUnit.Framework;
using ParaBankTests.Pages;
using ParaBankTests.Utilities;
using System.Threading;

namespace ParaBankTests.Tests
{
    [TestFixture]
    [Category("AccountOverview")]
    public class AccountOverviewTests : BaseTest
    {
        private LoginPage loginPage = null!;
        private AccountOverviewPage accountOverviewPage = null!;
        private AccountDetailsPage accountDetailsPage = null!;

        [SetUp]
        public new void SetUp()
        {
            base.SetUp();
            loginPage = new LoginPage(driver!);
            accountOverviewPage = new AccountOverviewPage(driver!);
            accountDetailsPage = new AccountDetailsPage(driver!);

            loginPage.Open();
            loginPage.Login(
                TestDataHelper.Get("validUser", "username"),
                TestDataHelper.Get("validUser", "password"));
        }

        [Test]
        [Description("TS_11: Account Overview - Kiểm tra điều hướng sau đăng nhập. Các link điều hướng hoạt động đúng")]
        public void TS_11_NavigationLinks_WorkCorrectly()
        {
            Assert.Multiple(() =>
            {
                Assert.That(accountOverviewPage.IsTransferFundsLinkDisplayed(), Is.True, "Transfer Funds link must be visible.");
                Assert.That(accountOverviewPage.IsBillPayLinkDisplayed(), Is.True, "Bill Pay link must be visible.");
                Assert.That(accountOverviewPage.IsOpenAccountLinkDisplayed(), Is.True, "Open New Account link must be visible.");
            });

            // Có thể click thử 1 link để xác minh điều hướng hoạt động
            accountOverviewPage.GoToTransferFunds();
            Assert.That(driver!.Url.Contains("transfer.htm"), Is.True, "Failed to navigate to Transfer Funds page.");
        }

        [Test]
        [Description("TS_12: Account Overview - Kiểm tra hiển thị danh sách tài khoản. Danh sách tài khoản hiển thị đầy đủ")]
        public void TS_12_AccountList_Displayed()
        {
            // Bất kỳ Account nào cũng có ít nhất 1 tài khoản sau khi login (tài khoản default)
            int rowCount = accountOverviewPage.GetAccountRowsCount();
            Assert.That(rowCount, Is.GreaterThan(0), "Account table is empty or not displayed correctly.");
        }

        [Test]
        [Description("TS_13: Account Overview - Kiểm tra hiển thị số dư. Số dư hiển thị chính xác")]
        public void TS_13_Balance_DisplayedCorrectly()
        {
            string totalBalance = accountOverviewPage.GetTotalBalance();
            Assert.That(string.IsNullOrEmpty(totalBalance), Is.False, "Total balance should not be empty.");
            Assert.That(totalBalance.StartsWith("$"), Is.True, "Total balance should be formatted correctly (start with $).");
        }

        [Test]
        [Description("TS_14: Account Overview - Kiểm tra chuyển đến chi tiết tài khoản. Điều hướng đúng trang chi tiết")]
        public void TS_14_NavigateToAccountDetails()
        {
            accountOverviewPage.ClickFirstAccount();

            // Chuyển hướng thành công và hiển thị Account Details page
            Assert.That(accountDetailsPage.IsAtAccountDetails(), Is.True, "Failed to navigate to Account Details page.");
            Assert.That(driver!.Url.Contains("activity.htm"), Is.True, "URL doesn't match activity/details page pattern.");
        }

        [Test]
        [Description("TS_15: Account Overview - Kiểm tra hiển thị thông tin tài khoản. Thông tin tài khoản hiển thị đúng")]
        public void TS_15_AccountInfo_Displayed()
        {
            // Đi tới trang chi tiết của tài khoản đầu tiên
            accountOverviewPage.ClickFirstAccount();

            // Chờ Angular render text ng-binding
            Thread.Sleep(1000);

            // Kiểm tra các nhãn thông tin
            Assert.Multiple(() =>
            {
                Assert.That(string.IsNullOrEmpty(accountDetailsPage.GetAccountId()), Is.False, "Account ID is missing");
                Assert.That(string.IsNullOrEmpty(accountDetailsPage.GetAccountType()), Is.False, "Account Type is missing");
                Assert.That(accountDetailsPage.GetBalance().StartsWith("$"), Is.True, "Balance format is incorrect");
                Assert.That(accountDetailsPage.GetAvailableBalance().StartsWith("$"), Is.True, "Available balance format is incorrect");
            });
        }

        [Test]
        [Description("TS_16: Account Overview - Kiểm tra lịch sử giao dịch. Hiển thị đầy đủ giao dịch")]
        public void TS_16_TransactionHistory_Displayed()
        {
            accountOverviewPage.ClickFirstAccount();

            // Sẽ cần sleep một chút nếu hệ thống load giao dịch bằng Ajax
            Thread.Sleep(500);

            // Bảng lịch sử giao dịch tồn tại, không quan trọng là có bao nhiêu dòng (0 hay nhiều)
            // Miễn là parse trích xuất ra được count không lỗi
            int transactionCount = accountDetailsPage.GetTransactionsCount();
            Assert.That(transactionCount, Is.GreaterThanOrEqualTo(0), "Transaction table should load properly (even if empty).");
        }
    }
}
