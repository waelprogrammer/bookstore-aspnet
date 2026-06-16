# Account.aspx — Login + Profile (one page, two modes)

This single page is **both** the login screen and the profile/dashboard:

- **Not logged in** → shows `pnlLogin` (email + password form).
- **Logged in** → shows `pnlProfile` (edit profile, change password, order history).

**Files:** `Account.aspx`, `Account.aspx.cs`, `Account.aspx.designer.cs`.

**Relations:** `DataAccess.GetUserByEmail`, `GetUserById`, `GetOrdersByUser`,
`UpdateUser`, `ChangePassword`, `LogActivity`; `PasswordHasher.Verify/Hash`;
`CurrentUser.SignIn`. Other pages send guests here with `?returnUrl=…`.

---

## Account.aspx (markup) — key lines

```
32 <asp:Panel ID="pnlLogin" Visible="true">  … login card …
54 <asp:Panel ID="pnlProfile" Visible="false"> … profile + orders …
```
The two modes. Defaults: login visible, profile hidden. `Page_Load` flips them
based on login state.

**Login card**
```
38 <asp:Panel ID="pnlLoginErr" Visible="false" CssClass="form-error"><Literal litLoginErr/></asp:Panel>
41 <asp:TextBox ID="txtLoginEmail" TextMode="Email" />
42 <asp:TextBox ID="txtLoginPassword" TextMode="Password" />
43 <asp:Button ID="btnLogin" ... OnClick="btnLogin_Click" />
45 link → Register.aspx     46 link → ForgotPassword.aspx
```
Hidden error panel, the two inputs (`TextMode="Password"` masks the field),
the sign‑in button, and links to register / reset.

**Profile card**
```
61 pnlSavedOk  (green "Profile updated.")
62 pnlSavedErr (red, with litSavedErr)
64 txtName   66 txtEmail (ReadOnly="true")  67 txtPhone  69 txtAddress
71 btnSave  → btnSave_Click
78 txtCur (current pwd)  79 txtNew (new pwd)  82 btnPwd → btnPwd_Click
```
Email is `ReadOnly` (the account key can't be changed here). Two independent
forms share the card: profile save and password change, each with its own
button.

**Orders list**
```
89 <asp:Repeater ID="rptOrders">
93   Order #<%# Eval("OrderId") %>
94   <%# Eval("CreatedAt", "{0:yyyy-MM-dd HH:mm}") %>
97   <span class="tag <%# StatusCss((string)Eval("OrderStatus")) %>"><%# Eval("OrderStatus") %></span>
98   <%# string.Format("${0:0.00}", Eval("TotalAmount")) %>
103 pnlNoOrders (shown when there are none)
```
One row per order. `StatusCss(...)` is a **code‑behind method called from the
template**, turning the status text into a colour class. `Eval("CreatedAt",
"{0:…}")` formats the date inside the bind expression.

---

## Account.aspx.cs — line by line

```csharp
20 protected void Page_Load(...)
22   if (CurrentUser.IsLoggedIn) {
25     pnlLogin.Visible = false; pnlProfile.Visible = true;
30     if (!IsPostBack) LoadProfile();
34   } else {
38     pnlLogin.Visible = true; pnlProfile.Visible = false;
40   }
```
Decides which mode to render. When logged in, fill the profile **only on first
load** (`!IsPostBack`) — on a postback the textboxes already hold what the user
typed, so re‑loading would wipe their edits. When logged out, show the login
form.

```csharp
44 private void LoadProfile()
46   User user = DataAccess.GetUserById(CurrentUser.Id);
47   if (user == null) return;
```
Fetch the full user row. **Null guard:** if somehow not found, bail out (don't
crash trying to read `user.FullName`).

```csharp
50 txtName.Text=user.FullName; txtEmail.Text=user.Email;
52 txtPhone.Text=user.Phone;   txtAddress.Text=user.Address;
56 var orders = DataAccess.GetOrdersByUser(user.UserId);
57 rptOrders.DataSource = orders; rptOrders.DataBind();
60 pnlNoOrders.Visible = (orders.Count == 0);
```
Fill the form, bind the order history, and show the "No orders yet" message
only when the list is empty.

```csharp
64 protected void btnLogin_Click(...)
67   string typedEmail    = (txtLoginEmail.Text ?? "").Trim().ToLower();
68   string typedPassword = txtLoginPassword.Text;
```
`(txtLoginEmail.Text ?? "")` — **null‑coalescing**: if the textbox text were
null, use `""` so `.Trim().ToLower()` can't throw. Email is normalised
(trimmed, lower‑cased) so logins are case‑insensitive.

```csharp
71 User user = DataAccess.GetUserByEmail(typedEmail);
74 bool passwordMatches =
75   user != null && PasswordHasher.Verify(typedPassword, user.PasswordHash);
```
Look up by email. `passwordMatches` combines two checks with `&&`:
1. `user != null` — an account exists.
2. `PasswordHasher.Verify(typed, storedHash)` — the typed password re‑hashes to
   the stored PBKDF2 hash.
`&&` short‑circuits, so `Verify` is only called when `user` is not null (no
NullReferenceException). One combined boolean also means the error message is
the same whether the email or the password was wrong — that's deliberate
(don't reveal which emails exist).

```csharp
77 if (!passwordMatches) {
79   pnlLoginErr.Visible = true;
80   litLoginErr.Text = "Invalid email or password.";
81   return;
82 }
```
Bad credentials → show the generic error and stop (no sign‑in).

```csharp
85 CurrentUser.SignIn(user.UserId, user.FullName, user.Email, user.RoleName);
86 DataAccess.LogActivity(user.UserId, "Login", "User signed in");
```
Store identity in Session (that's what `CurrentUser.IsLoggedIn` later checks)
and record a login in the activity log.

```csharp
89 string returnUrl = Request.QueryString["returnUrl"];
90 if (!string.IsNullOrEmpty(returnUrl)
91     && Uri.IsWellFormedUriString(returnUrl, UriKind.Relative)) {
93   Response.Redirect(returnUrl);
94   return;
95 }
```
If the user was sent here from another page (`?returnUrl=…`), go back there.
**Security guard:** `Uri.IsWellFormedUriString(returnUrl, UriKind.Relative)`
only allows a **relative** path. This blocks an open‑redirect attack like
`?returnUrl=http://evil.com` (an absolute URL fails the relative check, so it's
ignored).

```csharp
98 switch (user.RoleName) {
100  case "Admin":   Response.Redirect("~/Pages/Admin.aspx"); break;
103  default:        Response.Redirect("~/Default.aspx");      break;
```
No return URL → send Admins to the admin dashboard, everyone else (Customers)
to the home page. (Sales/Warehouse roles were removed, so only these two cases
remain.)

```csharp
110 protected void btnSave_Click(...)
112   User user = DataAccess.GetUserById(CurrentUser.Id);
113   if (user == null) return;
117   DataAccess.UpdateUser(user.UserId, txtName.Text, txtPhone.Text, txtAddress.Text, user.RoleId);
124   pnlSavedOk.Visible = true;
```
Save profile. Null guard first. `UpdateUser` is passed the **existing**
`user.RoleId` — the user keeps their role; this page only edits
name/phone/address (not email, not role). Show the green confirmation.

```csharp
128 protected void btnPwd_Click(...)
130   User user = DataAccess.GetUserById(CurrentUser.Id);
131   if (user == null) return;
134   if (!PasswordHasher.Verify(txtCur.Text, user.PasswordHash)) {
136     pnlSavedErr.Visible = true; litSavedErr.Text = "Current password is incorrect."; return;
137   }
142   if (string.IsNullOrEmpty(txtNew.Text) || txtNew.Text.Length < 6) {
144     pnlSavedErr.Visible = true; litSavedErr.Text = "New password must be at least 6 characters."; return;
145   }
150   string newHash = PasswordHasher.Hash(txtNew.Text);
151   DataAccess.ChangePassword(user.UserId, newHash);
154   pnlSavedOk.Visible = true; txtCur.Text=""; txtNew.Text="";
```
Change password in three guarded steps:
1. The **current** password must verify (proves it's really them).
2. The **new** password must be non‑empty and ≥ 6 chars
   (`string.IsNullOrEmpty(...) || length < 6`).
3. Hash the new password and save it; clear the boxes and confirm.
Each failed check shows an error and `return`s without changing anything.

```csharp
161 protected string StatusCss(string status)
163   switch (status) {
165     case "Paid": case "Delivered": return "success";  // green
168     case "Cancelled":              return "danger";   // red
170     case "Shipped":                return "info";     // blue
172     default:                       return "warning";  // yellow (Pending…)
```
Maps an order status to a CSS colour class for the badge. `case "Paid": case
"Delivered":` is a **fall‑through** — both return `"success"`. The `default`
covers Pending and anything else. (Shipped/Paid are legacy values still mapped
here for safety even though the admin now only sets Pending/Delivered/Cancelled.)

---

## Mental model

`Page_Load` picks the mode. Login verifies email+password as one combined
boolean (no info leak), stores Session identity, then either honours a safe
relative `returnUrl` or routes by role. Profile mode loads once, then the three
buttons (save profile / change password) each validate and update independently.
