Public Class Form9

    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Pago de servicios"
        Me.Size = New Size(420, 440)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = ColorFondo
        Me.FormBorderStyle = FormBorderStyle.FixedDialog

        lblTitulo.Text = "🧾  Pago de servicios"
        lblTitulo.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitulo.ForeColor = ColorDorado
        lblTitulo.Size = New Size(360, 36)
        lblTitulo.Location = New Point(30, 24)

        EstilarLabel(lblServicioLabel, "Selecciona el servicio", New Point(30, 84))

        cboServicio.Font = New Font("Segoe UI", 11)
        cboServicio.ForeColor = ColorTexto
        cboServicio.BackColor = ColorTarjeta
        cboServicio.FlatStyle = FlatStyle.Flat
        cboServicio.Size = New Size(360, 34)
        cboServicio.Location = New Point(30, 108)
        cboServicio.DropDownStyle = ComboBoxStyle.DropDownList
        cboServicio.Items.AddRange({
            "Luz (CFE)",
            "Agua",
            "Gas",
            "Internet",
            "Teléfono fijo",
            "Renta",
            "Otro..."
        })
        cboServicio.SelectedIndex = 0

        txtServicioCustom.Font = New Font("Segoe UI", 11)
        txtServicioCustom.ForeColor = ColorSubtexto
        txtServicioCustom.BackColor = ColorTarjeta
        txtServicioCustom.BorderStyle = BorderStyle.FixedSingle
        txtServicioCustom.Size = New Size(360, 34)
        txtServicioCustom.Location = New Point(30, 150)
        txtServicioCustom.Text = "Escribe el nombre del servicio..."
        txtServicioCustom.Visible = False

        AddHandler txtServicioCustom.Enter, Sub()
                                                If txtServicioCustom.Text = "Escribe el nombre del servicio..." Then
                                                    txtServicioCustom.Text = ""
                                                    txtServicioCustom.ForeColor = ColorTexto
                                                End If
                                            End Sub
        AddHandler txtServicioCustom.Leave, Sub()
                                                If txtServicioCustom.Text.Trim() = "" Then
                                                    txtServicioCustom.Text = "Escribe el nombre del servicio..."
                                                    txtServicioCustom.ForeColor = ColorSubtexto
                                                End If
                                            End Sub

        EstilarLabel(lblMontoLabel, "Monto a pagar", New Point(30, 200))

        txtMonto.Font = New Font("Segoe UI", 13)
        txtMonto.ForeColor = ColorTexto
        txtMonto.BackColor = ColorTarjeta
        txtMonto.BorderStyle = BorderStyle.FixedSingle
        txtMonto.Size = New Size(360, 38)
        txtMonto.Location = New Point(30, 224)

        btnPagar.Text = "PAGAR"
        btnPagar.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnPagar.ForeColor = ColorFondo
        btnPagar.BackColor = ColorDorado
        btnPagar.FlatStyle = FlatStyle.Flat
        btnPagar.FlatAppearance.BorderSize = 0
        btnPagar.Size = New Size(360, 48)
        btnPagar.Location = New Point(30, 286)
        btnPagar.Cursor = Cursors.Hand
        AddHandler btnPagar.MouseEnter, Sub() btnPagar.BackColor = ColorDoradoClaro
        AddHandler btnPagar.MouseLeave, Sub() btnPagar.BackColor = ColorDorado

        lblResultado.Font = New Font("Segoe UI", 9)
        lblResultado.Size = New Size(360, 40)
        lblResultado.Location = New Point(30, 348)
        lblResultado.TextAlign = ContentAlignment.MiddleCenter

        AddHandler cboServicio.SelectedIndexChanged, AddressOf CboServicio_Changed
        AddHandler btnPagar.Click, AddressOf Ejecutar
        AddHandler txtMonto.KeyDown, Sub(s, e2) If e2.KeyCode = Keys.Enter Then Ejecutar(Nothing, Nothing)
    End Sub

    Private Sub EstilarLabel(lbl As Label, texto As String, pos As Point)
        lbl.Text = texto
        lbl.Font = New Font("Segoe UI", 9)
        lbl.ForeColor = ColorSubtexto
        lbl.Size = New Size(360, 22)
        lbl.Location = pos
    End Sub

    Private Sub CboServicio_Changed(sender As Object, e As EventArgs)
        Dim esOtro = cboServicio.SelectedItem.ToString() = "Otro..."
        txtServicioCustom.Visible = esOtro

        Dim offsetY = If(esOtro, 44, 0)
        lblMontoLabel.Location = New Point(30, 200 + offsetY)
        txtMonto.Location = New Point(30, 224 + offsetY)
        btnPagar.Location = New Point(30, 286 + offsetY)
        lblResultado.Location = New Point(30, 348 + offsetY)
    End Sub

    Private Sub Ejecutar(sender As Object, e As EventArgs)
        If Not Cuentas(IndiceActivo).Activa Then
            Mostrar("✘  Operación rechazada. La tarjeta está bloqueada.", False)
            Return
        End If

        Dim servicio As String
        If cboServicio.SelectedItem.ToString() = "Otro..." Then
            servicio = txtServicioCustom.Text.Trim()
            If servicio = "" OrElse servicio = "Escribe el nombre del servicio..." Then
                Mostrar("⚠  Escribe el nombre del servicio.", False)
                Return
            End If
        Else
            servicio = cboServicio.SelectedItem.ToString()
        End If

        Dim monto As Decimal
        If Not Decimal.TryParse(txtMonto.Text.Trim(), monto) OrElse monto <= 0 Then
            Mostrar("⚠  Ingresa un monto válido.", False)
            Return
        End If

        If Not Retirar(IndiceActivo, monto) Then
            Mostrar($"✘  Saldo insuficiente. Disponible: ${Cuentas(IndiceActivo).Saldo:N2}", False)
            Return
        End If

        Dim c = Cuentas(IndiceActivo)
        Dim idx = c.Historial.Count - 1
        c.Historial(idx) = c.Historial(idx).Replace("Retiro", $"Pago de servicio: {servicio}")
        Cuentas(IndiceActivo) = c

        Mostrar($"✔  Pago de {servicio} por ${monto:N2} realizado.", True)
        txtMonto.Clear()
    End Sub

    Private Sub Mostrar(msg As String, ok As Boolean)
        lblResultado.Text = msg
        lblResultado.ForeColor = If(ok, ColorExito, ColorError)
    End Sub

End Class