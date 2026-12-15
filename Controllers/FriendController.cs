using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;
using NGO.Services;

namespace NGO.Controllers;

[Authorize(Policy = "RegularUser")]
public class FriendController : Controller
{
    private readonly NGOContext _context;
    private readonly ITransactionalEmailSender _emailSender;
    private readonly InvitationDirectory _invitations;
    private readonly IConfiguration _configuration;
    private readonly ILogger<FriendController> _logger;

    public FriendController(
        NGOContext context,
        ITransactionalEmailSender emailSender,
        InvitationDirectory invitations,
        IConfiguration configuration,
        ILogger<FriendController> logger)
    {
        _context = context;
        _emailSender = emailSender;
        _invitations = invitations;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<IActionResult> Invite()
    {
        await LoadHistoryAsync();
        return View(new FriendInvitation());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Invite(FriendInvitation invitation)
    {
        invitation.SenderUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        invitation.SentAt = DateTime.UtcNow;
        ModelState.Remove(nameof(FriendInvitation.SenderUserId));
        ModelState.Remove(nameof(FriendInvitation.SenderUser));
        if (!ModelState.IsValid)
        {
            await LoadHistoryAsync();
            return View(invitation);
        }

        var senderName = await _context.Users.AsNoTracking()
            .Where(user => user.Id == invitation.SenderUserId)
            .Select(user => user.FullName)
            .FirstOrDefaultAsync();
        if (string.IsNullOrWhiteSpace(senderName))
        {
            senderName = "A Give-AID member";
        }

        var registerPath = Url.Page("/Account/Register", values: new { area = "Identity" })
            ?? "/Identity/Account/Register";
        var publicBaseUrl = _configuration["App:PublicBaseUrl"];
        var registerUrl = string.IsNullOrWhiteSpace(publicBaseUrl)
            ? $"{Request.Scheme}://{Request.Host}{registerPath}"
            : $"{publicBaseUrl.TrimEnd('/')}{registerPath}";
        var content = InvitationEmail.Build(senderName, invitation.PersonalMessage, registerUrl);

        var result = await _emailSender.SendAsync(
            invitation.RecipientEmail,
            $"{senderName} invited you to join Give-AID",
            content.Text,
            content.Html);

        invitation.IsSent = result.Sent;
        _context.FriendInvitations.Add(invitation);
        await _context.SaveChangesAsync();

        TempData["StatusMessage"] = result.Sent
            ? "Invitation sent. Ask your friend to check their inbox (and spam folder)."
            : $"Invitation saved, but the email was not sent: {result.Error} Add your SMTP settings to enable delivery.";
        if (!result.Sent)
        {
            _logger.LogInformation("Invitation {InvitationId} saved without delivery.", invitation.Id);
        }

        return RedirectToAction(nameof(Invite));
    }

    private async Task LoadHistoryAsync()
    {
        var senderId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var history = string.IsNullOrEmpty(senderId)
            ? new List<InvitationListItem>()
            : (await _invitations.ForSenderAsync(senderId)).ToList();

        ViewBag.InvitationHistory = history;
        ViewBag.InvitationSentCount = history.Count(item => item.Status == InvitationStatus.Sent);
        ViewBag.InvitationJoinedCount = history.Count(item => item.Status == InvitationStatus.Joined);
        ViewBag.InvitationPendingCount = history.Count(item => item.Status == InvitationStatus.Pending);
    }
}
