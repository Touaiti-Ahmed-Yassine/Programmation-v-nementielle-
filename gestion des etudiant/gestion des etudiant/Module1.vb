Module etudiant
    Structure etudiants
        Dim nom As String
        Dim prenom As String
        Dim note As Integer
    End Structure

    Public listeedudiants As New List(Of etudiants)

    Public Sub ajouteretudiant(ByRef a As etudiants)
        listeedudiants.Add(a)
    End Sub
End Module
