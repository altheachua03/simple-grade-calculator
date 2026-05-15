Public Class gradeForm
    Private Sub processButton_Click(sender As Object, e As EventArgs) Handles processButton.Click
        Dim studentName As String
        Dim marks As Integer
        Dim grade As String

        ' validate student name
        If studentNameTextbox.Text.Trim() = "" Then
            MessageBox.Show("Student name cannot be empty.", "Input error")
            studentNameTextbox.Focus()
        End If

        ' validate marks input (must be numeric)
        If Not Integer.TryParse(marksTextbox.Text, marks) Then
            MessageBox.Show("Please enter valid numeric grade.", "Input Error")
            marksTextbox.Focus()
        End If

        ' validate range (0-100)
        If marks < 0 Or marks > 100 Then
            MessageBox.Show("Grade must be between 0 and 100.", "Input Error")
            marksTextbox.Focus()
        End If

        ' get student name
        studentName = studentNameTextbox.Text

        ' determine grade
        If marks >= 90 Then
            grade = "A - Excellent"
        ElseIf marks >= 80 Then
            grade = "B - Good"
        ElseIf marks >= 70 Then
            grade = "C - Average"
        ElseIf marks >= 60 Then
            grade = "D - Below Average"
        Else
            grade = "F - Failing"
        End If

        ' display result
        gradeTextbox.Text = grade

    End Sub

    Private Sub clearButton_Click(sender As Object, e As EventArgs) Handles clearButton.Click
        studentNameTextbox.Clear()
        marksTextbox.Clear()
        gradeTextbox.Clear()
        studentNameTextbox.Focus()
    End Sub

    Private Sub exitButton_Click(sender As Object, e As EventArgs) Handles exitButton.Click
        Me.Close()
    End Sub
End Class


