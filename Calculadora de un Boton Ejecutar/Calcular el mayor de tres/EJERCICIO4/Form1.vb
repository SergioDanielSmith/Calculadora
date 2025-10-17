Public Class Form1

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNum1.TextChanged

    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Num1.Click
       
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtSalir.Click
        End
    End Sub

    Private Sub Resultado_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TbResultado.TextChanged

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BtEjecutar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtEjecutar.Click
        Dim Num1 As Integer
        Dim Num2 As Integer
        Dim Num3 As Integer
        Num1 = txtNum1.Text
        Num2 = tetNum2.Text
        Num3 = txtNum3.Text

        If Num1 >= Num2 And Num1 >= Num3 Then
            TbResultado.Text = "El numero mayor es: " + Num1.ToString()
        End If

        If Num2 >= Num3 And Num2 >= Num1 Then
            TbResultado.Text = "El numero mayor es: " + Num1.ToString()
        End If

        If Num3 >= Num1 And Num3 >= Num2 Then
            TbResultado.Text = "El numero mayor es: " + Num3.ToString()
        End If

    End Sub

    Private Sub TbLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TbLimpiar.Click
        txtNum1.Text = ""
        tetNum2.Text = ""
        txtNum3.Text = ""
        TbResultado.Text = ""

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs)



    End Sub

    Private Sub Timer1_Tick_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        LbHora.text = TimeOfDay.TimeOfDay.ToString
        LbFecha.Text = DateString
    End Sub
End Class
