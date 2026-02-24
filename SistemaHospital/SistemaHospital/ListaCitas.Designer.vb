<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ListaCitas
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
        gbFiltros = New GroupBox()
        btnAplicarFiltros = New Button()
        chkSoloHoy = New CheckBox()
        cmbFiltroDoctor = New ComboBox()
        Label2 = New Label()
        txtFiltroPaciente = New TextBox()
        Label1 = New Label()
        dgvCitas = New DataGridView()
        gbEstadisticas = New GroupBox()
        lblPacientesUnicos = New Label()
        lblCitasHoy = New Label()
        lblTotalCitas = New Label()
        btnActualizar = New Button()
        btnVerDetalles = New Button()
        Panel1 = New Panel()
        btnSalir = New Button()
        gbFiltros.SuspendLayout()
        CType(dgvCitas, ComponentModel.ISupportInitialize).BeginInit()
        gbEstadisticas.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitulo
        ' 
        lblTitulo.AutoSize = True
        lblTitulo.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblTitulo.ForeColor = SystemColors.ButtonFace
        lblTitulo.Location = New Point(228, 9)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(342, 32)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "LISTA DE CITAS AGENDADAS"
        ' 
        ' gbFiltros
        ' 
        gbFiltros.Controls.Add(btnAplicarFiltros)
        gbFiltros.Controls.Add(chkSoloHoy)
        gbFiltros.Controls.Add(cmbFiltroDoctor)
        gbFiltros.Controls.Add(Label2)
        gbFiltros.Controls.Add(txtFiltroPaciente)
        gbFiltros.Controls.Add(Label1)
        gbFiltros.Location = New Point(12, 60)
        gbFiltros.Name = "gbFiltros"
        gbFiltros.Size = New Size(512, 131)
        gbFiltros.TabIndex = 1
        gbFiltros.TabStop = False
        gbFiltros.Text = "Filtrar Citas"
        ' 
        ' btnAplicarFiltros
        ' 
        btnAplicarFiltros.Location = New Point(355, 45)
        btnAplicarFiltros.Name = "btnAplicarFiltros"
        btnAplicarFiltros.Size = New Size(120, 30)
        btnAplicarFiltros.TabIndex = 2
        btnAplicarFiltros.Text = "Aplicar Filtros"
        btnAplicarFiltros.UseVisualStyleBackColor = True
        ' 
        ' chkSoloHoy
        ' 
        chkSoloHoy.AutoSize = True
        chkSoloHoy.Location = New Point(315, 101)
        chkSoloHoy.Name = "chkSoloHoy"
        chkSoloHoy.Size = New Size(197, 24)
        chkSoloHoy.TabIndex = 2
        chkSoloHoy.Text = "Mostrar solo citas de hoy"
        chkSoloHoy.UseVisualStyleBackColor = True
        ' 
        ' cmbFiltroDoctor
        ' 
        cmbFiltroDoctor.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFiltroDoctor.FormattingEnabled = True
        cmbFiltroDoctor.Items.AddRange(New Object() {"(Todos)", "Dr. Pérez", "Dra. García", "Dr. López", "Dra. Martínez", "Dr. Rodríguez"})
        cmbFiltroDoctor.Location = New Point(84, 62)
        cmbFiltroDoctor.Name = "cmbFiltroDoctor"
        cmbFiltroDoctor.Size = New Size(150, 28)
        cmbFiltroDoctor.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label2.Location = New Point(6, 74)
        Label2.Name = "Label2"
        Label2.Size = New Size(62, 20)
        Label2.TabIndex = 2
        Label2.Text = "Doctor:"
        ' 
        ' txtFiltroPaciente
        ' 
        txtFiltroPaciente.Location = New Point(84, 29)
        txtFiltroPaciente.Name = "txtFiltroPaciente"
        txtFiltroPaciente.Size = New Size(150, 27)
        txtFiltroPaciente.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label1.Location = New Point(6, 32)
        Label1.Name = "Label1"
        Label1.Size = New Size(72, 20)
        Label1.TabIndex = 2
        Label1.Text = "Paciente:"
        ' 
        ' dgvCitas
        ' 
        dgvCitas.AllowUserToAddRows = False
        dgvCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvCitas.Location = New Point(18, 213)
        dgvCitas.Name = "dgvCitas"
        dgvCitas.ReadOnly = True
        dgvCitas.RowHeadersWidth = 51
        dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCitas.Size = New Size(609, 188)
        dgvCitas.TabIndex = 2
        ' 
        ' gbEstadisticas
        ' 
        gbEstadisticas.Controls.Add(lblPacientesUnicos)
        gbEstadisticas.Controls.Add(lblCitasHoy)
        gbEstadisticas.Controls.Add(lblTotalCitas)
        gbEstadisticas.Location = New Point(559, 60)
        gbEstadisticas.Name = "gbEstadisticas"
        gbEstadisticas.Size = New Size(229, 131)
        gbEstadisticas.TabIndex = 3
        gbEstadisticas.TabStop = False
        gbEstadisticas.Text = "Resumen"
        ' 
        ' lblPacientesUnicos
        ' 
        lblPacientesUnicos.AutoSize = True
        lblPacientesUnicos.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblPacientesUnicos.Location = New Point(6, 98)
        lblPacientesUnicos.Name = "lblPacientesUnicos"
        lblPacientesUnicos.Size = New Size(157, 20)
        lblPacientesUnicos.TabIndex = 4
        lblPacientesUnicos.Text = "Pacientes distintos: 0"
        ' 
        ' lblCitasHoy
        ' 
        lblCitasHoy.AutoSize = True
        lblCitasHoy.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblCitasHoy.Location = New Point(6, 64)
        lblCitasHoy.Name = "lblCitasHoy"
        lblCitasHoy.Size = New Size(125, 20)
        lblCitasHoy.TabIndex = 4
        lblCitasHoy.Text = "Citas para hoy: 0"
        ' 
        ' lblTotalCitas
        ' 
        lblTotalCitas.AutoSize = True
        lblTotalCitas.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblTotalCitas.Location = New Point(6, 33)
        lblTotalCitas.Name = "lblTotalCitas"
        lblTotalCitas.Size = New Size(118, 20)
        lblTotalCitas.TabIndex = 4
        lblTotalCitas.Text = "Total de citas: 0"
        ' 
        ' btnActualizar
        ' 
        btnActualizar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnActualizar.Location = New Point(638, 230)
        btnActualizar.Name = "btnActualizar"
        btnActualizar.Size = New Size(150, 30)
        btnActualizar.TabIndex = 4
        btnActualizar.Text = "ACTUALIZAR LISTA"
        btnActualizar.UseVisualStyleBackColor = True
        ' 
        ' btnVerDetalles
        ' 
        btnVerDetalles.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnVerDetalles.Location = New Point(638, 291)
        btnVerDetalles.Name = "btnVerDetalles"
        btnVerDetalles.Size = New Size(150, 30)
        btnVerDetalles.TabIndex = 5
        btnVerDetalles.Text = "VER DETALLES"
        btnVerDetalles.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkTurquoise
        Panel1.Controls.Add(lblTitulo)
        Panel1.Location = New Point(-1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(801, 54)
        Panel1.TabIndex = 6
        ' 
        ' btnSalir
        ' 
        btnSalir.BackColor = Color.Red
        btnSalir.FlatStyle = FlatStyle.Flat
        btnSalir.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnSalir.ForeColor = SystemColors.ButtonFace
        btnSalir.Location = New Point(688, 398)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(100, 40)
        btnSalir.TabIndex = 7
        btnSalir.Text = "SALIR"
        btnSalir.UseVisualStyleBackColor = False
        ' 
        ' ListaCitas
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnSalir)
        Controls.Add(Panel1)
        Controls.Add(btnVerDetalles)
        Controls.Add(btnActualizar)
        Controls.Add(gbEstadisticas)
        Controls.Add(dgvCitas)
        Controls.Add(gbFiltros)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "ListaCitas"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Lista de Citas - Hospital"
        gbFiltros.ResumeLayout(False)
        gbFiltros.PerformLayout()
        CType(dgvCitas, ComponentModel.ISupportInitialize).EndInit()
        gbEstadisticas.ResumeLayout(False)
        gbEstadisticas.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents gbFiltros As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtFiltroPaciente As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnAplicarFiltros As Button
    Friend WithEvents chkSoloHoy As CheckBox
    Friend WithEvents cmbFiltroDoctor As ComboBox
    Friend WithEvents dgvCitas As DataGridView
    Friend WithEvents gbEstadisticas As GroupBox
    Friend WithEvents lblCitasHoy As Label
    Friend WithEvents lblTotalCitas As Label
    Friend WithEvents lblPacientesUnicos As Label
    Friend WithEvents btnActualizar As Button
    Friend WithEvents btnVerDetalles As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSalir As Button
End Class
