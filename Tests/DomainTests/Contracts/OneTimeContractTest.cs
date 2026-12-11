using Moq;
using MyMusicLabel.Domain.Contracts;

namespace Tests.DomainTests.Contracts;

public class OneTimeContractTest
{
    [Test]
    public void TestPaymentConditionOccursWhenContractIsCreated()
    {
        var mock = new Mock<IContractImplementation>();
        var signDate = DateOnly.FromDateTime(DateTime.Now);
        
        new OneTimeContract(mock.Object, signDate);
        
        mock.Verify(imp => imp.AddOccurenceOfPaymentConditionDate(signDate));
    }

    [Test]
    public void TestCalculatePaymentsIsCalled()
    {
        var mock = new Mock<IContractImplementation>();
        var contract = new OneTimeContract(mock.Object, DateOnly.FromDateTime(DateTime.Now));
        const decimal income = 10m;
        var startDate = DateOnly.Parse("2026-01-01");
        var endDate = DateOnly.Parse("2026-12-01");
        
        contract.CalculatePayment(income, startDate, endDate);
        
        mock.Verify(imp => imp.CalculatePayments(income, startDate, endDate));
    }
}