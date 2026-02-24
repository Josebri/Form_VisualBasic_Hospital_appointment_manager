Public Class RegistroPacientes
    ' Estructura del paciente (DEBE SER PÚBLICA para que otros formularios la vean)
    Public Class Paciente
        Public Property Nombre As String
        Public Property Edad As Integer
        Public Property TipoSangre As String
        Public Property Telefono As String
        Public Property Direccion As String
    End Class

    ' Lista compartida de pacientes (PUBLIC SHARED para acceso global)
    Public Shared listaPacientes As New List(Of Paciente)()

    ' Evento que se ejecuta al cargar el formulario
    Private Sub RegistroPacientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar el DataGridView
        ConfigurarDataGridView()

        ' Mostrar pacientes existentes (si los hay)
        ActualizarDataGridView()
    End Sub

    ' Configurar columnas del DataGridView
    Private Sub ConfigurarDataGridView()
        dgvPacientes.Columns.Clear()
        dgvPacientes.Columns.Add("Nombre", "Nombre")
        dgvPacientes.Columns.Add("Edad", "Edad")
        dgvPacientes.Columns.Add("TipoSangre", "Tipo de Sangre")
        dgvPacientes.Columns.Add("Telefono", "Teléfono")
        dgvPacientes.Columns.Add("Direccion", "Dirección")

        ' Ajustar ancho de columnas
        dgvPacientes.Columns(0).Width = 150
        dgvPacientes.Columns(1).Width = 50
        dgvPacientes.Columns(2).Width = 80
        dgvPacientes.Columns(3).Width = 100
        dgvPacientes.Columns(4).Width = 200
    End Sub

    ' Botón GUARDAR
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        ' VALIDACIONES
        If txtNombre.Text.Trim() = "" Then
            MessageBox.Show("El nombre es obligatorio", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombre.Focus()
            Return
        End If

        If txtEdad.Text.Trim() = "" Then
            MessageBox.Show("La edad es obligatoria", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEdad.Focus()
            Return
        End If

        ' Validar que la edad sea un número (USAMOS UN FOR)
        For i As Integer = 0 To txtEdad.Text.Length - 1
            If Not Char.IsDigit(txtEdad.Text.Chars(i)) Then
                MessageBox.Show("La edad debe contener solo números", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtEdad.Focus()
                Return
            End If
        Next

        ' Convertir edad a número
        Dim edad As Integer = CInt(txtEdad.Text)

        ' Validar edad razonable
        If edad < 0 Or edad > 120 Then
            MessageBox.Show("Por favor ingrese una edad válida (0-120)", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEdad.Focus()
            Return
        End If

        If cmbTipoSangre.Text = "" Then
            MessageBox.Show("Debe seleccionar un tipo de sangre", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbTipoSangre.Focus()
            Return
        End If

        ' Crear nuevo paciente
        Dim nuevoPaciente As New Paciente()
        nuevoPaciente.Nombre = txtNombre.Text.Trim()
        nuevoPaciente.Edad = edad
        nuevoPaciente.TipoSangre = cmbTipoSangre.Text
        nuevoPaciente.Telefono = txtTelefono.Text.Trim()
        nuevoPaciente.Direccion = txtDireccion.Text.Trim()

        ' Agregar a la lista
        listaPacientes.Add(nuevoPaciente)

        ' Actualizar DataGridView
        ActualizarDataGridView()

        ' Limpiar campos
        LimpiarCampos()

        MessageBox.Show("Paciente registrado exitosamente!", "Éxito",
                      MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Botón LIMPIAR
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
    End Sub

    ' Función para limpiar campos
    Private Sub LimpiarCampos()
        txtNombre.Clear()
        txtEdad.Clear()
        cmbTipoSangre.SelectedIndex = -1
        txtTelefono.Clear()
        txtDireccion.Clear()
        txtNombre.Focus()
    End Sub

    ' Actualizar DataGridView (USA FOR EACH)
    Private Sub ActualizarDataGridView()
        dgvPacientes.Rows.Clear()

        ' USAMOS FOR EACH para mostrar pacientes
        For Each paciente In listaPacientes
            dgvPacientes.Rows.Add(paciente.Nombre, paciente.Edad,
                                 paciente.TipoSangre, paciente.Telefono,
                                 paciente.Direccion)
        Next

        ' Mostrar mensaje si no hay pacientes
        If listaPacientes.Count = 0 Then
            dgvPacientes.Rows.Add("No hay pacientes registrados", "", "", "", "")
        End If

        ' Mostrar contador de pacientes
        Me.Text = $"Registro de Pacientes - Total: {listaPacientes.Count} pacientes"
    End Sub

    ' Validar que solo se escriban números en el campo edad
    Private Sub txtEdad_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtEdad.KeyPress
        ' Permitir solo números y teclas de control (backspace)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub
End Class