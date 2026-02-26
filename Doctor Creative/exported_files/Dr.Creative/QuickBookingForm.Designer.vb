Namespace Dr.Creative
	' Token: 0x0200000D RID: 13
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class QuickBookingForm
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000096 RID: 150 RVA: 0x00023A5C File Offset: 0x00021E5C
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000097 RID: 151 RVA: 0x00023A94 File Offset: 0x00021E94
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.QuickBookingForm))
			Me.txtPatientID = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtAppointmentid = New Global.DevExpress.XtraEditors.TextEdit()
			Me.btnAddPatient = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.txtAppointmentDateTime = New Global.DevExpress.XtraEditors.DateEdit()
			Me.txtStatus = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtNotes = New Global.DevExpress.XtraEditors.TextEdit()
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl2 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl3 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl4 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl5 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl6 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.cboPatient = New Global.DevExpress.XtraEditors.SearchLookUpEdit()
			Me.SearchLookUpEdit1View = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.btnBookAppointment = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.txtBookingAmount = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtPaidAmount = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtoutstand = New Global.DevExpress.XtraEditors.TextEdit()
			Me.LabelControl7 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl8 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl9 = New Global.DevExpress.XtraEditors.LabelControl()
			CType(Me.txtPatientID.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtAppointmentid.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtAppointmentDateTime.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtAppointmentDateTime.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtStatus.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtNotes.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.cboPatient.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.SearchLookUpEdit1View, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtBookingAmount.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtPaidAmount.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtoutstand.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim txtPatientID As Global.System.Windows.Forms.Control = Me.txtPatientID
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(80, 50)
			txtPatientID.Location = point
			Me.txtPatientID.Name = "txtPatientID"
			Me.txtPatientID.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtPatientID.Properties.Appearance.Options.UseFont = True
			Me.txtPatientID.Properties.[ReadOnly] = True
			Dim txtPatientID2 As Global.System.Windows.Forms.Control = Me.txtPatientID
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(187, 26)
			txtPatientID2.Size = size
			Me.txtPatientID.TabIndex = 1
			Dim txtAppointmentid As Global.System.Windows.Forms.Control = Me.txtAppointmentid
			point = New Global.System.Drawing.Point(81, 80)
			txtAppointmentid.Location = point
			Me.txtAppointmentid.Name = "txtAppointmentid"
			Me.txtAppointmentid.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtAppointmentid.Properties.Appearance.Options.UseFont = True
			Me.txtAppointmentid.Properties.[ReadOnly] = True
			Dim txtAppointmentid2 As Global.System.Windows.Forms.Control = Me.txtAppointmentid
			size = New Global.System.Drawing.Size(187, 26)
			txtAppointmentid2.Size = size
			Me.txtAppointmentid.TabIndex = 2
			Me.btnAddPatient.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnAddPatient.Appearance.Options.UseFont = True
			Dim btnAddPatient As Global.System.Windows.Forms.Control = Me.btnAddPatient
			point = New Global.System.Drawing.Point(234, 17)
			btnAddPatient.Location = point
			Me.btnAddPatient.Name = "btnAddPatient"
			Dim btnAddPatient2 As Global.System.Windows.Forms.Control = Me.btnAddPatient
			size = New Global.System.Drawing.Size(33, 27)
			btnAddPatient2.Size = size
			Me.btnAddPatient.TabIndex = 3
			Me.btnAddPatient.Text = "+"
			Me.txtAppointmentDateTime.EditValue = Nothing
			Dim txtAppointmentDateTime As Global.System.Windows.Forms.Control = Me.txtAppointmentDateTime
			point = New Global.System.Drawing.Point(81, 112)
			txtAppointmentDateTime.Location = point
			Me.txtAppointmentDateTime.Name = "txtAppointmentDateTime"
			Me.txtAppointmentDateTime.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtAppointmentDateTime.Properties.Appearance.Options.UseFont = True
			Me.txtAppointmentDateTime.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.txtAppointmentDateTime.Properties.CalendarTimeEditing = Global.DevExpress.Utils.DefaultBoolean.[True]
			Me.txtAppointmentDateTime.Properties.CalendarTimeProperties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Dim txtAppointmentDateTime2 As Global.System.Windows.Forms.Control = Me.txtAppointmentDateTime
			size = New Global.System.Drawing.Size(187, 26)
			txtAppointmentDateTime2.Size = size
			Me.txtAppointmentDateTime.TabIndex = 4
			Dim txtStatus As Global.System.Windows.Forms.Control = Me.txtStatus
			point = New Global.System.Drawing.Point(81, 144)
			txtStatus.Location = point
			Me.txtStatus.Name = "txtStatus"
			Me.txtStatus.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtStatus.Properties.Appearance.Options.UseFont = True
			Dim txtStatus2 As Global.System.Windows.Forms.Control = Me.txtStatus
			size = New Global.System.Drawing.Size(186, 26)
			txtStatus2.Size = size
			Me.txtStatus.TabIndex = 5
			Dim txtNotes As Global.System.Windows.Forms.Control = Me.txtNotes
			point = New Global.System.Drawing.Point(81, 176)
			txtNotes.Location = point
			Me.txtNotes.Name = "txtNotes"
			Me.txtNotes.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtNotes.Properties.Appearance.Options.UseFont = True
			Dim txtNotes2 As Global.System.Windows.Forms.Control = Me.txtNotes
			size = New Global.System.Drawing.Size(186, 26)
			txtNotes2.Size = size
			Me.txtNotes.TabIndex = 6
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl1
			point = New Global.System.Drawing.Point(11, 21)
			labelControl.Location = point
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl1
			size = New Global.System.Drawing.Size(54, 20)
			labelControl2.Size = size
			Me.LabelControl1.TabIndex = 8
			Me.LabelControl1.Text = "اسم المريض"
			Me.LabelControl2.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl2.Appearance.Options.UseFont = True
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl2
			point = New Global.System.Drawing.Point(11, 53)
			labelControl3.Location = point
			Me.LabelControl2.Name = "LabelControl2"
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl2
			size = New Global.System.Drawing.Size(44, 20)
			labelControl4.Size = size
			Me.LabelControl2.TabIndex = 9
			Me.LabelControl2.Text = "م. المريض"
			Me.LabelControl3.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl3.Appearance.Options.UseFont = True
			Dim labelControl5 As Global.System.Windows.Forms.Control = Me.LabelControl3
			point = New Global.System.Drawing.Point(11, 83)
			labelControl5.Location = point
			Me.LabelControl3.Name = "LabelControl3"
			Dim labelControl6 As Global.System.Windows.Forms.Control = Me.LabelControl3
			size = New Global.System.Drawing.Size(34, 20)
			labelControl6.Size = size
			Me.LabelControl3.TabIndex = 10
			Me.LabelControl3.Text = "م. الححز"
			Me.LabelControl4.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl4.Appearance.Options.UseFont = True
			Dim labelControl7 As Global.System.Windows.Forms.Control = Me.LabelControl4
			point = New Global.System.Drawing.Point(11, 115)
			labelControl7.Location = point
			Me.LabelControl4.Name = "LabelControl4"
			Dim labelControl8 As Global.System.Windows.Forms.Control = Me.LabelControl4
			size = New Global.System.Drawing.Size(51, 20)
			labelControl8.Size = size
			Me.LabelControl4.TabIndex = 11
			Me.LabelControl4.Text = "موعد الحجز"
			Me.LabelControl5.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl5.Appearance.Options.UseFont = True
			Dim labelControl9 As Global.System.Windows.Forms.Control = Me.LabelControl5
			point = New Global.System.Drawing.Point(11, 147)
			labelControl9.Location = point
			Me.LabelControl5.Name = "LabelControl5"
			Dim labelControl10 As Global.System.Windows.Forms.Control = Me.LabelControl5
			size = New Global.System.Drawing.Size(25, 20)
			labelControl10.Size = size
			Me.LabelControl5.TabIndex = 12
			Me.LabelControl5.Text = "الحالة"
			Me.LabelControl6.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl6.Appearance.Options.UseFont = True
			Dim labelControl11 As Global.System.Windows.Forms.Control = Me.LabelControl6
			point = New Global.System.Drawing.Point(11, 179)
			labelControl11.Location = point
			Me.LabelControl6.Name = "LabelControl6"
			Dim labelControl12 As Global.System.Windows.Forms.Control = Me.LabelControl6
			size = New Global.System.Drawing.Size(40, 20)
			labelControl12.Size = size
			Me.LabelControl6.TabIndex = 13
			Me.LabelControl6.Text = "ملاحظات"
			Dim cboPatient As Global.System.Windows.Forms.Control = Me.cboPatient
			point = New Global.System.Drawing.Point(81, 18)
			cboPatient.Location = point
			Me.cboPatient.Name = "cboPatient"
			Me.cboPatient.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.cboPatient.Properties.Appearance.Options.UseFont = True
			Me.cboPatient.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.cboPatient.Properties.NullText = ""
			Me.cboPatient.Properties.PopupSizeable = False
			Me.cboPatient.Properties.PopupView = Me.SearchLookUpEdit1View
			Dim cboPatient2 As Global.System.Windows.Forms.Control = Me.cboPatient
			size = New Global.System.Drawing.Size(147, 26)
			cboPatient2.Size = size
			Me.cboPatient.TabIndex = 0
			Me.SearchLookUpEdit1View.FocusRectStyle = Global.DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
			Me.SearchLookUpEdit1View.Name = "SearchLookUpEdit1View"
			Me.SearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = False
			Me.SearchLookUpEdit1View.OptionsView.ShowGroupPanel = False
			Me.btnBookAppointment.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F)
			Me.btnBookAppointment.Appearance.Options.UseFont = True
			Me.btnBookAppointment.ImageOptions.SvgImage = CType(resources.GetObject("btnBookAppointment.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnBookAppointment As Global.System.Windows.Forms.Control = Me.btnBookAppointment
			point = New Global.System.Drawing.Point(11, 313)
			btnBookAppointment.Location = point
			Me.btnBookAppointment.Name = "btnBookAppointment"
			Dim btnBookAppointment2 As Global.System.Windows.Forms.Control = Me.btnBookAppointment
			size = New Global.System.Drawing.Size(257, 38)
			btnBookAppointment2.Size = size
			Me.btnBookAppointment.TabIndex = 14
			Me.btnBookAppointment.Text = "تسجيـــــــــــــل"
			Dim txtBookingAmount As Global.System.Windows.Forms.Control = Me.txtBookingAmount
			point = New Global.System.Drawing.Point(82, 208)
			txtBookingAmount.Location = point
			Me.txtBookingAmount.Name = "txtBookingAmount"
			Me.txtBookingAmount.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F)
			Me.txtBookingAmount.Properties.Appearance.Options.UseFont = True
			Dim txtBookingAmount2 As Global.System.Windows.Forms.Control = Me.txtBookingAmount
			size = New Global.System.Drawing.Size(186, 26)
			txtBookingAmount2.Size = size
			Me.txtBookingAmount.TabIndex = 15
			Dim txtPaidAmount As Global.System.Windows.Forms.Control = Me.txtPaidAmount
			point = New Global.System.Drawing.Point(82, 240)
			txtPaidAmount.Location = point
			Me.txtPaidAmount.Name = "txtPaidAmount"
			Me.txtPaidAmount.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F)
			Me.txtPaidAmount.Properties.Appearance.Options.UseFont = True
			Dim txtPaidAmount2 As Global.System.Windows.Forms.Control = Me.txtPaidAmount
			size = New Global.System.Drawing.Size(185, 26)
			txtPaidAmount2.Size = size
			Me.txtPaidAmount.TabIndex = 16
			Dim txtoutstand As Global.System.Windows.Forms.Control = Me.txtoutstand
			point = New Global.System.Drawing.Point(82, 272)
			txtoutstand.Location = point
			Me.txtoutstand.Name = "txtoutstand"
			Me.txtoutstand.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F)
			Me.txtoutstand.Properties.Appearance.Options.UseFont = True
			Me.txtoutstand.Properties.[ReadOnly] = True
			Dim txtoutstand2 As Global.System.Windows.Forms.Control = Me.txtoutstand
			size = New Global.System.Drawing.Size(186, 26)
			txtoutstand2.Size = size
			Me.txtoutstand.TabIndex = 17
			Me.LabelControl7.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl7.Appearance.Options.UseFont = True
			Dim labelControl13 As Global.System.Windows.Forms.Control = Me.LabelControl7
			point = New Global.System.Drawing.Point(11, 211)
			labelControl13.Location = point
			Me.LabelControl7.Name = "LabelControl7"
			Dim labelControl14 As Global.System.Windows.Forms.Control = Me.LabelControl7
			size = New Global.System.Drawing.Size(61, 20)
			labelControl14.Size = size
			Me.LabelControl7.TabIndex = 18
			Me.LabelControl7.Text = "رسوم الكشف"
			Me.LabelControl8.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl8.Appearance.Options.UseFont = True
			Dim labelControl15 As Global.System.Windows.Forms.Control = Me.LabelControl8
			point = New Global.System.Drawing.Point(11, 243)
			labelControl15.Location = point
			Me.LabelControl8.Name = "LabelControl8"
			Dim labelControl16 As Global.System.Windows.Forms.Control = Me.LabelControl8
			size = New Global.System.Drawing.Size(38, 20)
			labelControl16.Size = size
			Me.LabelControl8.TabIndex = 19
			Me.LabelControl8.Text = "المدفوع"
			Me.LabelControl9.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.249999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl9.Appearance.Options.UseFont = True
			Dim labelControl17 As Global.System.Windows.Forms.Control = Me.LabelControl9
			point = New Global.System.Drawing.Point(11, 275)
			labelControl17.Location = point
			Me.LabelControl9.Name = "LabelControl9"
			Dim labelControl18 As Global.System.Windows.Forms.Control = Me.LabelControl9
			size = New Global.System.Drawing.Size(36, 20)
			labelControl18.Size = size
			Me.LabelControl9.TabIndex = 20
			Me.LabelControl9.Text = "المتبقي"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(278, 363)
			Me.ClientSize = size
			Me.Controls.Add(Me.LabelControl9)
			Me.Controls.Add(Me.LabelControl8)
			Me.Controls.Add(Me.LabelControl7)
			Me.Controls.Add(Me.txtoutstand)
			Me.Controls.Add(Me.txtPaidAmount)
			Me.Controls.Add(Me.txtBookingAmount)
			Me.Controls.Add(Me.btnBookAppointment)
			Me.Controls.Add(Me.LabelControl6)
			Me.Controls.Add(Me.LabelControl5)
			Me.Controls.Add(Me.LabelControl4)
			Me.Controls.Add(Me.LabelControl3)
			Me.Controls.Add(Me.LabelControl2)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.txtNotes)
			Me.Controls.Add(Me.txtStatus)
			Me.Controls.Add(Me.txtAppointmentDateTime)
			Me.Controls.Add(Me.btnAddPatient)
			Me.Controls.Add(Me.txtAppointmentid)
			Me.Controls.Add(Me.txtPatientID)
			Me.Controls.Add(Me.cboPatient)
			Me.Name = "QuickBookingForm"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "تسجيل حجز"
			CType(Me.txtPatientID.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtAppointmentid.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtAppointmentDateTime.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtAppointmentDateTime.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtStatus.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtNotes.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.cboPatient.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.SearchLookUpEdit1View, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtBookingAmount.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtPaidAmount.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtoutstand.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x04000038 RID: 56
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
