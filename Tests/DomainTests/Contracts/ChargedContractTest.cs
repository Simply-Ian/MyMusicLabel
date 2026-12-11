using MyMusicLabel.Domain.Contracts;

namespace Tests.DomainTests.Contracts;

public class ChargedContractTest
{
    [Test]
    public void TestCalculatePayments()
    {
        var charge = 0.1m;
        var contract = new ChargedContract(charge);
        var income = 123m;

        var payments = contract.CalculatePayments(income, DateOnly.MinValue, DateOnly.MaxValue);
        
        Assert.That(payments, Is.InRange(charge*income - 1e-5m, charge*income + 1e-5m)); // Assert-метод
    }
}