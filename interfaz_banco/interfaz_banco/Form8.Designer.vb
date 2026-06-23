<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form8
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
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.lblMontoLabel = New System.Windows.Forms.Label()
        Me.lblCodigo = New System.Windows.Forms.Label()
        Me.lblSeparador = New System.Windows.Forms.Label()
        Me.lblCodigoLabel = New System.Windows.Forms.Label()
        Me.lblResultado = New System.Windows.Forms.Label()
        Me.txtMonto = New System.Windows.Forms.TextBox()
        Me.btnGenerar = New System.Windows.Forms.Button()
        Me.txtCodigo = New System.Windows.Forms.TextBox()
        Me.btnCanjear = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Location = New System.Drawing.Point(116, 37)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(39, 13)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Label1"
        '
        'lblMontoLabel
        '
        Me.lblMontoLabel.AutoSize = True
        Me.lblMontoLabel.Location = New System.Drawing.Point(255, 37)
        Me.lblMontoLabel.Name = "lblMontoLabel"
        Me.lblMontoLabel.Size = New System.Drawing.Size(39, 13)
        Me.lblMontoLabel.TabIndex = 1
        Me.lblMontoLabel.Text = "Label2"
        '
        'lblCodigo
        '
        Me.lblCodigo.AutoSize = True
        Me.lblCodigo.Location = New System.Drawing.Point(377, 37)
        Me.lblCodigo.Name = "lblCodigo"
        Me.lblCodigo.Size = New System.Drawing.Size(39, 13)
        Me.lblCodigo.TabIndex = 2
        Me.lblCodigo.Text = "Label3"
        '
        'lblSeparador
        '
        Me.lblSeparador.AutoSize = True
        Me.lblSeparador.Location = New System.Drawing.Point(119, 82)
        Me.lblSeparador.Name = "lblSeparador"
        Me.lblSeparador.Size = New System.Drawing.Size(39, 13)
        Me.lblSeparador.TabIndex = 3
        Me.lblSeparador.Text = "Label4"
        '
        'lblCodigoLabel
        '
        Me.lblCodigoLabel.AutoSize = True
        Me.lblCodigoLabel.Location = New System.Drawing.Point(258, 82)
        Me.lblCodigoLabel.Name = "lblCodigoLabel"
        Me.lblCodigoLabel.Size = New System.Drawing.Size(39, 13)
        Me.lblCodigoLabel.TabIndex = 4
        Me.lblCodigoLabel.Text = "Label5"
        '
        'lblResultado
        '
        Me.lblResultado.AutoSize = True
        Me.lblResultado.Location = New System.Drawing.Point(380, 82)
        Me.lblResultado.Name = "lblResultado"
        Me.lblResultado.Size = New System.Drawing.Size(0, 13)
        Me.lblResultado.TabIndex = 5
        '
        'txtMonto
        '
        Me.txtMonto.Location = New System.Drawing.Point(119, 147)
        Me.txtMonto.Name = "txtMonto"
        Me.txtMonto.Size = New System.Drawing.Size(100, 20)
        Me.txtMonto.TabIndex = 6
        '
        'btnGenerar
        '
        Me.btnGenerar.Location = New System.Drawing.Point(301, 147)
        Me.btnGenerar.Name = "btnGenerar"
        Me.btnGenerar.Size = New System.Drawing.Size(75, 23)
        Me.btnGenerar.TabIndex = 7
        Me.btnGenerar.Text = "Button1"
        Me.btnGenerar.UseVisualStyleBackColor = True
        '
        'txtCodigo
        '
        Me.txtCodigo.Location = New System.Drawing.Point(453, 149)
        Me.txtCodigo.Name = "txtCodigo"
        Me.txtCodigo.Size = New System.Drawing.Size(100, 20)
        Me.txtCodigo.TabIndex = 8
        '
        'btnCanjear
        '
        Me.btnCanjear.Location = New System.Drawing.Point(301, 195)
        Me.btnCanjear.Name = "btnCanjear"
        Me.btnCanjear.Size = New System.Drawing.Size(75, 23)
        Me.btnCanjear.TabIndex = 9
        Me.btnCanjear.Text = "Button1"
        Me.btnCanjear.UseVisualStyleBackColor = True
        '
        'Form8
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnCanjear)
        Me.Controls.Add(Me.txtCodigo)
        Me.Controls.Add(Me.btnGenerar)
        Me.Controls.Add(Me.txtMonto)
        Me.Controls.Add(Me.lblResultado)
        Me.Controls.Add(Me.lblCodigoLabel)
        Me.Controls.Add(Me.lblSeparador)
        Me.Controls.Add(Me.lblCodigo)
        Me.Controls.Add(Me.lblMontoLabel)
        Me.Controls.Add(Me.lblTitulo)
        Me.Name = "Form8"
        Me.Text = "Form8"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblMontoLabel As Label
    Friend WithEvents lblCodigo As Label
    Friend WithEvents lblSeparador As Label
    Friend WithEvents lblCodigoLabel As Label
    Friend WithEvents lblResultado As Label
    Friend WithEvents txtMonto As TextBox
    Friend WithEvents btnGenerar As Button
    Friend WithEvents txtCodigo As TextBox
    Friend WithEvents btnCanjear As Button
End Class
