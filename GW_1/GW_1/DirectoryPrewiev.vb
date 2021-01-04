Public Class DirectoryPrewiev
    Private Sub Dialog2_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        ListBox1.Items.Clear()
        For Each data_text As String In My.Computer.FileSystem.GetFiles(Application.StartupPath)
            ListBox1.Items.Add(data_text)
        Next
        dat = 0
        Timer1.Enabled = True
    End Sub
    Dim dat As Integer = 0
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If dat = 500 Then
            Timer1.Enabled = False
            Me.Close()
        End If
        If ListBox1.SelectedIndex < ListBox1.Items.Count - 1 Then
            ListBox1.SelectedIndex += 1
        Else
            ListBox1.SelectedIndex = 0
        End If
        dat += 1
    End Sub
End Class
