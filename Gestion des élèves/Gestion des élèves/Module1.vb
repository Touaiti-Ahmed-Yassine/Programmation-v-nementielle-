
Module elevee
        Structure eleve
            Dim code As Integer
            Dim nom As String
            Dim prenom As String
            Dim age As Integer
        End Structure

        Public Listeeleves As New List(Of eleve)

        Public Sub ajouterelve(ByRef a As eleve)
            a.code = Listeeleves.Count + 1
            Listeeleves.Add(a)
        End Sub
    End Module
