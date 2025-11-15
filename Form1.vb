Public Class Form1
    Private Sub Btn_plus_click(sender As Object, e As EventArgs) Handles Btn_plus.Click
        Dim a, b As Integer
        If Not Integer.TryParse(txtA.Text, a) Then
            MessageBox.Show("a doit etre un entier", "Erreur")
            Return
        End If
        If Not Integer.TryParse(txtB.Text, b) Then
            MessageBox.Show("b doit etre un entier", "Erreur")
            Return
        End If
        Dim resultText As String = a & "+" & b & " = " & (a + b)
        lblResultat.Text = resultText
    End Sub
    Private Sub Btn_Minus_Click(sender As Object, e As EventArgs) Handles btn_Minus.Click
        Dim a, b As Integer
        If Not Integer.TryParse(txtA.Text, a) Then
            MessageBox.Show("a doit etre un entier", "Erreur")
            Return
        End If
        If Not Integer.TryParse(txtB.Text, b) Then
            MessageBox.Show("b doit etre un entier", "Erreur")
            Return
        End If
        Dim resultText As String = a & "-" & b & " = " & (a - b)
        lblResultat.Text = resultText
    End Sub
    Private Sub Btn_Multiply_Click(sender As Object, e As EventArgs) Handles Btn_Multiply.Click
        Dim a, b As Integer
        If Not Integer.TryParse(txtA.Text, a) Then
            MessageBox.Show("a doit etre un entier", "Erreur")
            Return
        End If
        If Not Integer.TryParse(txtB.Text, b) Then
            MessageBox.Show("b doit etre un entier", "Erreur")
            Return
        End If
        Dim resultText As String = a & "*" & b & " = " & (a * b)
        lblResultat.Text = resultText
    End Sub
    Private Sub Btn_Division_Click(sender As Object, e As EventArgs) Handles Btn_Division.Click
        Dim a, b As Integer
        If Not Integer.TryParse(txtA.Text, a) Then
            MessageBox.Show("a doit etre un entier", "Erreur")
            Return
        End If
        If Not Integer.TryParse(txtB.Text, b) Then
            MessageBox.Show("b doit etre un entier", "Erreur")
            Return
        End If
        Dim resultText As String = a & "/" & b & " = " & (a / b)
        lblResultat.Text = resultText
    End Sub
    Private Sub BtnEqual_click(sender As Object, e As EventArgs) Handles BtnEqual.Click
        txtA.Clear()
        txtB.Clear()
        lblResultat.Text = ""
    End Sub
End Class
