using System.Net;

namespace NGO.Services;

public sealed record InvitationEmailContent(string Html, string Text);

public static class InvitationEmail
{
    public static InvitationEmailContent Build(string senderName, string? personalMessage, string registerUrl)
    {
        var safeSender = WebUtility.HtmlEncode(senderName);
        var note = string.IsNullOrWhiteSpace(personalMessage)
            ? "I thought you would like to join this cause."
            : personalMessage.Trim();
        var safeNote = WebUtility.HtmlEncode(note);
        var safeUrl = WebUtility.HtmlEncode(registerUrl);

        var html = $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1" />
              <title>{safeSender} invited you to Give-AID</title>
            </head>
            <body style="margin:0; padding:0; background-color:#f4efe4;">
              <div style="display:none; max-height:0; overflow:hidden; opacity:0;">
                {safeSender} invited you to join Give-AID, a network of NGOs supporting education, health care and community welfare.
              </div>
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#f4efe4; padding:32px 12px;">
                <tr>
                  <td align="center">
                    <table role="presentation" width="600" cellpadding="0" cellspacing="0" border="0" style="width:100%; max-width:600px; background-color:#fffdf7; border-radius:6px; overflow:hidden; box-shadow:0 12px 32px rgba(22,63,48,0.14);">

                      <!-- Header -->
                      <tr>
                        <td style="background-color:#163f30; padding:28px 36px;">
                          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                              <td style="font-family:Georgia,'Times New Roman',serif; font-size:24px; font-weight:bold; color:#fffdf7; letter-spacing:0.5px;">
                                Give&#8209;AID
                              </td>
                              <td align="right" style="font-family:Arial,Helvetica,sans-serif; font-size:11px; letter-spacing:2px; text-transform:uppercase; color:#a8c6b8;">
                                Invitation
                              </td>
                            </tr>
                          </table>
                        </td>
                      </tr>

                      <!-- Accent rule -->
                      <tr><td style="height:4px; background-color:#bd5a36; font-size:0; line-height:0;">&nbsp;</td></tr>

                      <!-- Body -->
                      <tr>
                        <td style="padding:40px 36px 8px 36px;">
                          <p style="margin:0 0 12px 0; font-family:Arial,Helvetica,sans-serif; font-size:11px; letter-spacing:2px; text-transform:uppercase; color:#bd5a36; font-weight:bold;">
                            You have been invited
                          </p>
                          <h1 style="margin:0 0 18px 0; font-family:Georgia,'Times New Roman',serif; font-size:30px; line-height:1.2; font-weight:normal; color:#163f30;">
                            {safeSender} wants you to join the cause.
                          </h1>
                          <p style="margin:0 0 24px 0; font-family:Arial,Helvetica,sans-serif; font-size:15px; line-height:1.65; color:#4a544f;">
                            Give&#8209;AID connects people with NGOs working across education, health care and community welfare. Your invitation is ready &mdash; create a free account to follow the work and get involved.
                          </p>
                        </td>
                      </tr>

                      <!-- Personal note -->
                      <tr>
                        <td style="padding:0 36px;">
                          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#f4efe4; border-left:4px solid #bd5a36; border-radius:0 4px 4px 0;">
                            <tr>
                              <td style="padding:20px 24px;">
                                <p style="margin:0 0 10px 0; font-family:Arial,Helvetica,sans-serif; font-size:11px; letter-spacing:1.5px; text-transform:uppercase; color:#7a837e;">
                                  A note from {safeSender}
                                </p>
                                <p style="margin:0; font-family:Georgia,'Times New Roman',serif; font-size:17px; line-height:1.6; font-style:italic; color:#163f30;">
                                  &ldquo;{safeNote}&rdquo;
                                </p>
                              </td>
                            </tr>
                          </table>
                        </td>
                      </tr>

                      <!-- CTA -->
                      <tr>
                        <td align="center" style="padding:34px 36px 10px 36px;">
                          <table role="presentation" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                              <td align="center" style="background-color:#1f5c45; border-radius:4px;">
                                <a href="{safeUrl}" style="display:inline-block; padding:15px 40px; font-family:Arial,Helvetica,sans-serif; font-size:15px; font-weight:bold; color:#fffdf7; text-decoration:none; letter-spacing:0.4px;">
                                  Create my free account
                                </a>
                              </td>
                            </tr>
                          </table>
                          <p style="margin:14px 0 0 0; font-family:Arial,Helvetica,sans-serif; font-size:12px; color:#7a837e;">
                            It only takes a minute. No payment is required.
                          </p>
                        </td>
                      </tr>

                      <!-- Fallback URL -->
                      <tr>
                        <td style="padding:22px 36px 0 36px;">
                          <p style="margin:0 0 6px 0; font-family:Arial,Helvetica,sans-serif; font-size:12px; color:#7a837e;">
                            Button not working? Copy this link into your browser:
                          </p>
                          <p style="margin:0; font-family:Arial,Helvetica,sans-serif; font-size:12px; line-height:1.5; word-break:break-all;">
                            <a href="{safeUrl}" style="color:#1f5c45;">{safeUrl}</a>
                          </p>
                        </td>
                      </tr>

                      <!-- Benefits -->
                      <tr>
                        <td style="padding:30px 36px 10px 36px;">
                          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="border-top:1px solid #e4ddcd;">
                            <tr>
                              <td width="33%" valign="top" style="padding:22px 10px 0 0; font-family:Arial,Helvetica,sans-serif; font-size:13px; line-height:1.5; color:#4a544f;">
                                <strong style="display:block; color:#163f30; font-size:13px; margin-bottom:4px;">Discover NGOs</strong>
                                Browse causes and programs near you.
                              </td>
                              <td width="33%" valign="top" style="padding:22px 10px 0 10px; font-family:Arial,Helvetica,sans-serif; font-size:13px; line-height:1.5; color:#4a544f;">
                                <strong style="display:block; color:#163f30; font-size:13px; margin-bottom:4px;">Give with confidence</strong>
                                Every cause is listed with clear details.
                              </td>
                              <td width="33%" valign="top" style="padding:22px 0 0 10px; font-family:Arial,Helvetica,sans-serif; font-size:13px; line-height:1.5; color:#4a544f;">
                                <strong style="display:block; color:#163f30; font-size:13px; margin-bottom:4px;">Stay connected</strong>
                                Follow updates from the causes you support.
                              </td>
                            </tr>
                          </table>
                        </td>
                      </tr>

                      <!-- Footer -->
                      <tr>
                        <td style="padding:30px 36px 34px 36px;">
                          <p style="margin:0 0 8px 0; font-family:Arial,Helvetica,sans-serif; font-size:12px; line-height:1.6; color:#7a837e;">
                            Give&#8209;AID is a demonstration site. Donations use a test card form and no real money is transferred.
                          </p>
                          <p style="margin:0; font-family:Arial,Helvetica,sans-serif; font-size:12px; color:#7a837e;">
                            You received this email because {safeSender} invited you to join. If you were not expecting it, you can safely ignore it.
                          </p>
                          <p style="margin:16px 0 0 0; font-family:Georgia,'Times New Roman',serif; font-size:13px; color:#163f30;">
                            &mdash; The Give&#8209;AID team
                          </p>
                        </td>
                      </tr>

                    </table>
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """;

        var text = $"""
            Hello,

            {senderName} invited you to join Give-AID, a network of NGOs supporting education, health care and community welfare.

            "{(string.IsNullOrWhiteSpace(personalMessage) ? "I thought you would like to join this cause." : personalMessage.Trim())}"

            Create your free account here:
            {registerUrl}

            Give-AID is a demonstration site. Donations use a test card form and no real money is transferred.

            — The Give-AID team
            """;

        return new InvitationEmailContent(html, text);
    }
}
