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
        Me.components = New System.ComponentModel.Container()
        Me.Num1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtNum1 = New System.Windows.Forms.TextBox()
        Me.tetNum2 = New System.Windows.Forms.TextBox()
        Me.txtNum3 = New System.Windows.Forms.TextBox()
        Me.BtSalir = New System.Windows.Forms.Button()
        Me.lblResultado = New System.Windows.Forms.Label()
        Me.TbResultado = New System.Windows.Forms.TextBox()
        Me.BtEjecutar = New System.Windows.Forms.Button()
        Me.TbLimpiar = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.LbHora = New System.Windows.Forms.Label()
        Me.LbFecha = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Num1
        '
        Me.Num1.AutoSize = True
        Me.Num1.Location = New System.Drawing.Point(36, 45)
        Me.Num1.Name = "Num1"
        Me.Num1.Size = New System.Drawing.Size(35, 13)
        Me.Num1.TabIndex = 0
        Me.Num1.Text = "Num1"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(39, 103)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Num2"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(39, 166)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(35, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Num3"
        '
        'txtNum1
        '
        Me.txtNum1.Location = New System.Drawing.Point(192, 45)
        Me.txtNum1.Name = "txtNum1"
        Me.txtNum1.Size = New System.Drawing.Size(100, 20)
        Me.txtNum1.TabIndex = 0
        Me.txtNum1.Text = "txtNum1"
        Me.txtNum1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'tetNum2
        '
        Me.tetNum2.Location = New System.Drawing.Point(192, 103)
        Me.tetNum2.Name = "tetNum2"
        Me.tetNum2.Size = New System.Drawing.Size(100, 20)
        Me.tetNum2.TabIndex = 1
        Me.tetNum2.Text = "tetNum2"
        Me.tetNum2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtNum3
        '
        Me.txtNum3.Location = New System.Drawing.Point(192, 166)
        Me.txtNum3.Name = "txtNum3"
        Me.txtNum3.Size = New System.Drawing.Size(100, 20)
        Me.txtNum3.TabIndex = 2
        Me.txtNum3.Text = "txtNum3"
        Me.txtNum3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'BtSalir
        '
        Me.BtSalir.Location = New System.Drawing.Point(337, 303)
        Me.BtSalir.Name = "BtSalir"
        Me.BtSalir.Size = New System.Drawing.Size(75, 23)
        Me.BtSalir.TabIndex = 5
        Me.BtSalir.Text = "Salir"
        Me.BtSalir.UseVisualStyleBackColor = True
        '
        'lblResultado
        '
        Me.lblResultado.AutoSize = True
        Me.lblResultado.Location = New System.Drawing.Point(36, 222)
        Me.lblResultado.Name = "lblResultado"
        Me.lblResultado.Size = New System.Drawing.Size(55, 13)
        Me.lblResultado.TabIndex = 7
        Me.lblResultado.Text = "Resultado"
        '
        'TbResultado
        '
        Me.TbResultado.BackColor = System.Drawing.SystemColors.ControlLight
        Me.TbResultado.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TbResultado.ForeColor = System.Drawing.Color.Red
        Me.TbResultado.Location = New System.Drawing.Point(139, 222)
        Me.TbResultado.Name = "TbResultado"
        Me.TbResultado.ReadOnly = True
        Me.TbResultado.Size = New System.Drawing.Size(211, 22)
        Me.TbResultado.TabIndex = 3
        Me.TbResultado.Text = "TbResultado"
        Me.TbResultado.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'BtEjecutar
        '
        Me.BtEjecutar.Location = New System.Drawing.Point(201, 263)
        Me.BtEjecutar.Name = "BtEjecutar"
        Me.BtEjecutar.Size = New System.Drawing.Size(75, 23)
        Me.BtEjecutar.TabIndex = 3
        Me.BtEjecutar.Text = "Ejecutar"
        Me.BtEjecutar.UseVisualStyleBackColor = True
        '
        'TbLimpiar
        '
        Me.TbLimpiar.Location = New System.Drawing.Point(201, 303)
        Me.TbLimpiar.Name = "TbLimpiar"
        Me.TbLimpiar.Size = New System.Drawing.Size(75, 23)
        Me.TbLimpiar.TabIndex = 4
        Me.TbLimpiar.Text = "Limpiar"
        Me.TbLimpiar.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        '
        'LbHora
        '
        Me.LbHora.AutoSize = True
        Me.LbHora.Location = New System.Drawing.Point(30, 339)
        Me.LbHora.Name = "LbHora"
        Me.LbHora.Size = New System.Drawing.Size(30, 13)
        Me.LbHora.TabIndex = 11
        Me.LbHora.Text = "Hora"
        '
        'LbFecha
        '
        Me.LbFecha.AutoSize = True
        Me.LbFecha.Location = New System.Drawing.Point(30, 352)
        Me.LbFecha.Name = "LbFecha"
        Me.LbFecha.Size = New System.Drawing.Size(37, 13)
        Me.LbFecha.TabIndex = 12
        Me.LbFecha.Text = "Fecha"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(453, 384)
        Me.Controls.Add(Me.LbFecha)
        Me.Controls.Add(Me.LbHora)
        Me.Controls.Add(Me.TbLimpiar)
        Me.Controls.Add(Me.BtEjecutar)
        Me.Controls.Add(Me.TbResultado)
        Me.Controls.Add(Me.lblResultado)
        Me.Controls.Add(Me.BtSalir)
        Me.Controls.Add(Me.txtNum3)
        Me.Controls.Add(Me.tetNum2)
        Me.Controls.Add(Me.txtNum1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Num1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Num1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtNum1 As System.Windows.Forms.TextBox
    Friend WithEvents tetNum2 As System.Windows.Forms.TextBox
    Friend WithEvents txtNum3 As System.Windows.Forms.TextBox
    Friend WithEvents BtSalir As System.Windows.Forms.Button
    Friend WithEvents lblResultado As System.Windows.Forms.Label
    Friend WithEvents TbResultado As System.Windows.Forms.TextBox
    Friend WithEvents BtEjecutar As System.Windows.Forms.Button
    Friend WithEvents TbLimpiar As System.Windows.Forms.Button
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents LbHora As System.Windows.Forms.Label
    Friend WithEvents LbFecha As System.Windows.Forms.Label

End Class
