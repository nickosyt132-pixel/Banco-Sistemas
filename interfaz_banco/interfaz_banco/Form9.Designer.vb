<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form9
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
        Me.lblServicioLabel = New System.Windows.Forms.Label()
        Me.cboServicio = New System.Windows.Forms.ComboBox()
        Me.txtServicioCustom = New System.Windows.Forms.TextBox()
        Me.lblMontoLabel = New System.Windows.Forms.Label()
        Me.txtMonto = New System.Windows.Forms.TextBox()
        Me.btnPagar = New System.Windows.Forms.Button()
        Me.lblResultado = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Location = New System.Drawing.Point(327, 38)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(39, 13)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Label1"
        '
        'lblServicioLabel
        '
        Me.lblServicioLabel.AutoSize = True
        Me.lblServicioLabel.Location = New System.Drawing.Point(158, 85)
        Me.lblServicioLabel.Name = "lblServicioLabel"
        Me.lblServicioLabel.Size = New System.Drawing.Size(39, 13)
        Me.lblServicioLabel.TabIndex = 1
        Me.lblServicioLabel.Text = "Label1"
        '
        'cboServicio
        '
        Me.cboServicio.FormattingEnabled = True
        Me.cboServicio.Location = New System.Drawing.Point(330, 168)
        Me.cboServicio.Name = "cboServicio"
        Me.cboServicio.Size = New System.Drawing.Size(121, 21)
        Me.cboServicio.TabIndex = 2
        '
        'txtServicioCustom
        '
        Me.txtServicioCustom.Location = New System.Drawing.Point(341, 217)
        Me.txtServicioCustom.Name = "txtServicioCustom"
        Me.txtServicioCustom.Size = New System.Drawing.Size(100, 20)
        Me.txtServicioCustom.TabIndex = 3
        '
        'lblMontoLabel
        '
        Me.lblMontoLabel.AutoSize = True
        Me.lblMontoLabel.Location = New System.Drawing.Point(161, 134)
        Me.lblMontoLabel.Name = "lblMontoLabel"
        Me.lblMontoLabel.Size = New System.Drawing.Size(39, 13)
        Me.lblMontoLabel.TabIndex = 4
        Me.lblMontoLabel.Text = "Label1"
        '
        'txtMonto
        '
        Me.txtMonto.Location = New System.Drawing.Point(341, 255)
        Me.txtMonto.Name = "txtMonto"
        Me.txtMonto.Size = New System.Drawing.Size(100, 20)
        Me.txtMonto.TabIndex = 5
        '
        'btnPagar
        '
        Me.btnPagar.Location = New System.Drawing.Point(353, 308)
        Me.btnPagar.Name = "btnPagar"
        Me.btnPagar.Size = New System.Drawing.Size(75, 23)
        Me.btnPagar.TabIndex = 6
        Me.btnPagar.Text = "Button1"
        Me.btnPagar.UseVisualStyleBackColor = True
        '
        'lblResultado
        '
        Me.lblResultado.AutoSize = True
        Me.lblResultado.Location = New System.Drawing.Point(164, 175)
        Me.lblResultado.Name = "lblResultado"
        Me.lblResultado.Size = New System.Drawing.Size(0, 13)
        Me.lblResultado.TabIndex = 7
        '
        'Form9
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblResultado)
        Me.Controls.Add(Me.btnPagar)
        Me.Controls.Add(Me.txtMonto)
        Me.Controls.Add(Me.lblMontoLabel)
        Me.Controls.Add(Me.txtServicioCustom)
        Me.Controls.Add(Me.cboServicio)
        Me.Controls.Add(Me.lblServicioLabel)
        Me.Controls.Add(Me.lblTitulo)
        Me.Name = "Form9"
        Me.Text = "Form9"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblServicioLabel As Label
    Friend WithEvents cboServicio As ComboBox
    Friend WithEvents txtServicioCustom As TextBox
    Friend WithEvents lblMontoLabel As Label
    Friend WithEvents txtMonto As TextBox
    Friend WithEvents btnPagar As Button
    Friend WithEvents lblResultado As Label
End Class
