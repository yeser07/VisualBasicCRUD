<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label3 = New Label()
        txtNombre = New TextBox()
        txtCorreo = New TextBox()
        btnGuardar = New Button()
        dgvClientes = New DataGridView()
        txtIdCliente = New TextBox()
        Button1 = New Button()
        CType(dgvClientes, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(175, 75)
        Label1.Name = "Label1"
        Label1.Size = New Size(86, 25)
        Label1.TabIndex = 0
        Label1.Text = "Nombre"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(175, 116)
        Label3.Name = "Label3"
        Label3.Size = New Size(74, 25)
        Label3.TabIndex = 2
        Label3.Text = "Correo"
        ' 
        ' txtNombre
        ' 
        txtNombre.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNombre.Location = New Point(310, 80)
        txtNombre.MaxLength = 150
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(253, 33)
        txtNombre.TabIndex = 3
        ' 
        ' txtCorreo
        ' 
        txtCorreo.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCorreo.Location = New Point(310, 119)
        txtCorreo.MaxLength = 150
        txtCorreo.Name = "txtCorreo"
        txtCorreo.Size = New Size(253, 33)
        txtCorreo.TabIndex = 4
        ' 
        ' btnGuardar
        ' 
        btnGuardar.Location = New Point(605, 80)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(75, 23)
        btnGuardar.TabIndex = 5
        btnGuardar.Text = "Guardar"
        btnGuardar.UseVisualStyleBackColor = True
        ' 
        ' dgvClientes
        ' 
        dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvClientes.Location = New Point(102, 202)
        dgvClientes.Name = "dgvClientes"
        dgvClientes.Size = New Size(643, 162)
        dgvClientes.TabIndex = 6
        ' 
        ' txtIdCliente
        ' 
        txtIdCliente.Font = New Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtIdCliente.Location = New Point(310, 41)
        txtIdCliente.MaxLength = 150
        txtIdCliente.Name = "txtIdCliente"
        txtIdCliente.Size = New Size(253, 33)
        txtIdCliente.TabIndex = 7
        txtIdCliente.Visible = False
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(605, 109)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 8
        Button1.Text = "Limpiar Formulario"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button1)
        Controls.Add(txtIdCliente)
        Controls.Add(dgvClientes)
        Controls.Add(btnGuardar)
        Controls.Add(txtCorreo)
        Controls.Add(txtNombre)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(dgvClientes, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtCorreo As TextBox
    Friend WithEvents btnGuardar As Button
    Friend WithEvents dgvClientes As DataGridView
    Friend WithEvents txtIdCliente As TextBox
    Friend WithEvents Button1 As Button

End Class
