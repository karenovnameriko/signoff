namespace Signoff.Approvals.Domain;

public class ApprovalStage
{
    public string Name { get; }
    public IEnumerable<Guid> ApproverIds { get; }

    public ApprovalStage(string name, IEnumerable<Guid> approverIds)
    {
        Name = name;
        ApproverIds = approverIds.ToList();
    }
}