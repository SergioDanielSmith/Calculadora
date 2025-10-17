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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Num1 = New System.Windows.Forms.TextBox()
        Me.Num2 = New System.Windows.Forms.TextBox()
        Me.Suma = New System.Windows.Forms.TextBox()
        Me.Resta = New System.Windows.Forms.TextBox()
        Me.Multiplicacion = New System.Windows.Forms.TextBox()
        Me.Division = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Hora = New System.Windows.Forms.Label()
        Me.Fecha = New System.Windows.Forms.Label()
        Me.Porcentaje = New System.Windows.Forms.Label()
        Me.TextBoxPorcentaje = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Potencia = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.RaizCuadrada = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.RaizCubica = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(56, 37)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(49, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Dato1"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(56, 89)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(49, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Dato2"
        '
        'Num1
        '
        Me.Num1.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.Num1.ForeColor = System.Drawing.Color.White
        Me.Num1.Location = New System.Drawing.Point(195, 31)
        Me.Num1.Margin = New System.Windows.Forms.Padding(4)
        Me.Num1.Name = "Num1"
        Me.Num1.Size = New System.Drawing.Size(157, 22)
        Me.Num1.TabIndex = 0
        Me.Num1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Num2
        '
        Me.Num2.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.Num2.ForeColor = System.Drawing.SystemColors.Window
        Me.Num2.Location = New System.Drawing.Point(195, 83)
        Me.Num2.Margin = New System.Windows.Forms.Padding(4)
        Me.Num2.Name = "Num2"
        Me.Num2.Size = New System.Drawing.Size(157, 22)
        Me.Num2.TabIndex = 1
        Me.Num2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Suma
        '
        Me.Suma.Location = New System.Drawing.Point(20, 214)
        Me.Suma.Margin = New System.Windows.Forms.Padding(4)
        Me.Suma.Name = "Suma"
        Me.Suma.Size = New System.Drawing.Size(148, 22)
        Me.Suma.TabIndex = 4
        Me.Suma.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Resta
        '
        Me.Resta.Location = New System.Drawing.Point(204, 213)
        Me.Resta.Margin = New System.Windows.Forms.Padding(4)
        Me.Resta.Name = "Resta"
        Me.Resta.Size = New System.Drawing.Size(148, 22)
        Me.Resta.TabIndex = 5
        Me.Resta.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Multiplicacion
        '
        Me.Multiplicacion.Location = New System.Drawing.Point(384, 213)
        Me.Multiplicacion.Margin = New System.Windows.Forms.Padding(4)
        Me.Multiplicacion.Name = "Multiplicacion"
        Me.Multiplicacion.Size = New System.Drawing.Size(148, 22)
        Me.Multiplicacion.TabIndex = 6
        Me.Multiplicacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Division
        '
        Me.Division.Location = New System.Drawing.Point(574, 213)
        Me.Division.Margin = New System.Windows.Forms.Padding(4)
        Me.Division.Name = "Division"
        Me.Division.Size = New System.Drawing.Size(148, 22)
        Me.Division.TabIndex = 7
        Me.Division.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(450, 31)
        Me.Button1.Margin = New System.Windows.Forms.Padding(4)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(201, 62)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Ejecutar"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(69, 174)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 16)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Suma"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(258, 174)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(49, 16)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Resta"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(409, 174)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(103, 16)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Multiplicacion"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(615, 174)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(64, 16)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Division"
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Button2.Location = New System.Drawing.Point(588, 370)
        Me.Button2.Margin = New System.Windows.Forms.Padding(4)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(105, 66)
        Me.Button2.TabIndex = 4
        Me.Button2.Text = "Salir"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Button3.Location = New System.Drawing.Point(296, 382)
        Me.Button3.Margin = New System.Windows.Forms.Padding(4)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(78, 42)
        Me.Button3.TabIndex = 3
        Me.Button3.Text = "Borrar"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        '
        'Hora
        '
        Me.Hora.AutoSize = True
        Me.Hora.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Hora.Location = New System.Drawing.Point(22, 423)
        Me.Hora.Name = "Hora"
        Me.Hora.Size = New System.Drawing.Size(30, 13)
        Me.Hora.TabIndex = 13
        Me.Hora.Text = "Hora"
        '
        'Fecha
        '
        Me.Fecha.AutoSize = True
        Me.Fecha.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Fecha.Location = New System.Drawing.Point(22, 441)
        Me.Fecha.Name = "Fecha"
        Me.Fecha.Size = New System.Drawing.Size(37, 13)
        Me.Fecha.TabIndex = 14
        Me.Fecha.Text = "Fecha"
        '
        'Porcentaje
        '
        Me.Porcentaje.AutoSize = True
        Me.Porcentaje.Location = New System.Drawing.Point(56, 279)
        Me.Porcentaje.Name = "Porcentaje"
        Me.Porcentaje.Size = New System.Drawing.Size(83, 16)
        Me.Porcentaje.TabIndex = 15
        Me.Porcentaje.Text = "Porcentaje"
        '
        'TextBoxPorcentaje
        '
        Me.TextBoxPorcentaje.Location = New System.Drawing.Point(20, 314)
        Me.TextBoxPorcentaje.Name = "TextBoxPorcentaje"
        Me.TextBoxPorcentaje.Size = New System.Drawing.Size(148, 22)
        Me.TextBoxPorcentaje.TabIndex = 16
        Me.TextBoxPorcentaje.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(248, 279)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(69, 16)
        Me.Label7.TabIndex = 17
        Me.Label7.Text = "Potencia"
        '
        'Potencia
        '
        Me.Potencia.Location = New System.Drawing.Point(204, 314)
        Me.Potencia.Name = "Potencia"
        Me.Potencia.Size = New System.Drawing.Size(148, 22)
        Me.Potencia.TabIndex = 18
        Me.Potencia.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(409, 279)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(111, 16)
        Me.Label8.TabIndex = 19
        Me.Label8.Text = "Raiz Cuadrada"
        '
        'RaizCuadrada
        '
        Me.RaizCuadrada.Location = New System.Drawing.Point(384, 315)
        Me.RaizCuadrada.Name = "RaizCuadrada"
        Me.RaizCuadrada.Size = New System.Drawing.Size(148, 22)
        Me.RaizCuadrada.TabIndex = 20
        Me.RaizCuadrada.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(602, 279)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(91, 16)
        Me.Label9.TabIndex = 21
        Me.Label9.Text = "Raiz Cubica"
        '
        'RaizCubica
        '
        Me.RaizCubica.Location = New System.Drawing.Point(574, 315)
        Me.RaizCubica.Name = "RaizCubica"
        Me.RaizCubica.Size = New System.Drawing.Size(148, 22)
        Me.RaizCubica.TabIndex = 22
        Me.RaizCubica.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Image = Global.WindowsApplication1.My.Resources.Resources.Raiz3
        Me.Label10.Location = New System.Drawing.Point(410, 37)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(22, 24)
        Me.Label10.TabIndex = 23
        Me.Label10.Text = "  "
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(380, 37)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(25, 20)
        Me.Label11.TabIndex = 24
        Me.Label11.Text = "%"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(380, 83)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(20, 24)
        Me.Label12.TabIndex = 25
        Me.Label12.Text = "^"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.BackgroundImage = Global.WindowsApplication1.My.Resources.Resources.stv_chip
        Me.ClientSize = New System.Drawing.Size(739, 464)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.RaizCubica)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.RaizCuadrada)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Potencia)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.TextBoxPorcentaje)
        Me.Controls.Add(Me.Porcentaje)
        Me.Controls.Add(Me.Fecha)
        Me.Controls.Add(Me.Hora)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Division)
        Me.Controls.Add(Me.Multiplicacion)
        Me.Controls.Add(Me.Resta)
        Me.Controls.Add(Me.Suma)
        Me.Controls.Add(Me.Num2)
        Me.Controls.Add(Me.Num1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.Red
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BY SERGIO SMITH"
        Me.TransparencyKey = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Num1 As System.Windows.Forms.TextBox
    Friend WithEvents Num2 As System.Windows.Forms.TextBox
    Friend WithEvents Suma As System.Windows.Forms.TextBox
    Friend WithEvents Resta As System.Windows.Forms.TextBox
    Friend WithEvents Multiplicacion As System.Windows.Forms.TextBox
    Friend WithEvents Division As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Hora As System.Windows.Forms.Label
    Friend WithEvents Fecha As System.Windows.Forms.Label
    Friend WithEvents Porcentaje As System.Windows.Forms.Label
    Friend WithEvents TextBoxPorcentaje As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Potencia As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents RaizCuadrada As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents RaizCubica As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label

End Class
