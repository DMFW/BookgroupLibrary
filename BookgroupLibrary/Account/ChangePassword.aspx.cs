using SharedCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace BookgroupLibrary.Account
{
	public partial class ChangePassword : System.Web.UI.Page
	{
		Account.SimpleUserStructure _SignedOnUser;
		private int _SelectedGroupMemberID;
		private System.Configuration.ConnectionStringSettings _ConnectionSettings;

		protected void Page_Load(object sender, EventArgs e)
		{

			if (Session["SignedOnUser"] != null)
			{
				_SignedOnUser = (Account.SimpleUserStructure)Session["SignedOnUser"];
			}
			else
			{
				// We shouldn't be on this page so however we got here, reject
				Server.Transfer("~/Account/UnauthorisedPage.aspx", true);
			}

			_ConnectionSettings = Config.GetDBConnectionSettings("SouthendBookgroupConnectionString");

			string requestedID = Request.QueryString["GroupMemberID"];

			if (string.IsNullOrWhiteSpace(requestedID))
			{
				// No ID supplied: change the signed-in member's password.
				_SelectedGroupMemberID = _SignedOnUser.GroupMemberID;
			}
			else
			{
				if (!Int32.TryParse(requestedID, out _SelectedGroupMemberID))
				{
					Server.Transfer(
							"~/Account/UnauthorisedPage.aspx?RedirectionError=02",
							true);
					return;
				}

				if (_SelectedGroupMemberID != _SignedOnUser.GroupMemberID)
				{
					Server.Transfer(
							"~/Account/UnauthorisedPage.aspx?RedirectionError=03",
							true);
					return;
				}
			}

			if (!Page.IsPostBack)
			{
				SetPageLayout();
			}
		}

		private void SetPageLayout()
		{
			Label lblPasswordIdentity = (Label)ControlExtensions.FindControlRecursive(Page, "lblPasswordIdentity");
			lblPasswordIdentity.Text = _SignedOnUser.LoginName + " [" + _SignedOnUser.FirstName + " " + _SignedOnUser.LastName + "]";
			lblCompulsoryChange.Visible = _SignedOnUser.MustChangePassword;
		}

		protected void ChangeUserPassword_ChangePasswordError(object sender,EventArgs e)
		{
			BookgroupMembershipProvider provider = (BookgroupMembershipProvider)Membership.Providers["SiteSecurity"];

			if (!string.IsNullOrWhiteSpace(provider.PasswordValidationMessage))
			{
				ChangeUserPassword.ChangePasswordFailureText = provider.PasswordValidationMessage;
			}
		}

		protected void ChangeUserPassword_Cancel(object sender,EventArgs args)
		{
			if (_SignedOnUser.MustChangePassword)
			{
				System.Web.Security.FormsAuthentication.SignOut();
				Session.Clear();
				Session.Abandon();

				Response.Redirect("~/Account/Login.aspx", false);
				Context.ApplicationInstance.CompleteRequest();
				return;
			}

			// Voluntary cancellation: remain logged in.
			Response.Redirect("~/Default.aspx", false);
			Context.ApplicationInstance.CompleteRequest();
		}

		protected void ChangeUserPassword_ChangedPassword(object sender,EventArgs e)
		{
			_SignedOnUser.MustChangePassword = false;
			Session["SignedOnUser"] = _SignedOnUser;
		}

	}
}
