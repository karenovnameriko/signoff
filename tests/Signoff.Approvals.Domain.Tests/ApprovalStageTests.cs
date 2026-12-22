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
    
}