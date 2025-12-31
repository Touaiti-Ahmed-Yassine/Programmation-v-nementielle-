Public Class Form1
    Dim prtx As Integer

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Listboisson.Items.Add("cafe")
        Listboisson.Items.Add("citromade")
        Listboisson.Items.Add("just of orange")
        Listboisson.Items.Add("can minimize")
    End Sub

    Private Sub btbcommander_Click(sender As Object, e As EventArgs) Handles btbcommander.Click
        Dim commande As String

        If rdpizza.Checked Then
            commande = "pizza"
            prtx = 10
        ElseIf rdbWidget.Checked Then
            commande = "hunger"
            prtx = 8
        Else
            commande = "pate"
            prtx = 15
        End If

        For Each ctrl In Gapsupplement.Controls
            If ctrl.checked Then
                commande = commande + ctrl.text
                If ctrl.text = "frommage" Then
                    prtx = prtx + 2
                ElseIf ctrl.text = "frites" Then
                    prtx = prtx + 2
                ElseIf ctrl.text = "dessert" Then
                    prtx = prtx + 4
                End If
            End If
        Next

        commande = commande & " " & Listboisson.SelectedItem

        'blafficker.Text = commande & "total:" & prtx
    End Sub