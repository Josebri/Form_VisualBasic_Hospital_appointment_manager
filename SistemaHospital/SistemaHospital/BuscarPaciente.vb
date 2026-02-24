Public Class BuscarPaciente
    ' Evento que se ejecuta al cargar el formulario
    Private Sub BuscarPaciente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar el DataGridView
        ConfigurarDataGridView()

        ' Seleccionar operador por defecto
        cmbOperador.SelectedIndex = 0 ' Mayor que
    End Sub

    ' Configurar columnas del DataGridView
    Private Sub ConfigurarDataGridView()
        dgvResultados.Columns.Clear()
        dgvResultados.Columns.Add("Nombre", "Nombre")
        dgvResultados.Columns.Add("Edad", "Edad")
        dgvResultados.Columns.Add("TipoSangre", "Tipo de Sangre")
        dgvResultados.Columns.Add("Telefono", "Teléfono")
        dgvResultados.Columns.Add("Direccion", "Dirección")

        ' Ajustar ancho de columnas
        dgvResultados.Columns(0).Width = 150
        dgvResultados.Columns(1).Width = 50
        dgvResultados.Columns(2).Width = 80
        dgvResultados.Columns(3).Width = 100
        dgvResultados.Columns(4).Width = 150
    End Sub

    ' Botón BUSCAR (AQUÍ USAMOS EL WHILE)
    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        ' Validar que haya pacientes registrados
        If RegistroPacientes.listaPacientes.Count = 0 Then
            MessageBox.Show("No hay pacientes registrados en el sistema",
                          "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Validar que se ingresó una edad
        If txtEdadBuscar.Text.Trim() = "" Then
            MessageBox.Show("Debe ingresar una edad para buscar",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEdadBuscar.Focus()
            Return
        End If

        ' Validar que la edad sea número
        For i As Integer = 0 To txtEdadBuscar.Text.Length - 1
            If Not Char.IsDigit(txtEdadBuscar.Text.Chars(i)) Then
                MessageBox.Show("La edad debe contener solo números",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtEdadBuscar.Focus()
                Return
            End If
        Next

        ' Convertir edad a número
        Dim edadBuscar As Integer = CInt(txtEdadBuscar.Text)

        ' Obtener el operador seleccionado
        Dim operador As String = cmbOperador.Text

        ' Limpiar resultados anteriores
        dgvResultados.Rows.Clear()

        ' CONTADORES para el WHILE
        Dim indice As Integer = 0
        Dim encontrados As Integer = 0

        ' ===== AQUÍ ESTÁ EL WHILE QUE PIDIÓ EL PROYECTO =====
        While indice < RegistroPacientes.listaPacientes.Count
            ' Obtener el paciente actual
            Dim paciente = RegistroPacientes.listaPacientes(indice)

            ' Variable para saber si cumple la condición de edad
            Dim cumpleEdad As Boolean = False

            ' Aplicar el operador seleccionado
            Select Case operador
                Case "Mayor que"
                    If paciente.Edad > edadBuscar Then
                        cumpleEdad = True
                    End If
                Case "Menor que"
                    If paciente.Edad < edadBuscar Then
                        cumpleEdad = True
                    End If
                Case "Igual a"
                    If paciente.Edad = edadBuscar Then
                        cumpleEdad = True
                    End If
            End Select

            ' Verificar si cumple con el filtro adicional de teléfono
            Dim cumpleTelefono As Boolean = True
            If rbSoloConTelefono.Checked AndAlso paciente.Telefono.Trim() = "" Then
                cumpleTelefono = False
            End If

            ' Si cumple ambas condiciones, agregar al DataGridView
            If cumpleEdad AndAlso cumpleTelefono Then
                dgvResultados.Rows.Add(paciente.Nombre, paciente.Edad,
                                      paciente.TipoSangre, paciente.Telefono,
                                      paciente.Direccion)
                encontrados += 1
            End If

            ' Incrementar el índice para la siguiente iteración
            indice += 1
        End While
        ' ===== FIN DEL WHILE =====

        ' Mostrar mensaje con resultados
        If encontrados = 0 Then
            dgvResultados.Rows.Add("No se encontraron pacientes que cumplan los criterios", "", "", "", "")
            MessageBox.Show($"No se encontraron pacientes {operador.ToLower()} {edadBuscar} años",
                          "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show($"Se encontraron {encontrados} pacientes que cumplen los criterios",
                          "Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Opcional: Resaltar la fila si quieres (pero no necesario)
            ' dgvResultados.Rows(0).Selected = True
        End If
    End Sub

    ' Botón LIMPIAR
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        txtEdadBuscar.Clear()
        cmbOperador.SelectedIndex = 0
        rbIncluirTodos.Checked = True
        dgvResultados.Rows.Clear()
        txtEdadBuscar.Focus()
    End Sub

    ' Validar que solo se escriban números en el campo edad
    Private Sub txtEdadBuscar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtEdadBuscar.KeyPress
        ' Permitir solo números y teclas de control
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    ' Doble clic en un resultado para ver detalles (opcional)
    Private Sub dgvResultados_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvResultados.CellDoubleClick
        ' Evitar error si hace doble clic en encabezados
        If e.RowIndex >= 0 AndAlso dgvResultados.Rows(e.RowIndex).Cells(0).Value.ToString() <> "No se encontraron pacientes que cumplan los criterios" Then
            Dim nombre As String = dgvResultados.Rows(e.RowIndex).Cells(0).Value.ToString()
            MessageBox.Show($"Detalles del paciente:{vbCrLf}{vbCrLf}" &
                          $"Nombre: {nombre}{vbCrLf}" &
                          $"Edad: {dgvResultados.Rows(e.RowIndex).Cells(1).Value}{vbCrLf}" &
                          $"Tipo de sangre: {dgvResultados.Rows(e.RowIndex).Cells(2).Value}{vbCrLf}" &
                          $"Teléfono: {dgvResultados.Rows(e.RowIndex).Cells(3).Value}{vbCrLf}" &
                          $"Dirección: {dgvResultados.Rows(e.RowIndex).Cells(4).Value}",
                          "Detalles del Paciente", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub
End Class