using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using BookgroupLibrary.Account;

namespace BookgroupLibrary
{
	public class Global : System.Web.HttpApplication
	{

		void Application_Start(object sender, EventArgs e)
		{
			// Code that runs on application startup

		}

		protected void Application_AcquireRequestState(object sender, EventArgs e)
		{
			if (Context.Session == null)
				return;

			if (Context.Session["SignedOnUser"] == null)
			{
				if (Context.User != null &&
						Context.User.Identity.IsAuthenticated)
				{
					EndUserSession();
				}
				return;
			}

			if (!Context.User.Identity.IsAuthenticated)
			{
				EndUserSession();
				return;
			}

			SimpleUserStructure signedOnUser =
					(SimpleUserStructure)Context.Session["SignedOnUser"];

			if (!string.Equals(Context.User.Identity.Name, signedOnUser.LoginName, StringComparison.OrdinalIgnoreCase))
			{
				EndUserSession();
				return;
			}

			BookgroupMembershipProvider provider =
					(BookgroupMembershipProvider)
					Membership.Providers["SiteSecurity"];

			BookgroupMembershipUser user =
					(BookgroupMembershipUser)
					provider.GetUser(signedOnUser.LoginName, false);

			if (user == null ||
					!user.IsApproved ||
					user.IsLockedOut)
			{
				EndUserSession();
				return;
			}

			// Refresh the session's account status.
			signedOnUser.MustChangePassword =
					user.MustChangePassword;

			signedOnUser.IsAdministrator =
					user.IsAdministrator;

			Context.Session["SignedOnUser"] = signedOnUser;

			if (!user.MustChangePassword)
				return;

			string path =
					Request.AppRelativeCurrentExecutionFilePath;

			if (path.Equals(
					"~/Account/ChangePassword.aspx",
					StringComparison.OrdinalIgnoreCase))
				return;

			if (path.Equals(
					"~/Account/Logout.aspx",
					StringComparison.OrdinalIgnoreCase))
				return;

			if (path.EndsWith(
					".aspx",
					StringComparison.OrdinalIgnoreCase))
			{
				Response.Redirect(
						"~/Account/ChangePassword.aspx",
						false);

				Context.ApplicationInstance.CompleteRequest();
			}
		}

		private void EndUserSession()
		{
			FormsAuthentication.SignOut();

			Context.Session.Clear();
			Context.Session.Abandon();

			Response.Redirect(
					"~/Account/Login.aspx",
					false);

			Context.ApplicationInstance.CompleteRequest();
		}

		void Application_End(object sender, EventArgs e)
		{
			//  Code that runs on application shutdown

		}

		void Application_Error(object sender, EventArgs e)
		{
			// Code that runs when an unhandled error occurs

		}

		void Session_Start(object sender, EventArgs e)
		{
			// Code that runs when a new session is started

			// To force a test sign on use code as below. 
			// Comment out the session veriable setting to drop back to site sign ons.

			Account.SimpleUserStructure signedOnUser = new Account.SimpleUserStructure();
			signedOnUser.GroupMemberID = 1;
			signedOnUser.LoginName = "DW";
			signedOnUser.FirstName = "David";
			signedOnUser.LastName = "Worton";
			signedOnUser.IsAdministrator = true;

			// Session["SignedOnUser"] = signedOnUser; // Comment out in live code.

		}

		void Session_End(object sender, EventArgs e)
		{
			// Code that runs when a session ends. 
			// Note: The Session_End event is raised only when the sessionstate mode
			// is set to InProc in the Web.config file. If session mode is set to StateServer 
			// or SQLServer, the event is not raised.

		}

	}
}
