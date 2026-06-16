# Wishlist.aspx — Request a Book ("Wishlist")

Two tabs:
1. **Request a Book** — a form to ask for a title the store doesn't stock.
2. **My Requests** — the user's past requests with status; a fulfilled request
   shows the same "Book ready" message + buy button as the notification.

When an admin later adds a matching book, the request is marked *Fulfilled* and
a notification is created (see `DataAccess.NotifyUsersForMatchingRequests`).
**Login required.**

**Files:** `Wishlist.aspx`, `Wishlist.aspx.cs`, `Wishlist.aspx.designer.cs`.

**Relations:** `DataAccess.GetAllCategories`, `InsertBookRequest`,
`GetUserBookRequests`, `GetUserNotifications`, `GetBookById`. Tabs are switched
client‑side with a tiny script that triggers a postback for tab 2.

---

## Wishlist.aspx (markup) — key lines

```
10-14 <style> .tab-pane{display:none} .tab-pane.active{display:block} </style>
```
The **only** custom CSS — purely structural (which tab panel is shown). All
visual styling comes from `Site.css`.

```
43 <div class="dash-tabs">
44   <a ... class="active" onclick="switchTab('request', this)">Request a Book</a>
45   <a ...                onclick="switchTab('myRequests', this)">My Requests</a>
```
The two tab links. `switchTab` (script at the bottom) toggles the `.active`
class and, for "My Requests", forces a postback to load data.

```
51 <div id="request" class="tab-pane active">
53   <asp:Panel ID="pnlMsg" Visible="false" CssClass="form-ok"><Literal litMsg/></asp:Panel>
60 tbxTitle * 64 tbxAuthor * 69 tbxISBN 73 tbxPublisher
79 ddlCategory (first item Value="")  85 tbxYear (TextMode="Number")
90 tbxDescription (MultiLine)
93 btnSubmit → btnSubmit_Click
```
Tab 1: the request form. `pnlMsg`/`litMsg` is the success/error banner (its CSS
class is swapped in code). Title and Author are required (`*`); the rest are
optional. `ddlCategory`'s first item has an empty value = "none chosen".

```
100 <div id="myRequests" class="tab-pane">
101   <div id="requestsContainer" runat="server"> ... empty state ... </div>
```
Tab 2: a server `<div>` the code‑behind fills with HTML (cards) for each
request.

```
118 <script> function switchTab(tabName, link) { ...
120   remove .active from all .tab-pane and .dash-tabs a
122   add .active to the chosen panel + link
124   if (tabName === 'myRequests') __doPostBack('', 'loadRequests');
```
Client‑side tab switch. The key line: opening **My Requests** calls
`__doPostBack('', 'loadRequests')` — an ASP.NET function that posts the form
back with the event argument `'loadRequests'`, so the server can build the list
only when that tab is opened.

---

## Wishlist.aspx.cs — line by line

```csharp
8  protected void Page_Load(...)
10   if (!CurrentUser.IsLoggedIn) {
12     Response.Redirect("~/Pages/Account.aspx?returnUrl=/Pages/Wishlist.aspx"); return;
13   }
16   if (!IsPostBack) { LoadCategories(); LoadRequests(); }
22   else { HandlePostBack(); }
```
Login gate (guests bounced to login, returning here after). First visit: fill
the category dropdown and pre‑render the requests list. Postback: route to
`HandlePostBack()` (handles the tab‑2 trigger).

```csharp
27 private void LoadCategories()
29   List<Category> categories = DataAccess.GetAllCategories();
31   foreach (var cat in categories)
32     ddlCategory.Items.Add(new ListItem(cat.CategoryName, cat.CategoryId.ToString()));
```
Append each DB category after the initial "— Select category —" item (so the
empty option remains the default).

```csharp
36 protected void btnSubmit_Click(...)
38   if (ValidateForm()) {
40     int userId = CurrentUser.Id;
41     string title = tbxTitle.Text.Trim();  ... author/isbn/publisher/category/description
47     int? year = string.IsNullOrEmpty(tbxYear.Text) ? (int?)null : Convert.ToInt32(tbxYear.Text);
49     int requestId = DataAccess.InsertBookRequest(userId, title, author, isbn, publisher, description, category, year);
51     if (requestId > 0) { ShowMessage("✓ Book request submitted! ...", "success"); ClearForm(); LoadRequests(); }
58     else               { ShowMessage("Error submitting request. Please try again.", "error"); }
```
On submit, validate first. `year` uses a **ternary**: if the year box is empty,
store `null` (`(int?)null`); otherwise convert the text to int. So an omitted
year is NULL, not 0. Insert the request; a positive `requestId` = success →
confirm, clear the form, refresh the list. Otherwise show an error.

```csharp
64 private bool ValidateForm()
66   if (string.IsNullOrWhiteSpace(tbxTitle.Text))  { ShowMessage("Please enter the book title.","error"); return false; }
72   if (string.IsNullOrWhiteSpace(tbxAuthor.Text)) { ShowMessage("Please enter the author name.","error"); return false; }
78   if (!string.IsNullOrEmpty(tbxYear.Text) && !int.TryParse(tbxYear.Text, out int year)) {
80     ShowMessage("Please enter a valid year.","error"); return false; }
84   return true;
```
Title and author are mandatory. Year is optional **but** if something was typed
it must be a valid integer: `!IsNullOrEmpty && !int.TryParse` → "they typed
something AND it isn't a number" → error. Returns true only if all checks pass.

```csharp
87 private void ShowMessage(string message, string type)
89   litMsg.Text = System.Web.HttpUtility.HtmlEncode(message);
90   pnlMsg.CssClass = type == "success" ? "form-ok" : "form-error";
91   pnlMsg.Visible = true;
```
One banner for both success and error. `HtmlEncode` is defensive. A **ternary**
picks the CSS theme class: `"success"` → green `form-ok`, anything else → red
`form-error`.

```csharp
94 private void ClearForm() → resets all the textboxes/dropdown after a successful submit.
```

```csharp
105 private void LoadRequests()
107   int userId = CurrentUser.Id;
108   List<BookRequest> requests = DataAccess.GetUserBookRequests(userId);
109   List<Notification> notifs   = DataAccess.GetUserNotifications(userId);
111   if (requests.Count == 0) { requestsContainer.InnerHtml = "<div class=\"empty\">…No requests yet…</div>"; return; }
```
Load this user's requests **and** their notifications (needed to match a
fulfilled request to its "Book ready" message). If there are none, write the
empty‑state HTML and stop.

```csharp
118 foreach (var req in requests) {
121   string tagStyle; switch (req.Status) {
124     case "Found":     tagStyle = "...accent-brown"; break;
127     case "Fulfilled": tagStyle = "...success";      break;
130     default:          tagStyle = "...warning";      break;  // Pending
133   }
```
Build a card per request. The status pill colour is chosen by `switch` on
`req.Status` using theme CSS variables (Found = brown, Fulfilled = green,
Pending/other = amber).

```csharp
135-150  card HTML: title, "by author", "Requested {date}", status pill,
        and (if present) an "Admin note" box — all HtmlEncoded.
```
Each value is `HttpUtility.HtmlEncode`d so book titles/notes can't inject markup.

```csharp
154 if (req.Status == "Fulfilled") {
156   Notification match = null;
157   foreach (var n in notifs) if (n.BookRequestId == req.RequestId) { match = n; break; }
160   if (match != null) {
161     string unavailable = GetUnavailableMessage(match);
162     if (unavailable != null) { ...muted "no longer available / out of stock" box... }
171     else { ...green form-ok box: match.Title, match.Message, "View & buy the book" button... }
```
For a **Fulfilled** request, find the matching notification by
`BookRequestId == req.RequestId` (linear search, first match). If found:
- `GetUnavailableMessage(match)` decides if the book is still buyable.
- **unavailable != null** → show the muted "removed / out of stock" note
  instead of a dead buy button.
- **else** → show the same "Book ready" message + a buy button linking to
  `BookDetail.aspx?id=<BookId>`.
`if (match != null)` guards the case where no notification row exists yet.

```csharp
189 private string GetUnavailableMessage(Notification n)
191   if (!n.BookId.HasValue || n.BookId.Value <= 0)
192     return "…no longer available — removed…";
194   Book bk = DataAccess.GetBookById(n.BookId.Value);
195   if (bk == null)               return "…removed from our store.";
197   if (bk.StockQuantity <= 0)    return "…currently out of stock…";
199   return null;
```
Returns `null` when the book is buyable, otherwise the reason string:
- `!n.BookId.HasValue || n.BookId.Value <= 0` — the notification has no linked
  book (e.g. the admin deleted it and `BookId` was nulled) → "removed".
- book row missing → "removed". `StockQuantity <= 0` → "out of stock".
This is why a fulfilled request never shows a broken buy link.

```csharp
180 private void HandlePostBack()
182   string eventArgument = Page.Request["__EVENTARGUMENT"];
185   if (eventArgument == "loadRequests") LoadRequests();
```
When the page posts back, read the `__EVENTARGUMENT` (set by
`__doPostBack('', 'loadRequests')` in the tab script). If it's `"loadRequests"`,
(re)build the My Requests list — so tab 2 is populated only when opened.

---

## Mental model

Login required. Tab 1 validates (title+author required, year must be numeric if
given) and inserts a request. Tab 2 posts back with `loadRequests`; the server
renders each request as a card, colours the status pill, and for Fulfilled ones
matches the notification and either shows a buy button or a "no longer
available / out of stock" note (decided by `GetUnavailableMessage`).
