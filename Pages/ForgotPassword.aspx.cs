using System;
using System.Web.UI;

namespace BookStore.Pages
{
    // =========================================================================
    // ForgotPassword.aspx — Reset a Forgotten Password
    // -------------------------------------------------------------------------
    // Two-step, identity-verified flow:
    //   Step 1: user enters their email -> we show the security question they
    //           chose at registration.
    //   Step 2: user answers the question and sets a new password. The password
    //           is only changed if the answer matches the stored answer hash.
    //
    // This prevents anyone who merely knows an email from resetting another
    // person's password.
    // =========================================================================
    public partial class ForgotPassword : Page
    {
        // ---- Step 1: look up the account and show its security question ----
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            ClearMessages();

            string email = (txtEmail.Text ?? "").Trim().ToLower();
            if (email.Length == 0)
            {
                ShowError("Please enter your email.");
                return;
            }

            User user = DataAccess.GetUserByEmail(email);
            if (user == null)
            {
                ShowError("No account found with that email.");
                return;
            }

           

            // Move to step 2.
            hfEmail.Value = email;
            litQuestion.Text = Server.HtmlEncode(user.SecurityQuestion);
            ShowStep2();
        }

        // ---- Step 2: verify the answer, then set the new password ----
        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearMessages();

            string email = (hfEmail.Value ?? "").Trim().ToLower();
            User user = DataAccess.GetUserByEmail(email);

            

            // Keep the question visible while we're still on step 2.
            litQuestion.Text = Server.HtmlEncode(user.SecurityQuestion);
            ShowStep2();

            string answer = (txtAnswer.Text ?? "").Trim();
            if (answer.Length == 0)
            {
                ShowError("Please answer the security question.");
                return;
            }

            // Same normalisation as registration (case/space-insensitive).
            if (!PasswordHasher.Verify(answer.ToLowerInvariant(), user.SecurityAnswerHash))
            {
                ShowError("That answer is incorrect.");
                return;
            }

            if (string.IsNullOrEmpty(txtNew.Text) || txtNew.Text.Length < 6)
            {
                ShowError("Password must be at least 6 characters.");
                return;
            }

            if (txtNew.Text != txtConfirm.Text)
            {
                ShowError("Passwords don't match.");
                return;
            }

            string newHash = PasswordHasher.Hash(txtNew.Text);
            int affected = DataAccess.ResetPasswordByEmail(email, newHash);

            if (affected > 0)
            {
                DataAccess.LogActivity(user.UserId, "PasswordReset", "Reset via security question for " + email);
                pnlStep1.Visible = false;
                pnlStep2.Visible = false;
                pnlOk.Visible = true;
            }
            else
            {
                ShowError("Could not update the password. Please try again.");
            }
        }

        // ---------- small helpers ----------
        private void ClearMessages()
        {
            pnlErr.Visible = false;
            pnlOk.Visible = false;
        }

        private void ShowError(string message)
        {
            pnlErr.Visible = true;
            litErr.Text = Server.HtmlEncode(message);
        }

        private void ShowStep1()
        {
            pnlStep1.Visible = true;
            pnlStep2.Visible = false;
        }

        private void ShowStep2()
        {
            pnlStep1.Visible = false;
            pnlStep2.Visible = true;
        }
    }
}
