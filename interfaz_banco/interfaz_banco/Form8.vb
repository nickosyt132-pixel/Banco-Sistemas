Public Class Form8

    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Retiro sin tarjeta"
        Me.Size = New Size(420, 520)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = ColorFondo
        Me.FormBorderStyle = FormBorderStyle.FixedDialog

        ' ── Título ───────────────────────────────────────────────────────────
        lblTitulo.Text = "📵  Retiro sin tarjeta"
        lblTitulo.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitulo.ForeColor = ColorDorado
        lblTitulo.Size = New Size(360, 36)
        lblTitulo.Location = New Point(30, 24)

        ' ── Sección 1: Generar código ─────────────────────────────────────
        EstilarLabel(lblMontoLabel, "Monto a retirar", New Point(30, 84))

        txtMonto.Font = New Font("Segoe UI", 13)
        txtMonto.ForeColor = ColorTexto
        txtMonto.BackColor = ColorTarjeta
        txtMonto.BorderStyle = BorderStyle.FixedSingle
        txtMonto.Size = New Size(360, 38)
        txtMonto.Location = New Point(30, 108)

        btnGenerar.Text = "GENERAR CÓDIGO"
        EstilarBoton(btnGenerar, New Point(30, 162), ColorDorado)

        lblCodigo.Text = ""
        lblCodigo.Font = New Font("Segoe UI", 26, FontStyle.Bold)
        lblCodigo.ForeColor = ColorExito
        lblCodigo.Size = New Size(360, 50)
        lblCodigo.Location = New Point(30, 220)
        lblCodigo.TextAlign = ContentAlignment.MiddleCenter

        ' ── Separador ────────────────────────────────────────────────────────
        lblSeparador.Text = "────────────────────────────"
        lblSeparador.Font = New Font("Segoe UI", 9)
        lblSeparador.ForeColor = ColorSubtexto
        lblSeparador.Size = New Size(360, 20)
        lblSeparador.Location = New Point(30, 278)
        lblSeparador.TextAlign = ContentAlignment.MiddleCenter

        ' ── Sección 2: Canjear código ─────────────────────────────────────
        EstilarLabel(lblCodigoLabel, "Ingresa el código de 6 dígitos", New Point(30, 306))

        txtCodigo.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        txtCodigo.ForeColor = ColorTexto
        txtCodigo.BackColor = ColorTarjeta
        txtCodigo.BorderStyle = BorderStyle.FixedSingle
        txtCodigo.Size = New Size(360, 46)
        txtCodigo.Location = New Point(30, 330)
        txtCodigo.TextAlign = HorizontalAlignment.Center
        txtCodigo.MaxLength = 6

        btnCanjear.Text = "CANJEAR CÓDIGO"
        EstilarBoton(btnCanjear, New Point(30, 392), Color.FromArgb(52, 211, 153))

        lblResultado.Font = New Font("Segoe UI", 9)
        lblResultado.Size = New Size(360, 40)
        lblResultado.Location = New Point(30, 450)
        lblResultado.TextAlign = ContentAlignment.MiddleCenter

        AddHandler btnGenerar.Click, AddressOf Generar
        AddHandler btnCanjear.Click, AddressOf Canjear
        AddHandler txtCodigo.KeyDown, Sub(s, e2) If e2.KeyCode = Keys.Enter Then Canjear(Nothing, Nothing)
    End Sub

    Private Sub EstilarLabel(lbl As Label, texto As String, pos As Point)
        lbl.Text = texto
        lbl.Font = New Font("Segoe UI", 9)
        lbl.ForeColor = ColorSubtexto
        lbl.Size = New Size(360, 22)
        lbl.Location = pos
    End Sub

    Private Sub EstilarBoton(btn As Button, pos As Point, color As Color)
        btn.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btn.ForeColor = ColorFondo
        btn.BackColor = color
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Size = New Size(360, 46)
        btn.Location = pos
        btn.Cursor = Cursors.Hand
    End Sub

    Private Sub Generar(sender As Object, e As EventArgs)
        If Not Cuentas(IndiceActivo).Activa Then
            Mostrar("✘  La tarjeta está bloqueada.", False)
            Return
        End If

        Dim monto As Decimal
        If Not Decimal.TryParse(txtMonto.Text.Trim(), monto) OrElse monto <= 0 Then
            Mostrar("⚠  Ingresa un monto válido.", False)
            Return
        End If

        If monto > Cuentas(IndiceActivo).Saldo Then
            Mostrar("✘  Saldo insuficiente.", False)
            Return
        End If

        Try
            Dim codigo = GenerarCodigoRetiro(IndiceActivo, monto)
            If codigo = "" Then
                Mostrar("✘  No se pudo generar el código.", False)
                Return
            End If
            lblCodigo.Text = codigo
            Mostrar($"✔  Código válido por 10 minutos para retirar ${monto:N2}", True)
        Catch ex As Exception
            Mostrar("✘  Error de conexión.", False)
        End Try
    End Sub

    Private Sub Canjear(sender As Object, e As EventArgs)
        Dim codigo = txtCodigo.Text.Trim()
        If codigo.Length <> 6 Then
            Mostrar("⚠  El código debe ser de 6 dígitos.", False)
            Return
        End If

        Try
            Dim resultado = EjecutarRetiroConCodigo(IndiceActivo, codigo)
            If resultado = "" Then
                lblCodigo.Text = ""
                txtMonto.Clear()
                txtCodigo.Clear()
                Mostrar("✔  Retiro realizado correctamente.", True)
            Else
                Mostrar($"✘  {resultado}", False)
            End If
        Catch ex As Exception
            Mostrar("✘  Error de conexión.", False)
        End Try
    End Sub

    Private Sub Mostrar(msg As String, ok As Boolean)
        lblResultado.Text = msg
        lblResultado.ForeColor = If(ok, ColorExito, ColorError)
    End Sub

End Class