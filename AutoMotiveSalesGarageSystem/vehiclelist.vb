Imports System.Data.OleDb
Public Class vehiclelist
    Private Sub vehiclelist_Load(sender As Object, e As EventArgs) Handles Me.Load
        display_vehicles()
    End Sub
    Private Sub display_vehicles()
        con.Open()
        Dim Dt As New DataTable("vehiclereg")
        Dim rs As OleDbDataAdapter
        rs = New OleDbDataAdapter("Select * from vehiclereg", con)
        rs.Fill(Dt)
        Dim indx As Integer
        ListView1.Items.Clear()
        For indx = 0 To Dt.Rows.Count - 1
            Dim lv As New ListViewItem
            lv.Text = Dt.Rows(indx).Item("ID")
            lv.SubItems.Add(Dt.Rows(indx).Item("vname"))
            lv.SubItems.Add(Dt.Rows(indx).Item("vmake"))
            lv.SubItems.Add(Dt.Rows(indx).Item("vmodel"))
            lv.SubItems.Add(Dt.Rows(indx).Item("vmileage"))
            lv.SubItems.Add(Dt.Rows(indx).Item("enginecap"))
            lv.SubItems.Add(Dt.Rows(indx).Item("price"))
            lv.SubItems.Add(Dt.Rows(indx).Item("vtype"))
            lv.SubItems.Add(Dt.Rows(indx).Item("chasisno"))
            lv.SubItems.Add(Dt.Rows(indx).Item("vehicleno"))

            ListView1.Items.Add(lv)
        Next
        rs.Dispose()
        con.Close()
    End Sub

    Private Sub ListView1_DoubleClick(sender As Object, e As EventArgs) Handles ListView1.DoubleClick
        sellvehicle.vehicleidtxt.Text = ListView1.SelectedItems(0).Text
        sellvehicle.vehiclenametxt.Text = ListView1.SelectedItems(0).SubItems(1).Text
        sellvehicle.vehiclemaketxt.Text = ListView1.SelectedItems(0).SubItems(2).Text
        sellvehicle.vehiclemodeltxt.Text = ListView1.SelectedItems(0).SubItems(3).Text
        ''also show these details in vehicleMaintaince form.
        vehiclemaintaince.Label21.Text = ListView1.SelectedItems(0).Text
        vehiclemaintaince.vehiclenametxt.Text = ListView1.SelectedItems(0).SubItems(1).Text
        vehiclemaintaince.vehiclemaketxt.Text = ListView1.SelectedItems(0).SubItems(2).Text
        vehiclemaintaince.vehiclemodeltxt.Text = ListView1.SelectedItems(0).SubItems(3).Text
        vehiclemaintaince.vehicletypetxt.Text = ListView1.SelectedItems(0).SubItems(7).Text
        vehiclemaintaince.chasisnotxt.Text = ListView1.SelectedItems(0).SubItems(8).Text
        vehiclemaintaince.vehiclenotxt.Text = ListView1.SelectedItems(0).SubItems(9).Text
        ''Vehicle owner registeration

        RegVehicleOwner.vehicletxt.Text = ListView1.SelectedItems(0).SubItems(1).Text
        RegVehicleOwner.vehicletypetxt.Text = ListView1.SelectedItems(0).SubItems(7).Text
        RegVehicleOwner.chasisnotxt.Text = ListView1.SelectedItems(0).SubItems(8).Text
        RegVehicleOwner.vehiclenotxt.Text = ListView1.SelectedItems(0).SubItems(9).Text

        'vehicle reservation
        VehicleReservation.t9.Text = ListView1.SelectedItems(0).SubItems(0).Text
        VehicleReservation.t6.Text = ListView1.SelectedItems(0).SubItems(1).Text
        VehicleReservation.t7.Text = ListView1.SelectedItems(0).SubItems(7).Text
        VehicleReservation.t8.Text = ListView1.SelectedItems(0).SubItems(8).Text

        Me.Close()

    End Sub
End Class