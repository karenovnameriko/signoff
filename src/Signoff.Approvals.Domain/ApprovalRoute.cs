namespace Signoff.Approvals.Domain;

public class ApprovalRoute
{
    public IReadOnlyList<ApprovalStage> Stages { get; }

    public void Decide(Guid approverId, DecisionType decision)
    {
        var currentStage = Stages.FirstOrDefault(
            stage => stage.Status == StageStatus.Pending);

        if (currentStage == null)
            throw new InvalidOperationException("Маршрут уже завершён.");

        currentStage.Decide(approverId, decision);
    }
    
    public StageStatus Status
    {
        get
        {
            if (Stages.Any(stage => stage.Status == StageStatus.Rejected))
                return StageStatus.Rejected;

            if (Stages.All(stage => stage.Status == StageStatus.Approved))
                return StageStatus.Approved;

            return StageStatus.Pending;
        }
    }

    public ApprovalRoute(IEnumerable<ApprovalStage> stages)
    {
        Stages = stages.ToList();
    }
}