Namespace Dr.Creative
	' Token: 0x0200001D RID: 29
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class AddPatientForm
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000277 RID: 631 RVA: 0x000338A0 File Offset: 0x00031CA0
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000278 RID: 632 RVA: 0x000338D8 File Offset: 0x00031CD8
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.AddPatientForm))
			Me.txtID = New Global.DevExpress.XtraEditors.TextEdit()
			Me.btnAddPatient = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.LabelControl9 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl8 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl7 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl6 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl5 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl4 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl3 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl2 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.txtAddress = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtEmail = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtNotes = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtPhone = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtAge = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtFullName = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtBirthDate = New Global.DevExpress.XtraEditors.DateEdit()
			Me.txtGender = New Global.DevExpress.XtraEditors.ComboBoxEdit()
			Me.LabelControl10 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.txtMedicalHistory = New Global.DevExpress.XtraEditors.MemoEdit()
			Me.txtInsuranceDetails = New Global.DevExpress.XtraEditors.MemoEdit()
			CType(Me.txtID.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtAddress.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtEmail.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtNotes.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtPhone.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtAge.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtFullName.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtBirthDate.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtBirthDate.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtGender.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtMedicalHistory.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtInsuranceDetails.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim txtID As Global.System.Windows.Forms.Control = Me.txtID
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(15, 342)
			txtID.Location = point
			Me.txtID.Name = "txtID"
			Dim txtID2 As Global.System.Windows.Forms.Control = Me.txtID
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(100, 20)
			txtID2.Size = size
			Me.txtID.TabIndex = 40
			Me.txtID.Visible = False
			Me.btnAddPatient.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnAddPatient.Appearance.Options.UseFont = True
			Me.btnAddPatient.ImageOptions.SvgImage = CType(resources.GetObject("btnAddPatient.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnAddPatient As Global.System.Windows.Forms.Control = Me.btnAddPatient
			point = New Global.System.Drawing.Point(15, 312)
			btnAddPatient.Location = point
			Me.btnAddPatient.Name = "btnAddPatient"
			Dim btnAddPatient2 As Global.System.Windows.Forms.Control = Me.btnAddPatient
			size = New Global.System.Drawing.Size(528, 50)
			btnAddPatient2.Size = size
			Me.btnAddPatient.TabIndex = 39
			Me.btnAddPatient.Text = "إضافة مريض"
			Me.LabelControl9.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl9.Appearance.Options.UseFont = True
			Me.LabelControl9.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl9
			point = New Global.System.Drawing.Point(12, 171)
			labelControl.Location = point
			Me.LabelControl9.Name = "LabelControl9"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl9
			size = New Global.System.Drawing.Size(69, 23)
			labelControl2.Size = size
			Me.LabelControl9.TabIndex = 38
			Me.LabelControl9.Text = "التاريخ المرضي"
			Me.LabelControl8.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl8.Appearance.Options.UseFont = True
			Me.LabelControl8.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl8
			point = New Global.System.Drawing.Point(286, 107)
			labelControl3.Location = point
			Me.LabelControl8.Name = "LabelControl8"
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl8
			size = New Global.System.Drawing.Size(45, 23)
			labelControl4.Size = size
			Me.LabelControl8.TabIndex = 37
			Me.LabelControl8.Text = "ملاحظات"
			Me.LabelControl7.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl7.Appearance.Options.UseFont = True
			Me.LabelControl7.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl5 As Global.System.Windows.Forms.Control = Me.LabelControl7
			point = New Global.System.Drawing.Point(12, 114)
			labelControl5.Location = point
			Me.LabelControl7.Name = "LabelControl7"
			Dim labelControl6 As Global.System.Windows.Forms.Control = Me.LabelControl7
			size = New Global.System.Drawing.Size(76, 23)
			labelControl6.Size = size
			Me.LabelControl7.TabIndex = 36
			Me.LabelControl7.Text = "البريد الإلكتروني"
			Me.LabelControl6.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl6.Appearance.Options.UseFont = True
			Me.LabelControl6.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl7 As Global.System.Windows.Forms.Control = Me.LabelControl6
			point = New Global.System.Drawing.Point(286, 78)
			labelControl7.Location = point
			Me.LabelControl6.Name = "LabelControl6"
			Dim labelControl8 As Global.System.Windows.Forms.Control = Me.LabelControl6
			size = New Global.System.Drawing.Size(36, 23)
			labelControl8.Size = size
			Me.LabelControl6.TabIndex = 35
			Me.LabelControl6.Text = "العنوان"
			Me.LabelControl5.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl5.Appearance.Options.UseFont = True
			Me.LabelControl5.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl9 As Global.System.Windows.Forms.Control = Me.LabelControl5
			point = New Global.System.Drawing.Point(12, 78)
			labelControl9.Location = point
			Me.LabelControl5.Name = "LabelControl5"
			Dim labelControl10 As Global.System.Windows.Forms.Control = Me.LabelControl5
			size = New Global.System.Drawing.Size(60, 23)
			labelControl10.Size = size
			Me.LabelControl5.TabIndex = 34
			Me.LabelControl5.Text = "رقم الموبايل"
			Me.LabelControl4.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl4.Appearance.Options.UseFont = True
			Me.LabelControl4.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl11 As Global.System.Windows.Forms.Control = Me.LabelControl4
			point = New Global.System.Drawing.Point(286, 41)
			labelControl11.Location = point
			Me.LabelControl4.Name = "LabelControl4"
			Dim labelControl12 As Global.System.Windows.Forms.Control = Me.LabelControl4
			size = New Global.System.Drawing.Size(24, 23)
			labelControl12.Size = size
			Me.LabelControl4.TabIndex = 33
			Me.LabelControl4.Text = "السن"
			Me.LabelControl3.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl3.Appearance.Options.UseFont = True
			Me.LabelControl3.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl13 As Global.System.Windows.Forms.Control = Me.LabelControl3
			point = New Global.System.Drawing.Point(12, 41)
			labelControl13.Location = point
			Me.LabelControl3.Name = "LabelControl3"
			Dim labelControl14 As Global.System.Windows.Forms.Control = Me.LabelControl3
			size = New Global.System.Drawing.Size(32, 23)
			labelControl14.Size = size
			Me.LabelControl3.TabIndex = 32
			Me.LabelControl3.Text = "الجنس"
			Me.LabelControl2.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl2.Appearance.Options.UseFont = True
			Me.LabelControl2.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl15 As Global.System.Windows.Forms.Control = Me.LabelControl2
			point = New Global.System.Drawing.Point(286, 5)
			labelControl15.Location = point
			Me.LabelControl2.Name = "LabelControl2"
			Dim labelControl16 As Global.System.Windows.Forms.Control = Me.LabelControl2
			size = New Global.System.Drawing.Size(57, 23)
			labelControl16.Size = size
			Me.LabelControl2.TabIndex = 31
			Me.LabelControl2.Text = "تاريخ الميلاد"
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Me.LabelControl1.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl17 As Global.System.Windows.Forms.Control = Me.LabelControl1
			point = New Global.System.Drawing.Point(12, 5)
			labelControl17.Location = point
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl18 As Global.System.Windows.Forms.Control = Me.LabelControl1
			size = New Global.System.Drawing.Size(61, 23)
			labelControl18.Size = size
			Me.LabelControl1.TabIndex = 30
			Me.LabelControl1.Text = "اسم المريض"
			Me.txtAddress.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim txtAddress As Global.System.Windows.Forms.Control = Me.txtAddress
			point = New Global.System.Drawing.Point(349, 75)
			txtAddress.Location = point
			Me.txtAddress.Name = "txtAddress"
			Me.txtAddress.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtAddress.Properties.Appearance.Options.UseFont = True
			Dim txtAddress2 As Global.System.Windows.Forms.Control = Me.txtAddress
			size = New Global.System.Drawing.Size(194, 30)
			txtAddress2.Size = size
			Me.txtAddress.TabIndex = 28
			Me.txtEmail.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim txtEmail As Global.System.Windows.Forms.Control = Me.txtEmail
			point = New Global.System.Drawing.Point(94, 111)
			txtEmail.Location = point
			Me.txtEmail.Name = "txtEmail"
			Me.txtEmail.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtEmail.Properties.Appearance.Options.UseFont = True
			Dim txtEmail2 As Global.System.Windows.Forms.Control = Me.txtEmail
			size = New Global.System.Drawing.Size(169, 30)
			txtEmail2.Size = size
			Me.txtEmail.TabIndex = 27
			Me.txtNotes.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim txtNotes As Global.System.Windows.Forms.Control = Me.txtNotes
			point = New Global.System.Drawing.Point(349, 111)
			txtNotes.Location = point
			Me.txtNotes.Name = "txtNotes"
			Me.txtNotes.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtNotes.Properties.Appearance.Options.UseFont = True
			Dim txtNotes2 As Global.System.Windows.Forms.Control = Me.txtNotes
			size = New Global.System.Drawing.Size(194, 30)
			txtNotes2.Size = size
			Me.txtNotes.TabIndex = 26
			Me.txtPhone.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim txtPhone As Global.System.Windows.Forms.Control = Me.txtPhone
			point = New Global.System.Drawing.Point(94, 75)
			txtPhone.Location = point
			Me.txtPhone.Name = "txtPhone"
			Me.txtPhone.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtPhone.Properties.Appearance.Options.UseFont = True
			Dim txtPhone2 As Global.System.Windows.Forms.Control = Me.txtPhone
			size = New Global.System.Drawing.Size(169, 30)
			txtPhone2.Size = size
			Me.txtPhone.TabIndex = 25
			Me.txtAge.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim txtAge As Global.System.Windows.Forms.Control = Me.txtAge
			point = New Global.System.Drawing.Point(349, 38)
			txtAge.Location = point
			Me.txtAge.Name = "txtAge"
			Me.txtAge.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtAge.Properties.Appearance.Options.UseFont = True
			Me.txtAge.Properties.Mask.BeepOnError = True
			Me.txtAge.Properties.Mask.EditMask = "n"
			Me.txtAge.Properties.Mask.MaskType = Global.DevExpress.XtraEditors.Mask.MaskType.Numeric
			Dim txtAge2 As Global.System.Windows.Forms.Control = Me.txtAge
			size = New Global.System.Drawing.Size(194, 30)
			txtAge2.Size = size
			Me.txtAge.TabIndex = 24
			Me.txtFullName.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim txtFullName As Global.System.Windows.Forms.Control = Me.txtFullName
			point = New Global.System.Drawing.Point(94, 2)
			txtFullName.Location = point
			Me.txtFullName.Name = "txtFullName"
			Me.txtFullName.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtFullName.Properties.Appearance.Options.UseFont = True
			Dim txtFullName2 As Global.System.Windows.Forms.Control = Me.txtFullName
			size = New Global.System.Drawing.Size(169, 30)
			txtFullName2.Size = size
			Me.txtFullName.TabIndex = 21
			Me.txtBirthDate.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Me.txtBirthDate.EditValue = Nothing
			Dim txtBirthDate As Global.System.Windows.Forms.Control = Me.txtBirthDate
			point = New Global.System.Drawing.Point(349, 2)
			txtBirthDate.Location = point
			Me.txtBirthDate.Name = "txtBirthDate"
			Me.txtBirthDate.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtBirthDate.Properties.Appearance.Options.UseFont = True
			Me.txtBirthDate.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.txtBirthDate.Properties.CalendarTimeProperties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.txtBirthDate.Properties.Mask.EditMask = ""
			Me.txtBirthDate.Properties.Mask.MaskType = Global.DevExpress.XtraEditors.Mask.MaskType.None
			Dim txtBirthDate2 As Global.System.Windows.Forms.Control = Me.txtBirthDate
			size = New Global.System.Drawing.Size(194, 30)
			txtBirthDate2.Size = size
			Me.txtBirthDate.TabIndex = 22
			Me.txtGender.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Me.txtGender.EditValue = ""
			Dim txtGender As Global.System.Windows.Forms.Control = Me.txtGender
			point = New Global.System.Drawing.Point(94, 38)
			txtGender.Location = point
			Me.txtGender.Name = "txtGender"
			Me.txtGender.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtGender.Properties.Appearance.Options.UseFont = True
			Me.txtGender.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.txtGender.Properties.DropDownRows = 2
			Me.txtGender.Properties.Items.AddRange(New Object() { "أنثى", "ذكر" })
			Me.txtGender.Properties.Sorted = True
			Dim txtGender2 As Global.System.Windows.Forms.Control = Me.txtGender
			size = New Global.System.Drawing.Size(169, 30)
			txtGender2.Size = size
			Me.txtGender.TabIndex = 23
			Me.LabelControl10.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl10.Appearance.Options.UseFont = True
			Me.LabelControl10.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Dim labelControl19 As Global.System.Windows.Forms.Control = Me.LabelControl10
			point = New Global.System.Drawing.Point(12, 256)
			labelControl19.Location = point
			Me.LabelControl10.Name = "LabelControl10"
			Dim labelControl20 As Global.System.Windows.Forms.Control = Me.LabelControl10
			size = New Global.System.Drawing.Size(64, 23)
			labelControl20.Size = size
			Me.LabelControl10.TabIndex = 42
			Me.LabelControl10.Text = "بيانات التأمين"
			Me.txtMedicalHistory.Cursor = Global.System.Windows.Forms.Cursors.Arrow
			Me.txtMedicalHistory.EditValue = " "
			Dim txtMedicalHistory As Global.System.Windows.Forms.Control = Me.txtMedicalHistory
			point = New Global.System.Drawing.Point(98, 147)
			txtMedicalHistory.Location = point
			Me.txtMedicalHistory.Name = "txtMedicalHistory"
			Me.txtMedicalHistory.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtMedicalHistory.Properties.Appearance.Options.UseFont = True
			Dim txtMedicalHistory2 As Global.System.Windows.Forms.Control = Me.txtMedicalHistory
			size = New Global.System.Drawing.Size(445, 79)
			txtMedicalHistory2.Size = size
			Me.txtMedicalHistory.TabIndex = 29
			Dim txtInsuranceDetails As Global.System.Windows.Forms.Control = Me.txtInsuranceDetails
			point = New Global.System.Drawing.Point(98, 233)
			txtInsuranceDetails.Location = point
			Me.txtInsuranceDetails.Name = "txtInsuranceDetails"
			Me.txtInsuranceDetails.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.25F)
			Me.txtInsuranceDetails.Properties.Appearance.Options.UseFont = True
			Dim txtInsuranceDetails2 As Global.System.Windows.Forms.Control = Me.txtInsuranceDetails
			size = New Global.System.Drawing.Size(445, 73)
			txtInsuranceDetails2.Size = size
			Me.txtInsuranceDetails.TabIndex = 43
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(555, 371)
			Me.ClientSize = size
			Me.Controls.Add(Me.txtInsuranceDetails)
			Me.Controls.Add(Me.LabelControl10)
			Me.Controls.Add(Me.txtID)
			Me.Controls.Add(Me.btnAddPatient)
			Me.Controls.Add(Me.LabelControl9)
			Me.Controls.Add(Me.LabelControl8)
			Me.Controls.Add(Me.LabelControl7)
			Me.Controls.Add(Me.LabelControl6)
			Me.Controls.Add(Me.LabelControl5)
			Me.Controls.Add(Me.LabelControl4)
			Me.Controls.Add(Me.LabelControl3)
			Me.Controls.Add(Me.LabelControl2)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.txtAddress)
			Me.Controls.Add(Me.txtEmail)
			Me.Controls.Add(Me.txtNotes)
			Me.Controls.Add(Me.txtPhone)
			Me.Controls.Add(Me.txtAge)
			Me.Controls.Add(Me.txtFullName)
			Me.Controls.Add(Me.txtBirthDate)
			Me.Controls.Add(Me.txtGender)
			Me.Controls.Add(Me.txtMedicalHistory)
			Me.Name = "AddPatientForm"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "إضافة مريض جديد"
			CType(Me.txtID.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtAddress.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtEmail.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtNotes.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtPhone.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtAge.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtFullName.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtBirthDate.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtBirthDate.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtGender.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtMedicalHistory.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtInsuranceDetails.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x04000101 RID: 257
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
