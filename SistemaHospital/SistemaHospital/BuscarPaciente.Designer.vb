<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BuscarPaciente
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
        gbCriterios = New GroupBox()
        rbSoloConTelefono = New RadioButton()
        rbIncluirTodos = New RadioButton()
        txtEdadBuscar = New TextBox()
        Label2 = New Label()
        cmbOperador = New ComboBox()
        Label1 = New Label()
        btnBuscar = New Button()
        btnLimpiar = New Button()
        dgvResultados = New DataGridView()
        Button1 = New Button()
        btnSalir = New Button()
        Panel1 = New Panel()
        gbCriterios.SuspendLayout()
        CType(dgvResultados, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitulo
        ' 
        lblTitulo.AutoSize = True
        lblTitulo.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblTitulo.ForeColor = SystemColors.ButtonFace
        lblTitulo.Location = New Point(172, 12)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(442, 32)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "BÚSQUEDA DE PACIENTES POR EDAD"
        ' 
        ' gbCriterios
        ' 
        gbCriterios.Controls.Add(rbSoloConTelefono)
        gbCriterios.Controls.Add(rbIncluirTodos)
        gbCriterios.Controls.Add(txtEdadBuscar)
        gbCriterios.Controls.Add(Label2)
        gbCriterios.Controls.Add(cmbOperador)
        gbCriterios.Controls.Add(Label1)
        gbCriterios.Location = New Point(21, 77)
        gbCriterios.Name = "gbCriterios"
        gbCriterios.Size = New Size(568, 138)
        gbCriterios.TabIndex = 1
        gbCriterios.TabStop = False
        gbCriterios.Text = "Criterios de Búsqueda"
        ' 
        ' rbSoloConTelefono
        ' 
        rbSoloConTelefono.AutoSize = True
        rbSoloConTelefono.Location = New Point(331, 32)
        rbSoloConTelefono.Name = "rbSoloConTelefono"
        rbSoloConTelefono.Size = New Size(215, 24)
        rbSoloConTelefono.TabIndex = 2
        rbSoloConTelefono.TabStop = True
        rbSoloConTelefono.Text = "Solo pacientes con teléfono"
        rbSoloConTelefono.UseVisualStyleBackColor = True
        ' 
        ' rbIncluirTodos
        ' 
        rbIncluirTodos.AutoSize = True
        rbIncluirTodos.Checked = True
        rbIncluirTodos.Location = New Point(331, 90)
        rbIncluirTodos.Name = "rbIncluirTodos"
        rbIncluirTodos.Size = New Size(202, 24)
        rbIncluirTodos.TabIndex = 2
        rbIncluirTodos.TabStop = True
        rbIncluirTodos.Text = "Incluir todos los pacientes"
        rbIncluirTodos.UseVisualStyleBackColor = True
        ' 
        ' txtEdadBuscar
        ' 
        txtEdadBuscar.Location = New Point(76, 87)
        txtEdadBuscar.MaxLength = 3
        txtEdadBuscar.Name = "txtEdadBuscar"
        txtEdadBuscar.Size = New Size(60, 27)
        txtEdadBuscar.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label2.Location = New Point(6, 90)
        Label2.Name = "Label2"
        Label2.Size = New Size(47, 20)
        Label2.TabIndex = 2
        Label2.Text = "Edad:"
        ' 
        ' cmbOperador
        ' 
        cmbOperador.DropDownStyle = ComboBoxStyle.DropDownList
        cmbOperador.FormattingEnabled = True
        cmbOperador.Items.AddRange(New Object() {"Mayor que", "Menor que", "Igual a"})
        cmbOperador.Location = New Point(209, 26)
        cmbOperador.Name = "cmbOperador"
        cmbOperador.Size = New Size(80, 28)
        cmbOperador.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label1.Location = New Point(6, 32)
        Label1.Name = "Label1"
        Label1.Size = New Size(197, 20)
        Label1.TabIndex = 2
        Label1.Text = "Buscar pacientes con edad:"
        ' 
        ' btnBuscar
        ' 
        btnBuscar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnBuscar.Location = New Point(638, 192)
        btnBuscar.Name = "btnBuscar"
        btnBuscar.Size = New Size(100, 40)
        btnBuscar.TabIndex = 2
        btnBuscar.Text = "BUSCAR"
        btnBuscar.UseVisualStyleBackColor = True
        ' 
        ' btnLimpiar
        ' 
        btnLimpiar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnLimpiar.Location = New Point(638, 291)
        btnLimpiar.Name = "btnLimpiar"
        btnLimpiar.Size = New Size(100, 40)
        btnLimpiar.TabIndex = 3
        btnLimpiar.Text = "LIMPIAR"
        btnLimpiar.UseVisualStyleBackColor = True
        ' 
        ' dgvResultados
        ' 
        dgvResultados.AllowUserToAddRows = False
        dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvResultados.Location = New Point(21, 238)
        dgvResultados.Name = "dgvResultados"
        dgvResultados.ReadOnly = True
        dgvResultados.RowHeadersWidth = 51
        dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvResultados.Size = New Size(568, 200)
        dgvResultados.TabIndex = 4
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(713, 386)
        Button1.Name = "Button1"
        Button1.Size = New Size(8, 8)
        Button1.TabIndex = 5
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' btnSalir
        ' 
        btnSalir.BackColor = Color.Red
        btnSalir.FlatStyle = FlatStyle.Flat
        btnSalir.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnSalir.ForeColor = SystemColors.ButtonFace
        btnSalir.Location = New Point(688, 403)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(100, 35)
        btnSalir.TabIndex = 6
        btnSalir.Text = "SALIR"
        btnSalir.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.BlueViolet
        Panel1.Controls.Add(lblTitulo)
        Panel1.Location = New Point(-1, -3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(800, 62)
        Panel1.TabIndex = 7
        ' 
        ' BuscarPaciente
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        Controls.Add(btnSalir)
        Controls.Add(Button1)
        Controls.Add(dgvResultados)
        Controls.Add(btnLimpiar)
        Controls.Add(btnBuscar)
        Controls.Add(gbCriterios)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "BuscarPaciente"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Buscar Pacientes - Hospital"
        gbCriterios.ResumeLayout(False)
        gbCriterios.PerformLayout()
        CType(dgvResultados, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents gbCriterios As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbOperador As ComboBox
    Friend WithEvents rbIncluirTodos As RadioButton
    Friend WithEvents txtEdadBuscar As TextBox
    Friend WithEvents rbSoloConTelefono As RadioButton
    Friend WithEvents btnBuscar As Button
    Friend WithEvents btnLimpiar As Button
    Friend WithEvents dgvResultados As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents btnSalir As Button
    Friend WithEvents Panel1 As Panel
End Class
