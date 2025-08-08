Imports System.Net.Mail
Public Class VehicleReservation
    Dim con As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\automobile\automobileDB.accdb")
    Dim sql As String
    Dim cmd As New OleDb.OleDbCommand
    Dim i As Integer
    Dim da As New OleDb.OleDbDataAdapter
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim emailmessage As New MailMessage()

        If t1.Text = Nothing And t9.Text = Nothing Then
            MsgBox("Please fill all the fields")
        Else
            Try
                Con.Open()
                sql = "INSERT INTO vehiclereservation(customername,age,contactno,emailid,address,reservationdate,vehicleid,vehiclename,vehicletype,chasisno) values('" & t1.Text & "','" & t2.Text & "','" & t3.Text & "','" & t4.Text & "','" & t5.Text & "','" & DateTimePicker1.Value & "','" & t9.Text & "','" & t6.Text & "','" & t7.Text & "','" & t8.Text & "') "
                cmd.Connection = Con
                cmd.CommandText = Sql
                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MsgBox("Vehicle reserved succesfully", MsgBoxStyle.Information)
                    ' cleartxtboxes()
                Else
                    MsgBox("Vehicle owner registeration failed !", MsgBoxStyle.Critical)
                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                Con.Close()
            End Try
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        vehiclelist.ShowDialog(Me)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ownerlist.ShowDialog(Me)

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub
End Class