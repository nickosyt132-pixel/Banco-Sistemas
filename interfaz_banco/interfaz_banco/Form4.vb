Public Class Form4

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Retiro"
        Me.Size = New Size(420, 380)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = ColorFondo
        Me.FormBorderStyle = FormBorderStyle.FixedDialog

        ConfigurarForm("💸  Retiro",
                       "Ingresa el monto a retirar",
                       lblTitulo, lblMonto, txtMonto,
                       btnRetirar, lblResultado,
                       Color.FromArgb(248, 113, 113))

        AddHandler btnRetirar.Click, AddressOf Ejecutar
        AddHandler txtMonto.KeyDown, Sub(s, e2) If e2.KeyCode = Keys.Enter Then Ejecutar(Nothing, Nothing)
    End Sub

    Private Sub Ejecutar(sender As Object, e As EventArgs)
        Dim monto As Decimal
        If Not Cuentas(IndiceActivo).Activa Then
            lblResultado.Text = "✘  Operación rechazada. La tarjeta está bloqueada."
            lblResultado.ForeColor = ColorError
            Return
        End If
        If Not Retirar(IndiceActivo, monto) Then
            lblResultado.Text = $"✘  Saldo insuficiente. Disponible: ${Cuentas(IndiceActivo).Saldo:N2}"
            lblResultado.ForeColor = ColorError
            Return
        End If
        lblResultado.Text = $"✔  Retiro exitoso de ${monto:N2}"
        lblResultado.ForeColor = ColorExito
        txtMonto.Clear()
    End Sub

    Private Sub lblResultado_Click(sender As Object, e As EventArgs) Handles lblResultado.Click

    End Sub
End Class