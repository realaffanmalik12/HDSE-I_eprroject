namespace NGO.Models;

public enum InvitationStatus
{
    Pending,
    Sent,
    Joined
}

public sealed class InvitationListItem
{
    public int Id { get; init; }
    public string SenderUserId { get; init; } = string.Empty;
    public string InviterName { get; init; } = string.Empty;
    public string InviterEmail { get; init; } = string.Empty;
    public string RecipientEmail { get; init; } = string.Empty;
    public string? PersonalMessage { get; init; }
    public bool IsSent { get; init; }
    public DateTime SentAt { get; init; }
    public string? JoinedName { get; init; }
    public DateTime? JoinedAt { get; init; }

    public InvitationStatus Status => JoinedAt.HasValue
        ? InvitationStatus.Joined
        : IsSent
            ? InvitationStatus.Sent
            : InvitationStatus.Pending;
}

public sealed class InviterSummary
{
    public string SenderUserId { get; init; } = string.Empty;
    public string SenderName { get; init; } = string.Empty;
    public string SenderEmail { get; init; } = string.Empty;
    public int Total { get; init; }
    public int Joined { get; init; }
    public int Awaiting { get; init; }
    public int Pending { get; init; }
}

public sealed class AdminInvitationsViewModel
{
    public IReadOnlyList<InvitationListItem> Invitations { get; init; } = [];
    public IReadOnlyList<InviterSummary> Inviters { get; init; } = [];

    public int Total => Invitations.Count;
    public int Joined => Invitations.Count(item => item.Status == InvitationStatus.Joined);
    public int Awaiting => Invitations.Count(item => item.Status == InvitationStatus.Sent);
    public int Pending => Invitations.Count(item => item.Status == InvitationStatus.Pending);
}
