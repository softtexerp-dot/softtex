<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Grey_Challan_Printing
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
        Me.lblbuttonname = New System.Windows.Forms.Label()
        Me.BOOK_CODE = New System.Windows.Forms.Label()
        Me.lblpartyAccountcode = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblbuttonname
        '
        Me.lblbuttonname.AutoSize = True
        Me.lblbuttonname.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblbuttonname.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblbuttonname.Location = New System.Drawing.Point(110, 30)
        Me.lblbuttonname.Name = "lblbuttonname"
        Me.lblbuttonname.Size = New System.Drawing.Size(68, 14)
        Me.lblbuttonname.TabIndex = 91908
        Me.lblbuttonname.Text = "Entry No."
        '
        'BOOK_CODE
        '
        Me.BOOK_CODE.AutoSize = True
        Me.BOOK_CODE.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BOOK_CODE.ForeColor = System.Drawing.Color.DarkBlue
        Me.BOOK_CODE.Location = New System.Drawing.Point(110, 64)
        Me.BOOK_CODE.Name = "BOOK_CODE"
        Me.BOOK_CODE.Size = New System.Drawing.Size(68, 14)
        Me.BOOK_CODE.TabIndex = 91909
        Me.BOOK_CODE.Text = "Entry No."
        '
        'lblpartyAccountcode
        '
        Me.lblpartyAccountcode.AutoSize = True
        Me.lblpartyAccountcode.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblpartyAccountcode.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblpartyAccountcode.Location = New System.Drawing.Point(110, 93)
        Me.lblpartyAccountcode.Name = "lblpartyAccountcode"
        Me.lblpartyAccountcode.Size = New System.Drawing.Size(68, 14)
        Me.lblpartyAccountcode.TabIndex = 91910
        Me.lblpartyAccountcode.Text = "Entry No."
        '
        'Grey_Challan_Printing
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblpartyAccountcode)
        Me.Controls.Add(Me.BOOK_CODE)
        Me.Controls.Add(Me.lblbuttonname)
        Me.Name = "Grey_Challan_Printing"
        Me.Text = "Grey_Challan_Printing"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblbuttonname As Label
    Friend WithEvents BOOK_CODE As Label
    Friend WithEvents lblpartyAccountcode As Label
End Class
