Imports System.IO

Public Class Form1
    Dim filePath As String = "numbers.txt"
    Dim numbers As New List(Of Integer)

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim num As Integer
        If Integer.TryParse(txtNumber.Text, num) Then
            numbers.Add(num)
            txtNumber.Clear()
            MessageBox.Show("Number added!")
        Else
            MessageBox.Show("Please enter a valid number.")
        End If
    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        ' Save numbers to file
        Using writer As New StreamWriter(filePath)
            For Each n In numbers
                writer.WriteLine(n)
            Next
        End Using


        Dim fileNumbers As New List(Of Integer)
        Using reader As New StreamReader(filePath)
            While Not reader.EndOfStream
                Dim line As String = reader.ReadLine()
                Dim num As Integer
                If Integer.TryParse(line, num) Then
                    fileNumbers.Add(num)
                End If
            End While
        End Using


        Dim sortedNumbers = fileNumbers.OrderBy(Function(n) n).ToList()


        lstNumbers.Items.Clear()
        For Each n In sortedNumbers
            lstNumbers.Items.Add(n)
        Next
    End Sub
End Class
