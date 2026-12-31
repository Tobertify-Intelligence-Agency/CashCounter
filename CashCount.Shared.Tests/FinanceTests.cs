using CashCount.Shared.Models;
using Xunit;

namespace CashCount.Shared.Tests;

public class FinanceTests
{
    [Fact]
    public void CoinTotal_PreservesCents()
    {
        var coin = new Denomination(0.10m, "10c") { Quantity = 3 };

        Assert.Equal(0.30m, coin.Total);
    }

    [Fact]
    public void Ledger_KeepsAccountBalancesSeparateAndIncludesOpeningBalances()
    {
        var ledger = new AccountLedger
        {
            Accounts =
            [
                new() { Id = "cash", OpeningBalance = 20m },
                new() { Id = "bank", OpeningBalance = 100m }
            ],
            Transactions =
            [
                new() { AccountId = "cash", Direction = CashFlowDirection.Outgoing, Amount = 2.45m },
                new() { AccountId = "bank", Direction = CashFlowDirection.Incoming, Amount = 10.50m }
            ]
        };

        Assert.Equal(17.55m, ledger.GetAccountBalance("cash"));
        Assert.Equal(110.50m, ledger.GetAccountBalance("bank"));
        Assert.Equal(8.05m, ledger.NetFlow);
        Assert.Equal(128.05m, ledger.TotalBalance);
    }

    [Fact]
    public void TravelBalance_CanBeNegativeWhenExpensesExceedIncome()
    {
        var trip = new TravelCollection
        {
            Entries =
            [
                new() { Type = EntryType.Income, Amount = 50m },
                new() { Type = EntryType.Expense, Amount = 40m },
                new() { Type = EntryType.Expense, Amount = 12.35m }
            ]
        };

        Assert.Equal(-2.35m, trip.Balance);
    }
}
