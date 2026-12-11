using MyMusicLabel.Domain.Contracts;
using MyMusicLabel.Domain.Exceptions;
using Moq;

namespace Tests.DomainTests.Contracts;

public class PersistentContractTests
{
    [Test]
    public void TestCannotBreakContractBeforeItIsSigned()
    {
        var imp = new FixedSumContract(0);
        var signDate = DateOnly.FromDateTime(DateTime.Now);
        var contract = new PersistentContract(imp, signDate, 1);
        var intendedBreakDate = signDate.AddDays(-1);

        Assert.Throws<ContractInactiveException>(() => contract.Break(intendedBreakDate));
    }

    [Test]
    public void TestCannotBreakUnfulfilledContract()
    {
        var imp = new FixedSumContract(0);
        var contract = new PersistentContract(imp, DateOnly.FromDateTime(DateTime.Now), 2);
        contract.AddNewRelease(Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Now).AddDays(1));
        
        Assert.Throws<ContractNotFulfilledException>(() => contract.Break(DateOnly.FromDateTime(DateTime.Now)));
    }

    [Test]
    public void TestContractIsInactiveBeforeItIsSigned()
    {
        var imp = new FixedSumContract(0);
        var signDate = DateOnly.FromDateTime(DateTime.Now);
        var contract = new PersistentContract(imp, signDate, 1);
        var probeDate = signDate.AddDays(-1);
        
        Assert.That(contract.IsActiveToDate(probeDate), Is.False);
    }

    [Test]
    public void TestContractBecomesInactiveAfterAllReleasesArePublished()
    {
        var imp = new FixedSumContract(0);
        var signDate = DateOnly.FromDateTime(DateTime.Now);
        var contract = new PersistentContract(imp, signDate, 1);
        
        contract.AddNewRelease(Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Now));
        
        Assert.That(contract.IsActiveToDate(DateOnly.FromDateTime(DateTime.Now)), Is.False); // Assert-метод
    }

    [Test]
    public void TestCannotAddReleaseToInactiveContract()
    {
        var imp = new FixedSumContract(0);
        var signDate = DateOnly.FromDateTime(DateTime.Now).AddDays(1);
        var contract = new PersistentContract(imp, signDate, 1);
        
        Assert.Throws<ContractInactiveException>(() => contract.AddNewRelease(
            Guid.NewGuid(), 
            DateOnly.FromDateTime(DateTime.Now))
        );
    }

    [Test]
    public void TestOccurenceOfPaymentConditionIsRecorded()
    {
        var mock = new Mock<IContractImplementation>();
        var contract = new PersistentContract(mock.Object, DateOnly.FromDateTime(DateTime.Now), 2);
        var releasePublicationDate =  DateOnly.FromDateTime(DateTime.Now).AddDays(1);
        
        contract.AddNewRelease(Guid.NewGuid(), releasePublicationDate);
        
        mock.Verify(imp => imp.AddOccurenceOfPaymentConditionDate(releasePublicationDate));
    }

    [Test]
    public void TestPaymentsCalculationCalled()
    {
        var mock = new Mock<IContractImplementation>();
        DateOnly startDate = DateOnly.Parse("2026-01-01"), endDate = DateOnly.Parse("2026-01-12");
        mock.Setup(imp => imp.CalculatePayments(
                It.IsAny<decimal>(), startDate, endDate
            )
        ).Returns(10u);
        var contract = new PersistentContract(mock.Object, DateOnly.FromDateTime(DateTime.Now), 2);
        decimal income = 123;
        
        contract.CalculatePayments(income, startDate, endDate);
        
        mock.Verify(imp => imp.CalculatePayments(income, startDate, endDate));
    }
}