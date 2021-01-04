Public Class Mini
    Dim start As Boolean = False
    Private Sub Dialog1_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        If start = True Then
            Main.end_dat = False
            start = False
            Me.Close()
        End If
    End Sub
    Private Sub Dialog1_Shown(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Shown
        Main.Hide()
        Me.WindowState = 0
        start = True
        Me.Left = 80
        Me.Top = My.Computer.Screen.Bounds.Height - 90
    End Sub
End Class
