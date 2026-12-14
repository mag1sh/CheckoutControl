using CheckoutControl.Core;
using Moq;
using NUnit.Framework;
using System.ComponentModel.DataAnnotations;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{
    // Един примерен тест. НЕ го изтривайте.
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(150m);

        // Assert
        Assert.That(actual, Is.True);
    }

    [TestCase(99, false)]
    [TestCase(100, true)]
    [TestCase(101, true)]
    public void IsFreeDelivery_DifferentAmount_ReturnsExpected(decimal amount, bool expected)
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);
        var result = checkout.IsFreeDelivery(amount);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void IsFreeDelivery_NegativeAmount_ThrowsException()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);
        Assert.Throws<ArgumentOutOfRangeException>(() => checkout.IsFreeDelivery(-1m));
    }

    [Test]
    public void CalculateFinalPrice_ValidPromocode_ReturnsResult()
    {
        var discountMock = new Mock<IDiscountService>();
        discountMock.Setup(d => d.GetDiscount("SAVE10")).Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);
        var result = checkout.CalculateFinalPrice(80m, "SAVE10");
        Assert.That(result, Is.EqualTo(70m));

        discountMock.Verify(x => x.GetDiscount("SAVE10"), Times.Once());
    }

    [Test]
    public void CalculateFinalPrice_Amount80NoDiscount_ReturnsResult()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        var result = checkout.CalculateFinalPrice(80m, "");
        Assert.That(result, Is.EqualTo(80m));


        discountMock.Verify(x => x.GetDiscount(It.IsAny<string>()), Times.Never());
    }

    // ТУК ДОБАВЕТЕ СВОИТЕ ТЕСТОВЕ.
    // 1) [TestCase] за 99, 100 и 101
    // 2) Assert.Throws при отрицателна сума
    // 3) Setup / Returns + Assert.That за промокод SAVE10
    // 4) Verify / Times.Once за SAVE10
    // 5) Verify / Times.Never за празен промокод
}
