<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Fomr1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        processButton = New Button()
        clearButton = New Button()
        exitButton = New Button()
        studentNameTextbox = New TextBox()
        marksTextbox = New TextBox()
        Label3 = New Label()
        Label4 = New Label()
        gradeTextbox = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(29, 106)
        Label1.Name = "Label1"
        Label1.Size = New Size(111, 18)
        Label1.TabIndex = 0
        Label1.Text = "Student Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(29, 155)
        Label2.Name = "Label2"
        Label2.Size = New Size(121, 18)
        Label2.TabIndex = 1
        Label2.Text = "Enter the marks:"
        ' 
        ' processButton
        ' 
        processButton.Location = New Point(354, 105)
        processButton.Name = "processButton"
        processButton.Size = New Size(76, 33)
        processButton.TabIndex = 2
        processButton.Text = "Process"
        processButton.UseVisualStyleBackColor = True
        ' 
        ' clearButton
        ' 
        clearButton.Location = New Point(354, 144)
        clearButton.Name = "clearButton"
        clearButton.Size = New Size(76, 33)
        clearButton.TabIndex = 3
        clearButton.Text = "Clear"
        clearButton.UseVisualStyleBackColor = True
        ' 
        ' exitButton
        ' 
        exitButton.Location = New Point(354, 183)
        exitButton.Name = "exitButton"
        exitButton.Size = New Size(76, 33)
        exitButton.TabIndex = 4
        exitButton.Text = "Exit"
        exitButton.UseVisualStyleBackColor = True
        ' 
        ' studentNameTextbox
        ' 
        studentNameTextbox.Location = New Point(158, 106)
        studentNameTextbox.Name = "studentNameTextbox"
        studentNameTextbox.Size = New Size(162, 23)
        studentNameTextbox.TabIndex = 5
        ' 
        ' marksTextbox
        ' 
        marksTextbox.Location = New Point(158, 150)
        marksTextbox.Name = "marksTextbox"
        marksTextbox.Size = New Size(162, 23)
        marksTextbox.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Elephant", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(77, 40)
        Label3.Name = "Label3"
        Label3.Size = New Size(295, 27)
        Label3.TabIndex = 7
        Label3.Text = "Simple Grade Calculator"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(29, 198)
        Label4.Name = "Label4"
        Label4.Size = New Size(124, 18)
        Label4.TabIndex = 8
        Label4.Text = "Grade Obtained:"
        ' 
        ' gradeTextbox
        ' 
        gradeTextbox.Location = New Point(158, 193)
        gradeTextbox.Name = "gradeTextbox"
        gradeTextbox.Size = New Size(162, 23)
        gradeTextbox.TabIndex = 9
        ' 
        ' Fomr1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(465, 278)
        Controls.Add(gradeTextbox)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(marksTextbox)
        Controls.Add(studentNameTextbox)
        Controls.Add(exitButton)
        Controls.Add(clearButton)
        Controls.Add(processButton)
        Controls.Add(Label2)
        Controls.Add(Label1)
        MaximizeBox = False
        Name = "Fomr1"
        Text = "Simple Grade Calculator"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents processButton As Button
    Friend WithEvents clearButton As Button
    Friend WithEvents exitButton As Button
    Friend WithEvents studentNameTextbox As TextBox
    Friend WithEvents marksTextbox As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents gradeTextbox As TextBox

End Class
