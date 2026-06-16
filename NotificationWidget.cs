using System.Collections.Generic;
using System.Text;
using System.Web;

namespace BookStore
{
    // =========================================================================
    // NotificationWidget — site-wide notification bell with a dropdown panel.
    // -------------------------------------------------------------------------
    // Any page shows it via HeaderNav (which calls Render()).
    // Clicking the bell opens a small panel with the most recent notifications
    // plus a "See all" link to the full Notifications page.
    //
    // Returns plain HTML (+ tiny inline CSS/JS) so it works on every page
    // without per-page server-control wiring.
    // =========================================================================
    public static class NotificationWidget
    {
        private const int PreviewCount = 5;

        public static string Render()
        {
            if (!CurrentUser.IsLoggedIn)
                return "";

            int unread = DataAccess.GetUnreadNotificationCount(CurrentUser.Id);
            List<Notification> recent = DataAccess.GetUserNotifications(CurrentUser.Id);

            string allUrl = VirtualPathUtility.ToAbsolute("~/Pages/Notifications.aspx");

            var sb = new StringBuilder();

            // Styles + toggle script (one bell per page, so defining once is fine)
            sb.Append("<style>");
            sb.Append(".bs-notif{position:relative;display:inline-block}");
            sb.Append(".bs-notif-badge{position:absolute;top:-8px;right:-10px;background:var(--accent-orange);color:#fff;font-size:11px;font-weight:700;padding:2px 6px;border-radius:var(--r-pill)}");
            sb.Append(".bs-notif-panel{display:none;position:absolute;right:0;top:30px;width:320px;background:var(--bg-card);border:1px solid var(--border-soft);border-radius:var(--r-md);box-shadow:var(--shadow-md);z-index:1000;text-align:left;overflow:hidden}");
            sb.Append(".bs-notif-panel.open{display:block}");
            sb.Append(".bs-notif-row{padding:12px 14px;border-bottom:1px solid var(--border-soft)}");
            sb.Append(".bs-notif-row .t{font-weight:700;color:var(--text-dark);font-size:13px}");
            sb.Append(".bs-notif-row .m{color:var(--text-muted);font-size:12px;margin-top:3px}");
            sb.Append(".bs-notif-empty{padding:20px;text-align:center;color:var(--text-muted);font-size:13px}");
            sb.Append(".bs-notif-all{display:block;text-align:center;padding:10px;font-weight:700;color:var(--accent-brown);text-decoration:none;background:var(--bg-cream)}");
            sb.Append(".bs-notif-all:hover{color:var(--accent-orange)}");
            sb.Append("</style>");

            sb.Append("<span class=\"bs-notif\">");
            sb.Append("<a class=\"account-link\" href=\"javascript:void(0)\" onclick=\"BSNotifToggle(event)\">Notifications");
            if (unread > 0)
                sb.Append("<span class=\"bs-notif-badge\">").Append(unread).Append("</span>");
            sb.Append("</a>");

            sb.Append("<div class=\"bs-notif-panel\" id=\"bsNotifPanel\">");
            if (recent.Count == 0)
            {
                sb.Append("<div class=\"bs-notif-empty\">No notifications yet.</div>");
            }
            else
            {
                int shown = 0;
                foreach (var n in recent)
                {
                    if (shown >= PreviewCount) break;
                    sb.Append("<div class=\"bs-notif-row\">");
                    sb.Append("<div class=\"t\">").Append(HttpUtility.HtmlEncode(n.Title)).Append("</div>");
                    sb.Append("<div class=\"m\">").Append(HttpUtility.HtmlEncode(TrimText(n.Message, 90))).Append("</div>");
                    sb.Append("</div>");
                    shown++;
                }
            }
            sb.Append("<a class=\"bs-notif-all\" href=\"").Append(HttpUtility.HtmlAttributeEncode(allUrl)).Append("\">See all &rarr;</a>");
            sb.Append("</div>");
            sb.Append("</span>");

            sb.Append("<script>");
            sb.Append("function BSNotifToggle(e){e.stopPropagation();var p=document.getElementById('bsNotifPanel');if(p){p.classList.toggle('open');}}");
            sb.Append("document.addEventListener('click',function(){var p=document.getElementById('bsNotifPanel');if(p){p.classList.remove('open');}});");
            sb.Append("</script>");

            return sb.ToString();
        }

        private static string TrimText(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= max ? s : s.Substring(0, max) + "...";
        }
    }
}
