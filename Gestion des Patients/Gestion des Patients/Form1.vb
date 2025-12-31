Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim nom As String
        nom = TextBox1.Text
        If nom = "" Then
            MessageBox.Show("pleas entre your name", "input", MessageBoxButtons.OK)
        End If

    End Sub
End Class
