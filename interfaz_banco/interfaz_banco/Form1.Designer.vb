<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lblBanco = New System.Windows.Forms.Label()
        Me.lblSub = New System.Windows.Forms.Label()
        Me.lblNumero = New System.Windows.Forms.Label()
        Me.txtNumero = New System.Windows.Forms.TextBox()
        Me.lblPin = New System.Windows.Forms.Label()
        Me.txtPin = New System.Windows.Forms.TextBox()
        Me.btnEntrar = New System.Windows.Forms.Button()
        Me.lblMensaje = New System.Windows.Forms.Label()
        Me.pnlLinea = New System.Windows.Forms.Panel()
        Me.SuspendLayout()
        '
        'lblBanco
        '
        Me.lblBanco.AutoSize = True
        Me.lblBanco.Location = New System.Drawing.Point(224, 18)
        Me.lblBanco.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblBanco.Name = "lblBanco"
        Me.lblBanco.Size = New System.Drawing.Size(101, 13)
        Me.lblBanco.TabIndex = 0
        Me.lblBanco.Text = "BANCO SISTEMAS"
        '
        'lblSub
        '
        Me.lblSub.AutoSize = True
        Me.lblSub.Location = New System.Drawing.Point(230, 73)
        Me.lblSub.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblSub.Name = "lblSub"
        Me.lblSub.Size = New System.Drawing.Size(107, 13)
        Me.lblSub.TabIndex = 1
        Me.lblSub.Text = "Banca Digital Segura"
        '
        'lblNumero
        '
        Me.lblNumero.AutoSize = True
        Me.lblNumero.Location = New System.Drawing.Point(230, 94)
        Me.lblNumero.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblNumero.Name = "lblNumero"
        Me.lblNumero.Size = New System.Drawing.Size(95, 13)
        Me.lblNumero.TabIndex = 2
        Me.lblNumero.Text = "Número de cuenta"
        '
        'txtNumero
        '
        Me.txtNumero.Location = New System.Drawing.Point(186, 110)
        Me.txtNumero.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(207, 20)
        Me.txtNumero.TabIndex = 3
        '
        'lblPin
        '
        Me.lblPin.AutoSize = True
        Me.lblPin.Location = New System.Drawing.Point(269, 143)
        Me.lblPin.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPin.Name = "lblPin"
        Me.lblPin.Size = New System.Drawing.Size(21, 13)
        Me.lblPin.TabIndex = 4
        Me.lblPin.Text = "pin"
        '
        'txtPin
        '
        Me.txtPin.Location = New System.Drawing.Point(196, 205)
        Me.txtPin.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtPin.Name = "txtPin"
        Me.txtPin.Size = New System.Drawing.Size(182, 20)
        Me.txtPin.TabIndex = 5
        '
        'btnEntrar
        '
        Me.btnEntrar.Location = New System.Drawing.Point(268, 258)
        Me.btnEntrar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnEntrar.Name = "btnEntrar"
        Me.btnEntrar.Size = New System.Drawing.Size(56, 19)
        Me.btnEntrar.TabIndex = 6
        Me.btnEntrar.Text = "INGRESAR"
        Me.btnEntrar.UseVisualStyleBackColor = True
        '
        'lblMensaje
        '
        Me.lblMensaje.AutoSize = True
        Me.lblMensaje.Location = New System.Drawing.Point(259, 177)
        Me.lblMensaje.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblMensaje.Name = "lblMensaje"
        Me.lblMensaje.Size = New System.Drawing.Size(7, 13)
        Me.lblMensaje.TabIndex = 7
        Me.lblMensaje.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'pnlLinea
        '
        Me.pnlLinea.Location = New System.Drawing.Point(410, 73)
        Me.pnlLinea.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.pnlLinea.Name = "pnlLinea"
        Me.pnlLinea.Size = New System.Drawing.Size(150, 81)
        Me.pnlLinea.TabIndex = 8
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 366)
        Me.Controls.Add(Me.pnlLinea)
        Me.Controls.Add(Me.lblMensaje)
        Me.Controls.Add(Me.btnEntrar)
        Me.Controls.Add(Me.txtPin)
        Me.Controls.Add(Me.lblPin)
        Me.Controls.Add(Me.txtNumero)
        Me.Controls.Add(Me.lblNumero)
        Me.Controls.Add(Me.lblSub)
        Me.Controls.Add(Me.lblBanco)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblBanco As Label
    Friend WithEvents lblSub As Label
    Friend WithEvents lblNumero As Label
    Friend WithEvents txtNumero As TextBox
    Friend WithEvents lblPin As Label
    Friend WithEvents txtPin As TextBox
    Friend WithEvents btnEntrar As Button
    Friend WithEvents lblMensaje As Label
    Friend WithEvents pnlLinea As Panel
End Class
