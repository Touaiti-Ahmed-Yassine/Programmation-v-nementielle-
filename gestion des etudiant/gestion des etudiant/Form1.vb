Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Private Sub btnajouter_Click(Sender As Object, e As EventArgs) Handles btnajouter.Click
        Dim nom As String = Textnom.Text.Trim()
        Dim prenom As String = Textprenom.Text.Trim()
        Dim note As Integer

        If nom = "" Or IsNumeric(nom) Then
            ErrorProvider1.SetError(Textnom, "nom invalide!")
        Else
            ErrorProvider1.SetError(Textnom, "")
        End If

        If prenom = "" Or IsNumeric(prenom) Then
            ErrorProvider1.SetError(Textprenom, "prenom invalide!")
        Else
            ErrorProvider1.SetError(Textprenom, "")
        End If

        If Not Integer.TryParse(Textnote.Text, note) Then
            ErrorProvider1.SetError(Textnote, "note invalide!")
        Else
            ErrorProvider1.SetError(Textnote, "")
        End If

        For Each x In listeedudiants
            If x.nom = nom And x.prenom = prenom Then
                ErrorProvider1.SetError(Textnom, "donner un autre nom!")
                ErrorProvider1.SetError(Textprenom, "donner un autre prenom")
            End If
        Next

        Dim a As etudiants
        a.nom = nom
        a.prenom = prenom
        a.note = note
        ajouteretudiant(a)

        Textnom.Clear()
        Textprenom.Clear()
        Textnote.Clear()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub
End Class