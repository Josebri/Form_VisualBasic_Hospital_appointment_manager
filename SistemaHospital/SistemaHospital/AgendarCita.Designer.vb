<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AgendarCita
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
        Label1 = New Label()
        cmbPacientes = New ComboBox()
        Label2 = New Label()
        cmbDoctores = New ComboBox()
        Label3 = New Label()
        dtpFecha = New DateTimePicker()
        Label4 = New Label()
        cmbHora = New ComboBox()
        btnAgendar = New Button()
        dgvCitas = New DataGridView()
        btnLimpiar = New Button()
        GroupBox1 = New GroupBox()
        Panel1 = New Panel()
        btnSalir = New Button()
        CType(dgvCitas, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitulo
        ' 
        lblTitulo.AutoSize = True
        lblTitulo.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblTitulo.ForeColor = SystemColors.ButtonFace
        lblTitulo.Location = New Point(255, 18)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(278, 32)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "AGENDAR NUEVA CITA"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label1.Location = New Point(6, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(72, 20)
        Label1.TabIndex = 1
        Label1.Text = "Paciente:"
        ' 
        ' cmbPacientes
        ' 
        cmbPacientes.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPacientes.FormattingEnabled = True
        cmbPacientes.Location = New Point(84, 26)
        cmbPacientes.Name = "cmbPacientes"
        cmbPacientes.Size = New Size(200, 28)
        cmbPacientes.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label2.Location = New Point(6, 66)
        Label2.Name = "Label2"
        Label2.Size = New Size(62, 20)
        Label2.TabIndex = 3
        Label2.Text = "Doctor:"
        ' 
        ' cmbDoctores
        ' 
        cmbDoctores.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDoctores.FormattingEnabled = True
        cmbDoctores.Items.AddRange(New Object() {"Dr. Pérez", "Dra. García", "Dr. López", "Dra. Martínez", "Dr. Rodríguez"})
        cmbDoctores.Location = New Point(84, 66)
        cmbDoctores.Name = "cmbDoctores"
        cmbDoctores.Size = New Size(200, 28)
        cmbDoctores.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label3.Location = New Point(356, 69)
        Label3.Name = "Label3"
        Label3.Size = New Size(53, 20)
        Label3.TabIndex = 5
        Label3.Text = "Fecha:"
        ' 
        ' dtpFecha
        ' 
        dtpFecha.Format = DateTimePickerFormat.Short
        dtpFecha.Location = New Point(412, 64)
        dtpFecha.Name = "dtpFecha"
        dtpFecha.Size = New Size(200, 27)
        dtpFecha.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label4.Location = New Point(356, 34)
        Label4.Name = "Label4"
        Label4.Size = New Size(47, 20)
        Label4.TabIndex = 7
        Label4.Text = "Hora:"
        ' 
        ' cmbHora
        ' 
        cmbHora.DropDownStyle = ComboBoxStyle.DropDownList
        cmbHora.FormattingEnabled = True
        cmbHora.Items.AddRange(New Object() {"09:00 AM", "10:00 AM", "11:00 AM", "02:00 PM", "03:00 PM", "04:00 PM"})
        cmbHora.Location = New Point(412, 26)
        cmbHora.Name = "cmbHora"
        cmbHora.Size = New Size(100, 28)
        cmbHora.TabIndex = 8
        ' 
        ' btnAgendar
        ' 
        btnAgendar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnAgendar.Location = New Point(316, 387)
        btnAgendar.Name = "btnAgendar"
        btnAgendar.Size = New Size(150, 40)
        btnAgendar.TabIndex = 9
        btnAgendar.Text = "AGENDAR CITA"
        btnAgendar.UseVisualStyleBackColor = True
        ' 
        ' dgvCitas
        ' 
        dgvCitas.AllowUserToAddRows = False
        dgvCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvCitas.Location = New Point(18, 227)
        dgvCitas.Name = "dgvCitas"
        dgvCitas.ReadOnly = True
        dgvCitas.RowHeadersWidth = 51
        dgvCitas.Size = New Size(612, 142)
        dgvCitas.TabIndex = 10
        ' 
        ' btnLimpiar
        ' 
        btnLimpiar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnLimpiar.Location = New Point(92, 387)
        btnLimpiar.Name = "btnLimpiar"
        btnLimpiar.Size = New Size(125, 40)
        btnLimpiar.TabIndex = 11
        btnLimpiar.Text = "LIMPIAR"
        btnLimpiar.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.ActiveBorder
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(cmbPacientes)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(cmbDoctores)
        GroupBox1.Controls.Add(dtpFecha)
        GroupBox1.Controls.Add(cmbHora)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Font = New Font("Segoe UI", 9F)
        GroupBox1.Location = New Point(18, 88)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(678, 133)
        GroupBox1.TabIndex = 12
        GroupBox1.TabStop = False
        GroupBox1.Text = "Datos"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.MenuHighlight
        Panel1.Controls.Add(lblTitulo)
        Panel1.Location = New Point(1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(798, 66)
        Panel1.TabIndex = 13
        ' 
        ' btnSalir
        ' 
        btnSalir.BackColor = Color.Red
        btnSalir.FlatAppearance.BorderSize = 0
        btnSalir.FlatStyle = FlatStyle.Flat
        btnSalir.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnSalir.ForeColor = SystemColors.ButtonFace
        btnSalir.Location = New Point(688, 403)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(100, 35)
        btnSalir.TabIndex = 14
        btnSalir.Text = "SALIR"
        btnSalir.UseVisualStyleBackColor = False
        ' 
        ' AgendarCita
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnSalir)
        Controls.Add(Panel1)
        Controls.Add(GroupBox1)
        Controls.Add(btnLimpiar)
        Controls.Add(dgvCitas)
        Controls.Add(btnAgendar)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "AgendarCita"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Agendar Cita - Hospital"
        CType(dgvCitas, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbPacientes As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbDoctores As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpFecha As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbHora As ComboBox
    Friend WithEvents btnAgendar As Button
    Friend WithEvents dgvCitas As DataGridView
    Friend WithEvents btnLimpiar As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSalir As Button
End Class
