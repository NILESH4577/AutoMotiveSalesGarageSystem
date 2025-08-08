Public Class VehicleRegisteration
    Dim con As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\automobile\automobileDB.accdb")
    Dim sql As String
    Dim cmd As New OleDb.OleDbCommand
    Dim i As Integer
    Dim da As New OleDb.OleDbDataAdapter
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        vnametxt.Text = ""
        vehiclenotxt.Text = ""
        vmaketxt.Text = ""
        vmodeltxt.Text = ""
        chasisnotxt.Text = ""
        vmileagetxt.Text = ""
        enignecaptxt.Text = ""
        pricetxt.Text = ""

        Try
            'open the connection
            con.Open()
            'check using if statement if the connection is open
            If con.State = ConnectionState.Open Then
                'Display a message box if successfully connected or Not
                MsgBox("Connected")
            Else
                MsgBox("Not Connected!")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            'close the connection
            con.Close()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim type As String = ComboBox1.SelectedItem.ToString
        Dim etype As String = ComboBox2.SelectedItem.ToString
        Try
            con.Open()
            sql = "INSERT INTO vehiclereg (vname,vmake,vmodel,vmileage,enginecap,price,vtype,chasisno,vehicleno,enginetype) values ('" & vnametxt.Text & "', '" & vmaketxt.Text & "','" & vmodeltxt.Text & "','" & vmileagetxt.Text & "','" & enignecaptxt.Text & "','" & pricetxt.Text & "', '" & type & "'  ,'" & chasisnotxt.Text & "', '" & vehiclenotxt.Text & "' , '" & etype & "');"
            cmd.Connection = con
            cmd.CommandText = sql
            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MsgBox("New record has been inserted successfully!")
            Else
                MsgBox("No record has been inserted successfully!")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        vnametxt.Text = ""
        vehiclenotxt.Text = ""
        vmaketxt.Text = ""
        vmodeltxt.Text = ""
        chasisnotxt.Text = ""
        vmileagetxt.Text = ""
        enignecaptxt.Text = ""
        pricetxt.Text = ""
    End Sub
End Class
