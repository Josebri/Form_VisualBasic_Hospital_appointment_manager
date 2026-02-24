Public Class ListaCitas
    ' Variable para guardar todas las citas sin filtrar
    Private todasLasCitas As New List(Of AgendarCita.Cita)

    ' Evento que se ejecuta al cargar el formulario
    Private Sub ListaCitas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar el DataGridView
        ConfigurarDataGridView()

        ' Configurar ComboBox de filtros
        cmbFiltroDoctor.SelectedIndex = 0 ' Seleccionar "(Todos)"

        ' Cargar las citas
        CargarCitas()
    End Sub

    ' Configurar columnas del DataGridView
    Private Sub ConfigurarDataGridView()
        dgvCitas.Columns.Clear()
        dgvCitas.Columns.Add("Paciente", "Paciente")
        dgvCitas.Columns.Add("Doctor", "Doctor")
        dgvCitas.Columns.Add("Fecha", "Fecha")
        dgvCitas.Columns.Add("Hora", "Hora")
        dgvCitas.Columns.Add("EdadPaciente", "Edad") ' Opcional, si queremos mostrar edad

        ' Ajustar ancho de columnas
        dgvCitas.Columns(0).Width = 150
        dgvCitas.Columns(1).Width = 150
        dgvCitas.Columns(2).Width = 100
        dgvCitas.Columns(3).Width = 80
        dgvCitas.Columns(4).Width = 50

        ' Configurar colores
        dgvCitas.AlternatingRowsDefaultCellStyle.BackColor = Color.LightCyan
    End Sub

    ' Cargar todas las citas
    Private Sub CargarCitas()
        ' Limpiar el DataGridView
        dgvCitas.Rows.Clear()

        ' Verificar si hay citas
        If AgendarCita.listaCitas.Count = 0 Then
            dgvCitas.Rows.Add("No hay citas agendadas", "", "", "", "")
            ActualizarEstadisticas()
            Return
        End If

        ' Guardar copia de todas las citas
        todasLasCitas.Clear()
        For Each cita In AgendarCita.listaCitas
            todasLasCitas.Add(cita)
        Next

        ' Mostrar todas las citas (SIN FILTROS)
        MostrarCitas(AgendarCita.listaCitas)

        ' Actualizar estadísticas
        ActualizarEstadisticas()
    End Sub

    ' Mostrar citas en el DataGridView (recibe una lista)
    Private Sub MostrarCitas(listaMostrar As List(Of AgendarCita.Cita))
        dgvCitas.Rows.Clear()

        If listaMostrar.Count = 0 Then
            dgvCitas.Rows.Add("No hay citas que coincidan con los filtros", "", "", "", "")
            Return
        End If

        ' USAMOS UN FOR EACH para mostrar las citas
        For Each cita In listaMostrar
            ' Buscar la edad del paciente (opcional)
            Dim edadPaciente As String = ""
            For Each paciente In RegistroPacientes.listaPacientes
                If paciente.Nombre = cita.Paciente Then
                    edadPaciente = paciente.Edad.ToString()
                    Exit For
                End If
            Next

            dgvCitas.Rows.Add(cita.Paciente, cita.Doctor,
                             cita.Fecha.ToShortDateString(), cita.Hora, edadPaciente)
        Next

        ' Resaltar citas de hoy (opcional)
        ResaltarCitasDeHoy()
    End Sub

    ' Resaltar las filas de citas de hoy
    Private Sub ResaltarCitasDeHoy()
        For Each row As DataGridViewRow In dgvCitas.Rows
            If row.Cells(2).Value IsNot Nothing Then
                Dim fechaCita As Date
                If Date.TryParse(row.Cells(2).Value.ToString(), fechaCita) Then
                    If fechaCita.Date = DateTime.Today Then
                        row.DefaultCellStyle.BackColor = Color.LightGreen
                        row.DefaultCellStyle.Font = New Font(dgvCitas.Font, FontStyle.Bold)
                    End If
                End If
            End If
        Next
    End Sub

    ' APLICAR FILTROS (AQUÍ USAMOS UN WHILE)
    Private Sub btnAplicarFiltros_Click(sender As Object, e As EventArgs) Handles btnAplicarFiltros.Click
        ' Si no hay citas, no hacer nada
        If AgendarCita.listaCitas.Count = 0 Then
            MessageBox.Show("No hay citas para filtrar", "Información",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Crear lista para resultados filtrados
        Dim citasFiltradas As New List(Of AgendarCita.Cita)

        ' Obtener valores de filtro
        Dim filtroPaciente As String = txtFiltroPaciente.Text.Trim().ToLower()
        Dim filtroDoctor As String = cmbFiltroDoctor.Text
        Dim soloHoy As Boolean = chkSoloHoy.Checked

        ' ===== USAMOS UN WHILE PARA FILTRAR =====
        Dim indice As Integer = 0
        While indice < AgendarCita.listaCitas.Count
            Dim cita = AgendarCita.listaCitas(indice)
            Dim incluir As Boolean = True

            ' Filtrar por paciente (si se ingresó texto)
            If filtroPaciente <> "" AndAlso Not cita.Paciente.ToLower().Contains(filtroPaciente) Then
                incluir = False
            End If

            ' Filtrar por doctor (si no es "Todos")
            If filtroDoctor <> "(Todos)" AndAlso cita.Doctor <> filtroDoctor Then
                incluir = False
            End If

            ' Filtrar solo citas de hoy
            If soloHoy AndAlso cita.Fecha.Date <> DateTime.Today Then
                incluir = False
            End If

            ' Si pasa todos los filtros, agregar
            If incluir Then
                citasFiltradas.Add(cita)
            End If

            indice += 1
        End While
        ' ===== FIN DEL WHILE =====

        ' Mostrar resultados filtrados
        MostrarCitas(citasFiltradas)

        ' Mostrar mensaje con cantidad de resultados
        MessageBox.Show($"Se encontraron {citasFiltradas.Count} citas que coinciden con los filtros",
                      "Filtro aplicado", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Botón ACTUALIZAR
    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        ' Limpiar filtros
        txtFiltroPaciente.Clear()
        cmbFiltroDoctor.SelectedIndex = 0
        chkSoloHoy.Checked = False

        ' Recargar todas las citas
        CargarCitas()

        MessageBox.Show("Lista actualizada", "Actualizado",
                      MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Botón VER DETALLES
    Private Sub btnVerDetalles_Click(sender As Object, e As EventArgs) Handles btnVerDetalles.Click
        ' Verificar que haya una fila seleccionada
        If dgvCitas.SelectedRows.Count = 0 OrElse
           dgvCitas.SelectedRows(0).Cells(0).Value.ToString() = "No hay citas agendadas" OrElse
           dgvCitas.SelectedRows(0).Cells(0).Value.ToString() = "No hay citas que coincidan con los filtros" Then
            MessageBox.Show("Seleccione una cita válida para ver detalles",
                          "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Obtener datos de la fila seleccionada
        Dim fila As DataGridViewRow = dgvCitas.SelectedRows(0)
        Dim nombrePaciente As String = fila.Cells(0).Value.ToString()
        Dim doctor As String = fila.Cells(1).Value.ToString()
        Dim fecha As String = fila.Cells(2).Value.ToString()
        Dim hora As String = fila.Cells(3).Value.ToString()

        ' Buscar información adicional del paciente
        Dim telefonoPaciente As String = "No registrado"
        Dim direccionPaciente As String = "No registrada"
        Dim edadPaciente As String = fila.Cells(4).Value.ToString()

        For Each paciente In RegistroPacientes.listaPacientes
            If paciente.Nombre = nombrePaciente Then
                If paciente.Telefono.Trim() <> "" Then
                    telefonoPaciente = paciente.Telefono
                End If
                If paciente.Direccion.Trim() <> "" Then
                    direccionPaciente = paciente.Direccion
                End If
                Exit For
            End If
        Next

        ' Mostrar detalles
        MessageBox.Show($"=== DETALLES DE LA CITA ==={vbCrLf}{vbCrLf}" &
                      $"PACIENTE: {nombrePaciente}{vbCrLf}" &
                      $"EDAD: {edadPaciente} años{vbCrLf}" &
                      $"TELÉFONO: {telefonoPaciente}{vbCrLf}" &
                      $"DIRECCIÓN: {direccionPaciente}{vbCrLf}{vbCrLf}" &
                      $"DOCTOR: {doctor}{vbCrLf}" &
                      $"FECHA: {fecha}{vbCrLf}" &
                      $"HORA: {hora}",
                      "Detalles de la Cita",
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Information)
    End Sub

    ' Actualizar estadísticas
    Private Sub ActualizarEstadisticas()
        Dim total As Integer = AgendarCita.listaCitas.Count
        lblTotalCitas.Text = $"Total de citas: {total}"

        ' Contar citas de hoy (USAMOS UN FOR)
        Dim citasHoy As Integer = 0
        For i As Integer = 0 To AgendarCita.listaCitas.Count - 1
            If AgendarCita.listaCitas(i).Fecha.Date = DateTime.Today Then
                citasHoy += 1
            End If
        Next
        lblCitasHoy.Text = $"Citas para hoy: {citasHoy}"

        ' Contar pacientes distintos (USAMOS UN WHILE)
        Dim pacientesUnicos As New List(Of String)
        Dim indice As Integer = 0
        While indice < AgendarCita.listaCitas.Count
            Dim paciente = AgendarCita.listaCitas(indice).Paciente
            If Not pacientesUnicos.Contains(paciente) Then
                pacientesUnicos.Add(paciente)
            End If
            indice += 1
        End While
        lblPacientesUnicos.Text = $"Pacientes distintos: {pacientesUnicos.Count}"
    End Sub

    ' Doble clic en una cita para ver detalles rápidos
    Private Sub dgvCitas_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCitas.CellDoubleClick
        ' Llamar al botón Ver Detalles
        btnVerDetalles_Click(sender, e)
    End Sub

    ' Al cerrar el formulario, actualizar (opcional)
    Private Sub ListaCitas_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ' No necesitamos hacer nada especial
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub
End Class