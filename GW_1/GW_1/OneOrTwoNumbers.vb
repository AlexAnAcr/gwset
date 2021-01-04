Public Class OneOrTwoNumbers
    Dim dat1 As Integer = 0
    Private Sub Dialog2_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        TextBox1.Text = ""
        Timer1.Enabled = True
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If dat1 = 1000 Then
            Timer1.Enabled = False
            Me.Close()
        End If
        If TextBox1.Text.Length = 638 Then
            TextBox1.Text = ""
        Else
            Dim r As New Random()
            Dim dat As Short = r.Next(2)
            If dat = 0 Then
                TextBox1.Text &= 0
            Else
                TextBox1.Text &= 1
            End If
        End If
        dat1 += 1
    End Sub
End Class
