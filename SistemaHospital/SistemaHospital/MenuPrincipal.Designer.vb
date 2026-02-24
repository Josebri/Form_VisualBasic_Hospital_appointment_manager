<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MenuPrincipal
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MenuPrincipal))
        lblTitulo = New Label()
        btnRegistrarPaciente = New Button()
        btnVerCitas = New Button()
        btnAgendarCita = New Button()
        btnBuscarPaciente = New Button()
        picHospital = New PictureBox()
        Panel1 = New Panel()
        picLogo = New PictureBox()
        Panel2 = New Panel()
        CType(picHospital, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitulo
        ' 
        lblTitulo.AutoSize = True
        lblTitulo.Font = New Font("Segoe UI", 17F, FontStyle.Bold)
        lblTitulo.ForeColor = SystemColors.Control
        lblTitulo.Location = New Point(186, 29)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(413, 40)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "SISTEMA DE CITAS HOSPITAL"
        ' 
        ' btnRegistrarPaciente
        ' 
        btnRegistrarPaciente.BackColor = Color.LightGreen
        btnRegistrarPaciente.FlatAppearance.BorderSize = 2
        btnRegistrarPaciente.FlatStyle = FlatStyle.Flat
        btnRegistrarPaciente.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnRegistrarPaciente.Location = New Point(49, 151)
        btnRegistrarPaciente.Name = "btnRegistrarPaciente"
        btnRegistrarPaciente.Size = New Size(162, 74)
        btnRegistrarPaciente.TabIndex = 1
        btnRegistrarPaciente.Text = " Registrar Paciente"
        btnRegistrarPaciente.UseVisualStyleBackColor = False
        ' 
        ' btnVerCitas
        ' 
        btnVerCitas.BackColor = Color.LightGreen
        btnVerCitas.FlatAppearance.BorderSize = 2
        btnVerCitas.FlatStyle = FlatStyle.Flat
        btnVerCitas.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnVerCitas.Location = New Point(340, 34)
        btnVerCitas.Name = "btnVerCitas"
        btnVerCitas.Size = New Size(162, 75)
        btnVerCitas.TabIndex = 4
        btnVerCitas.Text = "Ver Lista de Citas"
        btnVerCitas.UseVisualStyleBackColor = False
        ' 
        ' btnAgendarCita
        ' 
        btnAgendarCita.BackColor = Color.LightGreen
        btnAgendarCita.FlatAppearance.BorderSize = 2
        btnAgendarCita.FlatStyle = FlatStyle.Flat
        btnAgendarCita.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnAgendarCita.ForeColor = SystemColors.Desktop
        btnAgendarCita.Location = New Point(49, 34)
        btnAgendarCita.Name = "btnAgendarCita"
        btnAgendarCita.Size = New Size(162, 75)
        btnAgendarCita.TabIndex = 3
        btnAgendarCita.Text = vbTab & "Agendar Cita"
        btnAgendarCita.UseVisualStyleBackColor = False
        ' 
        ' btnBuscarPaciente
        ' 
        btnBuscarPaciente.BackColor = Color.LightGreen
        btnBuscarPaciente.FlatAppearance.BorderSize = 2
        btnBuscarPaciente.FlatStyle = FlatStyle.Flat
        btnBuscarPaciente.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnBuscarPaciente.Location = New Point(340, 151)
        btnBuscarPaciente.Name = "btnBuscarPaciente"
        btnBuscarPaciente.Size = New Size(162, 74)
        btnBuscarPaciente.TabIndex = 2
        btnBuscarPaciente.Text = "Buscar Paciente"
        btnBuscarPaciente.UseVisualStyleBackColor = False
        ' 
        ' picHospital
        ' 
        picHospital.Image = CType(resources.GetObject("picHospital.Image"), Image)
        picHospital.Location = New Point(23, 12)
        picHospital.Name = "picHospital"
        picHospital.Size = New Size(137, 85)
        picHospital.SizeMode = PictureBoxSizeMode.StretchImage
        picHospital.TabIndex = 5
        picHospital.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.ForestGreen
        Panel1.Controls.Add(picLogo)
        Panel1.Controls.Add(picHospital)
        Panel1.Controls.Add(lblTitulo)
        Panel1.Location = New Point(1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(798, 105)
        Panel1.TabIndex = 6
        ' 
        ' picLogo
        ' 
        picLogo.Image = CType(resources.GetObject("picLogo.Image"), Image)
        picLogo.Location = New Point(620, 12)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(137, 85)
        picLogo.SizeMode = PictureBoxSizeMode.StretchImage
        picLogo.TabIndex = 6
        picLogo.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.LightGray
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(btnVerCitas)
        Panel2.Controls.Add(btnAgendarCita)
        Panel2.Controls.Add(btnBuscarPaciente)
        Panel2.Controls.Add(btnRegistrarPaciente)
        Panel2.Location = New Point(122, 141)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(537, 272)
        Panel2.TabIndex = 7
        ' 
        ' MenuPrincipal
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "MenuPrincipal"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Menu Principal"
        CType(picHospital, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents btnRegistrarPaciente As Button
    Friend WithEvents btnVerCitas As Button
    Friend WithEvents btnAgendarCita As Button
    Friend WithEvents btnBuscarPaciente As Button
    Friend WithEvents picHospital As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents Panel2 As Panel
End Class
