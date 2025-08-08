Imports System.Data.OleDb

Public Class soldvehicles
    Private con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\automobile\automobileDB.accdb")
    Private Sub soldvehicles_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AutomobileDBDataSet.vehiclebuyerreg' table. You can move, or remove it, as needed.
        PopulateDataGridView()
    End Sub

    Private Sub PopulateDataGridView()
        Try
            ' Open the database connection
            con.Open()

            ' SQL query to select data from the reports table
            Dim sql As String = "SELECT * FROM vehiclebuyerreg"
            Dim cmd As New OleDbCommand(sql, con)

            ' Create a DataAdapter to fetch data
            Dim da As New OleDbDataAdapter(cmd)

            ' Create a DataTable to hold the data
            Dim dt As New DataTable()

            ' Fill the DataTable with data from the database
            da.Fill(dt)

            ' Bind the DataTable to the DataGridView
            DataGridView1.DataSource = dt

        Catch ex As Exception
            ' Display any errors
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the connection
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub
End Class