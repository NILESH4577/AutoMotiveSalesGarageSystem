Imports System.Data.OleDb
Public Class Login

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Trim(TextBox1.Text) = "" Or Trim(TextBox2.Text) = "" Then
            MsgBox("Please Enter Both Fields!", vbInformation, "Note")
        End If
        If ComboBox1.SelectedIndex = 0 Then
            Con.Open()
            Dim sql = "SELECT * FROM adminlogin WHERE username = '" & SafeSqlLiteral(TextBox1.Text, 2) & "' AND password = '" & SafeSqlLiteral(TextBox2.Text, 2) & "'"
            Dim cmd = New OleDbCommand(sql, Con)
            Dim dr As OleDbDataReader = cmd.ExecuteReader
            Try
                If dr.Read = False Then
                    MsgBox("Failed to login, invalid username or password" + vbNewLine + "please try again!", vbCritical, "Note")
                    TextBox1.Text = ""
                    TextBox2.Text = ""
                Else
                    MsgBox("Login Successful!", vbInformation, "Note")
                    adminrole = True
                    Con.Close()
                    Me.Hide()
                    Homepage.ShowDialog()
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            con.Close()
            'check employee login
        ElseIf ComboBox1.SelectedIndex = 1 Then
            Con.Open()
            Dim sql = "SELECT * FROM userlogin WHERE username = '" & SafeSqlLiteral(TextBox1.Text, 2) & "' AND password = '" & SafeSqlLiteral(TextBox2.Text, 2) & "'"
            Dim cmd = New OleDbCommand(sql, Con)
            Dim dr As OleDbDataReader = cmd.ExecuteReader
            Try
                If dr.Read = False Then
                    MsgBox("Failed to login, invalid username or password" + vbNewLine + "please try again!", vbCritical, "Note")
                    TextBox1.Text = ""
                    TextBox2.Text = ""
                Else
                    MsgBox("Login Successful!", vbInformation, "Note")
                    adminrole = False
                    Con.Close()
                    Me.Hide()
                    Homepage.ShowDialog()
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            Con.Close()
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Application.Exit()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If TextBox2.UseSystemPasswordChar = False Then
            TextBox2.UseSystemPasswordChar = True
        ElseIf TextBox2.UseSystemPasswordChar = True Then
            TextBox2.UseSystemPasswordChar = False
        End If
    End Sub
End Class