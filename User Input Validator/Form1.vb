Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim input As String = TextBox1.Text
            Dim age As Integer = Integer.Parse(input)

            If age < 0 Then
                Throw New Exception("Age cannot be negative.")
            End If

            Label1.Text = "You are " & age & " years old."
        Catch ex As FormatException
            Label1.Text = "Invalid input. Please enter a numeric value."
        Catch ex As Exception
            Label1.Text = ex.Message
        End Try
    End Sub
End Class
