Namespace Dr.Creative
	' Token: 0x0200000E RID: 14
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class Waitingform
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x060000CD RID: 205 RVA: 0x00025CF4 File Offset: 0x000240F4
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x060000CE RID: 206 RVA: 0x00025D2C File Offset: 0x0002412C
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Me.GroupControl1 = New Global.DevExpress.XtraEditors.GroupControl()
			Me.lblNextAppointment = New Global.DevExpress.XtraEditors.LabelControl()
			Me.lblCurrentAppointment = New Global.DevExpress.XtraEditors.LabelControl()
			CType(Me.GroupControl1, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.GroupControl1.SuspendLayout()
			Me.SuspendLayout()
			Me.GroupControl1.Controls.Add(Me.lblNextAppointment)
			Me.GroupControl1.Controls.Add(Me.lblCurrentAppointment)
			Dim groupControl As Global.System.Windows.Forms.Control = Me.GroupControl1
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(13, 12)
			groupControl.Location = point
			Me.GroupControl1.Name = "GroupControl1"
			Dim groupControl2 As Global.System.Windows.Forms.Control = Me.GroupControl1
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(1913, 1044)
			groupControl2.Size = size
			Me.GroupControl1.TabIndex = 0
			Me.lblNextAppointment.Appearance.Font = New Global.System.Drawing.Font("Cairo Medium", 100F, Global.System.Drawing.FontStyle.Bold)
			Me.lblNextAppointment.Appearance.Options.UseFont = True
			Dim lblNextAppointment As Global.System.Windows.Forms.Control = Me.lblNextAppointment
			point = New Global.System.Drawing.Point(826, 606)
			lblNextAppointment.Location = point
			Me.lblNextAppointment.Name = "lblNextAppointment"
			Dim lblNextAppointment2 As Global.System.Windows.Forms.Control = Me.lblNextAppointment
			size = New Global.System.Drawing.Size(602, 253)
			lblNextAppointment2.Size = size
			Me.lblNextAppointment.TabIndex = 1
			Me.lblNextAppointment.Text = "الحجز التالي"
			Me.lblCurrentAppointment.Appearance.Font = New Global.System.Drawing.Font("Cairo Medium", 100F, Global.System.Drawing.FontStyle.Bold)
			Me.lblCurrentAppointment.Appearance.Options.UseFont = True
			Dim lblCurrentAppointment As Global.System.Windows.Forms.Control = Me.lblCurrentAppointment
			point = New Global.System.Drawing.Point(787, 146)
			lblCurrentAppointment.Location = point
			Me.lblCurrentAppointment.Name = "lblCurrentAppointment"
			Dim lblCurrentAppointment2 As Global.System.Windows.Forms.Control = Me.lblCurrentAppointment
			size = New Global.System.Drawing.Size(641, 253)
			lblCurrentAppointment2.Size = size
			Me.lblCurrentAppointment.TabIndex = 0
			Me.lblCurrentAppointment.Text = "الحجز الحالي"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(1938, 1068)
			Me.ClientSize = size
			Me.Controls.Add(Me.GroupControl1)
			Me.Name = "Waitingform"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "شاشة الإنتظار"
			Me.WindowState = Global.System.Windows.Forms.FormWindowState.Maximized
			CType(Me.GroupControl1, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.GroupControl1.ResumeLayout(False)
			Me.GroupControl1.PerformLayout()
			Me.ResumeLayout(False)
		End Sub

		' Token: 0x04000051 RID: 81
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
