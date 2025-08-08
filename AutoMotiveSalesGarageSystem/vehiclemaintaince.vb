Imports System.Data.OleDb
Public Class vehiclemaintaince
    Dim discountamt As String
    Dim accident As String
    Dim addchrgs As Int32
    Dim totalprice As Int32
    Dim discount As Int32
    Dim grandtotal As Int32
    Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\automobile\automobileDB.accdb")
    Dim sql As String
    Dim cmd As New OleDb.OleDbCommand
    Dim i As Integer
    Dim da As New OleDbDataAdapter

    Private Sub additionalchargestxt_TextChanged(sender As Object, e As EventArgs) Handles additionalchargestxt.TextChanged
        Try
            addchrgs = additionalchargestxt.Text
        Catch
            ''
        End Try
    End Sub

    Private Sub totalpricetxt_TextChanged(sender As Object, e As EventArgs) Handles totalpricetxt.TextChanged
        Try
            totalprice = totalpricetxt.Text
        Catch
            '
        End Try
    End Sub

    Private Sub discounttxt_TextChanged(sender As Object, e As EventArgs) Handles discounttxt.TextChanged
        Try
            granttotaltxt.Text = ""
            discountamt = discounttxt.Text
            grandtotal = addchrgs + totalprice
            discount = grandtotal - discountamt
            granttotaltxt.Text = discount
        Catch
            ''
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim vehiclelist1 As New vehiclelist
        vehiclelist.ShowDialog()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ownerlist.ShowDialog()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        If RadioButton1.Checked = True Then
            accident = "YES"
        Else
            accident = "NO"
        End If
        Try
            Dim servicetype As String
            servicetype = ComboBox1.SelectedItem.ToString
            con.Open()
            sql = "INSERT INTO reports(vehiclename,vehiclemake,vehiclemodel,vtype,chasisno,vehicleno,ownername,contactno,emailid,servicetype,accident,noofworks,additionalcharges,totalpriceofparts,discount,grandtotal) values('" & vehiclenametxt.Text & "','" & vehiclemaketxt.Text & "','" & vehiclemodeltxt.Text & "','" & vehicletypetxt.Text & "','" & chasisnotxt.Text & "','" & vehiclenotxt.Text & "','" & nametxt.Text & "','" & contacttxt.Text & "','" & emailtxt.Text & "','" & servicetype & "','" & accident & "','" & noofworkstxt.Text & "','" & additionalchargestxt.Text & "','" & totalpricetxt.Text & "','" & discounttxt.Text & "','" & grandtotal & "')"
            cmd.Connection = con
            cmd.CommandText = sql
            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MsgBox("Saved Successfully")
                cleartextboxes()
            Else
                MsgBox("Something went wrong")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        cleartextboxes()
    End Sub
    Private Sub cleartextboxes()
        Label21.Text = ""
        vehiclenametxt.Text = ""
        vehiclemaketxt.Text = ""
        vehiclemodeltxt.Text = ""
        vehiclenotxt.Text = ""
        vehicletypetxt.Text = ""
        chasisnotxt.Text = ""
        nametxt.Text = ""
        contacttxt.Text = ""
        emailtxt.Text = ""
        ComboBox1.SelectedItem = Nothing
        noofworkstxt.Text = ""
        additionalchargestxt.Text = ""
        totalpricetxt.Text = ""
        discounttxt.Text = ""
        granttotaltxt.Text = ""
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Homepage.Show()
        Me.Close()
    End Sub

    Private Sub vehiclemaintaince_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim strPrint As String
        strPrint = "-----------------Vehicle Management System----------------------" & vbCrLf
        strPrint = strPrint & "________________________________________________________________" & vbCrLf
        strPrint = strPrint & "Vehicle ID                    :   " & Label21.Text & " " & vbCrLf
        strPrint = strPrint & "Vehicle Name                  :   " & vehiclenametxt.Text & " " & vbCrLf
        strPrint = strPrint & "Vehicle Make                  :   " & vehiclemaketxt.Text & " " & vbCrLf
        strPrint = strPrint & "Vehicle Model                 :   " & vehiclemodeltxt.Text & " " & vbCrLf
        strPrint = strPrint & "Vehicle Type                  :   " & vehicletypetxt.Text & " " & vbCrLf
        strPrint = strPrint & "Vehicle Chasis number         :   " & chasisnotxt.Text & " " & vbCrLf
        strPrint = strPrint & "Vehicle Number                :   " & vehiclenotxt.Text & " " & vbCrLf
        strPrint = strPrint & "________________________________________________________________" & vbCrLf
        strPrint = strPrint & "---------------------VEHICLE OWNER Details----------------------" & vbCrLf
        strPrint = strPrint & "________________________________________________________________" & vbCrLf
        strPrint = strPrint & "Name                          :  " & nametxt.Text & " " & vbCrLf
        strPrint = strPrint & "Mobile No                     :  " & contacttxt.Text & " " & vbCrLf
        strPrint = strPrint & "Email ID                      :  " & emailtxt.Text & " " & vbCrLf
        strPrint = strPrint & "________________________________________________________________" & vbCrLf
        strPrint = strPrint & "----------------------MAINTENACE DETAILS------------------------" & vbCrLf
        strPrint = strPrint & "________________________________________________________________" & vbCrLf
        strPrint = strPrint & "Service Type                  :  " & ComboBox1.Text & " " & vbCrLf
        strPrint = strPrint & "Had Accident                  :  " & accident & " " & vbCrLf
        strPrint = strPrint & "Number of works               :  " & noofworkstxt.Text & " " & vbCrLf
        strPrint = strPrint & "Additional Charges            :  " & additionalchargestxt.Text & " " & vbCrLf
        strPrint = strPrint & "Total price of parts          :  " & totalpricetxt.Text & " " & vbCrLf
        strPrint = strPrint & "Discount Amount               :  " & discounttxt.Text & " " & vbCrLf
        strPrint = strPrint & "Grand Total                   :  " & granttotaltxt.Text & " " & vbCrLf
        strPrint = strPrint & "________________________________________________________________" & vbCrLf
        strPrint = strPrint & "                 Thank you for visiting !                       " & vbCrLf
        strPrint = strPrint & "________________________________________________________________" & vbCrLf
        Printer.Print(strPrint)
    End Sub
End Class