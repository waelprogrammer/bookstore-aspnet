# Cart.aspx — Shopping Cart

Lists the logged‑in user's cart rows with a per‑row quantity update, a per‑row
remove, a running subtotal, and links to keep shopping or go to checkout.
**Login required.**

**Files:** `Cart.aspx`, `Cart.aspx.cs`, `Cart.aspx.designer.cs`.

**Relations:** `DataAccess.GetCart`, `UpdateCartQuantity`, `RemoveFromCart`.
The `CartItem.LineTotal` property (Price × Quantity) is computed in the model.
Guests are redirected to `Account.aspx?returnUrl=/Pages/Cart.aspx`.

---

## Cart.aspx (markup) — key lines

```
34 <asp:Panel ID="pnlEmpty" Visible="false"> ... Your cart is empty ... </asp:Panel>
40 <asp:Panel ID="pnlCart"  runat="server"> ... the table ... </asp:Panel>
```
Two mutually exclusive panels. Code‑behind shows exactly one depending on
whether the cart has items.

```
42 <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
```
`OnItemCommand` is the key wiring: **any** button/LinkButton inside the
Repeater that has a `CommandName` fires the single `rpt_ItemCommand` method in
code‑behind. This is the standard Web Forms pattern for "buttons inside a list".

```
45 <img src='<%# ResolveUrl(!string.IsNullOrEmpty((string)Eval("ImageUrl"))
                 ? (string)Eval("ImageUrl") : "~/Default.aspx") %>' alt="" />
```
Image with a **null/empty‑guard ternary**: if the row has an `ImageUrl`, use
it; otherwise fall back to `~/Default.aspx` (a placeholder URL so the `<img>`
isn't empty). `ResolveUrl` makes the path correct from the `Pages/` folder.

```
47 <%# Eval("Title") %>
48 <%# Eval("Author") %>
49 <%# string.Format("${0:0.00}", Eval("Price")) %>
```
Per‑row title, author, unit price (money‑formatted), all data‑bound.

```
52 <asp:TextBox ID="txtQty" Text='<%# Eval("Quantity") %>' />
53 <asp:Button Text="Update" CommandName="Update" CommandArgument='<%# Eval("CartId") %>' />
```
Editable quantity box pre‑filled with the current quantity. The Update button
carries `CommandName="Update"` and `CommandArgument=<CartId>` — both are read
in `rpt_ItemCommand` to know *what action* on *which row*.

```
56 <%# string.Format("${0:0.00}", Eval("LineTotal")) %>
58 <asp:LinkButton Text="X" CommandName="Remove" CommandArgument='<%# Eval("CartId") %>' />
```
The line total (Price × Quantity, computed in the model) and the remove "X"
(`CommandName="Remove"`, same CartId argument).

```
67 <asp:Literal ID="litTotal" runat="server" />   (subtotal)
70 Continue shopping → Books.aspx
71 Proceed to checkout → Checkout.aspx
```
Subtotal placeholder filled by code‑behind; two plain navigation links.

---

## Cart.aspx.cs — line by line

```csharp
15 protected void Page_Load(...)
19   if (!CurrentUser.IsLoggedIn) {
21     Response.Redirect("~/Pages/Account.aspx?returnUrl=/Pages/Cart.aspx");
22     return;
23   }
```
**Login gate.** A cart belongs to a user, so guests are bounced to the login
page. `returnUrl=/Pages/Cart.aspx` tells `Account.aspx` to send them back here
after signing in. `return` stops the rest of `Page_Load`.

```csharp
26 if (!IsPostBack) Load();
```
Load the cart only on the first view. Button clicks (postbacks) are handled by
`rpt_ItemCommand`, which calls `Load()` itself afterward — so we don't double
load and we don't overwrite the textbox the user just edited before the click
is processed.

```csharp
30 private void Load()
32   var items = DataAccess.GetCart(CurrentUser.Id);
34   rpt.DataSource = items; rpt.DataBind();
```
Fetch this user's cart rows and bind the Repeater (this renders one
`cart-row` per item).

```csharp
38 pnlEmpty.Visible = items.Count == 0;
39 pnlCart.Visible  = items.Count > 0;
```
Show the empty message when there are zero items; show the table when there's
at least one. The two booleans are opposite, so exactly one panel renders.

```csharp
42 decimal total = 0;
43 foreach (var i in items) total += i.LineTotal;
44 litTotal.Text = string.Format("${0:0.00}", total);
```
Sum every row's `LineTotal` (the model computes Price × Quantity) and show the
money‑formatted subtotal. Doing the sum here (not in SQL) keeps it simple and
consistent with the displayed line totals.

```csharp
49 protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
51   int cartId = Convert.ToInt32(e.CommandArgument);
```
Fires for any command button in the Repeater. `e.CommandArgument` is the
`CartId` we put on the button, converted to int. `e.CommandName` tells which
button was clicked.

```csharp
53 if (e.CommandName == "Update") {
56   var tb = (TextBox)e.Item.FindControl("txtQty");
57   int qty;
58   int.TryParse(tb.Text, out qty);
60   DataAccess.UpdateCartQuantity(cartId, qty);
61 }
```
Update branch. `e.Item` is the specific Repeater row that was clicked;
`FindControl("txtQty")` digs out *that row's* quantity textbox (each row has its
own `txtQty`). Parse its text to `qty` (stays 0 if invalid). `UpdateCartQuantity`
is documented to **delete the row when qty ≤ 0**, so typing 0 removes the item —
no extra logic needed here.

```csharp
62 else if (e.CommandName == "Remove") {
64   DataAccess.RemoveFromCart(cartId);
65 }
```
Remove branch: delete that cart row outright.

```csharp
67 Load();
```
After **either** action, reload from the database so the table, the
empty/non‑empty panels, and the subtotal all reflect the change.

---

## Mental model

Guest → redirected to login. Member → first load binds the cart and totals.
Each row carries its `CartId` on its buttons; one `ItemCommand` handler reads
`CommandName` (Update/Remove) + `CommandArgument` (CartId), changes the DB, then
`Load()` refreshes everything. Setting quantity to 0 deletes the row (handled
in the data layer).
