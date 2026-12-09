using System.Text;
using WebApp.DataModels;

namespace WebApp.API;

internal static class HtmlFormatter
{
    public static string FormatAsHtml(this List<Notification> notifications)
    {
        if (notifications.Count == 0) return string.Empty;

        var htmlSb = new StringBuilder("<div class=\"gaepdit-notifications\">");
        htmlSb.Append("<div>");

        if (notifications.Count == 1)
        {
            htmlSb.Append("<h3>Notice</h3><div>");
            htmlSb.Append(notifications[0].Message);
            htmlSb.Append("</div>");
        }
        else
        {
            htmlSb.Append("<h3>Notices</h3><ul>");
            foreach (var notification in notifications)
            {
                htmlSb.Append($"<li>{notification.Message}</li>");
            }

            htmlSb.Append("</ul>");
        }

        htmlSb.Append("</div></div>");
        return htmlSb.ToString();
    }
}
