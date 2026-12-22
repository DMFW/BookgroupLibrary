<%@ Page Title="Log In" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs" Inherits="BookgroupLibrary.Account.Login" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <script type="text/javascript">
function showLoginWait(button) {

    // Check client-side validation first.
    if (typeof Page_ClientValidate === "function") {
        if (!Page_ClientValidate("LoginUserValidationGroup")) {
            return false;
        }
    }

    // Prevent repeated submissions.
    if (button.disabled) {
        return false;
    }

    // Show progress feedback.
    button.value = "Logging in...";
    button.disabled = true;

    var message = document.getElementById("loginWaitMessage");

    if (message) {
        message.style.display = "inline";
    }

    return true;
}
</script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2>Log In
    </h2>
    <asp:Label ID="PasswordChangeMessage" runat="server" Visible="false" CssClass="passwordHelp" Text="Log in using your current password. You will then be able to change it." />
    <p>
        Please enter your username and password.
    </p>
    <asp:Login ID="LoginUser" runat="server" MembershipProvider="SiteSecurity" EnableViewState="false" RenderOuterTable="false" OnAuthenticate="LoginUser_Authenticate" OnLoggedIn="LoginUser_LoggedIn" OnLoginError="LoginUser_LoginError">
        <LayoutTemplate>
            <span class="failureNotification">
                <asp:Literal ID="FailureText" runat="server"></asp:Literal>
            </span>
            <asp:ValidationSummary ID="LoginUserValidationSummary" runat="server" CssClass="failureNotification"
                ValidationGroup="LoginUserValidationGroup" />
            <div class="accountInfo">
                <fieldset class="login">
                    <legend>Account Information</legend>
                    <p>
                        <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName">Username:</asp:Label>
                        <asp:TextBox ID="UserName" runat="server" CssClass="textEntry"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="UserName"
                            CssClass="failureNotification" ErrorMessage="User Name is required." ToolTip="User Name is required."
                            ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                    </p>
                    <p>
                        <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password">Password:</asp:Label>
                        <asp:TextBox ID="Password" runat="server" CssClass="passwordEntry" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="Password"
                            CssClass="failureNotification" ErrorMessage="Password is required." ToolTip="Password is required."
                            ValidationGroup="LoginUserValidationGroup">*</asp:RequiredFieldValidator>
                    </p>
                    <p class="passwordChangeOption">
                        <asp:CheckBox
                            ID="ChangePasswordAfterLogin"
                            runat="server"
                            Text="Change my password after login"
                            CssClass="inlineCheckbox" />
                    </p>
                </fieldset>
                <p class="submitButton">
                    <asp:Button ID="LoginButton" runat="server" CommandName="Login" Text="Log In"
                        ValidationGroup="LoginUserValidationGroup" UseSubmitBehavior="false" OnClientClick="if (!showLoginWait(this)) return false;" />
                    <span id="loginWaitMessage" class="loginWaitMessage" style="display: none;" role="status" aria-live="polite">Please wait whilst your credentials are verified...</span>
                </p>
            </div>
        </LayoutTemplate>
    </asp:Login>
    <p>If you have forgotten your password, please ask the site administrator to reset it. They can issue you with a temporary password which will require changing upon first login. A more sophisticated approach to personal password management is being considered for future updates.</p>
</asp:Content>
