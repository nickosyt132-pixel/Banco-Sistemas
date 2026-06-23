Public Class Form7

    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Tarjeta"
        Me.Size = New Size(420, 340)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = ColorFondo
        Me.FormBorderStyle = FormBorderStyle.FixedDialog

        lblTitulo.Text = "🔒  Tarjeta"
        lblTitulo.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitulo.ForeColor = ColorDorado
        lblTitulo.Size = New Size(360, 36)
        lblTitulo.Location = New Point(30, 30)

        lblEstadoActual.Font = New Font("Segoe UI", 12)
        lblEstadoActual.Size = New Size(360, 34)
        lblEstadoActual.Location = New Point(30, 100)
        lblEstadoActual.TextAlign = ContentAlignment.MiddleCenter

        btnToggle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnToggle.ForeColor = ColorFondo
        btnToggle.FlatStyle = FlatStyle.Flat
        btnToggle.FlatAppearance.BorderSize = 0
        btnToggle.Size = New Size(360, 48)
        btnToggle.Location = New Point(30, 160)
        btnToggle.Cursor = Cursors.Hand

        lblResultado.Font = New Font("Segoe UI", 9)
        lblResultado.Size = New Size(360, 40)
        lblResultado.Location = New Point(30, 228)
        lblResultado.TextAlign = ContentAlignment.MiddleCenter

        ActualizarEstado()
        AddHandler btnToggle.Click, AddressOf Ejecutar
    End Sub

    Private Sub ActualizarEstado()
        Dim activa = Cuentas(IndiceActivo).Activa
        If activa Then
            lblEstadoActual.Text = "Estado actual:  ✔ Tarjeta ACTIVA"
            lblEstadoActual.ForeColor = ColorExito
            btnToggle.Text = "DESACTIVAR TARJETA"
            btnToggle.BackColor = Color.FromArgb(248, 113, 113)
        Else
            lblEstadoActual.Text = "Estado actual:  ✘ Tarjeta INACTIVA"
            lblEstadoActual.ForeColor = ColorError
            btnToggle.Text = "ACTIVAR TARJETA"
            btnToggle.BackColor = ColorExito
        End If
        lblResultado.Text = ""
    End Sub

    Private Sub Ejecutar(sender As Object, e As EventArgs)
        Dim activa = Cuentas(IndiceActivo).Activa
        Dim nuevoEstado = Not activa
        Dim mensaje = If(nuevoEstado,
                         "¿Deseas ACTIVAR tu tarjeta? Podrás volver a realizar operaciones.",
                         "¿Deseas DESACTIVAR tu tarjeta? No podrás realizar depósitos, retiros ni transferencias.")

        Dim confirm = MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        Try
            CambiarEstadoTarjeta(IndiceActivo, nuevoEstado)
            ActualizarEstado()
            lblResultado.Text = If(nuevoEstado, "✔  Tarjeta activada correctamente.", "✔  Tarjeta desactivada correctamente.")
            lblResultado.ForeColor = ColorExito
        Catch ex As Exception
            lblResultado.Text = "✘  Error al actualizar. Intenta de nuevo."
            lblResultado.ForeColor = ColorError
        End Try
    End Sub

End Class