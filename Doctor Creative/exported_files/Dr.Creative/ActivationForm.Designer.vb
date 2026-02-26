Namespace Dr.Creative
	' Token: 0x0200000C RID: 12
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class ActivationForm
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000082 RID: 130 RVA: 0x0002318C File Offset: 0x0002158C
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000083 RID: 131 RVA: 0x000231C4 File Offset: 0x000215C4
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.ActivationForm))
			Me.lblstatus = New Global.DevExpress.XtraEditors.LabelControl()
			Me.txtDeviceID = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtSerial = New Global.DevExpress.XtraEditors.TextEdit()
			Me.btnCopyID = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnActivate = New Global.DevExpress.XtraEditors.SimpleButton()
			CType(Me.txtDeviceID.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtSerial.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Me.lblstatus.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.lblstatus.Appearance.Options.UseFont = True
			Dim lblstatus As Global.System.Windows.Forms.Control = Me.lblstatus
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(113, 80)
			lblstatus.Location = point
			Me.lblstatus.Name = "lblstatus"
			Dim lblstatus2 As Global.System.Windows.Forms.Control = Me.lblstatus
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(78, 24)
			lblstatus2.Size = size
			Me.lblstatus.TabIndex = 0
			Me.lblstatus.Text = "LabelControl1"
			Dim txtDeviceID As Global.System.Windows.Forms.Control = Me.txtDeviceID
			point = New Global.System.Drawing.Point(12, 10)
			txtDeviceID.Location = point
			Me.txtDeviceID.Name = "txtDeviceID"
			Me.txtDeviceID.Properties.[ReadOnly] = True
			Dim txtDeviceID2 As Global.System.Windows.Forms.Control = Me.txtDeviceID
			size = New Global.System.Drawing.Size(315, 20)
			txtDeviceID2.Size = size
			Me.txtDeviceID.TabIndex = 1
			Dim txtSerial As Global.System.Windows.Forms.Control = Me.txtSerial
			point = New Global.System.Drawing.Point(13, 44)
			txtSerial.Location = point
			Me.txtSerial.Name = "txtSerial"
			Dim txtSerial2 As Global.System.Windows.Forms.Control = Me.txtSerial
			size = New Global.System.Drawing.Size(356, 20)
			txtSerial2.Size = size
			Me.txtSerial.TabIndex = 2
			Me.btnCopyID.ImageOptions.SvgImage = CType(resources.GetObject("btnCopyID.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnCopyID As Global.System.Windows.Forms.Control = Me.btnCopyID
			point = New Global.System.Drawing.Point(333, 2)
			btnCopyID.Location = point
			Me.btnCopyID.Name = "btnCopyID"
			Dim btnCopyID2 As Global.System.Windows.Forms.Control = Me.btnCopyID
			size = New Global.System.Drawing.Size(36, 36)
			btnCopyID2.Size = size
			Me.btnCopyID.TabIndex = 3
			Me.btnActivate.Appearance.Font = New Global.System.Drawing.Font("Cairo", 11.25F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnActivate.Appearance.Options.UseFont = True
			Dim btnActivate As Global.System.Windows.Forms.Control = Me.btnActivate
			point = New Global.System.Drawing.Point(13, 80)
			btnActivate.Location = point
			Me.btnActivate.Name = "btnActivate"
			Dim btnActivate2 As Global.System.Windows.Forms.Control = Me.btnActivate
			size = New Global.System.Drawing.Size(65, 32)
			btnActivate2.Size = size
			Me.btnActivate.TabIndex = 4
			Me.btnActivate.Text = "تفعيل"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(379, 124)
			Me.ClientSize = size
			Me.Controls.Add(Me.btnActivate)
			Me.Controls.Add(Me.btnCopyID)
			Me.Controls.Add(Me.txtSerial)
			Me.Controls.Add(Me.txtDeviceID)
			Me.Controls.Add(Me.lblstatus)
			Me.Name = "ActivationForm"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "تفعيل النظام"
			CType(Me.txtDeviceID.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtSerial.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x04000031 RID: 49
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
