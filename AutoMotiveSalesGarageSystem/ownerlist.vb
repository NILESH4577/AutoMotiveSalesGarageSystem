Imports System.Data.OleDb
Public Class ownerlist
    Private Sub ownerlist_Load(sender As Object, e As EventArgs) Handles Me.Load
        display_owners()

    End Sub
    Private Sub display_owners()
        con.Open()
        Dim dt As New DataTable
        Dim rs As OleDbDataAdapter
        rs = New OleDbDataAdapter("Select * from regvehicleowner", con)
        rs.Fill(dt)
        Dim indx As Integer
        ListView1.Items.Clear()
        For indx = 0 To dt.Rows.Count - 1
            Dim lv As New ListViewItem

            lv.SubItems.Add(dt.Rows(indx).Item("ownername"))
            lv.SubItems.Add(dt.Rows(indx).Item("age"))
            lv.SubItems.Add(dt.Rows(indx).Item("contactno"))
            lv.SubItems.Add(dt.Rows(indx).Item("emailid"))
            lv.SubItems.Add(dt.Rows(indx).Item("owneraddress"))
            lv.SubItems.Add(dt.Rows(indx).Item("vehiclename"))
            lv.SubItems.Add(dt.Rows(indx).Item("vehicletype"))
            lv.SubItems.Add(dt.Rows(indx).Item("chasisno"))
            lv.SubItems.Add(dt.Rows(indx).Item("vehicleno"))
            ListView1.Items.Add(lv)
        Next
        rs.Dispose()
        con.Close()
    End Sub

    Private Sub ListView1_DoubleClick(sender As Object, e As EventArgs) Handles ListView1.DoubleClick
        vehiclemaintaince.nametxt.Text = ListView1.SelectedItems(0).SubItems(1).Text
        vehiclemaintaince.contacttxt.Text = ListView1.SelectedItems(0).SubItems(3).Text
        vehiclemaintaince.emailtxt.Text = ListView1.SelectedItems(0).SubItems(4).Text
        VehicleReservation.t1.Text = ListView1.SelectedItems(0).SubItems(1).Text
        VehicleReservation.t2.Text = ListView1.SelectedItems(0).SubItems(2).Text
        VehicleReservation.t3.Text = ListView1.SelectedItems(0).SubItems(3).Text
        VehicleReservation.t4.Text = ListView1.SelectedItems(0).SubItems(4).Text
        VehicleReservation.t5.Text = ListView1.SelectedItems(0).SubItems(5).Text
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Homepage.Show()
        Me.Close()
    End Sub
End Class