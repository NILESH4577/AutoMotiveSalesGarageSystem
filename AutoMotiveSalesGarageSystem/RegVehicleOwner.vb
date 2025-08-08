Public Class RegVehicleOwner
    Dim con As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\automobile\automobileDB.accdb")
    Dim sql As String
    Dim cmd As New OleDb.OleDbCommand
    Dim i As Integer
    Dim da As New OleDb.OleDbDataAdapter
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        cleartxtboxes()
    End Sub
    Private Sub cleartxtboxes()
        vehicletypetxt.Text = ""
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        nametxt.Clear()
        addresstxt.Clear()
        contacttxt.Clear()
        agetxt.Clear()
        vehicletxt.Clear()
        emailtxt.Clear()
        chasisnotxt.Clear()
        vehiclenotxt.Clear()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If nametxt.Text = Nothing And agetxt.Text = Nothing Then
            MsgBox("Please fill all the fields")
        Else
            Try
                Dim type As String = vehicletypetxt.Text
                con.Open()
                sql = "INSERT INTO regvehicleowner(ownername,age,contactno,emailid,owneraddress,vehiclename,vehicletype,chasisno,vehicleno) values('" & nametxt.Text & "','" & Val(agetxt.Text) & "','" & Val(contacttxt.Text) & "','" & emailtxt.Text & "','" & addresstxt.Text & "','" & vehicletxt.Text & "','" & type & "','" & Val(chasisnotxt.Text) & "','" & vehiclenotxt.Text & "') "
                cmd.Connection = con
                cmd.CommandText = sql
                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MsgBox("Vehicle owner registered succesfully", MsgBoxStyle.Information)
                    cleartxtboxes()
                Else
                    MsgBox("Vehicle owner registeration failed !", MsgBoxStyle.Critical)
                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                con.Close()
            End Try
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub DateTimePicker1_TextChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.TextChanged
        Dim yr As String = DateDiff(DateInterval.Year, DateTimePicker1.Value, Now)
        agetxt.Text = yr
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        vehiclelist.Show()
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        Dim yr As Integer = DateDiff(DateInterval.Year, DateTimePicker1.Value, Now)
        Dim month As Integer = DateDiff(DateInterval.Month, DateTimePicker1.Value, Now) Mod 12
        Dim day As Integer = DateDiff(DateInterval.Day, DateTimePicker1.Value, Now) Mod 30 - 10
        agetxt.Text = yr & " Years, " & month & " Months "
    End Sub
End Class