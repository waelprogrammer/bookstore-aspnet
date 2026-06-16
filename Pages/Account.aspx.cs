using System;
using System.Web.UI;

namespace BookStore.Pages
{
    // =========================================================================
    // Account page - shows EITHER the login form OR the profile panel,
    // depending on whether the user is logged in.
    //
    //   - Not logged in -> show the login form (pnlLogin)
    //   - Logged in     -> show the profile (pnlProfile) with their orders
    //
    // Button events on this page:
    //   - btnLogin_Click : sign in
    //   - btnSave_Click  : save profile changes (name, phone, address)
    //   - btnPwd_Click   : change password
    // =========================================================================
    public partial class Account : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentUser.IsLoggedIn)
            {
                // Show profile, hide login
                pnlLogin.Visible = false;
                pnlProfile.Visible = true;

                // Only fill the form on the FIRST visit; if this is a postback
                // (button click), the textboxes already have user-typed values.
                if (!IsPostBack)
                {
                    LoadProfile();
                }
            }
            else
            {
                // Show login, hide profile
                pnlLogin.Visible = true;
                pnlProfile.Visible = false;
            }
        }

        // -------- Fill the profile form + order list from the database --------
        private void LoadProfile()
        {
            User user = DataAccess.GetUserById(CurrentUser.Id);
            if (user == null) return;

            // Fill the form fields with the user's stored values
            txtName.Text    = user.FullName;
            txtEmail.Text   = user.Email;
            txtPhone.Text   = user.Phone;
            txtAddress.Text = user.Address;

            // Show their order history below the form
            var orders = DataAccess.GetOrdersByUser(user.UserId);
            rptOrders.DataSource = orders;
            rptOrders.DataBind();

            pnlNoOrders.Visible = (orders.Count == 0);
        }

        // -------- Login button --------
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Read the typed email + password
            string typedEmail    = (txtLoginEmail.Text ?? "").Trim().ToLower();
            string typedPassword = txtLoginPassword.Text;

            // Look the user up by email
            User user = DataAccess.GetUserByEmail(typedEmail);

            // If no such user, OR the password doesn't match, show error
            bool passwordMatches =
                user != null && PasswordHasher.Verify(typedPassword, user.PasswordHash);

            if (!passwordMatches)
            {
                pnlLoginErr.Visible = true;
                litLoginErr.Text = "Invalid email or password.";
                return;
            }

            // Password is correct -> save the user info to Session
            CurrentUser.SignIn(user.UserId, user.FullName, user.Email, user.RoleName);
            DataAccess.LogActivity(user.UserId, "Login", "User signed in");

            // If they were redirected here from another page, send them back to it
            string returnUrl = Request.QueryString["returnUrl"];
            if (!string.IsNullOrEmpty(returnUrl)
                && Uri.IsWellFormedUriString(returnUrl, UriKind.Relative))
            {
                Response.Redirect(returnUrl);
                return;
            }

            // Otherwise, send them to the dashboard for their role
            switch (user.RoleName)
            {
                case "Admin":
                    Response.Redirect("~/Pages/Admin.aspx");
                    break;
                default:    // Customer (or anything else)
                    Response.Redirect("~/Default.aspx");
                    break;
            }
        }

        // -------- Save profile (name, phone, address) --------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            User user = DataAccess.GetUserById(CurrentUser.Id);
            if (user == null) return;

            // The user keeps their existing role; we only let them edit
            // name / phone / address from this page.
            DataAccess.UpdateUser(
                user.UserId,
                txtName.Text,
                txtPhone.Text,
                txtAddress.Text,
                user.RoleId);

            pnlSavedOk.Visible = true;
        }

        // -------- Change password --------
        protected void btnPwd_Click(object sender, EventArgs e)
        {
            User user = DataAccess.GetUserById(CurrentUser.Id);
            if (user == null) return;

            // Step 1 - require the CURRENT password to be correct
            if (!PasswordHasher.Verify(txtCur.Text, user.PasswordHash))
            {
                pnlSavedErr.Visible = true;
                litSavedErr.Text = "Current password is incorrect.";
                return;
            }

            // Step 2 - the new password must be at least 6 characters
            if (string.IsNullOrEmpty(txtNew.Text) || txtNew.Text.Length < 6)
            {
                pnlSavedErr.Visible = true;
                litSavedErr.Text = "New password must be at least 6 characters.";
                return;
            }

            // Step 3 - hash the new password and save it
            string newHash = PasswordHasher.Hash(txtNew.Text);
            DataAccess.ChangePassword(user.UserId, newHash);

            // Reset the form + show success
            pnlSavedOk.Visible = true;
            txtCur.Text = "";
            txtNew.Text = "";
        }

        // -------- Helper used inside the orders Repeater --------
        // The order status determines the colour of the badge (CSS class).
        protected string StatusCss(string status)
        {
            switch (status)
            {
                case "Paid":
                case "Delivered":
                    return "success";   // green
                case "Cancelled":
                    return "danger";    // red
                case "Shipped":
                    return "info";      // blue
                default:
                    return "warning";   // yellow (Pending, etc.)
            }
        }
    }
}
