Imports System.Data.OleDb
Public Class frmStudent
    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\HP\OneDrive\Documents\StudentRecords.accdb")
    Private Sub frmStudent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            con.Open()
            MessageBox.Show("Database Connected Successfully!")
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)

        End Try
        dgvStudents.Rows.Add("ADM001", "John Smith", "Male", "03/12/2001", "Computer Science", "2", "0712345678", "john.smith@gmail.com")
        dgvStudents.Rows.Add("ADM002", "Mary Jane", "Female", "07/23/2002", "Information Technology", "1", "0723456789", "mary.jane@gmail.com")
        dgvStudents.Rows.Add("ADM003", "Peter Mwangi", "Male", "01/05/2001", "Software Engineering", "3", "0734567890", "peter.mwangi@gmail.com")
        dgvStudents.Rows.Add("ADM004", "Susan Kim", "Female", "09/17/2002", "Computer Science", "2", "0745678901", "susan.kim@gmail.com")
    End Sub

    Private Sub StatusStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles StatusStrip1.ItemClicked

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim gender As String

        If rbMale.Checked Then
            gender = "Male"
        ElseIf rbFemale.Checked Then
            gender = "Female"
        Else
            gender = ""
        End If

        Try
            con.Open()

            Dim sql As String = "INSERT INTO Students (AdmissionNo, StudentName, Gender, DateOfBirth, Course, [Year], Phone, Email) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"

            Dim cmd As New OleDbCommand(sql, con)

            cmd.Parameters.AddWithValue("@p1", txtAdmission.Text)
            cmd.Parameters.AddWithValue("@p2", txtStudentName.Text)
            cmd.Parameters.AddWithValue("@p3", gender)
            cmd.Parameters.AddWithValue("@p4", dtDOB.Value)
            cmd.Parameters.AddWithValue("@p5", cboCourse.Text)
            cmd.Parameters.AddWithValue("@p6", cboYear.Text)
            cmd.Parameters.AddWithValue("@p7", txtPhone.Text)
            cmd.Parameters.AddWithValue("@p8", txtEmail.Text)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Student saved successfully!")

            con.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub
End Class
