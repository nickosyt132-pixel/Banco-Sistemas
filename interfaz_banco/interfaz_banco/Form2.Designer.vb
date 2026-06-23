<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblBienvenida = New System.Windows.Forms.Label()
        Me.lblCuenta = New System.Windows.Forms.Label()
        Me.lblSaldoTitulo = New System.Windows.Forms.Label()
        Me.lblSaldo = New System.Windows.Forms.Label()
        Me.btnDeposito = New System.Windows.Forms.Button()
        Me.btnRetiro = New System.Windows.Forms.Button()
        Me.btnTransferencia = New System.Windows.Forms.Button()
        Me.btnHistorial = New System.Windows.Forms.Button()
        Me.btnSalir = New System.Windows.Forms.Button()
        Me.pnlTarjeta = New System.Windows.Forms.Panel()
        Me.SuspendLayout()
        '
        'lblBienvenida
        '
        Me.lblBienvenida.AutoSize = True
        Me.lblBienvenida.Location = New System.Drawing.Point(250, 15)
        Me.lblBienvenida.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblBienvenida.Name = "lblBienvenida"
        Me.lblBienvenida.Size = New System.Drawing.Size(66, 13)
        Me.lblBienvenida.TabIndex = 0
        Me.lblBienvenida.Text = "¡Bienvenido!"
        '
        'lblCuenta
        '
        Me.lblCuenta.AutoSize = True
        Me.lblCuenta.Location = New System.Drawing.Point(75, 83)
        Me.lblCuenta.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCuenta.Name = "lblCuenta"
        Me.lblCuenta.Size = New System.Drawing.Size(59, 13)
        Me.lblCuenta.TabIndex = 1
        Me.lblCuenta.Text = "Tu cuenta:"
        '
        'lblSaldoTitulo
        '
        Me.lblSaldoTitulo.AutoSize = True
        Me.lblSaldoTitulo.Location = New System.Drawing.Point(85, 126)
        Me.lblSaldoTitulo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblSaldoTitulo.Name = "lblSaldoTitulo"
        Me.lblSaldoTitulo.Size = New System.Drawing.Size(37, 13)
        Me.lblSaldoTitulo.TabIndex = 2
        Me.lblSaldoTitulo.Text = "Saldo:"
        '
        'lblSaldo
        '
        Me.lblSaldo.AutoSize = True
        Me.lblSaldo.Location = New System.Drawing.Point(94, 168)
        Me.lblSaldo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblSaldo.Name = "lblSaldo"
        Me.lblSaldo.Size = New System.Drawing.Size(13, 13)
        Me.lblSaldo.TabIndex = 3
        Me.lblSaldo.Text = "$"
        '
        'btnDeposito
        '
        Me.btnDeposito.Location = New System.Drawing.Point(110, 213)
        Me.btnDeposito.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnDeposito.Name = "btnDeposito"
        Me.btnDeposito.Size = New System.Drawing.Size(76, 26)
        Me.btnDeposito.TabIndex = 4
        Me.btnDeposito.Text = "Depositar"
        Me.btnDeposito.UseVisualStyleBackColor = True
        '
        'btnRetiro
        '
        Me.btnRetiro.Location = New System.Drawing.Point(221, 217)
        Me.btnRetiro.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnRetiro.Name = "btnRetiro"
        Me.btnRetiro.Size = New System.Drawing.Size(56, 19)
        Me.btnRetiro.TabIndex = 5
        Me.btnRetiro.Text = "Retirar"
        Me.btnRetiro.UseVisualStyleBackColor = True
        '
        'btnTransferencia
        '
        Me.btnTransferencia.Location = New System.Drawing.Point(319, 217)
        Me.btnTransferencia.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnTransferencia.Name = "btnTransferencia"
        Me.btnTransferencia.Size = New System.Drawing.Size(81, 19)
        Me.btnTransferencia.TabIndex = 6
        Me.btnTransferencia.Text = "Transferir"
        Me.btnTransferencia.UseVisualStyleBackColor = True
        '
        'btnHistorial
        '
        Me.btnHistorial.Location = New System.Drawing.Point(147, 271)
        Me.btnHistorial.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnHistorial.Name = "btnHistorial"
        Me.btnHistorial.Size = New System.Drawing.Size(103, 19)
        Me.btnHistorial.TabIndex = 7
        Me.btnHistorial.Text = "Transacciones"
        Me.btnHistorial.UseVisualStyleBackColor = True
        '
        'btnSalir
        '
        Me.btnSalir.Location = New System.Drawing.Point(319, 271)
        Me.btnSalir.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(56, 19)
        Me.btnSalir.TabIndex = 8
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.UseVisualStyleBackColor = True
        '
        'pnlTarjeta
        '
        Me.pnlTarjeta.Location = New System.Drawing.Point(397, 15)
        Me.pnlTarjeta.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.pnlTarjeta.Name = "pnlTarjeta"
        Me.pnlTarjeta.Size = New System.Drawing.Size(150, 81)
        Me.pnlTarjeta.TabIndex = 9
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 366)
        Me.Controls.Add(Me.pnlTarjeta)
        Me.Controls.Add(Me.btnSalir)
        Me.Controls.Add(Me.btnHistorial)
        Me.Controls.Add(Me.btnTransferencia)
        Me.Controls.Add(Me.btnRetiro)
        Me.Controls.Add(Me.btnDeposito)
        Me.Controls.Add(Me.lblSaldo)
        Me.Controls.Add(Me.lblSaldoTitulo)
        Me.Controls.Add(Me.lblCuenta)
        Me.Controls.Add(Me.lblBienvenida)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "Form2"
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblBienvenida As Label
    Friend WithEvents lblCuenta As Label
    Friend WithEvents lblSaldoTitulo As Label
    Friend WithEvents lblSaldo As Label
    Friend WithEvents btnDeposito As Button
    Friend WithEvents btnRetiro As Button
    Friend WithEvents btnTransferencia As Button
    Friend WithEvents btnHistorial As Button
    Friend WithEvents btnSalir As Button
    Friend WithEvents pnlTarjeta As Panel
End Class
