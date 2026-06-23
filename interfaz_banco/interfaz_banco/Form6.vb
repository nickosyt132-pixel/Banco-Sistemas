Public Class Form6

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Banco Sistemas — Registro"
        Me.Size = New Size(460, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = ColorFondo

        lblTitulo.Text = "Crear cuenta"
        lblTitulo.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        lblTitulo.ForeColor = ColorDorado
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        lblTitulo.Size = New Size(400, 50)
        lblTitulo.Location = New Point(30, 40)

        lblSub.Text = "Completa tus datos para registrarte"
        lblSub.Font = New Font("Segoe UI", 10)
        lblSub.ForeColor = ColorSubtexto
        lblSub.TextAlign = ContentAlignment.MiddleCenter
        lblSub.Size = New Size(400, 24)
        lblSub.Location = New Point(30, 92)

        pnlLinea.Size = New Size(60, 3)
        pnlLinea.Location = New Point(200, 122)
        pnlLinea.BackColor = ColorDorado

        EstilarLabel(lblNombre, "Nombre completo", New Point(60, 160))
        EstilarTextBox(txtNombre, New Point(60, 186), False)

        EstilarLabel(lblNumero, "Número de cuenta", New Point(60, 244))
        EstilarTextBox(txtNumero, New Point(60, 270), False)

        EstilarLabel(lblPin, "PIN (4 dígitos)", New Point(60, 328))
        EstilarTextBox(txtPin, New Point(60, 354), True)

        EstilarLabel(lblPinConfirm, "Confirmar PIN", New Point(60, 412))
        EstilarTextBox(txtPinConfirm, New Point(60, 438), True)

        btnRegistrar.Text = "REGISTRARME"
        btnRegistrar.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnRegistrar.ForeColor = ColorFondo
        btnRegistrar.BackColor = ColorDorado
        btnRegistrar.FlatStyle = FlatStyle.Flat
        btnRegistrar.FlatAppearance.BorderSize = 0
        btnRegistrar.Size = New Size(340, 48)
        btnRegistrar.Location = New Point(60, 500)
        btnRegistrar.Cursor = Cursors.Hand
        AddHandler btnRegistrar.MouseEnter, Sub() btnRegistrar.BackColor = ColorDoradoClaro
        AddHandler btnRegistrar.MouseLeave, Sub() btnRegistrar.BackColor = ColorDorado

        lblMensaje.Font = New Font("Segoe UI", 9)
        lblMensaje.Size = New Size(340, 40)
        lblMensaje.Location = New Point(60, 558)
        lblMensaje.TextAlign = ContentAlignment.MiddleCenter
        lblMensaje.ForeColor = ColorError

        lblVolver.Text = "¿Ya tienes cuenta?  Inicia sesión"
        lblVolver.Font = New Font("Segoe UI", 9, FontStyle.Underline)
        lblVolver.ForeColor = ColorSubtexto
        lblVolver.TextAlign = ContentAlignment.MiddleCenter
        lblVolver.Size = New Size(340, 24)
        lblVolver.Location = New Point(60, 606)
        lblVolver.Cursor = Cursors.Hand

        AddHandler btnRegistrar.Click, AddressOf btnRegistrar_Click
        AddHandler lblVolver.Click, AddressOf VolverALogin
        AddHandler txtPinConfirm.KeyDown, Sub(s, e2) If e2.KeyCode = Keys.Enter Then btnRegistrar_Click(Nothing, Nothing)
    End Sub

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

    Private Sub btnRegistrar_Click(sender As Object, e As EventArgs)
        Dim nombre = txtNombre.Text.Trim()
        Dim numero = txtNumero.Text.Trim()
        Dim pin = txtPin.Text.Trim()
        Dim pinConfirm = txtPinConfirm.Text.Trim()

        If nombre = "" OrElse numero = "" OrElse pin = "" Then
            Mostrar("⚠  Completa todos los campos.")
            Return
        End If

        Dim esNumerico = True
        For Each ch In pin
            If Not Char.IsDigit(ch) Then esNumerico = False
        Next
        If pin.Length <> 4 OrElse Not esNumerico Then
            Mostrar("⚠  El PIN debe ser de 4 dígitos numéricos.")
            Return
        End If

        If pin <> pinConfirm Then
            Mostrar("⚠  Los PIN no coinciden.")
            Return
        End If

        Try
            If Not RegistrarCuenta(numero, nombre, pin) Then
                Mostrar("⚠  Ese número de cuenta ya existe.")
                Return
            End If
        Catch ex As Exception
            Mostrar("✘  Error de conexión con la base de datos.")
            Return
        End Try

        MessageBox.Show($"Cuenta {numero} creada con éxito. Ya puedes iniciar sesión.",
                        "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
        VolverALogin(Nothing, Nothing)
    End Sub

    Private Sub Mostrar(msg As String)
        lblMensaje.Text = msg
        lblMensaje.ForeColor = ColorError
    End Sub

    Private Sub VolverALogin(sender As Object, e As EventArgs)
        Dim login As New Form1()
        login.Show()
        Me.Close()
    End Sub

    Private Sub lblMensaje_Click(sender As Object, e As EventArgs) Handles lblMensaje.Click

    End Sub

    Private Sub txtNumero_TextChanged(sender As Object, e As EventArgs) 

    End Sub
End Class