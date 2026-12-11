using MoreLinq;
using MyMusicLabel.Domain.Contracts;

namespace Tests.DomainTests.Contracts;

[TestOf(typeof(FixedSumContract))]
public class FixedSumContractTest
{
    const decimal price = 10u;
    
    [Test]
    [TestCase(100, "2026-01-03", "2026-12-20", ExpectedResult = 30)]
    [TestCase(1000, "2026-01-03", "2026-12-20", ExpectedResult = 30, Description = "Payments by a fixed contract do not depend on income amount")]
    [TestCase(100, "2026-12-22", "2026-12-23", ExpectedResult = 0, Description = "Empty period")]
    [TestCase(100, "2026-12-20", "2026-01-03", ExpectedResult = 0, Description = "Swapped start and end")]
    [TestCase(100, "2026-01-01", "2026-12-20", ExpectedResult = 40, Description = "Start inclusive")]
    [TestCase(100, "2026-01-02", "2026-12-21", ExpectedResult = 40, Description = "End inclusive")]
    [TestCase(100, "2026-01-01", "2026-12-21", ExpectedResult = 50, Description = "Both ends inclusive")]
    [TestCase(100, "2026-12-31", "2026-12-31", ExpectedResult = 20, Description = "Handling duplicates")]
    public decimal TestPaymentsCalculation(decimal totalIncome, string startDate, string endDate)
    {
        var contract = new FixedSumContract(price);
        string[] releaseDates =
        [
            "2026-01-01",
            "2026-02-01",
            "2026-02-15",
            "2026-09-30",
            "2026-12-21",
            
            "2026-12-31",
            "2026-12-31"
        ];
        releaseDates.ForEach(
            dateStr => contract.AddOccurenceOfPaymentConditionDate(DateOnly.Parse(dateStr))
        );

        return contract.CalculatePayments(totalIncome, DateOnly.Parse(startDate), DateOnly.Parse(endDate));
    }
}