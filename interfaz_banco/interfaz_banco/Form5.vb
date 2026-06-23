Public Class Form5

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Transferencia"
        Me.Size = New Size(420, 440)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = ColorFondo
        Me.FormBorderStyle = FormBorderStyle.FixedDialog

        ' Título
        lblTitulo.Text = "🔄  Transferencia"
        lblTitulo.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitulo.ForeColor = ColorDorado
        lblTitulo.Size = New Size(360, 36)
        lblTitulo.Location = New Point(30, 30)

        ' Cuenta destino
        EstilarLabelCampo(lblDestino, "Número de cuenta destino", New Point(30, 90))
        EstilarTxtCampo(txtDestino, New Point(30, 114))

        ' Monto
        EstilarLabelCampo(lblMonto, "Monto a transferir", New Point(30, 172))
        EstilarTxtCampo(txtMonto, New Point(30, 196))

        ' Botón
        btnTransferir.Text = "TRANSFERIR"
        btnTransferir.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnTransferir.ForeColor = ColorFondo
        btnTransferir.BackColor = ColorDorado
        btnTransferir.FlatStyle = FlatStyle.Flat
        btnTransferir.FlatAppearance.BorderSize = 0
        btnTransferir.Size = New Size(360, 48)
        btnTransferir.Location = New Point(30, 264)
        btnTransferir.Cursor = Cursors.Hand
        AddHandler btnTransferir.MouseEnter, Sub() btnTransferir.BackColor = ColorDoradoClaro
        AddHandler btnTransferir.MouseLeave, Sub() btnTransferir.BackColor = ColorDorado

        ' Resultado
        lblResultado.Font = New Font("Segoe UI", 9)
        lblResultado.Size = New Size(360, 40)
        lblResultado.Location = New Point(30, 326)
        lblResultado.TextAlign = ContentAlignment.MiddleCenter

        AddHandler btnTransferir.Click, AddressOf Ejecutar
    End Sub

    Private Sub EstilarLabelCampo(lbl As Label, texto As String, pos As Point)
        lbl.Text = texto
        lbl.Font = New Font("Segoe UI", 9)
        lbl.ForeColor = ColorSubtexto
        lbl.Size = New Size(360, 20)
        lbl.Location = pos
    End Sub

    Private Sub EstilarTxtCampo(txt As TextBox, pos As Point)
        txt.Font = New Font("Segoe UI", 13)
        txt.ForeColor = ColorTexto
        txt.BackColor = ColorTarjeta
        txt.BorderStyle = BorderStyle.FixedSingle
        txt.Size = New Size(360, 38)
        txt.Location = pos
    End Sub

    Private Sub Ejecutar(sender As Object, e As EventArgs)
        If Not Cuentas(IndiceActivo).Activa Then
            Mostrar("✘  Operación rechazada. La tarjeta está bloqueada.", False)
            Return
        End If

        Dim numDest = txtDestino.Text.Trim()
        Dim monto As Decimal

        If numDest = Cuentas(IndiceActivo).Numero Then
            Mostrar("⚠  No puedes transferirte a ti mismo.", False) : Return
        End If

        Dim idxDest = BuscarCuenta(numDest)
        If idxDest = -1 Then
            Mostrar("⚠  Cuenta destino no encontrada.", False) : Return
        End If

        If Not Decimal.TryParse(txtMonto.Text.Trim(), monto) OrElse monto <= 0 Then
            Mostrar("⚠  Ingresa un monto válido.", False) : Return
        End If

        If Not Transferir(IndiceActivo, idxDest, monto) Then
            Mostrar($"✘  Saldo insuficiente. Disponible: ${Cuentas(IndiceActivo).Saldo:N2}", False) : Return
        End If

        Mostrar($"✔  Transferencia de ${monto:N2} a cuenta {numDest} exitosa.", True)
        txtDestino.Clear()
        txtMonto.Clear()
    End Sub

    Private Sub Mostrar(msg As String, ok As Boolean)
        lblResultado.Text = msg
        lblResultado.ForeColor = If(ok, ColorExito, ColorError)
    End Sub

End Class