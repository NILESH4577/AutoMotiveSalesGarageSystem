<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegisteredVehicles
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.VehicleregBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AutomobileDBDataSet = New AutoMotiveSalesGarageSystem.automobileDBDataSet()
        Me.VehicleregTableAdapter = New AutoMotiveSalesGarageSystem.automobileDBDataSetTableAdapters.vehicleregTableAdapter()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button8 = New System.Windows.Forms.Button()
        CType(Me.VehicleregBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AutomobileDBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'VehicleregBindingSource
        '
        Me.VehicleregBindingSource.DataMember = "vehiclereg"
        Me.VehicleregBindingSource.DataSource = Me.AutomobileDBDataSet
        '
        'AutomobileDBDataSet
        '
        Me.AutomobileDBDataSet.DataSetName = "automobileDBDataSet"
        Me.AutomobileDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'VehicleregTableAdapter
        '
        Me.VehicleregTableAdapter.ClearBeforeFill = True
        '
        'ListView1
        '
        Me.ListView1.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(16, 91)
        Me.ListView1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(1117, 431)
        Me.ListView1.TabIndex = 2
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(468, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(196, 27)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Registered Vehicles"
        '
        'Button8
        '
        Me.Button8.BackColor = System.Drawing.Color.Transparent
        Me.Button8.BackgroundImage = Global.AutoMotiveSalesGarageSystem.My.Resources.Resources.close_error_pngrepo_com
        Me.Button8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Button8.FlatAppearance.BorderSize = 0
        Me.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button8.Location = New System.Drawing.Point(1069, 15)
        Me.Button8.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(65, 49)
        Me.Button8.TabIndex = 59
        Me.Button8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.Button8.UseVisualStyleBackColor = False
        '
        'RegisteredVehicles
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1157, 538)
        Me.Controls.Add(Me.Button8)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ListView1)
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.ForeColor = System.Drawing.Color.Black
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "RegisteredVehicles"
        Me.Text = "RegisteredVehicles"
        CType(Me.VehicleregBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AutomobileDBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents AutomobileDBDataSet As automobileDBDataSet
    Friend WithEvents VehicleregBindingSource As BindingSource
    Friend WithEvents VehicleregTableAdapter As automobileDBDataSetTableAdapters.vehicleregTableAdapter
    Friend WithEvents ListView1 As ListView
    Friend WithEvents Label1 As Label
    Friend WithEvents Button8 As Button
End Class
