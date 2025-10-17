Public Class Form1
    Dim N1, N2, N3 As Decimal
    'Dim CultureInfo As Double


    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBoxN1.Focus()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        N1 = Me.TextBoxN1.Text = Format(CType(Me.TextBoxN1.Text, Decimal), "#,##0.")
        N1 = Val(Format(CType(Me.TextBoxN1.Text, Decimal), "#.##0.000"))
        N2 = Val(Format(CType(Me.TextBoxN2.Text, Decimal), "#.##0.000"))
        N3 = Val(Format(CType(Me.TextBoxN1.Text, Decimal), "#.##0.000")) + Val(Format(CType(Me.TextBoxN2.Text, Decimal), "#.##0.000"))
        N3 = Val(Replace(TextBoxN1.Text, ",", ".")) + Val(Replace(TextBoxN2.Text, ",", "."))
        TextBoxN1.Text = N1
        TextBoxN2.Text = N2
        TextBoxN3.Text = N3
        Label1.Text = "   +"
        Label6.Text = "  ="

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click

        N3 = Val(Format(CType(TextBoxN1.Text, Decimal), "#,##0.00")) - Val(Format(CType(TextBoxN2.Text, Decimal), "#,##0.00"))
        'N3 = TextBoxN2.Text = Format(CType(Me.TextBoxN2.Text, Decimal), "#,##0.00")
        TextBoxN1.Text = N1
        TextBoxN2.Text = N2
        TextBoxN3.Text = N3
        Label1.Text = "   +"
        Label6.Text = "  ="

    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        N3 = Val(Format(CType(TextBoxN1.Text, Decimal), "#,###.###.")) * Val(Format(CType(TextBoxN2.Text, Decimal), "#,###.###."))
        'N3 = Val(Replace(TextBoxN1.Text, ",", ".")) * Val(Replace(TextBoxN2.Text, ",", "."))
        TextBoxN1.Text = N1
        TextBoxN2.Text = N2
        TextBoxN3.Text = N3
        Label1.Text = "   *"
        Label6.Text = "  ="

    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        N3 = Val(Format(CType(TextBoxN1.Text, Decimal), "#.##0.000.")) / Val(Format(CType(TextBoxN2.Text, Decimal), "#.##0.000."))
        'N3 = Val(Replace(TextBoxN1.Text, ",", ".")) / Val(Replace(TextBoxN2.Text, ",", "."))
        TextBoxN1.Text = N1
        TextBoxN2.Text = N2
        TextBoxN3.Text = N3
        Label1.Text = "   /"
        Label6.Text = "  ="

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBoxN1.Text = ""
        TextBoxN2.Text = ""
        TextBoxN3.Text = ""
        Label1.Text = ""
        Label6.Text = ""

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        End
    End Sub

    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBoxN2.TextChanged

    End Sub

    Private Sub TextBox2_TextChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBoxN3.TextChanged

    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBoxN1.TextChanged

    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Hora.Tick
        Label7.Text = TimeOfDay.TimeOfDay.ToString
        Label8.Text = DateString
    End Sub

    Private Sub Fecha_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


End Class
