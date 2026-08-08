using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;
using Xunit;

namespace SchoolERP.Application.Tests.FeeManagement;

[Trait("Category", "FeeApplication")]
public class CreateSettlementCommandHandlerTests
{
    private readonly Mock<IFeeManagementDbContext> _mockContext;
    private readonly CreateSettlementCommandHandler _handler;

    public CreateSettlementCommandHandlerTests()
    {
        _mockContext = new Mock<IFeeManagementDbContext>();
        _handler = new CreateSettlementCommandHandler(_mockContext.Object);
    }

    [Fact]
    public async Task Handle_SameRequestIdTwice_ShouldReturnSameIdWithoutSaving()
    {
        // Arrange (Replay attack simulation)
        var requestId = Guid.NewGuid();
        var existingSettlement = new FinancialSettlement(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), requestId, SettlementType.FeePayment, new CashPayment(100m, DateTimeOffset.UtcNow), Guid.NewGuid());
        
        _mockContext.Setup(c => c.GetFinancialSettlementByRequestIdAsync(requestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingSettlement);

        var request = new CreateSettlementCommand(
            existingSettlement.OrganizationId,
            existingSettlement.StudentId,
            existingSettlement.AcademicSessionId,
            requestId,
            "FeePayment",
            100m,
            DateTimeOffset.UtcNow,
            "Cash",
            null, null, null, null, null, null, null, null, null, null
        );

        // Act
        var resultId = await _handler.Handle(request, CancellationToken.None);

        // Assert
        resultId.Should().Be(existingSettlement.Id);
        _mockContext.Verify(c => c.AddFinancialSettlement(It.IsAny<FinancialSettlement>()), Times.Never);
        _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_SameRequestIdDifferentPayload_ShouldThrow()
    {
        // Arrange
        var requestId = Guid.NewGuid();
        var existingSettlement = new FinancialSettlement(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), requestId, SettlementType.FeePayment, new CashPayment(100m, DateTimeOffset.UtcNow), Guid.NewGuid());
        
        _mockContext.Setup(c => c.GetFinancialSettlementByRequestIdAsync(requestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingSettlement);

        // Different amount (200m instead of 100m)
        var request = new CreateSettlementCommand(
            existingSettlement.OrganizationId,
            existingSettlement.StudentId,
            existingSettlement.AcademicSessionId,
            requestId,
            "FeePayment",
            200m,
            DateTimeOffset.UtcNow,
            "Cash",
            null, null, null, null, null, null, null, null, null, null
        );

        // Act & Assert
        var action = async () => await _handler.Handle(request, CancellationToken.None);
        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*different payload*");
    }

    [Fact]
    public void PaymentMethod_CorruptedJson_ShouldThrowJsonException()
    {
        var corruptedJson = @"{ ""Type"": ""Cash"", ""Amount"": ""not-a-number"", ""Date"": ""invalid-date"" }";
        
        var action = () => JsonSerializer.Deserialize<PaymentMethod>(corruptedJson);
        action.Should().Throw<Exception>();
    }
}
