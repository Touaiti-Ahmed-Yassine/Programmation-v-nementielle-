Public Class Form1
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        Dim r As Reservation

        If lstLigne.SelectedIndex = -1 Then
            ErrorProvider1.SetError(lstLigne, "Veuillez selectionner une ligne")
        End If
        r.ligne = lstLigne.Text

        If lstVilleDepart.SelectedIndex = -1 Then
            ErrorProvider1.SetError(lstVilleDepart, "Veuillez selectionner la ville de depart")
        End If
        r.villeDepart = lstVilleDepart.Text

        If lstVilleArrive.SelectedIndex = -1 Then
            ErrorProvider1.SetError(lstVilleArrive, "Veuillez selectionner la ville de depart")
        End If

        If lstVilleArrive.Text = lstVilleDepart.Text Then
            ErrorProvider1.SetError(lstVilleArrive, "Veuillez selectionner une ville de depart différente de la ville d'arrivée")
        End If

        ' ... (il manque la suite)
    End Sub
End Class