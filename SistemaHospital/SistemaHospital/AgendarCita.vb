Public Class AgendarCita
    ' Estructura para guardar los datos de la cita
    Public Class Cita
        Public Property Paciente As String
        Public Property Doctor As String
        Public Property Fecha As Date
        Public Property Hora As String
    End Class

    ' Lista compartida de citas (para usarla en otros formularios)
    Public Shared listaCitas As New List(Of Cita)()

    ' Evento que se ejecuta al cargar el formulario
    Private Sub AgendarCita_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar las columnas del DataGridView
        ConfigurarDataGridView()

        ' Cargar pacientes en el ComboBox
        CargarPacientes()

        ' Seleccionar fecha actual por defecto
        dtpFecha.Value = DateTime.Today
    End Sub

    ' Configurar las columnas del DataGridView
    Private Sub ConfigurarDataGridView()
        dgvCitas.Columns.Clear()
        dgvCitas.Columns.Add("Paciente", "Paciente")
        dgvCitas.Columns.Add("Doctor", "Doctor")
        dgvCitas.Columns.Add("Fecha", "Fecha")
        dgvCitas.Columns.Add("Hora", "Hora")

        ' Ajustar el ancho de las columnas
        dgvCitas.Columns(0).Width = 150
        dgvCitas.Columns(1).Width = 150
        dgvCitas.Columns(2).Width = 100
        dgvCitas.Columns(3).Width = 80
    End Sub

    ' Cargar pacientes desde RegistroPacientes
    Private Sub CargarPacientes()
        cmbPacientes.Items.Clear()

        ' Verificar si hay pacientes registrados
        If RegistroPacientes.listaPacientes.Count = 0 Then
            cmbPacientes.Items.Add("No hay pacientes registrados")
            cmbPacientes.Enabled = False
        Else
            ' USAMOS UN FOR para cargar los pacientes
            For i As Integer = 0 To RegistroPacientes.listaPacientes.Count - 1
                cmbPacientes.Items.Add(RegistroPacientes.listaPacientes(i).Nombre)
            Next
            cmbPacientes.Enabled = True
        End If
    End Sub

    ' Botón para agendar cita
    Private Sub btnAgendar_Click(sender As Object, e As EventArgs) Handles btnAgendar.Click
        ' Validaciones
        If cmbPacientes.Text = "" Or cmbPacientes.Text = "No hay pacientes registrados" Then
            MessageBox.Show("Debe seleccionar un paciente válido", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbDoctores.Text = "" Then
            MessageBox.Show("Debe seleccionar un doctor", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbHora.Text = "" Then
            MessageBox.Show("Debe seleccionar una hora", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Verificar si ya existe una cita para ese paciente en la misma fecha
        Dim fechaSeleccionada As Date = dtpFecha.Value.Date
        Dim pacienteSeleccionado As String = cmbPacientes.Text
        Dim horaSeleccionada As String = cmbHora.Text

        ' USAMOS UN FOR EACH para verificar citas existentes
        For Each citaExistente In listaCitas
            If citaExistente.Paciente = pacienteSeleccionado AndAlso
               citaExistente.Fecha.Date = fechaSeleccionada Then
                MessageBox.Show("El paciente ya tiene una cita agendada para esta fecha",
                              "Cita duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        Next

        ' Crear nueva cita
        Dim nuevaCita As New Cita()
        nuevaCita.Paciente = cmbPacientes.Text
        nuevaCita.Doctor = cmbDoctores.Text
        nuevaCita.Fecha = dtpFecha.Value
        nuevaCita.Hora = cmbHora.Text

        ' Agregar a la lista
        listaCitas.Add(nuevaCita)

        ' Actualizar el DataGridView
        ActualizarDataGridView()

        ' Limpiar campos (opcional)
        cmbPacientes.SelectedIndex = -1
        cmbDoctores.SelectedIndex = -1
        cmbHora.SelectedIndex = -1
        dtpFecha.Value = DateTime.Today

        MessageBox.Show("Cita agendada exitosamente!", "Éxito",
                      MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Actualizar el DataGridView con todas las citas
    Private Sub ActualizarDataGridView()
        dgvCitas.Rows.Clear()

        ' USAMOS UN FOR EACH para mostrar todas las citas
        For Each cita In listaCitas
            dgvCitas.Rows.Add(cita.Paciente, cita.Doctor,
                             cita.Fecha.ToShortDateString(), cita.Hora)
        Next

        ' Mostrar mensaje si no hay citas
        If listaCitas.Count = 0 Then
            dgvCitas.Rows.Add("No hay citas agendadas", "", "", "")
        End If
    End Sub

    ' Botón para limpiar (opcional - si quieres agregar un botón de limpiar)
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        cmbPacientes.SelectedIndex = -1
        cmbDoctores.SelectedIndex = -1
        cmbHora.SelectedIndex = -1
        dtpFecha.Value = DateTime.Today
    End Sub

    Private Sub btnLimpiar_Click_1(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        cmbPacientes.SelectedIndex = -1
        cmbDoctores.SelectedIndex = -1
        cmbHora.SelectedIndex = -1
        dtpFecha.Value = DateTime.Today
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub
End Class