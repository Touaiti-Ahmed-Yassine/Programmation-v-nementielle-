Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Public Class Form1
        Private Sub init()
            Textnom.ResetText()
            Textprenom.ResetText()
            textage.Value = 0
        End Sub

        Private Sub ex()
            dataeleve.Rows.Clear()
            For Each a As eleve In Listeeleves
                dataeleve.Rows.Add(a.code, a.nom, a.prenom, a.age)
            Next
        End Sub

        Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            lbiresultat.Text = Date.Today.ToLongDateString()
        End Sub

        Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles textage.ValueChanged
            ' Rien pour l'instant
        End Sub
    End Class
End Class
