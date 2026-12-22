using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using SharedCode;

namespace BookgroupLibrary.Account
{
	public struct SimpleUserStructure
	{
		public int GroupMemberID;
		public string LoginName;
		public string FirstName;
		public string LastName;
		public bool IsAdministrator;
		public bool MustChangePassword;
	}

	public partial class Login : System.Web.UI.Page
	{

		BookgroupMembershipUser _LoggedOnUser;

		protected void Page_Load(object sender, EventArgs e)
		{
			bool isAuthenticated = Context.User != null && Context.User.Identity.IsAuthenticated;


		}

		protected void LoginUser_Authenticate(object sender, AuthenticateEventArgs e)
		{
			BookgroupMembershipProvider provider = (BookgroupMembershipProvider)Membership.Providers["SiteSecurity"];
			e.Authenticated = provider.LogOn(LoginUser.UserName, LoginUser.Password);
		}

		protected void LoginUser_LoggedIn(object sender, EventArgs e)
		{
			BookgroupMembershipProvider provider = (BookgroupMembershipProvider)Membership.Providers["SiteSecurity"];
			BookgroupMembershipUser loggedOnUser = (BookgroupMembershipUser)provider.GetUser(LoginUser.UserName, true);

			if (loggedOnUser == null)
			{
				throw new InvalidOperationException(
						"Authenticated user could not be retrieved.");
			}

			SimpleUserStructure signedOnUser = new SimpleUserStructure();

			signedOnUser.GroupMemberID = Convert.ToInt32(loggedOnUser.ProviderUserKey);
			signedOnUser.LoginName = loggedOnUser.UserName;
			signedOnUser.FirstName = loggedOnUser.FirstName;
			signedOnUser.LastName = loggedOnUser.LastName;
			signedOnUser.IsAdministrator = loggedOnUser.IsAdministrator;
			signedOnUser.MustChangePassword = loggedOnUser.MustChangePassword;
			Session["SignedOnUser"] = signedOnUser;

			CheckBox changePasswordCheckbox = (CheckBox)LoginUser.FindControl("ChangePasswordAfterLogin");

			if (signedOnUser.MustChangePassword || (changePasswordCheckbox != null && changePasswordCheckbox.Checked))
			{
				LoginUser.DestinationPageUrl =
						"~/Account/ChangePassword.aspx";
			}
		}

		protected void LoginUser_LoginError(object sender,EventArgs e)
		{
			BookgroupMembershipProvider provider = (BookgroupMembershipProvider)Membership.Providers["SiteSecurity"];

			if (!string.IsNullOrWhiteSpace(provider.LogOnValidationMessage))
			{
				LoginUser.FailureText = "Your login attempt was not successful. " + provider.LogOnValidationMessage;
			}
		}
	}
}
