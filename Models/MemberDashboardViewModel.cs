using NGO.Data;

namespace NGO.Models;

public sealed class MemberDashboardViewModel
{
    public ApplicationUser Member { get; init; } = null!;

    public IReadOnlyList<Donation> Donations { get; init; } = [];
    public decimal TotalDonated { get; init; }

    public IReadOnlyList<InvitationListItem> Invitations { get; init; } = [];
    public int InvitationsJoined => Invitations.Count(item => item.Status == InvitationStatus.Joined);
    public int InvitationsSent => Invitations.Count(item => item.Status == InvitationStatus.Sent);
    public int InvitationsPending => Invitations.Count(item => item.Status == InvitationStatus.Pending);

    public IReadOnlyList<ContactQuery> Queries { get; init; } = [];
    public int OpenQueryCount { get; init; }

    public IReadOnlyList<ProgramRegistration> Registrations { get; init; } = [];
}
