Imports System.Data.SqlClient

Public Class Form1

    Private connectionString As String = "Server=.;Database=WinFormsDB;Trusted_Connection=True;"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
        AgregarBotonEliminar()
    End Sub



    Private Sub CargarClientes()

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand("sp_ListarClientes", conn)
                cmd.CommandType = CommandType.StoredProcedure
                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvClientes.DataSource = dt
            End Using
        End Using

    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If txtNombre.Text.Trim = "" Or txtCorreo.Text.Trim = "" Then
            MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try

            If txtIdCliente.Text <> "" Then
                ActualizarCliente()
                MessageBox.Show("Cliente actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                InsertarCliente()
                MessageBox.Show("Cliente agregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If



            LimpiarCampos()
            CargarClientes()

        Catch ex As Exception

            MessageBox.Show("Error al agregar el cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub LimpiarCampos()
        txtNombre.Clear()
        txtCorreo.Clear()
    End Sub

    Private Sub dgvClientes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellClick

        If e.RowIndex < 0 Then Exit Sub

        txtNombre.Text = dgvClientes.Rows(e.RowIndex).Cells("Nombre").Value.ToString()
        txtCorreo.Text = dgvClientes.Rows(e.RowIndex).Cells("Email").Value.ToString()

    End Sub

    Private Sub ActualizarCliente()

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand("sp_ActualizarCliente", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IdCliente", Convert.ToInt32(txtIdCliente.Text))
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim())
                cmd.Parameters.AddWithValue("@Email", txtCorreo.Text.Trim())
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

    End Sub

    Private Sub InsertarCliente()
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand("sp_InsertarCliente", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim())
                cmd.Parameters.AddWithValue("@Email", txtCorreo.Text.Trim())
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub


    Private Sub AgregarBotonEliminar()
        If dgvClientes.Columns.Contains("btnEliminar") Then Exit Sub

        Dim btnEliminar As New DataGridViewButtonColumn()
        btnEliminar.Name = "btnEliminar"
        btnEliminar.HeaderText = "Acciones"
        btnEliminar.Text = "Eliminar"
        btnEliminar.UseColumnTextForButtonValue = True

        dgvClientes.Columns.Add(btnEliminar)

    End Sub

    Private Sub dgvClientes_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellContentClick
        If e.RowIndex < 0 Then Exit Sub

        If dgvClientes.Columns(e.ColumnIndex).Name = "btnEliminar" Then
            Dim idCliente As Integer = CInt(dgvClientes.Rows(e.RowIndex).Cells("IdCliente").Value)

            Dim confirmar = MessageBox.Show("¿Está seguro de que desea eliminar este cliente?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If confirmar = DialogResult.No Then Exit Sub

            EliminarCliente(idCliente)

            CargarClientes()

        End If


    End Sub

    Private Sub EliminarCliente(idCliente As Integer)
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand("sp_EliminarCliente", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IdCliente", idCliente)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LimpiarCampos()
    End Sub
End Class
