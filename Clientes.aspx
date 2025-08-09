<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Clientes.aspx.vb" Inherits="Clientes" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Clientes</title>
</head>
<body>
    <form id="form1" runat="server">

        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="False" /><br />

        <asp:Button ID="btnAgregar" runat="server" Text="Agregar Cliente" OnClick="btnAgregar_Click" /><br /><br />

        <asp:Panel ID="pnlAgregar" runat="server" Visible="False" Style="margin-bottom:20px;">
            <asp:TextBox ID="txtNombre" runat="server" Placeholder="Nombre"></asp:TextBox><br />
            <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email"></asp:TextBox><br />
            <asp:TextBox ID="txtTelefono" runat="server" Placeholder="Teléfono"></asp:TextBox><br />
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
        </asp:Panel>

        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" 
            OnRowEditing="GridView1_RowEditing" 
            OnRowCancelingEdit="GridView1_RowCancelingEdit" 
            OnRowUpdating="GridView1_RowUpdating" 
            OnRowDeleting="GridView1_RowDeleting">

            <Columns>
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" HeaderText="Acciones" />
            </Columns>
        </asp:GridView>

    </form>
</body>
</html>
