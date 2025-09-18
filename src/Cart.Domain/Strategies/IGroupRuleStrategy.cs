using Cart.Domain.Enums;

namespace Cart.Domain.Strategies;

public interface IGroupRuleStrategy
{
    VerifyValue Kind { get; }
    bool Validate(int selected, int target);
}

public sealed class EqualThanRule : IGroupRuleStrategy
{
    public VerifyValue Kind => VerifyValue.EqualThan;
    public bool Validate(int selected, int target) => selected == target;
}

public sealed class LowerEqualThanRule : IGroupRuleStrategy
{
    public VerifyValue Kind => VerifyValue.LowerEqualThan;
    public bool Validate(int selected, int target) => selected <= target;
}

public interface IGroupRuleStrategyResolver
{
    IGroupRuleStrategy Resolve(VerifyValue v);
}

public sealed class GroupRuleStrategyResolver : IGroupRuleStrategyResolver
{
    readonly IEnumerable<IGroupRuleStrategy> _all;
    public GroupRuleStrategyResolver(IEnumerable<IGroupRuleStrategy> all) => _all = all;
    public IGroupRuleStrategy Resolve(VerifyValue v) => _all.First(x => x.Kind == v);
}
