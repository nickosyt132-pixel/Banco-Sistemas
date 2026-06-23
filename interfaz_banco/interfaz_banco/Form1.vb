Imports System.Drawing.Drawing2D
Imports System.Windows

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarCuentas()
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos:" & vbCrLf & ex.Message,
                            "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
            Return
        End Try

        ' ── Ventana ──────────────────────────────────────────────────────────
        Me.Text = "Banco Sistemas — Acceso"
        Me.Size = New Size(460, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = ColorFondo

        ' ── Logo / título ────────────────────────────────────────────────────
        lblBanco.Font = New Font("Segoe UI", 26, FontStyle.Bold)
        lblBanco.ForeColor = ColorDorado
        lblBanco.TextAlign = ContentAlignment.MiddleCenter
        lblBanco.Size = New Size(400, 50)
        lblBanco.Location = New Point(30, 60)

        lblSub.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        lblSub.ForeColor = ColorSubtexto
        lblSub.TextAlign = ContentAlignment.MiddleCenter
        lblSub.Size = New Size(400, 24)
        lblSub.Location = New Point(30, 112)

        ' ── Línea dorada ─────────────────────────────────────────────────────
        pnlLinea.Size = New Size(60, 3)
        pnlLinea.Location = New Point(200, 142)
        pnlLinea.BackColor = ColorDorado

        ' ── Campos ───────────────────────────────────────────────────────────
        EstilarLabel(lblNumero, "Número de cuenta", New Point(60, 200))
        EstilarTextBox(txtNumero, New Point(60, 226), False)

        EstilarLabel(lblPin, "PIN", New Point(60, 290))
        EstilarTextBox(txtPin, New Point(60, 316), True)

        ' ── Botón ────────────────────────────────────────────────────────────
        EstilarBoton(btnEntrar, New Point(60, 390))

        ' ── Mensaje ──────────────────────────────────────────────────────────
        lblMensaje.Font = New Font("Segoe UI", 9)
        lblMensaje.Size = New Size(340, 30)
        lblMensaje.Location = New Point(60, 450)
        lblMensaje.TextAlign = ContentAlignment.MiddleCenter
        lblMensaje.ForeColor = ColorError

        ' ── Link a registro ─────────────────────────────────────────────────
        Dim lblRegistro As New Label()
        lblRegistro.Text = "¿No tienes cuenta?  Regístrate"
        lblRegistro.Font = New Font("Segoe UI", 9, FontStyle.Underline)
        lblRegistro.ForeColor = ColorDorado
        lblRegistro.TextAlign = ContentAlignment.MiddleCenter
        lblRegistro.Size = New Size(340, 24)
        lblRegistro.Location = New Point(60, 490)
        lblRegistro.Cursor = Cursors.Hand
        Me.Controls.Add(lblRegistro)
        AddHandler lblRegistro.Click, Sub()
                                          Dim reg As New Form6()
                                          reg.Show()
                                          Me.Hide()
                                      End Sub

        ' ── Crédito ──────────────────────────────────────────────────────────
        Dim lblCredito As New Label()
        lblCredito.Text = "© 2025 Banco Sistemas  |  Transacciones protegidas"
        lblCredito.Font = New Font("Segoe UI", 7.5)
        lblCredito.ForeColor = ColorSubtexto
        lblCredito.TextAlign = ContentAlignment.MiddleCenter
        lblCredito.Size = New Size(400, 20)
        lblCredito.Location = New Point(30, 530)
        Me.Controls.Add(lblCredito)

        AddHandler btnEntrar.Click, AddressOf btnEntrar_Click
        AddHandler txtPin.KeyDown, AddressOf txtPin_KeyDown
    End Sub

    ' ── Helpers de estilo ─────────────────────────────────────────────────────
    Private Sub EstilarLabel(lbl As Label, texto As String, pos As Point)
        lbl.Text = texto
        lbl.Font = New Font("Segoe UI", 9, FontStyle.Regular)
        lbl.ForeColor = ColorSubtexto
        lbl.Size = New Size(340, 22)
        lbl.Location = pos
    End Sub

    Private Sub EstilarTextBox(txt As TextBox, pos As Point, esPassword As Boolean)
        txt.Font = New Font("Segoe UI", 13)
        txt.ForeColor = ColorTexto
        txt.BackColor = ColorTarjeta
        txt.BorderStyle = BorderStyle.FixedSingle
        txt.Size = New Size(340, 38)
        txt.Location = pos
        If esPassword Then txt.PasswordChar = "●"
    End Sub

    Private Sub EstilarBoton(btn As Button, pos As Point)
        btn.Text = "INGRESAR"
        btn.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btn.ForeColor = ColorFondo
        btn.BackColor = ColorDorado
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Size = New Size(340, 48)
        btn.Location = pos
        btn.Cursor = Cursors.Hand
        AddHandler btn.MouseEnter, Sub() btn.BackColor = ColorDoradoClaro
        AddHandler btn.MouseLeave, Sub() btn.BackColor = ColorDorado
    End Sub

    ' ── Lógica de login ───────────────────────────────────────────────────────
    Private Sub txtPin_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then btnEntrar_Click(Nothing, Nothing)
    End Sub

    Private Sub btnEntrar_Click(sender As Object, e As EventArgs)
        Dim numero = txtNumero.Text.Trim()
        Dim pin = txtPin.Text.Trim()
        Dim idx = BuscarCuenta(numero)

        If idx = -1 Then
            Mostrar("Número de cuenta no encontrado.", False)
            Sacudir(Me)
            Return
        End If

        If Cuentas(idx).PIN <> pin Then
            IntentosFallidos += 1
            If IntentosFallidos >= 3 Then
                MessageBox.Show("Cuenta bloqueada por 3 intentos fallidos.  Contacte a sucursal.",
                                "Acceso bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
            End If
            Mostrar($"PIN incorrecto. Intento {IntentosFallidos}/3.", False)
            Sacudir(Me)
            txtPin.Clear()
            Return
        End If

        ' Acceso correcto
        IntentosFallidos = 0
        IndiceActivo = idx
        RegistrarMovimiento(idx, "Inicio de sesión")

        Dim dash As New Form2()
        dash.Show()
        Me.Hide()
    End Sub

    Private Sub Mostrar(msg As String, exito As Boolean)
        lblMensaje.Text = msg
        lblMensaje.ForeColor = If(exito, ColorExito, ColorError)
    End Sub

    Private Async Sub Sacudir(frm As Form)
        Dim ox = frm.Left
        For i = 1 To 5
            frm.Left = ox + 8
            Await Task.Delay(30)
            frm.Left = ox - 8
            Await Task.Delay(30)
        Next
        frm.Left = ox
    End Sub

End Class