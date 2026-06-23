Public Class Form2

    Private WithEvents btnRetiroSinTarjeta As New Button()
    Private WithEvents btnPagoServicios As New Button()

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Banco Sistemas — Panel Principal"
        Me.Size = New Size(520, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = ColorFondo

        ' ── Encabezado ───────────────────────────────────────────────────────
        Dim pnlHeader As New Panel()
        pnlHeader.Size = New Size(520, 70)
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.BackColor = ColorPanel
        Me.Controls.Add(pnlHeader)

        Dim lblLogo As New Label()
        lblLogo.Text = "⬡  BANCO SISTEMAS"
        lblLogo.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblLogo.ForeColor = ColorDorado
        lblLogo.Location = New Point(20, 18)
        lblLogo.AutoSize = True
        pnlHeader.Controls.Add(lblLogo)

        Dim lblHora As New Label()
        lblHora.Name = "lblHora"
        lblHora.Font = New Font("Segoe UI", 8)
        lblHora.ForeColor = ColorSubtexto
        lblHora.Location = New Point(380, 26)
        lblHora.AutoSize = True
        pnlHeader.Controls.Add(lblHora)

        ' ── Tarjeta de saldo ─────────────────────────────────────────────────
        pnlTarjeta.Size = New Size(460, 170)
        pnlTarjeta.Location = New Point(30, 90)
        pnlTarjeta.BackColor = ColorTarjeta
        DibujarBordeRedondeado(pnlTarjeta)

        lblBienvenida.Font = New Font("Segoe UI", 9)
        lblBienvenida.ForeColor = ColorSubtexto
        lblBienvenida.Location = New Point(20, 18)
        lblBienvenida.AutoSize = True

        lblCuenta.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblCuenta.ForeColor = ColorTexto
        lblCuenta.Location = New Point(20, 40)
        lblCuenta.AutoSize = True

        lblSaldoTitulo.Text = "Saldo disponible"
        lblSaldoTitulo.Font = New Font("Segoe UI", 9)
        lblSaldoTitulo.ForeColor = ColorSubtexto
        lblSaldoTitulo.Location = New Point(20, 90)
        lblSaldoTitulo.AutoSize = True

        lblSaldo.Font = New Font("Segoe UI", 30, FontStyle.Bold)
        lblSaldo.ForeColor = ColorDorado
        lblSaldo.Location = New Point(16, 108)
        lblSaldo.AutoSize = True

        ' ── Botón tarjeta dentro del panel ───────────────────────────────────
        Dim btnEstadoTarjeta As New Button()
        btnEstadoTarjeta.Name = "btnEstadoTarjeta"
        btnEstadoTarjeta.Text = "🔒"
        btnEstadoTarjeta.Font = New Font("Segoe UI", 13)
        btnEstadoTarjeta.ForeColor = ColorDorado
        btnEstadoTarjeta.BackColor = Color.Transparent
        btnEstadoTarjeta.FlatStyle = FlatStyle.Flat
        btnEstadoTarjeta.FlatAppearance.BorderSize = 0
        btnEstadoTarjeta.Size = New Size(40, 40)
        btnEstadoTarjeta.Location = New Point(408, 10)
        btnEstadoTarjeta.Cursor = Cursors.Hand
        AddHandler btnEstadoTarjeta.Click, Sub() AbrirForm(New Form7())

        pnlTarjeta.Controls.AddRange({lblBienvenida, lblCuenta, lblSaldoTitulo, lblSaldo, btnEstadoTarjeta})
        Me.Controls.Add(pnlTarjeta)

        ' ── Botones de operación ─────────────────────────────────────────────
        Dim ops = {
            ("💳  Depósito", btnDeposito, Color.FromArgb(52, 211, 153), Color.FromArgb(10, 25, 47)),
            ("💸  Retiro", btnRetiro, Color.FromArgb(248, 113, 113), Color.FromArgb(10, 25, 47)),
            ("🔄  Transferencia", btnTransferencia, ColorDorado, ColorFondo),
            ("📋  Historial", btnHistorial, ColorTarjeta, ColorTexto),
            ("📵  Retiro s/tarjeta", btnRetiroSinTarjeta, ColorTarjeta, ColorTexto),
            ("🧾  Servicios", btnPagoServicios, ColorTarjeta, ColorTexto)
        }

        Dim startY = 280
        For i = 0 To ops.Length - 1
            Dim texto = ops(i).Item1
            Dim btn = ops(i).Item2
            Dim bg = ops(i).Item3
            Dim fg = ops(i).Item4

            btn.Text = texto
            btn.Font = New Font("Segoe UI", 11, FontStyle.Bold)
            btn.ForeColor = fg
            btn.BackColor = bg
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Size = New Size(210, 70)

            Dim fila = i \ 2
            Dim columna = i Mod 2
            btn.Location = New Point(30 + columna * 230, startY + fila * 90)
            btn.Cursor = Cursors.Hand

            Me.Controls.Add(btn)
        Next

        ' ── Botón salir ──────────────────────────────────────────────────────
        btnSalir.Text = "Cerrar sesión"
        btnSalir.Font = New Font("Segoe UI", 9)
        btnSalir.ForeColor = ColorSubtexto
        btnSalir.BackColor = Color.Transparent
        btnSalir.FlatStyle = FlatStyle.Flat
        btnSalir.FlatAppearance.BorderSize = 0
        btnSalir.Size = New Size(460, 36)
        btnSalir.Location = New Point(30, 610)
        btnSalir.Cursor = Cursors.Hand
        Me.Controls.Add(btnSalir)

        ' ── Timer para reloj ─────────────────────────────────────────────────
        Dim tmr As New Timer()
        tmr.Interval = 1000
        AddHandler tmr.Tick, Sub()
                                 Dim h = CType(pnlHeader.Controls("lblHora"), Label)
                                 If h IsNot Nothing Then h.Text = DateTime.Now.ToString("HH:mm:ss")
                             End Sub
        tmr.Start()

        ActualizarDatos()

        AddHandler btnDeposito.Click, Sub() AbrirForm(New Form3())
        AddHandler btnRetiro.Click, Sub() AbrirForm(New Form4())
        AddHandler btnTransferencia.Click, Sub() AbrirForm(New Form5())
        AddHandler btnHistorial.Click, AddressOf MostrarHistorial
        AddHandler btnSalir.Click, AddressOf Salir
        AddHandler btnRetiroSinTarjeta.Click, Sub() AbrirForm(New Form8())
        AddHandler btnPagoServicios.Click, Sub() AbrirForm(New Form9())
    End Sub

    Public Sub ActualizarDatos()
        Dim c = Cuentas(IndiceActivo)
        lblBienvenida.Text = "Bienvenido,"
        lblCuenta.Text = $"{c.Titular}   •   Cuenta N° {c.Numero}"
        lblSaldo.Text = $"${c.Saldo:N2}"
    End Sub

    Private Sub AbrirForm(frm As Form)
        frm.Owner = Me
        frm.ShowDialog()
        ActualizarDatos()
    End Sub

    Private Sub MostrarHistorial(sender As Object, e As EventArgs)
        Dim hist = Cuentas(IndiceActivo).Historial
        If hist.Count = 0 Then
            MessageBox.Show("Sin movimientos registrados.", "Historial", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim frm As New Form()
        frm.Text = "Historial de movimientos"
        frm.Size = New Size(480, 420)
        frm.StartPosition = FormStartPosition.CenterParent
        frm.BackColor = ColorFondo
        frm.FormBorderStyle = FormBorderStyle.FixedDialog

        Dim lst As New ListBox()
        lst.Font = New Font("Consolas", 9)
        lst.BackColor = ColorTarjeta
        lst.ForeColor = ColorTexto
        lst.BorderStyle = BorderStyle.None
        lst.Dock = DockStyle.Fill
        For Each mov In hist
            lst.Items.Add(mov)
        Next
        frm.Controls.Add(lst)
        frm.ShowDialog()
    End Sub

    Private Sub Salir(sender As Object, e As EventArgs)
        IndiceActivo = -1
        IntentosFallidos = 0
        Dim login As New Form1()
        login.Show()
        Me.Hide()
    End Sub

    Private Sub DibujarBordeRedondeado(pnl As Panel)
        AddHandler pnl.Paint, Sub(s, ev)
                                  Dim g = ev.Graphics
                                  g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                                  Dim rect = New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
                                  Dim pen As New Pen(ColorDorado, 1.5)
                                  g.DrawRoundedRectangle(pen, rect, 12)
                              End Sub
    End Sub

    Private Sub lblSaldo_Click(sender As Object, e As EventArgs) Handles lblSaldo.Click

    End Sub

End Class

' Extensión para rectángulo redondeado
Module GraphicsExtensions
    <System.Runtime.CompilerServices.Extension>
    Public Sub DrawRoundedRectangle(g As Graphics, pen As Pen, rect As Rectangle, radius As Integer)
        Dim path As New Drawing2D.GraphicsPath()
        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseAllFigures()
        g.DrawPath(pen, path)
    End Sub
End Module