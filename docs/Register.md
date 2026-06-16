# Register.aspx — Create a Customer Account

A sign‑up form: name, email, password + confirm, optional phone/address, and a
**security question + answer** (used later by the forgot‑password flow). On
success the user is created, signed in, and sent home.

**Files:** `Register.aspx`, `Register.aspx.cs`, `Register.aspx.designer.cs`.

**Relations:** `DataAccess.GetRoleIdByName`, `RegisterUser`, `LogActivity`;
`PasswordHasher.Hash`; `CurrentUser.SignIn`. The security Q/A links to
`ForgotPassword.aspx` (it verifies the same answer hash).

---

## Register.aspx (markup) — key lines

```
30 <asp:Panel ID="pnlErr" Visible="false" CssClass="form-error"><Literal litErr/></asp:Panel>
33 txtName    34 txtEmail (TextMode="Email")
36 txtPassword (Password)   37 txtConfirm (Password)
40 txtPhone   41 txtAddress   (both optional)
ddlSecQ  — security question dropdown (5 preset questions, first item Value="")
txtSecA  — the answer textbox
btnRegister → btnRegister_Click
```
Hidden error panel at the top; the first `ddlSecQ` item has an empty `Value`
so "no question chosen" is detectable. `TextMode="Password"` masks the password
fields. Only the markup is static here — all logic is in the code‑behind.

---

## Register.aspx.cs — line by line

```csharp
20 protected void btnRegister_Click(...)
23   pnlErr.Visible = false;
```
Runs when the user submits. Hide any previous error first.

```csharp
26 string name     = (txtName.Text ?? "").Trim();
27 string email    = (txtEmail.Text ?? "").Trim().ToLower();
28 string password = txtPassword.Text;
29 string confirm  = txtConfirm.Text;
30 string phone    = txtPhone.Text.Trim();
31 string address  = txtAddress.Text.Trim();
```
Read and tidy inputs. `(txtName.Text ?? "")` is **null‑coalescing** — if the
control's text were null, substitute `""` so `.Trim()` is safe. Email is also
lower‑cased so accounts are case‑insensitive and unique by lowercase email.

```csharp
34 if (string.IsNullOrWhiteSpace(name)) { ShowError("Please enter your full name."); return; }
```
Name required. `IsNullOrWhiteSpace` catches null, empty, and spaces‑only. Each
failed validation calls `ShowError(...)` then `return` — nothing is saved.

```csharp
41 if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) {
43   ShowError("Please enter a valid email."); return;
44 }
```
Email shape check via regex: one or more non‑`@`/non‑space chars, an `@`, more
chars, a `.`, then more chars (i.e. `x@y.z`). `!` = "does NOT match" → error.

```csharp
47 if (string.IsNullOrEmpty(password) || password.Length < 6) {
49   ShowError("Password must be at least 6 characters."); return;
50 }
53 if (password != confirm) { ShowError("Passwords don't match."); return; }
```
Password must exist and be ≥ 6 chars, and must equal the confirm box. `||` is
short‑circuit OR (if empty, it won't even check `.Length`).

```csharp
60 string secQuestion = ddlSecQ.SelectedValue;
61 string secAnswer   = (txtSecA.Text ?? "").Trim();
63 if (string.IsNullOrEmpty(secQuestion)) { ShowError("Please choose a security question."); return; }
69 if (secAnswer.Length < 2) { ShowError("Please enter an answer..."); return; }
```
The security question is mandatory (the empty first dropdown item makes
`SelectedValue` empty when nothing is chosen). The answer must be at least 2
characters. This data is what lets the user reset their password later.

```csharp
76 int customerRoleId = DataAccess.GetRoleIdByName("Customer");
77 if (customerRoleId == 0) { ShowError("Customer role missing - run SQLQuery1.sql first."); return; }
```
New sign‑ups are always the **Customer** role. Look up its id; `0` means the
Roles table isn't seeded — show a helpful setup message instead of crashing.

```csharp
84 string passwordHash = PasswordHasher.Hash(password);
87 string answerHash   = PasswordHasher.Hash(secAnswer.ToLowerInvariant());
88 int newUserId = DataAccess.RegisterUser(
89   name, email, passwordHash, phone, address, customerRoleId,
90   secQuestion, answerHash);
```
**Never store raw secrets.** The password is PBKDF2‑hashed. The security answer
is lower‑cased first (`ToLowerInvariant()`) so the later check is
case/space‑insensitive, then hashed the same way. `RegisterUser` inserts the
row and returns the new id (or `-1` if the email is taken).

```csharp
93 if (newUserId <= 0) { ShowError("An account with that email already exists."); return; }
```
`<= 0` means the insert failed — practically, the email is already registered
(the email column is unique). Show that and stop.

```csharp
100 DataAccess.LogActivity(newUserId, "Register", "New account: " + email);
101 CurrentUser.SignIn(newUserId, name, email, "Customer");
104 Response.Redirect("~/Default.aspx");
```
Log the registration, sign the user in immediately (store Session identity as a
Customer), and redirect to the home page — they're now logged in.

```csharp
108 private void ShowError(string message)
110   pnlErr.Visible = true;
111   litErr.Text = Server.HtmlEncode(message);
```
Shared error helper: reveal the red panel and set its text.
`Server.HtmlEncode` is defensive so the message can't inject markup.

---

## Mental model

Submit → tidy inputs → a chain of guard‑and‑`return` validations (name, email
shape, password length, confirm match, security Q, security answer) → resolve
Customer role → hash password **and** answer → `RegisterUser` → on success log,
`SignIn`, redirect home. Every failure path shows one error and writes nothing.
