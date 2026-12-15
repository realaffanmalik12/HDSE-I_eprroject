using System.Net;
using System.Text.RegularExpressions;

namespace NGO.Services;

public sealed record IdentityEmailContent(string Html, string Text);

public static class IdentityEmail
{
    public static IdentityEmailContent Build(string subject, string htmlMessage)
    {
        var safeSubject = WebUtility.HtmlEncode(subject);

        var html = $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1" />
              <title>{safeSubject}</title>
            </head>
            <body style="margin:0; padding:0; background-color:#f4efe4;">
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#f4efe4; padding:32px 12px;">
                <tr>
                  <td align="center">
                    <table role="presentation" width="600" cellpadding="0" cellspacing="0" border="0" style="width:100%; max-width:600px; background-color:#fffdf7; border-radius:6px; overflow:hidden; box-shadow:0 12px 32px rgba(22,63,48,0.14);">

                      <tr>
                        <td style="background-color:#163f30; padding:26px 36px;">
                          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                              <td style="font-family:Georgia,'Times New Roman',serif; font-size:24px; font-weight:bold; color:#fffdf7; letter-spacing:0.5px;">
                                Give&#8209;AID
                              </td>
                              <td align="right" style="font-family:Arial,Helvetica,sans-serif; font-size:11px; letter-spacing:2px; text-transform:uppercase; color:#a8c6b8;">
                                Account security
                              </td>
                            </tr>
                          </table>
                        </td>
                      </tr>

                      <tr><td style="height:4px; background-color:#bd5a36; font-size:0; line-height:0;">&nbsp;</td></tr>

                      <tr>
                        <td style="padding:38px 36px 6px 36px;">
                          <h1 style="margin:0 0 18px 0; font-family:Georgia,'Times New Roman',serif; font-size:27px; line-height:1.25; font-weight:normal; color:#163f30;">
                            {safeSubject}
                          </h1>
                          <div style="font-family:Arial,Helvetica,sans-serif; font-size:15px; line-height:1.7; color:#4a544f;">
                            {htmlMessage}
                          </div>
                        </td>
                      </tr>

                      <tr>
                        <td style="padding:26px 36px 0 36px;">
                          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#f4efe4; border-left:4px solid #bd5a36; border-radius:0 4px 4px 0;">
                            <tr>
                              <td style="padding:18px 22px;">
                                <p style="margin:0 0 6px 0; font-family:Arial,Helvetica,sans-serif; font-size:11px; letter-spacing:1.5px; text-transform:uppercase; color:#7a837e;">
                                  Keep your account safe
                                </p>
                                <p style="margin:0; font-family:Arial,Helvetica,sans-serif; font-size:13px; line-height:1.6; color:#4a544f;">
                                  Give&#8209;AID will never ask for your password by email. If you did not request this message, you can ignore it and nothing will change.
                                </p>
                              </td>
                            </tr>
                          </table>
                        </td>
                      </tr>

                      <tr>
                        <td style="padding:28px 36px 34px 36px;">
                          <p style="margin:0 0 8px 0; font-family:Arial,Helvetica,sans-serif; font-size:12px; line-height:1.6; color:#7a837e;">
                            For your security, this link expires and can only be used once.
                          </p>
                          <p style="margin:0; font-family:Arial,Helvetica,sans-serif; font-size:12px; line-height:1.6; color:#7a837e;">
                            Give&#8209;AID is a demonstration site. Donations use a test card form and no real money is transferred.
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

        var text = ToPlainText(htmlMessage);
        var plain = $"""
            {subject}

            {text}

            Keep your account safe: Give-AID will never ask for your password by email.
            If you did not request this message, you can ignore it and nothing will change.

            Give-AID is a demonstration site. Donations use a test card form and no real money is transferred.

            — The Give-AID team
            """;

        return new IdentityEmailContent(html, plain);
    }

    private static string ToPlainText(string htmlMessage)
    {
        var text = Regex.Replace(
            htmlMessage,
            "<a\\s[^>]*href=['\"](?<url>[^'\"]+)['\"][^>]*>(?<label>.*?)</a>",
            "${label} (${url})",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);
        text = Regex.Replace(text, "<br\\s*/?>|</p>", "\n", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, "<[^>]+>", string.Empty);
        text = WebUtility.HtmlDecode(text);
        text = Regex.Replace(text, "[ \\t]+", " ");
        text = Regex.Replace(text, "\\n\\s*\\n+", "\n\n");
        return text.Trim();
    }
}
