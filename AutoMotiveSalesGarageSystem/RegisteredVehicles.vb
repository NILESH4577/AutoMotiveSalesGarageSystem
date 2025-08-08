Imports System.Data.OleDb

Public Class RegisteredVehicles
    Dim conString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\automobile\automobileDB.accdb"
    ReadOnly con As OleDbConnection = New OleDbConnection(conString)
    Dim cmd As OleDbCommand
    Dim adapter As OleDbDataAdapter
    ReadOnly dt As DataTable = New DataTable()
    Private Sub RegisteredVehicles_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.SetupListView()
        Retrive()
    End Sub
    Private Sub SetupListView()
        ListView1.View = View.Details
        ListView1.FullRowSelect = True
        '' Construct Columins
        ListView1.Columns.Add("ID", 50)
        ListView1.Columns.Add("Vehicle Name", 100)
        ListView1.Columns.Add("Make", 70)
        ListView1.Columns.Add("Model", 70)
        ListView1.Columns.Add("Mileage", 50)
        ListView1.Columns.Add("Capacity", 80)
        ListView1.Columns.Add("Price", 90)
        ListView1.Columns.Add("type", 70)
    End Sub
    Private Sub Populate(ID As String, VehicleName As String, Make As String, Model As String, Mileage As String, EngineCapacity As String, Price As String, type As String)
        'Row array
        Dim row As String() = New String() {ID, VehicleName, Make, Model, Mileage, EngineCapacity, Price, type}
        Dim item As ListViewItem = New ListViewItem(row)
        ListView1.Items.Add(item)
    End Sub
    Private Sub Retrive()
        Dim sql As String = "Select *from vehiclereg"
        cmd = New OleDbCommand(sql, con)
        'Open Connection and retrive data\
        Try
            con.Open()
            adapter = New OleDbDataAdapter(cmd)
            adapter.Fill(dt)
            For Each row In dt.Rows
                Populate(row(0), row(1), row(2), row(3), row(4), row(5), row(6), row(7))
            Next
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Me.Close()
    End Sub
End Class