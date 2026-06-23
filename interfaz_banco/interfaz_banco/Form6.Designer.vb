<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Me.lblSub = New System.Windows.Forms.Label()
        Me.pnlLinea = New System.Windows.Forms.Panel()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.lblNumero = New System.Windows.Forms.Label()
        Me.lblPin = New System.Windows.Forms.Label()
        Me.lblPinConfirm = New System.Windows.Forms.Label()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.txtPin = New System.Windows.Forms.TextBox()
        Me.txtPinConfirm = New System.Windows.Forms.TextBox()
        Me.btnRegistrar = New System.Windows.Forms.Button()
        Me.lblMensaje = New System.Windows.Forms.Label()
        Me.lblVolver = New System.Windows.Forms.LinkLabel()
        Me.txtNumero = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Location = New System.Drawing.Point(360, 40)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(39, 13)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Label1"
        '
        'lblSub
        '
        Me.lblSub.AutoSize = True
        Me.lblSub.Location = New System.Drawing.Point(360, 70)
        Me.lblSub.Name = "lblSub"
        Me.lblSub.Size = New System.Drawing.Size(39, 13)
        Me.lblSub.TabIndex = 1
        Me.lblSub.Text = "Label1"
        '
        'pnlLinea
        '
        Me.pnlLinea.Location = New System.Drawing.Point(547, 12)
        Me.pnlLinea.Name = "pnlLinea"
        Me.pnlLinea.Size = New System.Drawing.Size(200, 100)
        Me.pnlLinea.TabIndex = 2
        '
        'lblNombre
        '
        Me.lblNombre.AutoSize = True
        Me.lblNombre.Location = New System.Drawing.Point(107, 134)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Size = New System.Drawing.Size(39, 13)
        Me.lblNombre.TabIndex = 3
        Me.lblNombre.Text = "Label1"
        '
        'lblNumero
        '
        Me.lblNumero.AutoSize = True
        Me.lblNumero.Location = New System.Drawing.Point(110, 173)
        Me.lblNumero.Name = "lblNumero"
        Me.lblNumero.Size = New System.Drawing.Size(39, 13)
        Me.lblNumero.TabIndex = 4
        Me.lblNumero.Text = "Label2"
        '
        'lblPin
        '
        Me.lblPin.AutoSize = True
        Me.lblPin.Location = New System.Drawing.Point(110, 209)
        Me.lblPin.Name = "lblPin"
        Me.lblPin.Size = New System.Drawing.Size(39, 13)
        Me.lblPin.TabIndex = 5
        Me.lblPin.Text = "Label3"
        '
        'lblPinConfirm
        '
        Me.lblPinConfirm.AutoSize = True
        Me.lblPinConfirm.Location = New System.Drawing.Point(110, 242)
        Me.lblPinConfirm.Name = "lblPinConfirm"
        Me.lblPinConfirm.Size = New System.Drawing.Size(39, 13)
        Me.lblPinConfirm.TabIndex = 6
        Me.lblPinConfirm.Text = "Label4"
        '
        'txtNombre
        '
        Me.txtNombre.Location = New System.Drawing.Point(186, 134)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(100, 20)
        Me.txtNombre.TabIndex = 7
        '
        'txtPin
        '
        Me.txtPin.Location = New System.Drawing.Point(186, 209)
        Me.txtPin.Name = "txtPin"
        Me.txtPin.Size = New System.Drawing.Size(100, 20)
        Me.txtPin.TabIndex = 9
        '
        'txtPinConfirm
        '
        Me.txtPinConfirm.Location = New System.Drawing.Point(186, 242)
        Me.txtPinConfirm.Name = "txtPinConfirm"
        Me.txtPinConfirm.Size = New System.Drawing.Size(100, 20)
        Me.txtPinConfirm.TabIndex = 10
        '
        'btnRegistrar
        '
        Me.btnRegistrar.Location = New System.Drawing.Point(345, 296)
        Me.btnRegistrar.Name = "btnRegistrar"
        Me.btnRegistrar.Size = New System.Drawing.Size(75, 23)
        Me.btnRegistrar.TabIndex = 11
        Me.btnRegistrar.Text = "Button1"
        Me.btnRegistrar.UseVisualStyleBackColor = True
        '
        'lblMensaje
        '
        Me.lblMensaje.AutoSize = True
        Me.lblMensaje.Location = New System.Drawing.Point(186, 333)
        Me.lblMensaje.Name = "lblMensaje"
        Me.lblMensaje.Size = New System.Drawing.Size(0, 13)
        Me.lblMensaje.TabIndex = 12
        '
        'lblVolver
        '
        Me.lblVolver.AutoSize = True
        Me.lblVolver.Location = New System.Drawing.Point(448, 333)
        Me.lblVolver.Name = "lblVolver"
        Me.lblVolver.Size = New System.Drawing.Size(59, 13)
        Me.lblVolver.TabIndex = 13
        Me.lblVolver.TabStop = True
        Me.lblVolver.Text = "LinkLabel1"
        '
        'txtNumero
        '
        Me.txtNumero.Location = New System.Drawing.Point(186, 170)
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(100, 20)
        Me.txtNumero.TabIndex = 14
        '
        'Form6
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txtNumero)
        Me.Controls.Add(Me.lblVolver)
        Me.Controls.Add(Me.lblMensaje)
        Me.Controls.Add(Me.btnRegistrar)
        Me.Controls.Add(Me.txtPinConfirm)
        Me.Controls.Add(Me.txtPin)
        Me.Controls.Add(Me.txtNombre)
        Me.Controls.Add(Me.lblPinConfirm)
        Me.Controls.Add(Me.lblPin)
        Me.Controls.Add(Me.lblNumero)
        Me.Controls.Add(Me.lblNombre)
        Me.Controls.Add(Me.pnlLinea)
        Me.Controls.Add(Me.lblSub)
        Me.Controls.Add(Me.lblTitulo)
        Me.Name = "Form6"
        Me.Text = "Form6"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblSub As Label
    Friend WithEvents pnlLinea As Panel
    Friend WithEvents lblNombre As Label
    Friend WithEvents lblNumero As Label
    Friend WithEvents lblPin As Label
    Friend WithEvents lblPinConfirm As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtPin As TextBox
    Friend WithEvents txtPinConfirm As TextBox
    Friend WithEvents btnRegistrar As Button
    Friend WithEvents lblMensaje As Label
    Friend WithEvents lblVolver As LinkLabel
    Friend WithEvents txtNumero As TextBox
End Class
