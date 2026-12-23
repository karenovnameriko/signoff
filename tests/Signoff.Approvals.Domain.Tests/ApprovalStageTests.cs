namespace Signoff.Approvals.Domain.Tests;

public class ApprovalStageTests
{
    [Fact]
    public void Decide_SingleApproverApproves_StageIsApproved()
    {
        var approverId = Guid.NewGuid();
        var stage = new ApprovalStage("Юристы", new[] {approverId});
        
        stage.Decide(approverId, DecisionType.Approved);
        Assert.Equal(StageStatus.Approved, stage.Status);
    }
    
    [Fact]
    public void Decide_OnlyOneOfTwoApproves_StageIsPending()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var stage = new ApprovalStage("Бухгалтерия", new[] { first, second });
   
        //первый одобряет, второй молчит
        stage.Decide(first, DecisionType.Approved);
        //проверить, что статус Pending
        Assert.Equal(StageStatus.Pending, stage.Status);
    }
    
    [Fact]
    public void Decide_UnknownApprover_ThrowsArgumentException()
    {
        var approverId = Guid.NewGuid();
        var unknownApproverId = Guid.NewGuid();

        var stage = new ApprovalStage("Юристы", new[] { approverId });

        Assert.Throws<ArgumentException>(() =>
            stage.Decide(unknownApproverId, DecisionType.Approved));
    }
}


