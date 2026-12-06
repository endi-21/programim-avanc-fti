<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLevizja
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblFTI = New Label()
        btnLevizX = New Button()
        btnLevizY = New Button()
        lblHapi = New Label()
        nudHapi = New NumericUpDown()
        btnRivendos = New Button()
        lblStatusi = New Label()
        CType(nudHapi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblFTI
        ' 
        lblFTI.AutoSize = True
        lblFTI.Location = New Point(243, 116)
        lblFTI.Name = "lblFTI"
        lblFTI.Size = New Size(23, 15)
        lblFTI.TabIndex = 0
        lblFTI.Text = "FTI"
        ' 
        ' btnLevizX
        ' 
        btnLevizX.Location = New Point(69, 216)
        btnLevizX.Name = "btnLevizX"
        btnLevizX.Size = New Size(75, 23)
        btnLevizX.TabIndex = 1
        btnLevizX.Text = "Leviz X"
        btnLevizX.UseVisualStyleBackColor = True
        ' 
        ' btnLevizY
        ' 
        btnLevizY.Location = New Point(163, 216)
        btnLevizY.Name = "btnLevizY"
        btnLevizY.Size = New Size(75, 23)
        btnLevizY.TabIndex = 2
        btnLevizY.Text = "Leviz Y"
        btnLevizY.UseVisualStyleBackColor = True
        ' 
        ' lblHapi
        ' 
        lblHapi.AutoSize = True
        lblHapi.Location = New Point(259, 220)
        lblHapi.Name = "lblHapi"
        lblHapi.Size = New Size(35, 15)
        lblHapi.TabIndex = 3
        lblHapi.Text = "Hapi:"
        ' 
        ' nudHapi
        ' 
        nudHapi.Location = New Point(300, 216)
        nudHapi.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        nudHapi.Name = "nudHapi"
        nudHapi.Size = New Size(62, 23)
        nudHapi.TabIndex = 4
        nudHapi.Value = New Decimal(New Integer() {20, 0, 0, 0})
        ' 
        ' btnRivendos
        ' 
        btnRivendos.Location = New Point(387, 216)
        btnRivendos.Name = "btnRivendos"
        btnRivendos.Size = New Size(75, 23)
        btnRivendos.TabIndex = 5
        btnRivendos.Text = "Rivendos"
        btnRivendos.UseVisualStyleBackColor = True
        ' 
        ' lblStatusi
        ' 
        lblStatusi.AutoSize = True
        lblStatusi.Location = New Point(173, 270)
        lblStatusi.Name = "lblStatusi"
        lblStatusi.Size = New Size(141, 15)
        lblStatusi.TabIndex = 6
        lblStatusi.Text = "X: 0, Y: 0, Ngjyra: #000000"
        ' 
        ' FormLevizja
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(523, 352)
        Controls.Add(lblStatusi)
        Controls.Add(btnRivendos)
        Controls.Add(nudHapi)
        Controls.Add(lblHapi)
        Controls.Add(btnLevizY)
        Controls.Add(btnLevizX)
        Controls.Add(lblFTI)
        Name = "FormLevizja"
        Text = "Levizja e Label-it"
        CType(nudHapi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblFTI As Label
    Friend WithEvents btnLevizX As Button
    Friend WithEvents btnLevizY As Button
    Friend WithEvents lblHapi As Label
    Friend WithEvents nudHapi As NumericUpDown
    Friend WithEvents btnRivendos As Button
    Friend WithEvents lblStatusi As Label

End Class
