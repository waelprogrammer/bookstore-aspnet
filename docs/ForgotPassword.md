# ForgotPassword.aspx — Two‑Step Password Reset

Lets a user reset their password **without** an email link, by answering the
security question they chose at registration.

- **Step 1:** enter email → the page shows that account's security question.
- **Step 2:** answer the question + set a new password.

Because you must answer the secret question, simply knowing an email is not
enough to take over an account.

**Files:** `ForgotPassword.aspx`, `ForgotPassword.aspx.cs`,
`ForgotPassword.aspx.designer.cs`.

**Relations:** `DataAccess.GetUserByEmail`, `ResetPasswordByEmail`,
`LogActivity`; `PasswordHasher.Verify/Hash`. The answer hash being verified
here is the one created in `Register.aspx`.

---

## ForgotPassword.aspx (markup) — key lines

```
29 pnlErr (red, litErr)        30 pnlOk ("Password updated. Sign in.")
35 <asp:Panel ID="pnlStep1" runat="server">         (visible by default)
38   txtEmail (TextMode="Email")
39   btnContinue → btnContinue_Click
45 <asp:Panel ID="pnlStep2" Visible="false">         (hidden until step 1 ok)
47   <asp:HiddenField ID="hfEmail" />                 (carries email across postbacks)
51   <asp:Literal ID="litQuestion" />                 (the account's question)
53   txtAnswer
55   txtNew (Password)   56 txtConfirm (Password)
58   btnReset → btnReset_Click
59   "Start over" link reloads the page (back to step 1)
```
`pnlStep1`/`pnlStep2` are the two stages — only one is visible at a time.
`hfEmail` is a hidden field that remembers which account we're resetting
between the two postbacks (Step 1 → Step 2), since the email box is in Step 1.

---

## ForgotPassword.aspx.cs — line by line

### Step 1 — `btnContinue_Click`

```csharp
21 protected void btnContinue_Click(...)
23   ClearMessages();
25   string email = (txtEmail.Text ?? "").Trim().ToLower();
```
Hide old messages. `(txtEmail.Text ?? "")` is **null‑coalescing** (null →
`""`), then trim + lower‑case so the lookup matches how emails are stored.

```csharp
26 if (email.Length == 0) { ShowError("Please enter your email."); return; }
```
Empty email → error, stop.

```csharp
32 User user = DataAccess.GetUserByEmail(email);
33 if (user == null) { ShowError("No account found with that email."); return; }
```
Look up the account. **Null guard:** unknown email → friendly error and
`return` (we never touch a null `user`).

```csharp
42 hfEmail.Value = email;
43 litQuestion.Text = Server.HtmlEncode(user.SecurityQuestion);
44 ShowStep2();
```
Account found: remember the email in the hidden field, display that user's
security question (`HtmlEncode`d so the stored text can't inject markup), and
switch to Step 2 (`ShowStep2()` hides Step 1, shows Step 2).

> Note: this version does not separately check whether `SecurityQuestion` is
> empty. For accounts created through `Register.aspx` it is always set; an old
> account with no question would show a blank question box.

### Step 2 — `btnReset_Click`

```csharp
48 protected void btnReset_Click(...)
50   ClearMessages();
52   string email = (hfEmail.Value ?? "").Trim().ToLower();
53   User user = DataAccess.GetUserByEmail(email);
```
Read the email back from the hidden field (not the textbox — that's in the
hidden Step 1). `?? ""` guards null. Re‑fetch the user from the DB (don't trust
anything kept on the page for the actual update).

```csharp
58 litQuestion.Text = Server.HtmlEncode(user.SecurityQuestion);
59 ShowStep2();
```
Re‑show the question and keep Step 2 visible (a postback would otherwise reset
to the default panel state).

> **Null note:** there is no `if (user == null)` guard before line 58. If the
> hidden email were missing/altered or the account vanished between steps,
> `user` would be null and `user.SecurityQuestion` would throw. In normal use
> `hfEmail` is set by a successful Step 1, so `user` is found.

```csharp
61 string answer = (txtAnswer.Text ?? "").Trim();
62 if (answer.Length == 0) { ShowError("Please answer the security question."); return; }
```
Require an answer (null‑guarded, trimmed).

```csharp
69 if (!PasswordHasher.Verify(answer.ToLowerInvariant(), user.SecurityAnswerHash)) {
71   ShowError("That answer is incorrect."); return;
72 }
```
Verify the answer. It's lower‑cased (`ToLowerInvariant()`) to match how it was
stored at registration, then `Verify` re‑hashes it and compares to
`SecurityAnswerHash`. Wrong answer → error, stop (password unchanged).

```csharp
75 if (string.IsNullOrEmpty(txtNew.Text) || txtNew.Text.Length < 6) {
77   ShowError("Password must be at least 6 characters."); return;
78 }
81 if (txtNew.Text != txtConfirm.Text) { ShowError("Passwords don't match."); return; }
```
New password must exist, be ≥ 6 chars, and equal the confirm box. Same
guard‑and‑`return` style as the other forms.

```csharp
87 string newHash = PasswordHasher.Hash(txtNew.Text);
88 int affected = DataAccess.ResetPasswordByEmail(email, newHash);
```
Hash the new password and update the row by email. `affected` is the number of
rows changed (1 on success, 0 if nothing matched).

```csharp
90 if (affected > 0) {
92   DataAccess.LogActivity(user.UserId, "PasswordReset", "Reset via security question for " + email);
93   pnlStep1.Visible = false; pnlStep2.Visible = false; pnlOk.Visible = true;
97 } else {
99   ShowError("Could not update the password. Please try again.");
```
Success (`affected > 0`): log it, hide both step panels, show the green
"Password updated. Sign in." panel. Otherwise show an error and leave the form.

### Helpers

```csharp
104 ClearMessages()  → pnlErr.Visible=false; pnlOk.Visible=false;
110 ShowError(msg)   → pnlErr.Visible=true;  litErr.Text=Server.HtmlEncode(msg);
116 ShowStep1()      → pnlStep1 visible, pnlStep2 hidden
122 ShowStep2()      → pnlStep1 hidden,  pnlStep2 visible
```
Small reusable helpers that keep the two handlers readable. `ShowError`
HTML‑encodes the message defensively.

---

## Mental model

Step 1: email → look up account (null = "not found") → store email in
`hfEmail`, show its question. Step 2: re‑load the user, verify the
lower‑cased answer against the stored hash, validate the new password, then
`ResetPasswordByEmail`. Success swaps to the confirmation panel. The hidden
field is what carries identity between the two postbacks.
