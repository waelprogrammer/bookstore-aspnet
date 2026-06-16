# Checkout.aspx — Place an Order

Turns the cart into a confirmed order. Shows a delivery form (pre‑filled from
the user's profile) plus an order summary. On success it records a payment,
marks the order Paid, logs the activity, and swaps the form for a thank‑you.
**Login required.**

**Files:** `Checkout.aspx`, `Checkout.aspx.cs`, `Checkout.aspx.designer.cs`.

**Relations:** `DataAccess.GetCart`, `GetUserById`, `CreateOrderFromCart`
(transactional), `GetOrderItems`, `InsertPayment`, `UpdateOrderStatus`,
`LogActivity`. `OrderStatuses.Paid` is a constant from the model.

---

## Checkout.aspx (markup) — key lines

```
34 <asp:Panel ID="pnlOk" Visible="false">  Thank you / Order #<litOrderId> </asp:Panel>
42 <asp:Panel ID="pnlCheckout" runat="server"> ... form + summary ... </asp:Panel>
```
Two panels. Initially the form (`pnlCheckout`) shows and `pnlOk` is hidden;
after a successful order they swap.

```
47 <asp:TextBox ID="txtName" />
48 <asp:TextBox ID="txtAddress" TextMode="MultiLine" Rows="3" />
50 <asp:TextBox ID="txtPhone" />   51 <asp:TextBox ID="txtEmail" />
55 <asp:DropDownList ID="ddlMethod"> Card / COD / Wallet </asp:DropDownList>
61 <asp:Panel ID="pnlErr" Visible="false" CssClass="form-error"><asp:Literal ID="litErr"/></asp:Panel>
62 <asp:Button ID="btnPlace" ... OnClick="btnPlace_Click" />
```
Delivery fields, payment‑method dropdown (the `Value=` is what the C# stores),
a hidden error panel, and the Place‑order button.

```
68 <asp:Repeater ID="rptItems">
72   <%# Eval("Title") %>
73   <%# Eval("Quantity") %> × <%# string.Format("${0:0.00}", Eval("Price")) %>
75   <%# string.Format("${0:0.00}", Eval("LineTotal")) %>
81 <asp:Literal ID="litTotal" />   (grand total)
```
Read‑only order summary built from the same cart items, plus the total
placeholder filled by code‑behind.

---

## Checkout.aspx.cs — line by line

```csharp
15 protected void Page_Load(...)
18   if (!CurrentUser.IsLoggedIn) {
20     Response.Redirect("~/Pages/Account.aspx?returnUrl=/Pages/Checkout.aspx");
21     return;
22   }
24 if (!IsPostBack) Load();
```
Login gate (same pattern as Cart) with a return URL back to checkout. Data is
loaded only on first view; the Place‑order postback is handled by its own
method.

```csharp
28 private void Load()
30   var items = DataAccess.GetCart(CurrentUser.Id);
33   if (items.Count == 0) { Response.Redirect("~/Pages/Cart.aspx"); return; }
```
Get the cart. **Guard:** you can't check out an empty cart, so if there are no
items, redirect to the Cart page and stop. This also prevents reaching checkout
by typing the URL directly with an empty cart.

```csharp
36 rptItems.DataSource = items; rptItems.DataBind();
40 decimal total = 0;
41 foreach (var i in items) total += i.LineTotal;
42 litTotal.Text = string.Format("${0:0.00}", total);
```
Bind the summary and compute/display the money‑formatted total (sum of each
row's computed `LineTotal`).

```csharp
45 var u = DataAccess.GetUserById(CurrentUser.Id);
46 if (u != null) {
48   txtName.Text=u.FullName; txtPhone.Text=u.Phone;
50   txtAddress.Text=u.Address; txtEmail.Text=u.Email;
51 }
```
Pre‑fill the delivery form from the saved profile so the user doesn't retype
it. The `if (u != null)` guard skips pre‑fill if the profile lookup somehow
returns nothing (defensive — avoids a NullReferenceException).

```csharp
56 protected void btnPlace_Click(...)
59   if (string.IsNullOrWhiteSpace(txtAddress.Text)) {
61     pnlErr.Visible = true;
62     litErr.Text = "Please provide a delivery address.";
63     return;
64   }
```
Validation: address is mandatory (can't ship without it).
`string.IsNullOrWhiteSpace` is true for null, empty, **or** only‑spaces input.
On failure, show the error panel and `return` (no order created).

```csharp
72 int orderId = DataAccess.CreateOrderFromCart(CurrentUser.Id);
```
The core step. `CreateOrderFromCart` runs **inside a DB transaction**: create
the `Orders` row, create one `OrderItems` row per cart item, decrement each
book's `StockQuantity`, and delete the cart rows. If any part fails the whole
thing rolls back — you never get a half‑made order. It returns the new
`OrderId`, or ≤ 0 on failure.

```csharp
74 if (orderId <= 0) {
76   pnlErr.Visible = true;
77   litErr.Text = "Could not place order — cart may be empty.";
78   return;
79 }
```
Guard on the result: non‑positive id means the order wasn't created (e.g., cart
emptied in another tab). Show the error and stop — nothing else runs.

```csharp
82 decimal total = 0;
83 foreach (var i in DataAccess.GetOrderItems(orderId)) total += i.LineTotal;
84 DataAccess.InsertPayment(orderId, ddlMethod.SelectedValue, "Paid", total);
```
Recompute the total from the **persisted order items** (authoritative, after
the transaction) and record a payment row with the chosen method and status
`"Paid"`. (Note: `"Paid"` here is the *payment* status, separate from the
*order* status.)

```csharp
87 DataAccess.UpdateOrderStatus(orderId, OrderStatuses.Paid);
```
Mark the order itself Paid. `OrderStatuses.Paid` is a model constant (using the
constant instead of the raw string `"Paid"` means a typo becomes a compile
error).

```csharp
90 DataAccess.LogActivity(CurrentUser.Id, "Checkout", "Order #" + orderId + " total " + total.ToString("0.00"));
```
Audit trail: who checked out, which order, what total. Visible to the admin
under Activity logs.

```csharp
93 pnlCheckout.Visible = false;
94 pnlOk.Visible = true;
95 litOrderId.Text = orderId.ToString();
```
Swap the UI: hide the form, show the thank‑you panel, and print the new order
number. Because this happens on the postback, the user immediately sees
confirmation without a redirect.

---

## Mental model

Guest → login (return to checkout). Member: empty cart → bounced to Cart;
otherwise summary + pre‑filled form. **Place order** validates the address,
then `CreateOrderFromCart` does the whole conversion atomically; on success we
add payment + status + log and flip to the thank‑you panel. Any failure shows
an inline error and creates nothing.
