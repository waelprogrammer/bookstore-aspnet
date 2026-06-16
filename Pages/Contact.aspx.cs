using System;
using System.Web.UI;

namespace BookStore.Pages
{
    // =========================================================================
    // Contact.aspx — Contact Form
    // -------------------------------------------------------------------------
    // Simple form: name, email, message.
    // On submit: saves the inquiry to ActivityLogs and shows a thank-you message.
    // The admin reads it under Admin → Activity logs. No real email is sent
    // (this is a learning project).
    // =========================================================================
    public partial class Contact : Page
    {
        // "Send message" button handler
        protected void btnSend_Click(object sender, EventArgs e)
        {
            pnlOk.Visible = false;
            pnlErr.Visible = false;

            string name    = (txtName.Text ?? "").Trim();
            string email   = (txtEmail.Text ?? "").Trim();
            string message = (txtMessage.Text ?? "").Trim();

            // Don't store blank inquiries — the admin would just see noise.
            if (name.Length == 0 || email.Length == 0 || message.Length == 0)
            {
                pnlErr.Visible = true;
                litErr.Text = "Please fill in your name, email, and message.";
                return;
            }

            // Log the message to ActivityLogs so the admin can read it.
            // Pass the user's ID if they are logged in, or null for guests.
            DataAccess.LogActivity(
                CurrentUser.IsLoggedIn ? (int?)CurrentUser.Id : null,
                "ContactForm",
                string.Format("{0} <{1}>: {2}", name, email, message));

            pnlOk.Visible = true;   // show "Thanks — we got it."

            // Clear the form after sending
            txtName.Text = txtEmail.Text = txtMessage.Text = "";
        }
    }
}
