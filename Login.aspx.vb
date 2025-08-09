Imports System.Data.SqlClient
Imports System.Configuration

Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblError.Visible = False
        lblError.Text = "" ' Limpia el mensaje en cada intento

        If String.IsNullOrWhiteSpace(txtUsuario.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            lblError.Visible = True
            lblError.Text = "Ingrese usuario y contraseña."
            Exit Sub
        End If

        Try
            Using conn As New SqlConnection(ConfigurationManager.ConnectionStrings("Examen_Dos").ConnectionString)
                conn.Open()

                ' Verificar si el usuario existe
                Dim queryExistencia As String = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=@user"
                Using cmdExistencia As New SqlCommand(queryExistencia, conn)
                    cmdExistencia.Parameters.AddWithValue("@user", txtUsuario.Text.Trim())
                    Dim existeUsuario As Integer = Convert.ToInt32(cmdExistencia.ExecuteScalar())

                    If existeUsuario = 0 Then
                        lblError.Visible = True
                        lblError.Text = "Usuario no se encuentra registrado."
                        Exit Sub
                    End If
                End Using

                ' Validar usuario y contraseña
                Dim queryLogin As String = "SELECT Rol FROM Usuarios WHERE Usuario=@user AND Contraseña=@pass"
                Using cmdLogin As New SqlCommand(queryLogin, conn)
                    cmdLogin.Parameters.AddWithValue("@user", txtUsuario.Text.Trim())
                    cmdLogin.Parameters.AddWithValue("@pass", txtPassword.Text.Trim())

                    Dim rolObj = cmdLogin.ExecuteScalar()

                    If rolObj IsNot Nothing Then
                        ' Guardar datos en sesión
                        Session("Usuario") = txtUsuario.Text.Trim()
                        Session("Rol") = rolObj.ToString()

                        ' Redirigir
                        Response.Redirect("Clientes.aspx")
                    Else
                        lblError.Visible = True
                        lblError.Text = "Contraseña incorrecta."
                    End If
                End Using
            End Using

        Catch ex As Exception
            lblError.Visible = True
            lblError.Text = "Error al conectar con la base de datos."
        End Try
    End Sub
End Class
