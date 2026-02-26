Namespace Dr.Creative
	' Token: 0x0200001E RID: 30
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class Payment
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x060002B5 RID: 693 RVA: 0x00035B68 File Offset: 0x00033F68
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x060002B6 RID: 694 RVA: 0x00035BA0 File Offset: 0x00033FA0
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.Payment))
			Me.txtname = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtamount = New Global.DevExpress.XtraEditors.TextEdit()
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl2 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl4 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl5 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl6 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl7 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.txtoldpaid = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtpaid = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtoutstand = New Global.DevExpress.XtraEditors.TextEdit()
			Me.SimpleButton1 = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.txtdate = New Global.DevExpress.XtraEditors.DateEdit()
			Me.cmbAppointments = New Global.DevExpress.XtraEditors.LookUpEdit()
			Me.LabelControl8 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl9 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.txtnotes = New Global.DevExpress.XtraEditors.TextEdit()
			CType(Me.txtname.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtamount.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtoldpaid.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtpaid.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtoutstand.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtdate.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtdate.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.cmbAppointments.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtnotes.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim txtname As Global.System.Windows.Forms.Control = Me.txtname
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(143, 30)
			txtname.Location = point
			Me.txtname.Name = "txtname"
			Dim txtname2 As Global.System.Windows.Forms.Control = Me.txtname
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(203, 20)
			txtname2.Size = size
			Me.txtname.TabIndex = 1
			Dim txtamount As Global.System.Windows.Forms.Control = Me.txtamount
			point = New Global.System.Drawing.Point(143, 56)
			txtamount.Location = point
			Me.txtamount.Name = "txtamount"
			Dim txtamount2 As Global.System.Windows.Forms.Control = Me.txtamount
			size = New Global.System.Drawing.Size(204, 20)
			txtamount2.Size = size
			Me.txtamount.TabIndex = 3
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.5F)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl1
			point = New Global.System.Drawing.Point(6, 1)
			labelControl.Location = point
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl1
			size = New Global.System.Drawing.Size(56, 24)
			labelControl2.Size = size
			Me.LabelControl1.TabIndex = 4
			Me.LabelControl1.Text = ": رقم الحجز"
			Me.LabelControl2.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.5F)
			Me.LabelControl2.Appearance.Options.UseFont = True
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl2
			point = New Global.System.Drawing.Point(6, 27)
			labelControl3.Location = point
			Me.LabelControl2.Name = "LabelControl2"
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl2
			size = New Global.System.Drawing.Size(69, 24)
			labelControl4.Size = size
			Me.LabelControl2.TabIndex = 5
			Me.LabelControl2.Text = ": اسم العميل"
			Me.LabelControl4.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.5F)
			Me.LabelControl4.Appearance.Options.UseFont = True
			Dim labelControl5 As Global.System.Windows.Forms.Control = Me.LabelControl4
			point = New Global.System.Drawing.Point(6, 53)
			labelControl5.Location = point
			Me.LabelControl4.Name = "LabelControl4"
			Dim labelControl6 As Global.System.Windows.Forms.Control = Me.LabelControl4
			size = New Global.System.Drawing.Size(66, 24)
			labelControl6.Size = size
			Me.LabelControl4.TabIndex = 7
			Me.LabelControl4.Text = ": رسوم الحجز"
			Me.LabelControl5.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.5F)
			Me.LabelControl5.Appearance.Options.UseFont = True
			Dim labelControl7 As Global.System.Windows.Forms.Control = Me.LabelControl5
			point = New Global.System.Drawing.Point(6, 84)
			labelControl7.Location = point
			Me.LabelControl5.Name = "LabelControl5"
			Dim labelControl8 As Global.System.Windows.Forms.Control = Me.LabelControl5
			size = New Global.System.Drawing.Size(125, 24)
			labelControl8.Size = size
			Me.LabelControl5.TabIndex = 8
			Me.LabelControl5.Text = ": المبلغ المدفوع مسبقاً"
			Me.LabelControl6.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.5F)
			Me.LabelControl6.Appearance.Options.UseFont = True
			Dim labelControl9 As Global.System.Windows.Forms.Control = Me.LabelControl6
			point = New Global.System.Drawing.Point(6, 112)
			labelControl9.Location = point
			Me.LabelControl6.Name = "LabelControl6"
			Dim labelControl10 As Global.System.Windows.Forms.Control = Me.LabelControl6
			size = New Global.System.Drawing.Size(110, 24)
			labelControl10.Size = size
			Me.LabelControl6.TabIndex = 9
			Me.LabelControl6.Text = ": المبلغ المدفوع الأن"
			Me.LabelControl7.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.5F)
			Me.LabelControl7.Appearance.Options.UseFont = True
			Dim labelControl11 As Global.System.Windows.Forms.Control = Me.LabelControl7
			point = New Global.System.Drawing.Point(6, 142)
			labelControl11.Location = point
			Me.LabelControl7.Name = "LabelControl7"
			Dim labelControl12 As Global.System.Windows.Forms.Control = Me.LabelControl7
			size = New Global.System.Drawing.Size(84, 24)
			labelControl12.Size = size
			Me.LabelControl7.TabIndex = 10
			Me.LabelControl7.Text = ": المبلغ المتبقي"
			Dim txtoldpaid As Global.System.Windows.Forms.Control = Me.txtoldpaid
			point = New Global.System.Drawing.Point(143, 87)
			txtoldpaid.Location = point
			Me.txtoldpaid.Name = "txtoldpaid"
			Dim txtoldpaid2 As Global.System.Windows.Forms.Control = Me.txtoldpaid
			size = New Global.System.Drawing.Size(203, 20)
			txtoldpaid2.Size = size
			Me.txtoldpaid.TabIndex = 11
			Dim txtpaid As Global.System.Windows.Forms.Control = Me.txtpaid
			point = New Global.System.Drawing.Point(142, 115)
			txtpaid.Location = point
			Me.txtpaid.Name = "txtpaid"
			Dim txtpaid2 As Global.System.Windows.Forms.Control = Me.txtpaid
			size = New Global.System.Drawing.Size(204, 20)
			txtpaid2.Size = size
			Me.txtpaid.TabIndex = 12
			Dim txtoutstand As Global.System.Windows.Forms.Control = Me.txtoutstand
			point = New Global.System.Drawing.Point(142, 145)
			txtoutstand.Location = point
			Me.txtoutstand.Name = "txtoutstand"
			Dim txtoutstand2 As Global.System.Windows.Forms.Control = Me.txtoutstand
			size = New Global.System.Drawing.Size(204, 20)
			txtoutstand2.Size = size
			Me.txtoutstand.TabIndex = 13
			Me.SimpleButton1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 11F)
			Me.SimpleButton1.Appearance.Options.UseFont = True
			Me.SimpleButton1.ImageOptions.SvgImage = CType(resources.GetObject("SimpleButton1.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim simpleButton As Global.System.Windows.Forms.Control = Me.SimpleButton1
			point = New Global.System.Drawing.Point(6, 233)
			simpleButton.Location = point
			Me.SimpleButton1.Name = "SimpleButton1"
			Dim simpleButton2 As Global.System.Windows.Forms.Control = Me.SimpleButton1
			size = New Global.System.Drawing.Size(340, 46)
			simpleButton2.Size = size
			Me.SimpleButton1.TabIndex = 14
			Me.SimpleButton1.Text = "حفظ"
			Me.txtdate.EditValue = Nothing
			Dim txtdate As Global.System.Windows.Forms.Control = Me.txtdate
			point = New Global.System.Drawing.Point(143, 177)
			txtdate.Location = point
			Me.txtdate.Name = "txtdate"
			Me.txtdate.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.txtdate.Properties.CalendarTimeEditing = Global.DevExpress.Utils.DefaultBoolean.[True]
			Me.txtdate.Properties.CalendarTimeProperties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.txtdate.Properties.DisplayFormat.FormatString = ""
			Me.txtdate.Properties.DisplayFormat.FormatType = Global.DevExpress.Utils.FormatType.DateTime
			Me.txtdate.Properties.EditFormat.FormatString = ""
			Me.txtdate.Properties.EditFormat.FormatType = Global.DevExpress.Utils.FormatType.DateTime
			Me.txtdate.Properties.Mask.EditMask = ""
			Me.txtdate.Properties.Mask.MaskType = Global.DevExpress.XtraEditors.Mask.MaskType.None
			Dim txtdate2 As Global.System.Windows.Forms.Control = Me.txtdate
			size = New Global.System.Drawing.Size(204, 20)
			txtdate2.Size = size
			Me.txtdate.TabIndex = 15
			Me.cmbAppointments.EditValue = ""
			Dim cmbAppointments As Global.System.Windows.Forms.Control = Me.cmbAppointments
			point = New Global.System.Drawing.Point(143, 4)
			cmbAppointments.Location = point
			Me.cmbAppointments.Name = "cmbAppointments"
			Me.cmbAppointments.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.cmbAppointments.Properties.ImmediatePopup = True
			Dim cmbAppointments2 As Global.System.Windows.Forms.Control = Me.cmbAppointments
			size = New Global.System.Drawing.Size(204, 20)
			cmbAppointments2.Size = size
			Me.cmbAppointments.TabIndex = 17
			Me.LabelControl8.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.5F)
			Me.LabelControl8.Appearance.Options.UseFont = True
			Dim labelControl13 As Global.System.Windows.Forms.Control = Me.LabelControl8
			point = New Global.System.Drawing.Point(6, 174)
			labelControl13.Location = point
			Me.LabelControl8.Name = "LabelControl8"
			Dim labelControl14 As Global.System.Windows.Forms.Control = Me.LabelControl8
			size = New Global.System.Drawing.Size(74, 24)
			labelControl14.Size = size
			Me.LabelControl8.TabIndex = 18
			Me.LabelControl8.Text = "التاريخ والوقت"
			Me.LabelControl9.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.5F)
			Me.LabelControl9.Appearance.Options.UseFont = True
			Dim labelControl15 As Global.System.Windows.Forms.Control = Me.LabelControl9
			point = New Global.System.Drawing.Point(6, 203)
			labelControl15.Location = point
			Me.LabelControl9.Name = "LabelControl9"
			Dim labelControl16 As Global.System.Windows.Forms.Control = Me.LabelControl9
			size = New Global.System.Drawing.Size(48, 24)
			labelControl16.Size = size
			Me.LabelControl9.TabIndex = 19
			Me.LabelControl9.Text = "ملاحظات"
			Dim txtnotes As Global.System.Windows.Forms.Control = Me.txtnotes
			point = New Global.System.Drawing.Point(143, 206)
			txtnotes.Location = point
			Me.txtnotes.Name = "txtnotes"
			Me.txtnotes.Properties.DisplayFormat.FormatType = Global.DevExpress.Utils.FormatType.DateTime
			Me.txtnotes.Properties.EditFormat.FormatType = Global.DevExpress.Utils.FormatType.DateTime
			Dim txtnotes2 As Global.System.Windows.Forms.Control = Me.txtnotes
			size = New Global.System.Drawing.Size(204, 20)
			txtnotes2.Size = size
			Me.txtnotes.TabIndex = 16
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(357, 289)
			Me.ClientSize = size
			Me.Controls.Add(Me.LabelControl9)
			Me.Controls.Add(Me.LabelControl8)
			Me.Controls.Add(Me.SimpleButton1)
			Me.Controls.Add(Me.txtoutstand)
			Me.Controls.Add(Me.txtpaid)
			Me.Controls.Add(Me.txtoldpaid)
			Me.Controls.Add(Me.LabelControl7)
			Me.Controls.Add(Me.LabelControl6)
			Me.Controls.Add(Me.LabelControl5)
			Me.Controls.Add(Me.LabelControl4)
			Me.Controls.Add(Me.LabelControl2)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.txtamount)
			Me.Controls.Add(Me.txtname)
			Me.Controls.Add(Me.txtdate)
			Me.Controls.Add(Me.cmbAppointments)
			Me.Controls.Add(Me.txtnotes)
			Me.Name = "Payment"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "المدفوعات"
			CType(Me.txtname.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtamount.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtoldpaid.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtpaid.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtoutstand.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtdate.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtdate.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.cmbAppointments.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtnotes.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x0400011B RID: 283
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
