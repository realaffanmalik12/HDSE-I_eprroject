using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;

namespace NGO.Services;

public sealed class InvitationDirectory(NGOContext context, UserManager<ApplicationUser> userManager)
{
    public async Task<IReadOnlyList<InvitationListItem>> ForSenderAsync(string senderId)
    {
        var invitations = await QueryInvitationsAsync()
            .Where(invitation => invitation.SenderUserId == senderId)
            .ToListAsync();
        var accounts = await LoadAccountsAsync();
        return invitations.Select(invitation => Map(invitation, accounts)).ToList();
    }

    public async Task<AdminInvitationsViewModel> AdminAsync()
    {
        var invitations = await QueryInvitationsAsync().ToListAsync();
        var accounts = await LoadAccountsAsync();
        var items = invitations.Select(invitation => Map(invitation, accounts)).ToList();

        var inviters = items
            .GroupBy(item => item.SenderUserId)
            .Select(group => new InviterSummary
            {
                SenderUserId = group.Key,
                SenderName = group.First().InviterName,
                SenderEmail = group.First().InviterEmail,
                Total = group.Count(),
                Joined = group.Count(item => item.Status == InvitationStatus.Joined),
                Awaiting = group.Count(item => item.Status == InvitationStatus.Sent),
                Pending = group.Count(item => item.Status == InvitationStatus.Pending)
            })
            .OrderByDescending(summary => summary.Total)
            .ThenBy(summary => summary.SenderName)
            .ToList();

        return new AdminInvitationsViewModel { Invitations = items, Inviters = inviters };
    }

    private IQueryable<FriendInvitation> QueryInvitationsAsync() => context.FriendInvitations
        .AsNoTracking()
        .Include(invitation => invitation.SenderUser)
        .OrderByDescending(invitation => invitation.SentAt);

    private async Task<Dictionary<string, ApplicationUser>> LoadAccountsAsync()
    {
        var accounts = await userManager.Users.AsNoTracking()
            .Where(user => user.Email != null && user.Email != "")
            .ToListAsync();

        return accounts
            .GroupBy(user => user.Email!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.OrderBy(user => user.CreatedAt).First(),
                StringComparer.OrdinalIgnoreCase);
    }

    private static InvitationListItem Map(
        FriendInvitation invitation,
        IReadOnlyDictionary<string, ApplicationUser> accounts)
    {
        accounts.TryGetValue(invitation.RecipientEmail.Trim(), out var account);
        var sender = invitation.SenderUser;

        return new InvitationListItem
        {
            Id = invitation.Id,
            SenderUserId = invitation.SenderUserId,
            InviterName = string.IsNullOrWhiteSpace(sender?.FullName)
                ? "Give-AID member"
                : sender.FullName,
            InviterEmail = sender?.Email ?? string.Empty,
            RecipientEmail = invitation.RecipientEmail,
            PersonalMessage = invitation.PersonalMessage,
            IsSent = invitation.IsSent,
            SentAt = invitation.SentAt,
            JoinedName = account?.FullName,
            JoinedAt = account?.CreatedAt
        };
    }
}
