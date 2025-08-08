Public Class sellvehicle
    Dim con As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\automobile\automobileDB.accdb")
    Dim sql As String
    Dim cmd As New OleDb.OleDbCommand
    Dim i As Integer
    Dim da As New OleDb.OleDbDataAdapter
    Dim gender As String
    Dim dateofbirth As String
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        vehiclelist.ShowDialog()
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        Dim yr As Integer = DateDiff(DateInterval.Year, DateTimePicker1.Value, Now)
        Dim month As Integer = DateDiff(DateInterval.Month, DateTimePicker1.Value, Now) Mod 12
        Dim day As Integer = DateDiff(DateInterval.Day, DateTimePicker1.Value, Now) Mod 30 - 10
        agetxt.Text = yr & " Years, " & month & " Months "
        dateofbirth = DateTimePicker1.MaxDate.ToShortDateString

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If RadioButton1.Checked = True Then
                gender = "Male"
            ElseIf RadioButton2.Checked = True Then
                gender = "Female"
            Else
                MsgBox("Please Select a gender", MsgBoxStyle.Critical)
            End If
            con.Open()
            sql = "INSERT INTO vehiclebuyerreg(bname,bage,dateofbirth,gender,contactno,emailid,buyeraddress,vehicleid,vehiclename,vehiclemake,vehiclemodel,adharno,licenseno) values('" & nametxt.Text & "','" & Val(agetxt.Text) & "','" & dateofbirth & "','" & gender & "','" & contacttxt.Text & "','" & emailtxt.Text & "','" & addresstxt.Text & "','" & vehicleidtxt.Text & "','" & vehiclenametxt.Text & "','" & vehiclemaketxt.Text & "','" & vehiclemodeltxt.Text & "','" & adharnotxt.Text & "','" & licensenotxt.Text & "') "
            cmd.Connection = con
            cmd.CommandText = sql
            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MsgBox("Vehicle sold succesfully", MsgBoxStyle.Information)
                cleartextboxes()
            Else
                MsgBox("Vehicle owner registeration failed !", MsgBoxStyle.Critical)
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub
    Private Sub cleartextboxes()
        nametxt.Text = ""
        agetxt.Text = ""
        DateTimePicker1 = Nothing
        contacttxt.Text = ""
        emailtxt.Text = ""
        addresstxt.Text = ""
        vehicleidtxt.Text = ""
        vehiclenametxt.Text = ""
        vehiclemodeltxt.Text = ""
        vehiclemaketxt.Text = ""
        adharnotxt.Text = ""
        licensenotxt.Text = ""
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        cleartextboxes()

    End Sub

    Private Sub sellvehicle_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class