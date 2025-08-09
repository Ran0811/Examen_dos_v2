<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Login.aspx.vb" Inherits="Login" %>
<html><body>
<form runat="server">
<asp:TextBox ID="txtUsuario" runat="server" Placeholder="Usuario" /><br />
<asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Placeholder="Contraseña" /><br />
<asp:Button ID="btnLogin" runat="server" Text="Ingresar" /><br />
<asp:Label ID="lblError" runat="server" ForeColor="Red" />
</form>
</body></html>