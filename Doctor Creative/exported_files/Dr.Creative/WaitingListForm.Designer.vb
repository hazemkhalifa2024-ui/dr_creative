Namespace Dr.Creative
	' Token: 0x0200000F RID: 15
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class WaitingListForm
		Inherits Global.DevExpress.XtraBars.Ribbon.RibbonForm

		' Token: 0x060000D9 RID: 217 RVA: 0x000261F0 File Offset: 0x000245F0
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x060000DA RID: 218 RVA: 0x00026228 File Offset: 0x00024628
		Private Sub InitializeComponent()
			Me.components = New Global.System.ComponentModel.Container()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.WaitingListForm))
			Me.dgvAppointments = New Global.DevExpress.XtraGrid.GridControl()
			Me.gridView = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.Timer1 = New Global.System.Windows.Forms.Timer(Me.components)
			Me.GroupControl1 = New Global.DevExpress.XtraEditors.GroupControl()
			Me.lblNextAppointment = New Global.DevExpress.XtraEditors.LabelControl()
			Me.lblCurrentAppointment = New Global.DevExpress.XtraEditors.LabelControl()
			Me.GroupControl2 = New Global.DevExpress.XtraEditors.GroupControl()
			Me.btnPostpone = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnWaitingForm = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnDoctorEntry = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnMarkDone = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnExportExcel = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.GroupControl3 = New Global.DevExpress.XtraEditors.GroupControl()
			Me.btnexcel = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnRefresh = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnprint = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnDelete = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnNew = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnEdit = New Global.DevExpress.XtraEditors.SimpleButton()
			CType(Me.dgvAppointments, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gridView, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.GroupControl1, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.GroupControl1.SuspendLayout()
			CType(Me.GroupControl2, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.GroupControl2.SuspendLayout()
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.GroupControl3.SuspendLayout()
			Me.SuspendLayout()
			Dim dgvAppointments As Global.System.Windows.Forms.Control = Me.dgvAppointments
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(0, 109)
			dgvAppointments.Location = point
			Me.dgvAppointments.MainView = Me.gridView
			Me.dgvAppointments.Name = "dgvAppointments"
			Me.dgvAppointments.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim dgvAppointments2 As Global.System.Windows.Forms.Control = Me.dgvAppointments
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(1589, 637)
			dgvAppointments2.Size = size
			Me.dgvAppointments.TabIndex = 2
			Me.dgvAppointments.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.gridView })
			Me.gridView.BorderStyle = Global.DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
			Me.gridView.GridControl = Me.dgvAppointments
			Me.gridView.Name = "gridView"
			Me.gridView.OptionsBehavior.Editable = False
			Me.gridView.OptionsBehavior.[ReadOnly] = True
			Me.GroupControl1.Controls.Add(Me.lblNextAppointment)
			Me.GroupControl1.Controls.Add(Me.lblCurrentAppointment)
			Dim groupControl As Global.System.Windows.Forms.Control = Me.GroupControl1
			point = New Global.System.Drawing.Point(1595, 288)
			groupControl.Location = point
			Me.GroupControl1.Name = "GroupControl1"
			Me.GroupControl1.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim groupControl2 As Global.System.Windows.Forms.Control = Me.GroupControl1
			size = New Global.System.Drawing.Size(311, 125)
			groupControl2.Size = size
			Me.GroupControl1.TabIndex = 4
			Me.GroupControl1.Text = "الانتظار"
			Me.lblNextAppointment.Appearance.Font = New Global.System.Drawing.Font("Cairo", 11.25F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.lblNextAppointment.Appearance.Options.UseFont = True
			Dim lblNextAppointment As Global.System.Windows.Forms.Control = Me.lblNextAppointment
			point = New Global.System.Drawing.Point(80, 86)
			lblNextAppointment.Location = point
			Me.lblNextAppointment.Name = "lblNextAppointment"
			Dim lblNextAppointment2 As Global.System.Windows.Forms.Control = Me.lblNextAppointment
			size = New Global.System.Drawing.Size(87, 29)
			lblNextAppointment2.Size = size
			Me.lblNextAppointment.TabIndex = 1
			Me.lblNextAppointment.Text = "LabelControl2"
			Me.lblCurrentAppointment.Appearance.Font = New Global.System.Drawing.Font("Cairo", 11.25F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.lblCurrentAppointment.Appearance.Options.UseFont = True
			Dim lblCurrentAppointment As Global.System.Windows.Forms.Control = Me.lblCurrentAppointment
			point = New Global.System.Drawing.Point(80, 37)
			lblCurrentAppointment.Location = point
			Me.lblCurrentAppointment.Name = "lblCurrentAppointment"
			Dim lblCurrentAppointment2 As Global.System.Windows.Forms.Control = Me.lblCurrentAppointment
			size = New Global.System.Drawing.Size(69, 29)
			lblCurrentAppointment2.Size = size
			Me.lblCurrentAppointment.TabIndex = 0
			Me.lblCurrentAppointment.Text = "الحجز الحالي"
			Me.GroupControl2.Controls.Add(Me.btnPostpone)
			Me.GroupControl2.Controls.Add(Me.btnWaitingForm)
			Me.GroupControl2.Controls.Add(Me.btnDoctorEntry)
			Me.GroupControl2.Controls.Add(Me.btnMarkDone)
			Dim groupControl3 As Global.System.Windows.Forms.Control = Me.GroupControl2
			point = New Global.System.Drawing.Point(1595, 109)
			groupControl3.Location = point
			Me.GroupControl2.Name = "GroupControl2"
			Me.GroupControl2.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim groupControl4 As Global.System.Windows.Forms.Control = Me.GroupControl2
			size = New Global.System.Drawing.Size(311, 125)
			groupControl4.Size = size
			Me.GroupControl2.TabIndex = 5
			Me.GroupControl2.Text = "اجــــــــــراءات"
			Me.btnPostpone.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnPostpone.Appearance.Options.UseFont = True
			Dim btnPostpone As Global.System.Windows.Forms.Control = Me.btnPostpone
			point = New Global.System.Drawing.Point(5, 26)
			btnPostpone.Location = point
			Me.btnPostpone.Name = "btnPostpone"
			Dim btnPostpone2 As Global.System.Windows.Forms.Control = Me.btnPostpone
			size = New Global.System.Drawing.Size(150, 43)
			btnPostpone2.Size = size
			Me.btnPostpone.TabIndex = 3
			Me.btnPostpone.Text = "تأجيل الحالة"
			Me.btnWaitingForm.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnWaitingForm.Appearance.Options.UseFont = True
			Dim btnWaitingForm As Global.System.Windows.Forms.Control = Me.btnWaitingForm
			point = New Global.System.Drawing.Point(5, 75)
			btnWaitingForm.Location = point
			Me.btnWaitingForm.Name = "btnWaitingForm"
			Dim btnWaitingForm2 As Global.System.Windows.Forms.Control = Me.btnWaitingForm
			size = New Global.System.Drawing.Size(150, 43)
			btnWaitingForm2.Size = size
			Me.btnWaitingForm.TabIndex = 2
			Me.btnWaitingForm.Text = "شاشة انتظار العملاء"
			Me.btnDoctorEntry.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnDoctorEntry.Appearance.Options.UseFont = True
			Dim btnDoctorEntry As Global.System.Windows.Forms.Control = Me.btnDoctorEntry
			point = New Global.System.Drawing.Point(161, 26)
			btnDoctorEntry.Location = point
			Me.btnDoctorEntry.Name = "btnDoctorEntry"
			Dim btnDoctorEntry2 As Global.System.Windows.Forms.Control = Me.btnDoctorEntry
			size = New Global.System.Drawing.Size(133, 43)
			btnDoctorEntry2.Size = size
			Me.btnDoctorEntry.TabIndex = 1
			Me.btnDoctorEntry.Text = "دخول الحالة"
			Me.btnMarkDone.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnMarkDone.Appearance.Options.UseFont = True
			Dim btnMarkDone As Global.System.Windows.Forms.Control = Me.btnMarkDone
			point = New Global.System.Drawing.Point(161, 75)
			btnMarkDone.Location = point
			Me.btnMarkDone.Name = "btnMarkDone"
			Dim btnMarkDone2 As Global.System.Windows.Forms.Control = Me.btnMarkDone
			size = New Global.System.Drawing.Size(133, 43)
			btnMarkDone2.Size = size
			Me.btnMarkDone.TabIndex = 0
			Me.btnMarkDone.Text = "خروج الحالة"
			Me.btnExportExcel.Caption = "تصدير كـ إكسل"
			Me.btnExportExcel.Id = 23
			Me.btnExportExcel.ImageOptions.Image = CType(resources.GetObject("btnExportExcel.ImageOptions.Image"), Global.System.Drawing.Image)
			Me.btnExportExcel.ImageOptions.LargeImage = CType(resources.GetObject("btnExportExcel.ImageOptions.LargeImage"), Global.System.Drawing.Image)
			Me.btnExportExcel.Name = "btnExportExcel"
			Me.GroupControl3.Controls.Add(Me.btnexcel)
			Me.GroupControl3.Controls.Add(Me.btnRefresh)
			Me.GroupControl3.Controls.Add(Me.btnprint)
			Me.GroupControl3.Controls.Add(Me.btnDelete)
			Me.GroupControl3.Controls.Add(Me.btnNew)
			Me.GroupControl3.Controls.Add(Me.btnEdit)
			Dim groupControl5 As Global.System.Windows.Forms.Control = Me.GroupControl3
			point = New Global.System.Drawing.Point(0, 3)
			groupControl5.Location = point
			Me.GroupControl3.Name = "GroupControl3"
			Dim groupControl6 As Global.System.Windows.Forms.Control = Me.GroupControl3
			size = New Global.System.Drawing.Size(683, 100)
			groupControl6.Size = size
			Me.GroupControl3.TabIndex = 8
			Me.GroupControl3.Text = "الإجراءات"
			Me.btnexcel.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnexcel.Appearance.Options.UseFont = True
			Me.btnexcel.ImageOptions.Image = CType(resources.GetObject("btnexcel.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnexcel As Global.System.Windows.Forms.Control = Me.btnexcel
			point = New Global.System.Drawing.Point(14, 26)
			btnexcel.Location = point
			Me.btnexcel.Name = "btnexcel"
			Dim btnexcel2 As Global.System.Windows.Forms.Control = Me.btnexcel
			size = New Global.System.Drawing.Size(143, 69)
			btnexcel2.Size = size
			Me.btnexcel.TabIndex = 10
			Me.btnexcel.Text = "تصدير كـإكسل"
			Me.btnRefresh.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnRefresh.Appearance.Options.UseFont = True
			Me.btnRefresh.ImageOptions.SvgImage = CType(resources.GetObject("btnRefresh.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnRefresh As Global.System.Windows.Forms.Control = Me.btnRefresh
			point = New Global.System.Drawing.Point(259, 26)
			btnRefresh.Location = point
			Me.btnRefresh.Name = "btnRefresh"
			Dim btnRefresh2 As Global.System.Windows.Forms.Control = Me.btnRefresh
			size = New Global.System.Drawing.Size(75, 69)
			btnRefresh2.Size = size
			Me.btnRefresh.TabIndex = 3
			Me.btnRefresh.Text = "تحديث"
			Me.btnprint.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnprint.Appearance.Options.UseFont = True
			Me.btnprint.ImageOptions.Image = CType(resources.GetObject("btnprint.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnprint As Global.System.Windows.Forms.Control = Me.btnprint
			point = New Global.System.Drawing.Point(163, 26)
			btnprint.Location = point
			Me.btnprint.Name = "btnprint"
			Dim btnprint2 As Global.System.Windows.Forms.Control = Me.btnprint
			size = New Global.System.Drawing.Size(90, 69)
			btnprint2.Size = size
			Me.btnprint.TabIndex = 9
			Me.btnprint.Text = "طباعة"
			Me.btnDelete.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnDelete.Appearance.Options.UseFont = True
			Me.btnDelete.ImageOptions.SvgImage = CType(resources.GetObject("btnDelete.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnDelete As Global.System.Windows.Forms.Control = Me.btnDelete
			point = New Global.System.Drawing.Point(340, 26)
			btnDelete.Location = point
			Me.btnDelete.Name = "btnDelete"
			Dim btnDelete2 As Global.System.Windows.Forms.Control = Me.btnDelete
			size = New Global.System.Drawing.Size(75, 69)
			btnDelete2.Size = size
			Me.btnDelete.TabIndex = 2
			Me.btnDelete.Text = "حذف"
			Me.btnNew.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnNew.Appearance.Options.UseFont = True
			Me.btnNew.ImageOptions.Image = CType(resources.GetObject("btnNew.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnNew As Global.System.Windows.Forms.Control = Me.btnNew
			point = New Global.System.Drawing.Point(596, 26)
			btnNew.Location = point
			Me.btnNew.Name = "btnNew"
			Dim btnNew2 As Global.System.Windows.Forms.Control = Me.btnNew
			size = New Global.System.Drawing.Size(75, 69)
			btnNew2.Size = size
			Me.btnNew.TabIndex = 0
			Me.btnNew.Text = "جديد"
			Me.btnEdit.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnEdit.Appearance.Options.UseFont = True
			Me.btnEdit.ImageOptions.SvgImage = CType(resources.GetObject("btnEdit.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnEdit As Global.System.Windows.Forms.Control = Me.btnEdit
			point = New Global.System.Drawing.Point(421, 26)
			btnEdit.Location = point
			Me.btnEdit.Name = "btnEdit"
			Dim btnEdit2 As Global.System.Windows.Forms.Control = Me.btnEdit
			size = New Global.System.Drawing.Size(169, 69)
			btnEdit2.Size = size
			Me.btnEdit.TabIndex = 1
			Me.btnEdit.Text = "حفظ التعديلات"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(1938, 776)
			Me.ClientSize = size
			Me.Controls.Add(Me.GroupControl3)
			Me.Controls.Add(Me.GroupControl2)
			Me.Controls.Add(Me.GroupControl1)
			Me.Controls.Add(Me.dgvAppointments)
			Me.Name = "WaitingListForm"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "  قائمة انتظار المرضى"
			CType(Me.dgvAppointments, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gridView, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.GroupControl1, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.GroupControl1.ResumeLayout(False)
			Me.GroupControl1.PerformLayout()
			CType(Me.GroupControl2, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.GroupControl2.ResumeLayout(False)
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.GroupControl3.ResumeLayout(False)
			Me.ResumeLayout(False)
		End Sub

		' Token: 0x04000056 RID: 86
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
