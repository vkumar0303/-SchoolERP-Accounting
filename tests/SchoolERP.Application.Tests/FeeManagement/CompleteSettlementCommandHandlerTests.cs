using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.FeeManagement.DTOs;
using SchoolERP.Application.FeeManagement.Interfaces;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Application.Tests.FeeManagement;

[Trait("Category", "FeeApplication")]
public class CompleteSettlementCommandHandlerTests
{
    private readonly Mock<IFeeManagementDbContext> _mockContext;
    private readonly Mock<ISequenceGenerator<FinancialSettlement>> _mockSequenceGenerator;
    private readonly Mock<ISettlementAccountingBridge> _mockBridge;
    private readonly CompleteSettlementCommandHandler _handler;

    public CompleteSettlementCommandHandlerTests()
    {
        _mockContext = new Mock<IFeeManagementDbContext>();
        _mockSequenceGenerator = new Mock<ISequenceGenerator<FinancialSettlement>>();
        _mockBridge = new Mock<ISettlementAccountingBridge>();
        
        _handler = new CompleteSettlementCommandHandler(
            _mockContext.Object,
            _mockSequenceGenerator.Object,
            _mockBridge.Object
        );
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldCompleteAndPostToBridge()
    {
        // Arrange
        var settlementId = Guid.NewGuid();
        var requestId = Guid.NewGuid();
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var settlement = new FinancialSettlement(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        settlement.ValidateSettlement();
        
        // Setup allocation (using reflection or just manually simulating state)
        var strategy = new FifoAllocationStrategy();
        settlement.Allocate(new List<FeeDemand>(), strategy); // Transition to Allocated

        _mockContext.Setup(c => c.GetFinancialSettlementAsync(settlementId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(settlement);

        _mockSequenceGenerator.Setup(g => g.GenerateNextAsync(It.IsAny<SequenceContext>()))
            .ReturnsAsync("RCPT-001");

        var request = new CompleteSettlementCommand(settlementId);

        // Act
        await _handler.Handle(request, CancellationToken.None);

        // Assert
        settlement.Status.Should().Be(SettlementStatus.Posted);
        
        _mockBridge.Verify(b => b.PostSettlementAsync(It.Is<SettlementPostingInstruction>(i => 
            i.CorrelationId == requestId &&
            i.ReceiptNumber == "RCPT-001" &&
            i.TotalAmount == 1000m
        ), It.IsAny<CancellationToken>()), Times.Once);

        _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2)); // Once before bridge, once after
    }
}
