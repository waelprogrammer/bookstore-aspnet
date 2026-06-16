# Logout.aspx — Sign Out

The simplest page in the app. It has **no UI** — it just clears the session and
redirects home. The "Sign out" link in the header points here.

**Files:** `Logout.aspx` (one line), `Logout.aspx.cs`.
There is intentionally **no** `.designer.cs` and **no** markup body — nothing is
ever displayed.

**Relations:** `CurrentUser.SignOut()`.

---

## Logout.aspx (markup) — the only line

```
1 <%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs"
        Inherits="BookStore.Pages.Logout" %>
```
Just the page directive — no `<html>`, no header, no form. There's no HTML
because the user never sees this page; `Page_Load` redirects away before
anything could render. Note there's also no `Title` (it would never be seen).

---

## Logout.aspx.cs — line by line

```csharp
6  public partial class Logout : Page
8    protected void Page_Load(object sender, EventArgs e)
10     CurrentUser.SignOut();
11     Response.Redirect("~/Default.aspx");
```
- `Page_Load` runs as soon as the page is requested (the moment the user clicks
  "Sign out").
- `CurrentUser.SignOut()` clears the session keys that marked the user as
  logged in (so `CurrentUser.IsLoggedIn` becomes `false` everywhere).
- `Response.Redirect("~/Default.aspx")` immediately sends the browser to the
  home page. Because the redirect happens during `Page_Load`, the page body is
  never rendered — which is why the `.aspx` needs no markup.

No `if`s, no `null`s, no postback handling — sign‑out is unconditional.

---

## Mental model

Click "Sign out" → request `Logout.aspx` → `Page_Load` clears the session and
redirects to Home. The header (via `HeaderNav`) then shows the logged‑out
links again because `CurrentUser.IsLoggedIn` is now false.
