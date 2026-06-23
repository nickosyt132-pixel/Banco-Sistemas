Public Class Form3

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Depósito"
        Me.Size = New Size(420, 380)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = ColorFondo
        Me.FormBorderStyle = FormBorderStyle.FixedDialog

        ConfigurarForm("💳  Depósito",
                       "Ingresa el monto a depositar",
                       lblTitulo, lblMonto, txtMonto,
                       btnDepositar, lblResultado,
                       Color.FromArgb(52, 211, 153))

        AddHandler btnDepositar.Click, AddressOf Ejecutar
        AddHandler txtMonto.KeyDown, Sub(s, e2) If e2.KeyCode = Keys.Enter Then Ejecutar(Nothing, Nothing)
    End Sub

    Private Sub Ejecutar(sender As Object, e As EventArgs)
        Dim monto As Decimal
        If Not Cuentas(IndiceActivo).Activa Then
            lblResultado.Text = "✘  Operación rechazada. La tarjeta está bloqueada."
            lblResultado.ForeColor = ColorError
            Return
        End If
        If monto > 100000 Then
            lblResultado.Text = "⚠  Límite por depósito: $100,000."
            lblResultado.ForeColor = ColorError
            Return
        End If
        Depositar(IndiceActivo, monto)
        lblResultado.Text = $"✔  Depósito exitoso de ${monto:N2}"
        lblResultado.ForeColor = ColorExito
        txtMonto.Clear()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblTitulo.Click

    End Sub

    Private Sub lblMonto_Click(sender As Object, e As EventArgs) Handles lblMonto.Click

    End Sub

    Private Sub txtMonto_TextChanged(sender As Object, e As EventArgs) Handles txtMonto.TextChanged

    End Sub
End Class