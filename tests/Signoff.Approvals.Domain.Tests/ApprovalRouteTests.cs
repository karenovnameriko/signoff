namespace Signoff.Approvals.Domain.Tests;

public class ApprovalRouteTests
{
    [Fact]
    public void Route_AllStagesApproved_RouteIsApproved()
    {
        var lawyerId = Guid.NewGuid();
        var accountantId = Guid.NewGuid();

        var lawyerStage = new ApprovalStage("Юристы", new[] { lawyerId });
        var accountantStage = new ApprovalStage("Бухгалтерия", new[] { accountantId });

        var route = new ApprovalRoute(new[] { lawyerStage, accountantStage });

        route.Decide(lawyerId, DecisionType.Approved);
        route.Decide(accountantId, DecisionType.Approved);

        Assert.Equal(StageStatus.Approved, route.Status);
    }

    [Fact]
    public void Route_OneStageRejected_RouteIsRejected()
    {
        var lawyerId = Guid.NewGuid();
        var accountantId = Guid.NewGuid();

        var lawyerStage = new ApprovalStage("Юристы", new[] { lawyerId });
        var accountantStage = new ApprovalStage("Бухгалтерия", new[] { accountantId });

        var route = new ApprovalRoute(new[] { lawyerStage, accountantStage });

        route.Decide(lawyerId, DecisionType.Rejected);

        Assert.Equal(StageStatus.Rejected, route.Status);
    }
    
    [Fact]
    public void Route_NotAllStagesApproved_RouteIsPending()
    {
        var lawyerId = Guid.NewGuid();
        var accountantId = Guid.NewGuid();

        var lawyerStage = new ApprovalStage("Юристы", new[] { lawyerId });
        var accountantStage = new ApprovalStage("Бухгалтерия", new[] { accountantId });

        var route = new ApprovalRoute(new[] { lawyerStage, accountantStage });

        route.Decide(lawyerId, DecisionType.Approved);

        Assert.Equal(StageStatus.Pending, route.Status);
    }
    
    [Fact]
    public void Route_SecondApproverCannotDecideBeforeFirstStageIsApproved()
    {
        var lawyerId = Guid.NewGuid();
        var accountantId = Guid.NewGuid();

        var lawyerStage = new ApprovalStage("Юристы", new[] { lawyerId });
        var accountantStage = new ApprovalStage("Бухгалтерия", new[] { accountantId });

        var route = new ApprovalRoute(new[] { lawyerStage, accountantStage });

        Assert.Throws<ArgumentException>(() =>
            route.Decide(accountantId, DecisionType.Approved));
    }
}