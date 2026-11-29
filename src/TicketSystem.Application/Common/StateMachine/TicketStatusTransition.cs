using System.Collections.Frozen;

namespace TicketSystem.Application.Common.StateMachine;

public static class TicketStatusTransition
{
    private static readonly FrozenDictionary<TicketStatus, FrozenSet<TicketStatus>> Rules =
        new Dictionary<TicketStatus, HashSet<TicketStatus>>
        {
            [TicketStatus.Open] =
        [
            TicketStatus.InProgress,
            TicketStatus.Resolved,
            TicketStatus.Closed,
            TicketStatus.PendingUser
        ],
            [TicketStatus.InProgress] =
        [
            TicketStatus.Resolved,
            TicketStatus.PendingUser,
            TicketStatus.Closed
        ],
            [TicketStatus.PendingUser] =
        [
            TicketStatus.InProgress,
            TicketStatus.Closed
        ],
            [TicketStatus.Resolved] =
        [
            TicketStatus.Reopened,
            TicketStatus.Closed
        ],
            [TicketStatus.Reopened] =
        [
            TicketStatus.InProgress,
            TicketStatus.Resolved
        ],
            [TicketStatus.Closed] = []
        }.ToFrozenDictionary(
        pair => pair.Key,
        pair => pair.Value.ToFrozenSet());

    /// <summary>
    /// 仅判断是否允许流转，不抛异常，适合前端按钮是否置灰
    /// </summary>
    public static bool CanTransition(TicketStatus from, TicketStatus to)
    {
        if (from == to) return false;
        return Rules.TryGetValue(from, out var targets) && targets.Contains(to);
    }

    /// <summary>
    /// 校验状态流转是否合法，并返回具体的结果和提示信息
    /// </summary>
    public static (bool IsAllowed, ErrorCodeEnum ErrorCode, string Message) TryTransition(TicketStatus from, TicketStatus to)
    {
        if (from == to)
            return (false, ErrorCodeEnum.StatusNotChanged, string.Format(ExceptionMessages.TicketStatusNotChangedFormat, from));

        if (!CanTransition(from, to))
            return (false, ErrorCodeEnum.InvalidStatusTransition, string.Format(ExceptionMessages.InvalidTicketStatusTransitionFormat, from, to));

        return (true, ErrorCodeEnum.Unknown, string.Empty);
    }

    /// <summary>
    /// 获取某个状态下所有可流转的目标状态，常用于给前端返回操作按钮
    /// </summary>
    public static IReadOnlyCollection<TicketStatus> GetNextStatuses(TicketStatus from)
    {
        return Rules.TryGetValue(from, out var targets)
            ? targets
            : FrozenSet<TicketStatus>.Empty;
    }
}