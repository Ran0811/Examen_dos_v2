Imports System.Configuration
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports System.Data

Public Class Clientes
    Inherits System.Web.UI.Page

    Private connString As String = ConfigurationManager.ConnectionStrings("Examen_Dos").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("usuario") Is Nothing OrElse Session("Rol") Is Nothing Then
            Response.Redirect("Login.aspx")
            Return
        End If

        Dim rolUsuario As String = Session("Rol").ToString()

        ' Controlar visibilidad de controles según rol
        If rolUsuario = "usuario" Then
            btnAgregar.Visible = False
            GridView1.Columns(3).Visible = False
        ElseIf rolUsuario = "admin" Then
            btnAgregar.Visible = True
            GridView1.Columns(3).Visible = True
        End If

        If Not IsPostBack Then
            pnlAgregar.Visible = False
            lblError.Visible = False
            CargarClientes()
        End If
    End Sub

    Private Sub CargarClientes()
        Using cn As New SqlConnection(connString)
            Dim cmd As New SqlCommand("SELECT * FROM Clientes", cn)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)

            GridView1.DataSource = dt
            GridView1.DataBind()
        End Using
    End Sub

    Protected Sub btnAgregar_Click(sender As Object, e As EventArgs)
        If Session("Rol").ToString() <> "admin" Then
            lblError.Visible = True
            lblError.Text = "No tiene permisos para realizar esta acción."
            Return
        End If

        pnlAgregar.Visible = True
        LimpiarFormulario()
        lblError.Visible = False
        lblError.Text = ""
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        If Session("Rol").ToString() <> "admin" Then
            lblError.Visible = True
            lblError.Text = "No tiene permisos para realizar esta acción."
            Return
        End If

        Dim email As String = txtEmail.Text.Trim()
        Dim patronEmail As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"

        If Not Regex.IsMatch(email, patronEmail) Then
            lblError.Visible = True
            lblError.Text = "El correo electrónico no tiene un formato válido. Intente de nuevo."
            Return
        End If

        Using cn As New SqlConnection(connString)
            Dim cmd As New SqlCommand("INSERT INTO Clientes (Nombre, Email, Telefono) VALUES (@Nombre, @Email, @Telefono)", cn)
            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim())
            cmd.Parameters.AddWithValue("@Email", email)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim())

            cn.Open()
            cmd.ExecuteNonQuery()
            cn.Close()
        End Using

        pnlAgregar.Visible = False
        lblError.Visible = False
        lblError.Text = ""
        CargarClientes()
    End Sub

    Protected Sub btnCancelar_Click(sender As Object, e As EventArgs)
        pnlAgregar.Visible = False
        lblError.Visible = False
        lblError.Text = ""
    End Sub

    Protected Sub GridView1_RowEditing(sender As Object, e As GridViewEditEventArgs)
        If Session("Rol").ToString() <> "admin" Then
            lblError.Visible = True
            lblError.Text = "No tiene permisos para realizar esta acción."
            Return
        End If

        GridView1.EditIndex = e.NewEditIndex
        lblError.Visible = False
        lblError.Text = ""
        CargarClientes()
    End Sub

    Protected Sub GridView1_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        GridView1.EditIndex = -1
        lblError.Visible = False
        lblError.Text = ""
        CargarClientes()
    End Sub

    Protected Sub GridView1_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        If Session("Rol").ToString() <> "admin" Then
            lblError.Visible = True
            lblError.Text = "No tiene permisos para realizar esta acción."
            e.Cancel = True
            Return
        End If

        Dim id As Integer = Convert.ToInt32(GridView1.DataKeys(e.RowIndex).Value)
        Dim row As GridViewRow = GridView1.Rows(e.RowIndex)

        Dim nombre As String = CType(row.Cells(0).Controls(0), TextBox).Text.Trim()
        Dim email As String = CType(row.Cells(1).Controls(0), TextBox).Text.Trim()
        Dim telefono As String = CType(row.Cells(2).Controls(0), TextBox).Text.Trim()

        Dim patronEmail As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"
        If Not Regex.IsMatch(email, patronEmail) Then
            lblError.Visible = True
            lblError.Text = "El correo electrónico no tiene un formato válido. Intente de nuevo."
            e.Cancel = True
            Return
        End If

        Using cn As New SqlConnection(connString)
            Dim cmd As New SqlCommand("UPDATE Clientes SET Nombre=@Nombre, Email=@Email, Telefono=@Telefono WHERE Id=@Id", cn)
            cmd.Parameters.AddWithValue("@Nombre", nombre)
            cmd.Parameters.AddWithValue("@Email", email)
            cmd.Parameters.AddWithValue("@Telefono", telefono)
            cmd.Parameters.AddWithValue("@Id", id)

            cn.Open()
            cmd.ExecuteNonQuery()
            cn.Close()
        End Using

        GridView1.EditIndex = -1
        lblError.Visible = False
        lblError.Text = ""
        CargarClientes()
    End Sub

    Protected Sub GridView1_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        If Session("Rol").ToString() <> "admin" Then
            lblError.Visible = True
            lblError.Text = "No tiene permisos para realizar esta acción."
            Return
        End If

        Dim id As Integer = Convert.ToInt32(GridView1.DataKeys(e.RowIndex).Value)

        Using cn As New SqlConnection(connString)
            Dim cmd As New SqlCommand("DELETE FROM Clientes WHERE Id=@Id", cn)
            cmd.Parameters.AddWithValue("@Id", id)

            cn.Open()
            cmd.ExecuteNonQuery()
            cn.Close()
        End Using

        CargarClientes()
    End Sub

    Private Sub LimpiarFormulario()
        txtNombre.Text = ""
        txtEmail.Text = ""
        txtTelefono.Text = ""
    End Sub
End Class
