Public Class Form1

    'Function to determine pass or fail
    Function GetResult(ByVal marks As Double) As String
        If marks >= 40 Then
            Return "PASS"
        Else
            Return "FAIL"
        End If
    End Function

    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click

        Dim marks As Double

        'Convert input safely
        Double.TryParse(txtMarks.Text, marks)

        Dim result As String = GetResult(marks)

        lblResult.Text = "Result: " & result

    End Sub

End Class
