# Contact.aspx — Contact Form

A name + email + message form. Submissions are written to the **ActivityLogs**
table; the admin reads them under *Admin → Activity logs* (the "Who" column
shows the sender's email). No real email is sent. There is **no Subject field**
(it was removed because nothing consumed it).

**Files:** `Contact.aspx`, `Contact.aspx.cs`, `Contact.aspx.designer.cs`.

**Relations:** `DataAccess.LogActivity`; `CurrentUser` (to attach the user id if
signed in). `Admin.aspx` reads these via `GetRecentActivity`, and
`ActivityLog.Who` parses the email out of the stored details.

---

## Contact.aspx (markup) — key lines

```
36 <asp:Panel ID="pnlOk"  Visible="false" CssClass="form-ok">Thanks — we got it.</asp:Panel>
37 <asp:Panel ID="pnlErr" Visible="false" CssClass="form-error"><Literal litErr/></asp:Panel>
40 txtName    41 txtEmail (TextMode="Email")
43 txtMessage (TextMode="MultiLine")
44 btnSend → btnSend_Click
47-55 static "Visit us / Hours / Email" info panel
```
Two status panels (success/error), three inputs, one submit button. The right
panel is static contact info. **Note:** no Subject input — only name, email,
message are collected.

---

## Contact.aspx.cs — line by line

```csharp
16 protected void btnSend_Click(object sender, EventArgs e)
19   pnlOk.Visible = false;
20   pnlErr.Visible = false;
```
On submit, clear any previous success/error so stale messages don't linger.

```csharp
22 string name    = (txtName.Text ?? "").Trim();
23 string email   = (txtEmail.Text ?? "").Trim();
24 string message = (txtMessage.Text ?? "").Trim();
```
Read and tidy the three fields. `(... ?? "")` is **null‑coalescing**: if a
textbox's `Text` were null, use `""` so `.Trim()` can't throw a
NullReferenceException. `Trim()` removes leading/trailing whitespace.

```csharp
27 if (name.Length == 0 || email.Length == 0 || message.Length == 0) {
29   pnlErr.Visible = true;
30   litErr.Text = "Please fill in your name, email, and message.";
31   return;
32 }
```
Validation: all three are required. The `||` chain is true if **any** one is
empty (after trimming, so spaces‑only also fails). On failure show the error
and `return` — nothing is logged. This prevents blank/noise entries the admin
would otherwise have to sift through.

```csharp
36 DataAccess.LogActivity(
37   CurrentUser.IsLoggedIn ? (int?)CurrentUser.Id : null,
38   "ContactForm",
39   string.Format("{0} <{1}>: {2}", name, email, message));
```
Store the message in `ActivityLogs`. First argument is a **ternary**:
- logged‑in → `(int?)CurrentUser.Id` (their id, cast to nullable int because
  the column allows NULL),
- guest → `null`.
The details string is formatted as **`Name <email>: message`**. That exact
shape matters: `Admin.aspx`'s `ActivityLog.Who` property extracts the text
between `<` and `>` to show the sender's email in the logs "Who" column.

```csharp
41 pnlOk.Visible = true;
43 txtName.Text = txtEmail.Text = txtMessage.Text = "";
```
Show the green "Thanks — we got it." panel and clear all three boxes (chained
assignment sets them all to `""`) so the form looks reset.

---

## Mental model

Submit → trim inputs (null‑safe) → require all three → log as
`Name <email>: message` with the user id (or null for guests) → confirm + clear.
The admin later reads these in Activity logs; the `<email>` is what the "Who"
column displays.
