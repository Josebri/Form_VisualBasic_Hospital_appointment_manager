<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegistroPacientes
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblTitulo = New Label()
        gbDatosPersonales = New GroupBox()
        cmbTipoSangre = New ComboBox()
        Label3 = New Label()
        txtEdad = New TextBox()
        Label2 = New Label()
        txtNombre = New TextBox()
        Label1 = New Label()
        gbContacto = New GroupBox()
        txtDireccion = New TextBox()
        Label5 = New Label()
        txtTelefono = New TextBox()
        Label4 = New Label()
        btnGuardar = New Button()
        Button1 = New Button()
        btnLimpiar = New Button()
        Label6 = New Label()
        dgvPacientes = New DataGridView()
        btnSalir = New Button()
        Panel1 = New Panel()
        gbDatosPersonales.SuspendLayout()
        gbContacto.SuspendLayout()
        CType(dgvPacientes, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitulo
        ' 
        lblTitulo.AutoSize = True
        lblTitulo.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(1), True)
        lblTitulo.ForeColor = SystemColors.ButtonFace
        lblTitulo.Location = New Point(246, 9)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(300, 32)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "REGISTRO DE PACIENTES"
        ' 
        ' gbDatosPersonales
        ' 
        gbDatosPersonales.Controls.Add(cmbTipoSangre)
        gbDatosPersonales.Controls.Add(Label3)
        gbDatosPersonales.Controls.Add(txtEdad)
        gbDatosPersonales.Controls.Add(Label2)
        gbDatosPersonales.Controls.Add(txtNombre)
        gbDatosPersonales.Controls.Add(Label1)
        gbDatosPersonales.Location = New Point(12, 62)
        gbDatosPersonales.Name = "gbDatosPersonales"
        gbDatosPersonales.Size = New Size(329, 150)
        gbDatosPersonales.TabIndex = 1
        gbDatosPersonales.TabStop = False
        gbDatosPersonales.Text = "Datos del paciente"
        ' 
        ' cmbTipoSangre
        ' 
        cmbTipoSangre.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTipoSangre.FormattingEnabled = True
        cmbTipoSangre.Items.AddRange(New Object() {"A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-"})
        cmbTipoSangre.Location = New Point(128, 105)
        cmbTipoSangre.Name = "cmbTipoSangre"
        cmbTipoSangre.Size = New Size(100, 28)
        cmbTipoSangre.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label3.Location = New Point(6, 108)
        Label3.Name = "Label3"
        Label3.Size = New Size(116, 20)
        Label3.TabIndex = 2
        Label3.Text = "Tipo de sangre:"
        ' 
        ' txtEdad
        ' 
        txtEdad.Location = New Point(59, 66)
        txtEdad.MaxLength = 3
        txtEdad.Name = "txtEdad"
        txtEdad.Size = New Size(125, 27)
        txtEdad.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label2.Location = New Point(6, 69)
        Label2.Name = "Label2"
        Label2.Size = New Size(47, 20)
        Label2.TabIndex = 2
        Label2.Text = "Edad:"
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(153, 30)
        txtNombre.MaxLength = 100
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(125, 27)
        txtNombre.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label1.Location = New Point(6, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(141, 20)
        Label1.TabIndex = 2
        Label1.Text = "Nombre completo:"
        ' 
        ' gbContacto
        ' 
        gbContacto.Controls.Add(txtDireccion)
        gbContacto.Controls.Add(Label5)
        gbContacto.Controls.Add(txtTelefono)
        gbContacto.Controls.Add(Label4)
        gbContacto.Location = New Point(378, 62)
        gbContacto.Name = "gbContacto"
        gbContacto.Size = New Size(410, 150)
        gbContacto.TabIndex = 2
        gbContacto.TabStop = False
        gbContacto.Text = "Información de Contacto"
        ' 
        ' txtDireccion
        ' 
        txtDireccion.Location = New Point(90, 62)
        txtDireccion.Multiline = True
        txtDireccion.Name = "txtDireccion"
        txtDireccion.ScrollBars = ScrollBars.Vertical
        txtDireccion.Size = New Size(300, 40)
        txtDireccion.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label5.Location = New Point(6, 69)
        Label5.Name = "Label5"
        Label5.Size = New Size(78, 20)
        Label5.TabIndex = 3
        Label5.Text = "Dirección:"
        ' 
        ' txtTelefono
        ' 
        txtTelefono.Location = New Point(86, 26)
        txtTelefono.MaxLength = 11
        txtTelefono.Name = "txtTelefono"
        txtTelefono.Size = New Size(125, 27)
        txtTelefono.TabIndex = 3
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label4.Location = New Point(6, 33)
        Label4.Name = "Label4"
        Label4.Size = New Size(74, 20)
        Label4.TabIndex = 3
        Label4.Text = "Teléfono:"
        ' 
        ' btnGuardar
        ' 
        btnGuardar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnGuardar.Location = New Point(638, 250)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(150, 40)
        btnGuardar.TabIndex = 3
        btnGuardar.Text = "GUARDAR"
        btnGuardar.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(594, 182)
        Button1.Name = "Button1"
        Button1.Size = New Size(8, 8)
        Button1.TabIndex = 4
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' btnLimpiar
        ' 
        btnLimpiar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnLimpiar.Location = New Point(638, 308)
        btnLimpiar.Name = "btnLimpiar"
        btnLimpiar.Size = New Size(150, 40)
        btnLimpiar.TabIndex = 5
        btnLimpiar.Text = "LIMPIAR CAMPOS"
        btnLimpiar.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label6.Location = New Point(18, 227)
        Label6.Name = "Label6"
        Label6.Size = New Size(162, 20)
        Label6.TabIndex = 6
        Label6.Text = "Pacientes registrados:"
        ' 
        ' dgvPacientes
        ' 
        dgvPacientes.AllowUserToAddRows = False
        dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPacientes.Location = New Point(18, 250)
        dgvPacientes.Name = "dgvPacientes"
        dgvPacientes.ReadOnly = True
        dgvPacientes.RowHeadersWidth = 51
        dgvPacientes.Size = New Size(614, 188)
        dgvPacientes.TabIndex = 7
        ' 
        ' btnSalir
        ' 
        btnSalir.BackColor = Color.Red
        btnSalir.FlatStyle = FlatStyle.Flat
        btnSalir.ForeColor = SystemColors.ButtonFace
        btnSalir.Location = New Point(688, 398)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(100, 40)
        btnSalir.TabIndex = 8
        btnSalir.Text = "SALIR"
        btnSalir.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkCyan
        Panel1.Controls.Add(lblTitulo)
        Panel1.Location = New Point(-1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(800, 56)
        Panel1.TabIndex = 9
        ' 
        ' RegistroPacientes
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        Controls.Add(btnSalir)
        Controls.Add(dgvPacientes)
        Controls.Add(Label6)
        Controls.Add(btnLimpiar)
        Controls.Add(Button1)
        Controls.Add(btnGuardar)
        Controls.Add(gbContacto)
        Controls.Add(gbDatosPersonales)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "RegistroPacientes"
        StartPosition = FormStartPosition.CenterScreen
        Text = "RegistroPacientes"
        gbDatosPersonales.ResumeLayout(False)
        gbDatosPersonales.PerformLayout()
        gbContacto.ResumeLayout(False)
        gbContacto.PerformLayout()
        CType(dgvPacientes, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents gbDatosPersonales As GroupBox
    Friend WithEvents cmbTipoSangre As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtEdad As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents gbContacto As GroupBox
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnGuardar As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents btnLimpiar As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents dgvPacientes As DataGridView
    Friend WithEvents btnSalir As Button
    Friend WithEvents Panel1 As Panel
End Class
