using System;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace BookStore.Pages
{
    // =========================================================================
    // Register page - creates a new Customer account.
    //
    // Flow:
    //   1) User fills in name, email, password.
    //   2) Clicks "Create account" -> btnRegister_Click runs.
    //   3) We validate the inputs (not empty, valid email, matching passwords).
    //   4) We look up the Customer role's id.
    //   5) We hash the password and save the user with DataAccess.RegisterUser.
    //   6) We sign them in (saves their info in Session) and redirect home.
    // =========================================================================
    public partial class Register : Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Hide any previous error
            pnlErr.Visible = false;

            // ---- Step 1: read what the user typed (and tidy it) ----
            string name     = (txtName.Text ?? "").Trim();
            string email    = (txtEmail.Text ?? "").Trim().ToLower();
            string password = txtPassword.Text;
            string confirm  = txtConfirm.Text;
            string phone    = txtPhone.Text.Trim();
            string address  = txtAddress.Text.Trim();

            // ---- Step 2: validate ----
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Please enter your full name.");
                return;
            }

            // Simple email check - must look like "something@something.something"
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowError("Please enter a valid email.");
                return;
            }

            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                ShowError("Password must be at least 6 characters.");
                return;
            }

            if (password != confirm)
            {
                ShowError("Passwords don't match.");
                return;
            }

            // Security question is required so the account can be recovered later.
            string secQuestion = ddlSecQ.SelectedValue;
            string secAnswer   = (txtSecA.Text ?? "").Trim();

            if (string.IsNullOrEmpty(secQuestion))
            {
                ShowError("Please choose a security question.");
                return;
            }

            if (secAnswer.Length < 2)
            {
                ShowError("Please enter an answer to your security question.");
                return;
            }

            // ---- Step 3: find the Customer role id ----
            int customerRoleId = DataAccess.GetRoleIdByName("Customer");
            if (customerRoleId == 0)
            {
                ShowError("Customer role missing - run SQLQuery1.sql first.");
                return;
            }

            // ---- Step 4: hash the password and create the user ----
            string passwordHash = PasswordHasher.Hash(password);
            // Answer is normalised (lower-cased) so the later check is
            // case/space-insensitive, then hashed like a password.
            string answerHash = PasswordHasher.Hash(secAnswer.ToLowerInvariant());
            int newUserId = DataAccess.RegisterUser(
                name, email, passwordHash, phone, address, customerRoleId,
                secQuestion, answerHash);

            // RegisterUser returns -1 if the email is already taken
            if (newUserId <= 0)
            {
                ShowError("An account with that email already exists.");
                return;
            }

            // ---- Step 5: log the activity and sign the user in ----
            DataAccess.LogActivity(newUserId, "Register", "New account: " + email);
            CurrentUser.SignIn(newUserId, name, email, "Customer");

            // ---- Step 6: send them to the homepage ----
            Response.Redirect("~/Default.aspx");
        }

        // Helper to show an error in the red panel at the top of the form.
        private void ShowError(string message)
        {
            pnlErr.Visible = true;
            litErr.Text = Server.HtmlEncode(message);
        }
    }
}
