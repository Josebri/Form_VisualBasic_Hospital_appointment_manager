Public Class MenuPrincipal
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblTitulo.Click

    End Sub

    Private Sub btnRegistrarPaciente_Click(sender As Object, e As EventArgs) Handles btnRegistrarPaciente.Click
        Dim formularioRegistro As New RegistroPacientes()
        formularioRegistro.ShowDialog()
    End Sub

    Private Sub btnBuscarPaciente_Click(sender As Object, e As EventArgs) Handles btnBuscarPaciente.Click
        Dim formularioBuscar As New BuscarPaciente()
        formularioBuscar.ShowDialog()
    End Sub

    Private Sub btnAgendarCita_Click(sender As Object, e As EventArgs) Handles btnAgendarCita.Click
        Dim formularioAgendar As New AgendarCita()
        formularioAgendar.ShowDialog()
    End Sub

    Private Sub btnVerCitas_Click(sender As Object, e As EventArgs) Handles btnVerCitas.Click
        Dim formularioLista As New ListaCitas()
        formularioLista.ShowDialog()
    End Sub

    Private Sub MenuPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class