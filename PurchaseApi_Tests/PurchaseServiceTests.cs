using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using PurchaseApi.Data;
using PurchaseApi.Models;
using PurchaseApi.Services;

namespace PurcjaseApi_Tests
{
    [TestFixture]
    public class PurchaseServiceTests
    {
        private static AppDbContext GetInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Test]
        public async Task CreateAsync_Should_Create_And_Save_Purchase()
        {
            var db = GetInMemoryDb();
            var treasuryMock = new Mock<ITreasuryClient>();
            var service = new PurchaseService(db, treasuryMock.Object);

            var result = await service.CreateAsync("Test Purchase", DateOnly.FromDateTime(DateTime.UtcNow), 100.25m);

            result.Should().NotBeNull();
            result.Id.Should().NotBe(Guid.Empty);
            db.Purchases.Should().ContainSingle();
        }

        [Test]
        public async Task ConvertAsync_Should_Use_Cached_ExchangeRate_When_Available()
        {
            var db = GetInMemoryDb();

            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                Description = "Test",
                TransactionDate = DateOnly.FromDateTime(DateTime.UtcNow),
                AmountUsd = 100m
            };
            db.Purchases.Add(purchase);

            var rate = new ExchangeRate
            {
                Currency = "EUR",
                RateDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
                Rate = 0.9m,
                Source = "Mock"
            };
            db.ExchangeRates.Add(rate);
            await db.SaveChangesAsync();

            var treasuryMock = new Mock<ITreasuryClient>();
            var service = new PurchaseService(db, treasuryMock.Object);

            var result = await service.ConvertAsync(purchase.Id, "EUR");

            result.AmountTargetCurrency.Should().Be(90.00m);
            treasuryMock.Verify(t => t.GetRatesUpToDateAsync(It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()), Times.Never);
        }

        [Test]
        public async Task ConvertAsync_Should_Fetch_And_Cache_Rate_When_Not_In_Db()
        {
            var db = GetInMemoryDb();

            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                Description = "Test 2",
                TransactionDate = DateOnly.FromDateTime(DateTime.UtcNow),
                AmountUsd = 100m
            };
            db.Purchases.Add(purchase);
            await db.SaveChangesAsync();

            var treasuryMock = new Mock<ITreasuryClient>();
            treasuryMock.Setup(t => t.GetRatesUpToDateAsync("EUR", It.IsAny<DateOnly>(), It.IsAny<DateOnly>()))
                .ReturnsAsync(new List<ExchangeRate>
                {
                    new() { Currency = "EUR", RateDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)), Rate = 0.85m, Source = "MockedAPI" }
                });

            var service = new PurchaseService(db, treasuryMock.Object);

            var result = await service.ConvertAsync(purchase.Id, "EUR");

            result.AmountTargetCurrency.Should().Be(85.00m);
            db.ExchangeRates.Should().ContainSingle(e => e.Currency == "EUR");
        }

        [Test]
        public async Task ConvertAsync_Should_Throw_When_No_Rate_Available()
        {
            var db = GetInMemoryDb();

            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                Description = "Test 3",
                TransactionDate = DateOnly.FromDateTime(DateTime.UtcNow),
                AmountUsd = 100m
            };
            db.Purchases.Add(purchase);
            await db.SaveChangesAsync();

            var treasuryMock = new Mock<ITreasuryClient>();
            treasuryMock.Setup(t => t.GetRatesUpToDateAsync("JPY", It.IsAny<DateOnly>(), It.IsAny<DateOnly>()))
                .ReturnsAsync(new List<ExchangeRate>());

            var service = new PurchaseService(db, treasuryMock.Object);

            Func<Task> act = async () => await service.ConvertAsync(purchase.Id, "JPY");

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*No exchange rate available*");
        }
    }
}
