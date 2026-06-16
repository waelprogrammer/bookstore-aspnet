# Notifications.aspx — Notifications List

The full list of the logged‑in user's notifications (book‑request "Book ready"
messages and order‑status updates). Has a **Clear all** button. Opening the
page marks everything read. **Login required.**

**Files:** `Notifications.aspx`, `Notifications.aspx.cs`,
`Notifications.aspx.designer.cs`.

**Relations:** `DataAccess.GetUserNotifications`, `MarkNotificationAsRead`,
`ClearUserNotifications`, `GetBookById`. The bell dropdown
(`NotificationWidget`) links here via "See all".

---

## Notifications.aspx (markup) — key lines

```
34 <asp:Button ID="btnClear" CssClass="btn btn-outline btn-small" Text="Clear all"
35     OnClick="btnClear_Click"
35     OnClientClick="return confirm('Clear all your notifications?');" />
```
`OnClientClick` runs in the browser **before** the postback: the JS `confirm`
returns true/false; returning false cancels the postback. So the user must
confirm before `btnClear_Click` (server) ever runs.

```
38 <div id="notifList" runat="server">
39   <div class="empty"><h3>No notifications yet</h3>…</div>
40 </div>
```
A server `<div>` the code‑behind fills with one card per notification. The
inner empty‑state HTML is the default shown if code‑behind doesn't replace it.

---

## Notifications.aspx.cs — line by line

```csharp
8  protected void Page_Load(...)
10   if (!CurrentUser.IsLoggedIn) {
12     Response.Redirect("~/Pages/Account.aspx?returnUrl=/Pages/Notifications.aspx"); return;
13   }
16   if (!IsPostBack) LoadNotifications();
```
Login gate (return here after sign‑in). Build the list only on first view;
the Clear button postback runs its own handler.

```csharp
20 private void LoadNotifications()
22   int userId = CurrentUser.Id;
23   List<Notification> notifications = DataAccess.GetUserNotifications(userId);
25   if (notifications.Count == 0) {
27     btnClear.Visible = false;
28     notifList.InnerHtml = "<div class=\"empty\">…No notifications yet…</div>";
29     return;
30   }
32 btnClear.Visible = true;
```
Fetch this user's notifications. If none: hide "Clear all" (nothing to clear),
show the empty state, stop. Otherwise show the button and continue.

```csharp
35 foreach (var n in notifications) {
37   string unreadTag = n.IsRead
38     ? ""
39     : "<span class=\"tag\" …>New</span>";
```
Per notification. A **ternary**: read ones get no badge (`""`); unread ones get
a "New" pill.

```csharp
43 string unavailableMsg = GetUnavailableMessage(n);
45 …open card… 47 <h3>{HtmlEncode(n.Title)}</h3> {unreadTag}
51 if (unavailableMsg != null) {
54   …muted box with the "removed / out of stock" text + date…
57 } else {
59   …n.Message + date…
61   if (n.BookId.HasValue && n.BookId.Value > 0) {
63     …"View & buy the book" button → BookDetail.aspx?id=n.BookId…
64   }
65 }
```
The body has two branches:
- **`unavailableMsg != null`** — for a book notification whose book is gone or
  out of stock: show the explanatory note instead of the "ready" text/button
  (so there's never a dead buy link).
- **else** — show the stored message + date, and a buy button **only if**
  `n.BookId.HasValue && n.BookId.Value > 0`. This `if` is essential:
  order‑status notifications have **no BookId**, so they correctly show just
  text with no button (and `n.BookId.Value` is never read when null → no
  exception).

```csharp
68 notifList.InnerHtml = html;
71 foreach (var n in notifications)
72   if (!n.IsRead) DataAccess.MarkNotificationAsRead(n.NotificationId);
```
Write all the cards into the server `<div>`. Then mark every unread one as read
— **viewing the page counts as reading**, so the header bell's unread badge
clears on the next load.

```csharp
79 private string GetUnavailableMessage(Notification n)
81   bool isBookRequest = n.BookRequestId > 0;
83   if (!n.BookId.HasValue || n.BookId.Value <= 0)
84     return isBookRequest ? "…requested book … removed …" : null;
88   Book bk = DataAccess.GetBookById(n.BookId.Value);
89   if (bk == null)            return "…removed from our store.";
91   if (bk.StockQuantity <= 0) return "…currently out of stock…";
94   return null;
```
Decides if a notification's book is still buyable:
- `isBookRequest` = it came from a book request (`BookRequestId > 0`).
- No/zero `BookId`: if it's a book‑request notification → "removed" message;
  if it's **not** (e.g. an order notification) → `null` (no warning, it's not
  about a book at all). This is the **ternary** on line 84.
- Otherwise look up the book: missing row → "removed"; zero stock → "out of
  stock"; healthy → `null` (buyable).

```csharp
97 protected void btnClear_Click(object sender, EventArgs e)
99   DataAccess.ClearUserNotifications(CurrentUser.Id);
100  LoadNotifications();
```
"Clear all" (after the JS confirm): delete all this user's notifications, then
re‑render — the list becomes the empty state and the button hides itself.

---

## Mental model

Login required. First load pulls all notifications; each is rendered as a card
with a "New" pill if unread. Book notifications that became unavailable show a
note instead of a buy button; order notifications (no BookId) show just text.
Viewing the page marks all read. "Clear all" confirms in the browser, then
deletes everything server‑side.
