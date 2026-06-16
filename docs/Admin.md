# Admin.aspx — Admin Dashboard

A single page with **7 tabs**: Overview, Books, Categories, Orders, Users,
Activity logs, Book requests. **Admin role only** — everyone else sees an
"Access denied" panel. The active tab is stored in `Session` so it survives the
many postbacks.

**Files:** `Admin.aspx`, `Admin.aspx.cs`, `Admin.aspx.designer.cs`.

**Relations:** almost the whole `DataAccess` API (stats, books, categories,
orders, users, logs, book requests, notifications). `CurrentUser.InRole` gates
access. Adding a book triggers `NotifyUsersForMatchingRequests`; changing an
order status creates a customer notification.

---

## Markup structure (Admin.aspx)

```
31 <asp:Panel ID="pnlDenied" Visible="false"> Access denied / Admin only </asp:Panel>
35 <asp:Panel ID="pnlAdmin"> ... whole dashboard ... </asp:Panel>
```
Two top‑level panels. `Page_Load` shows exactly one based on role.

```
37 Welcome, <asp:Literal ID="litName" />
39 <div class="dash-tabs">
40-46 7 <asp:LinkButton> tabs, each OnClick="Tab_Click" CommandArgument="<key>"
```
Each tab is a `LinkButton`; clicking it posts back and calls `Tab_Click`, which
reads the `CommandArgument` ("overview", "books", …) to know which tab.

Then **7 `<asp:Panel>`** sections, all `Visible="false"` except Overview; the
code‑behind toggles them:

- **Overview** (50‑101): four `stat-card`s (`litRevenue/litOrders/litBooks/
  litUsers/litPending/litLow`), a vertical revenue bar chart (`rptRevenue` +
  `rptRevLbl`), a horizontal "Sales by category" chart (`rptCatSales`), and a
  "Top selling books" table (`rptTop`). Bar sizes use `<%# BarPct(...) %>`.
- **Books** (104‑164): a hidden add/edit form (`pnlBookForm` with `hfBookId`,
  `bTitle`…`bDesc`, Save/Cancel) + a list (`rptBooks`) with Edit/Delete
  command buttons.
- **Categories** (167‑195): add box + `rptCats` with inline rename textbox
  (`txtCEdit`) and Rename/Delete commands.
- **Orders** (198‑254): a hidden order detail panel (`pnlOrderDetail`,
  status dropdown limited to Pending/Delivered/Cancelled) + list
  (`rptOrdersList`) with "Open" command.
- **Users** (257‑279): `rptUsers` with **Delete only** (no edit).
- **Logs** (282‑300): `rptLogs`; the "Who" column binds `Eval("Who")`.
- **Book requests** (303‑332): `rptRequests` (Fulfilled ones filtered out in
  code), with a null/empty‑guarded details column and `pnlNoRequests`.

Notable bound expressions:
```
246 <span class="tag <%# StatusCss((string)Eval("OrderStatus")) %>"><%# Eval("OrderStatus") %></span>
317 <%# string.IsNullOrEmpty((string)Eval("ISBN")) ? "" : "ISBN: " + Eval("ISBN") + "<br/>" %>
320 <%# Eval("PublishYear") == null ? "" : "Year: " + Eval("PublishYear") %>
```
`StatusCss(...)` is a code‑behind method called per row to colour the badge.
Lines 317‑320 are **null/empty‑guard ternaries**: only print "ISBN: …",
"Publisher: …", etc. when that optional field has a value — otherwise output
nothing (no "ISBN:" label with a blank).

---

## Admin.aspx.cs — line by line

```csharp
17 private decimal _maxRev = 1m;
```
Largest revenue value seen, used to scale chart bars. Starts at `1` so we never
divide by zero.

```csharp
20 private string CurrentTab
22   get { return Session["admin_tab"] as string ?? "overview"; }
23   set { Session["admin_tab"] = value; }
```
The selected tab, persisted in **Session** (survives every postback).
`Session["admin_tab"] as string` is `null` if unset or not a string; `?? "overview"`
(**null‑coalescing**) then defaults to the Overview tab on first visit.

```csharp
26 protected void Page_Load(...)
29   if (!CurrentUser.IsLoggedIn || !CurrentUser.InRole(Roles.Admin)) {
31     pnlAdmin.Visible = false; pnlDenied.Visible = true; return;
33   }
36 litName.Text = Server.HtmlEncode(CurrentUser.FullName);
38 if (!IsPostBack) { LoadCategoriesDropdown(); Render(); }
```
**Access gate:** not logged in **or** not an Admin → show the denied panel,
hide the dashboard, `return`. `||` short‑circuits (if not logged in it doesn't
call `InRole`). Otherwise greet the admin (name HTML‑encoded). On first load
only, fill the book‑form category dropdown and render the current tab. On
postbacks the specific button handlers run instead.

```csharp
48 protected void Tab_Click(object sender, EventArgs e)
50   var lb = (LinkButton)sender;
51   CurrentTab = lb.CommandArgument;
52   Render();
```
`sender` is the clicked tab button; its `CommandArgument` ("books" etc.) is
saved as the current tab, then `Render()` shows it.

```csharp
56 private void Render()
58-64  panelX.Visible = CurrentTab == "<key>";   // for all 7 panels
66-72  tabX.CssClass  = CurrentTab == "<key>" ? "active" : "";
74 switch (CurrentTab) { case "overview": LoadOverview(); … case "requests": LoadRequests(); }
```
Show only the matching panel, highlight only the matching tab (a **ternary**
per tab: matched → `"active"`, else `""`), then load that tab's data via a
`switch`. This is the heart of the tabbing.

### Overview

```csharp
87 private void LoadOverview()
89   var s = DataAccess.GetDashboardStats();
90-95  fill the 6 stat literals (revenue money-formatted, counts ToString)
97   var rev = DataAccess.GetRevenueByMonth();
98   rev.Reverse();                              // oldest → newest for the chart
99   foreach (var r in rev) if (r.Revenue > _maxRev) _maxRev = r.Revenue;
100  rptRevenue.DataSource=rev; rptRevenue.DataBind(); rptRevLbl … 
103  var cat = DataAccess.GetSalesByCategory();
104  foreach (var c in cat) if (c.Revenue > _maxRev) _maxRev = c.Revenue;
105  rptCatSales … 107 rptTop = GetTopSellingBooks(8)
```
Load stats and both charts. The two `foreach`+`if` loops compute `_maxRev` (the
biggest bar) so `BarPct` can scale every bar relative to it.

```csharp
112 protected int BarPct(decimal value)
114   if (_maxRev <= 0) return 4;
115   int pct = (int)Math.Round((value / _maxRev) * 100m);
116   if (pct < 4)  pct = 4;
117   if (pct > 100) pct = 100;
118   return pct;
```
Converts a revenue value into a 4–100 % bar height. Guards: `_maxRev <= 0` →
return the 4 % floor (avoid divide‑by‑zero); clamp the result so a tiny value
is still visible (≥ 4 %) and nothing exceeds 100 %.

### Books

```csharp
122 private void LoadCategoriesDropdown()
124   bCat.Items.Clear();
125   bCat.Items.Add(new ListItem("— None —", ""));
126   foreach (var c in DataAccess.GetAllCategories())
127     bCat.Items.Add(new ListItem(c.CategoryName, c.CategoryId.ToString()));
```
Fills the book form's category dropdown. First a "— None —" option with empty
value (a book can have no category), then one per DB category.

```csharp
130 LoadBooks() → rptBooks bound to DataAccess.GetAllBooks().
136 btnNewBook_Click → ClearBookForm(); title="New book"; show pnlBookForm.
143 btnBookCancel_Click → just hide the form. (CausesValidation="false" in markup
    so Cancel never triggers validators.)
```

```csharp
147 protected void btnBookSave_Click(...)
152   if (string.IsNullOrWhiteSpace(bTitle.Text) || string.IsNullOrWhiteSpace(bAuthor.Text))
153     { pnlBookErr.Visible=true; litBookErr.Text="Title and Author are required."; return; }
154   if (!decimal.TryParse(bPrice.Text, out price))
155     { … "Price must be numeric."; return; }
157   if (!int.TryParse(bStock.Text, out stock)) stock = 0;
158   int? cat = int.TryParse(bCat.SelectedValue, out catId) ? (int?)catId : null;
159   DateTime? pubDate = DateTime.TryParse(bDate.Text, out pd) ? (DateTime?)pd : null;
```
Validation + parsing:
- Title & author required (whitespace‑safe) → error+return.
- Price must parse as decimal → error+return.
- Stock: if it doesn't parse, default to `0` (not an error).
- Category & publish date use **ternaries** producing **nullable** types:
  parse ok → the value, else `null`. So "no category"/"no date" become NULL,
  not 0/MinValue.

```csharp
162 var book = new Book { Title=…, Author=…, Price=price, StockQuantity=stock,
    CategoryId=cat, PublishDate=pubDate, IsFeatured=bFeat.Checked, … };
177 int id;
178 if (int.TryParse(hfBookId.Value, out id) && id > 0) {
181   book.BookId = id; DataAccess.UpdateBook(book);     // edit
183 } else {
187   int newBookId = DataAccess.InsertBook(book);       // new
190   if (newBookId > 0)
191     DataAccess.NotifyUsersForMatchingRequests(newBookId, book.Title);
192 }
194 pnlBookForm.Visible = false; LoadBooks();
```
`hfBookId` (hidden field) decides edit vs. insert: a positive parsed id →
update; empty → insert. **Key cross‑feature link:** after inserting a new book,
`NotifyUsersForMatchingRequests` finds pending book‑requests whose title
matches, marks them Fulfilled, and creates "Book ready" notifications. The
`if (newBookId > 0)` guard ensures we only notify if the insert succeeded.

```csharp
198 protected void rptBooks_ItemCommand(...)
200   int id = Convert.ToInt32(e.CommandArgument);
201   if (e.CommandName == "Delete") { DataAccess.DeleteBook(id); LoadBooks(); return; }
202   if (e.CommandName == "Edit") {
204     var b = DataAccess.GetBookById(id);
205     if (b == null) return;
206     … copy b into the form fields …
213     if (b.CategoryId.HasValue && bCat.Items.FindByValue(b.CategoryId.Value.ToString()) != null)
214       bCat.SelectedValue = b.CategoryId.Value.ToString();
215     else bCat.SelectedValue = "";
216     bDate.Text = b.PublishDate.HasValue ? b.PublishDate.Value.ToString("yyyy-MM-dd") : "";
221     pnlBookForm.Visible = true;
```
One handler for both row buttons (via `CommandName`). Delete removes and
reloads. Edit loads the book (null guard) and fills the form. The category line
guards two things with `&&`: the book actually has a category
(`HasValue`) **and** that category still exists in the dropdown
(`FindByValue != null`) — otherwise select the "— None —" blank. `bDate` uses a
**ternary** on `HasValue` so a missing date shows as empty, not `01/01/0001`.

```csharp
225 ClearBookForm() → blank every field, clear hidden id, hide the error panel.
```

### Categories

```csharp
236 LoadCats() → rptCats bound to GetCategoriesWithCounts().
238 btnAddCat_Click → if name not blank: InsertCategory(trimmed); clear; reload.
248 rptCats_ItemCommand:
251   Delete → DataAccess.DeleteCategory(id)
252   Rename → tb = (TextBox)e.Item.FindControl("txtCEdit");
255            if (tb != null && !IsNullOrWhiteSpace(tb.Text)) UpdateCategory(id, trimmed)
258   LoadCats();   // refresh after either
```
Inline rename: each row has its own `txtCEdit` textbox; `FindControl` on the
clicked row (`e.Item`) gets it. Guards: control found **and** non‑blank text
before updating.

### Orders

```csharp
262 private void LoadOrders()
264   int oid = (int)(ViewState["openOrder"] ?? 0);
265   if (oid > 0) OpenOrder(oid);
266   else { pnlOrderDetail.Visible=false; rptOrdersList = GetAllOrders(); }
```
Which view to show is remembered in `ViewState["openOrder"]`.
`ViewState[...] ?? 0` is **null‑coalescing**: unset → `0` → show the list;
a stored id → open that order's detail.

```csharp
269 rptOrders_ItemCommand → on "Open": ViewState["openOrder"]=id; LoadOrders();
278 private void OpenOrder(int id)
280   var o = DataAccess.GetOrderById(id);
281   if (o == null) { ViewState["openOrder"]=0; LoadOrders(); return; }
282   … fill litOd* customer/total …
289   if (ddlOdStatus.Items.FindByValue(o.OrderStatus) != null)
290     ddlOdStatus.SelectedValue = o.OrderStatus;
291   rptOdItems = GetOrderItems(o.OrderId)
```
Open detail. Null guard: order vanished → reset and show the list. The status
dropdown is only pre‑selected if the order's status is one of the allowed
options (`FindByValue != null`) — a legacy status like "Shipped" simply isn't
pre‑selected.

```csharp
295 btnOdBack_Click → ViewState["openOrder"]=0; back to the list.
296 protected void btnOdStatus_Click(...)
298   int oid = (int)(ViewState["openOrder"] ?? 0);
299   if (oid <= 0) return;
301   var order = DataAccess.GetOrderById(oid);
302   if (order == null) return;
304   string newStatus = ddlOdStatus.SelectedValue;
305   string oldStatus = order.OrderStatus;
307   DataAccess.UpdateOrderStatus(oid, newStatus);
308   DataAccess.LogActivity(CurrentUser.Id, "OrderStatus", "Order #"+oid+" → "+newStatus);
311   if (!string.Equals(oldStatus, newStatus, StringComparison.OrdinalIgnoreCase)) {
313     string msg; switch (newStatus) {
316       case "Delivered": msg = "Good news! Your order #"+oid+" has been delivered…"; break;
319       case "Cancelled": msg = "Your order #"+oid+" has been cancelled…"; break;
322       default:          msg = "Your order #"+oid+" is now marked as Pending."; break;
325     }
327     DataAccess.InsertNotification(order.UserId, null, null,
329       "Order #"+oid+" — "+newStatus, msg, "Order");
331   }
333   OpenOrder(oid);
```
Update an order's status (limited to Pending/Delivered/Cancelled by the
dropdown). Guards: a valid open order id and a found order. Always log the
change. **Only if the status actually changed** (`!string.Equals(...,
OrdinalIgnoreCase)`) create a customer notification — a `switch` picks the
message. `InsertNotification(order.UserId, null, null, …, "Order")` passes
`null` for both `bookRequestId` and `bookId` (an order notification has no
book), which is why the Notifications table allows a NULL `BookRequestId`.

```csharp
336 protected string StatusCss(string s)
338   case "Paid": case "Delivered": return "success";
339   case "Cancelled": return "danger";
340   case "Shipped":   return "info";
342   default:          return "warning";
```
Order‑status → badge colour, used by the orders list and (a copy of the same
idea) the Account page. Fall‑through `case "Paid": case "Delivered":` returns
the same class. Legacy "Paid"/"Shipped" stay mapped defensively.

### Users / Logs / Requests

```csharp
345 LoadUsers() → rptUsers bound to GetAllUsers().
351 rptUsers_ItemCommand → only "Delete" is handled (DeleteUser + reload).
```
Admins can **remove** a user but not edit profiles (the edit UI/code was
intentionally removed).

```csharp
359 LoadLogs() → rptLogs bound to GetRecentActivity(200).
```
The markup binds `Eval("Who")` — a computed property on `ActivityLog` that
shows the user's email, or for contact‑form rows the email parsed out of the
details (`Name <email>: message`).

```csharp
362 private void LoadRequests()
365   var all = DataAccess.GetAllBookRequests();
366   var requests = new List<BookRequest>();
367   foreach (var r in all)
368     if (r.Status != "Fulfilled")
369       requests.Add(r);
371   rptRequests.DataSource = requests; rptRequests.DataBind();
373   pnlNoRequests.Visible = requests.Count == 0;
```
Show the user "wishlist" requests, but **filter out Fulfilled ones** (those are
done — the user already got their notification). Show the empty panel when
nothing is left.

---

## Mental model

`Page_Load` gates on Admin role. A clicked tab → `Tab_Click` saves the tab in
Session → `Render()` shows that one panel and loads its data via a `switch`.
Each tab's Repeater uses `OnItemCommand` so row buttons (`CommandName` +
`CommandArgument`) route to one handler. Two cross‑feature hooks: **adding a
book** notifies matching wishlist requests; **changing an order status**
notifies the customer.
