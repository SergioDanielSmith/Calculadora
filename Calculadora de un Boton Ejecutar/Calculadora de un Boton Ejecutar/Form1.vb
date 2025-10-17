Public Class Form1
    Dim r1, r2, r3, r4, r5, r6, r7, r8 As Double
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        r1 = Val(Replace(Num1.Text, ",", ".")) + Val(Replace(Num2.Text, ",", "."))          ' Val(Replace(centimetros.Text * 2.54, ",", "."))
        Suma.Text = r1

        r2 = Val(Replace(Num1.Text, ",", ".")) - Val(Replace(Num2.Text, ",", "."))          ' Val(Num1.Text) - Val(Replace(Num2.Text, ",", "."))
        Resta.Text = r2

        r3 = Val(Replace(Num1.Text, ",", ".")) * Val(Replace(Num2.Text, ",", "."))          'Val(Replace(Num2.Text, ",", "."))
        Multiplicacion.Text = r3

        r4 = Val(Replace(Num1.Text, ",", ".")) / Val(Replace(Num2.Text, ",", "."))
        Division.Text = r4

        r5 = Val(Replace(Num1.Text, ",", ".")) * Val(Replace(Num2.Text, ",", ".")) / 100        ' Val(Replace(centimetros.Text * 2.54, ",", "."))
        TextBoxPorcentaje.Text = r5

        r6 = Val(Replace(Num1.Text, ",", ".")) ^ Val(Replace(Num2.Text, ",", "."))
        Potencia.Text = r6

        r7 = Val(Replace(Num1.Text, ",", ".")) ^ (1 / 2)
        RaizCuadrada.Text = r7

        r8 = Val(Replace(Num1.Text, ",", ".")) ^ (1 / 3)
        raizCubica.Text = r8

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        End
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Suma.Text = ""
        Resta.Text = ""
        Multiplicacion.Text = ""
        Division.Text = ""
        Num1.Text = ""
        Num2.Text = ""
        TextBoxPorcentaje.Text = ""
        TextBoxPorcentaje.Text = ""
        Potencia.Text = ""
        RaizCuadrada.Text = ""
        RaizCubica.Text = ""

    End Sub

    Private Sub Num1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Num1.TextChanged
        Num1.Focus()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Hora.Text = TimeOfDay.TimeOfDay.ToString
        Fecha.Text = DateString
    End Sub
End Class
