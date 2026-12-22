namespace Signoff.Approvals.Domain;

public class ApprovalStage
{
    public string Name { get; }
    public IReadOnlyList<Guid> ApproverIds { get; }

    private readonly Dictionary<Guid, DecisionType> _decisions = new ();
    
    public ApprovalStage(string name, IEnumerable<Guid> approverIds)
    {
        Name = name;
        ApproverIds = approverIds.ToList();
    }
    
    public void Decide(Guid approverId, DecisionType decision)
    {
        _decisions[approverId] = decision;
    }
    
    public StageStatus Status
    {
        get
        {
            if (_decisions.Values.Contains(DecisionType.Approved))
            return StageStatus.Approved;

            if (ApproverIds.All(id => _decisions.TryGetValue(id, out var d) && d == DecisionType.Rejected))
                return StageStatus.Rejected;

            return StageStatus.Pending;
        }
    }

}