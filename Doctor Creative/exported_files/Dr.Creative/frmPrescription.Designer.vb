Namespace Dr.Creative
	' Token: 0x02000012 RID: 18
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Friend Partial Class frmPrescription
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000136 RID: 310 RVA: 0x00028E78 File Offset: 0x00027278
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000137 RID: 311 RVA: 0x00028EB0 File Offset: 0x000272B0
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.frmPrescription))
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.dtPrescriptionDate = New Global.DevExpress.XtraEditors.DateEdit()
			Me.gcPrescription = New Global.DevExpress.XtraGrid.GridControl()
			Me.gvPrescription = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.btnSavePrescription = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnPrintPrescription = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.luePatient = New Global.DevExpress.XtraEditors.LookUpEdit()
			Me.txtPrescriptionCode = New Global.DevExpress.XtraEditors.TextEdit()
			Me.LabelControl2 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl3 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl4 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.memoGeneralNotes = New Global.DevExpress.XtraEditors.MemoEdit()
			CType(Me.dtPrescriptionDate.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.dtPrescriptionDate.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gcPrescription, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gvPrescription, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.luePatient.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtPrescriptionCode.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.memoGeneralNotes.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl1
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(1035, 9)
			labelControl.Location = point
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl1
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(67, 23)
			labelControl2.Size = size
			Me.LabelControl1.TabIndex = 0
			Me.LabelControl1.Text = ": اسم المريض"
			Me.dtPrescriptionDate.EditValue = Nothing
			Dim dtPrescriptionDate As Global.System.Windows.Forms.Control = Me.dtPrescriptionDate
			point = New Global.System.Drawing.Point(446, 12)
			dtPrescriptionDate.Location = point
			Me.dtPrescriptionDate.Name = "dtPrescriptionDate"
			Me.dtPrescriptionDate.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.dtPrescriptionDate.Properties.CalendarTimeProperties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.dtPrescriptionDate.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim dtPrescriptionDate2 As Global.System.Windows.Forms.Control = Me.dtPrescriptionDate
			size = New Global.System.Drawing.Size(184, 20)
			dtPrescriptionDate2.Size = size
			Me.dtPrescriptionDate.TabIndex = 2
			Dim gcPrescription As Global.System.Windows.Forms.Control = Me.gcPrescription
			point = New Global.System.Drawing.Point(10, 74)
			gcPrescription.Location = point
			Me.gcPrescription.MainView = Me.gvPrescription
			Me.gcPrescription.Name = "gcPrescription"
			Me.gcPrescription.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim gcPrescription2 As Global.System.Windows.Forms.Control = Me.gcPrescription
			size = New Global.System.Drawing.Size(1452, 200)
			gcPrescription2.Size = size
			Me.gcPrescription.TabIndex = 3
			Me.gcPrescription.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.gvPrescription })
			Me.gvPrescription.GridControl = Me.gcPrescription
			Me.gvPrescription.Name = "gvPrescription"
			Me.btnSavePrescription.Appearance.Font = New Global.System.Drawing.Font("Cairo", 10F)
			Me.btnSavePrescription.Appearance.Options.UseFont = True
			Me.btnSavePrescription.ImageOptions.SvgImage = CType(resources.GetObject("btnSavePrescription.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnSavePrescription As Global.System.Windows.Forms.Control = Me.btnSavePrescription
			point = New Global.System.Drawing.Point(846, 433)
			btnSavePrescription.Location = point
			Me.btnSavePrescription.Name = "btnSavePrescription"
			Dim btnSavePrescription2 As Global.System.Windows.Forms.Control = Me.btnSavePrescription
			size = New Global.System.Drawing.Size(118, 46)
			btnSavePrescription2.Size = size
			Me.btnSavePrescription.TabIndex = 5
			Me.btnSavePrescription.Text = "حفظ"
			Me.btnPrintPrescription.Appearance.Font = New Global.System.Drawing.Font("Cairo", 10F)
			Me.btnPrintPrescription.Appearance.Options.UseFont = True
			Me.btnPrintPrescription.ImageOptions.SvgImage = CType(resources.GetObject("btnPrintPrescription.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnPrintPrescription As Global.System.Windows.Forms.Control = Me.btnPrintPrescription
			point = New Global.System.Drawing.Point(615, 433)
			btnPrintPrescription.Location = point
			Me.btnPrintPrescription.Name = "btnPrintPrescription"
			Dim btnPrintPrescription2 As Global.System.Windows.Forms.Control = Me.btnPrintPrescription
			size = New Global.System.Drawing.Size(122, 46)
			btnPrintPrescription2.Size = size
			Me.btnPrintPrescription.TabIndex = 6
			Me.btnPrintPrescription.Text = "طباعة"
			Dim luePatient As Global.System.Windows.Forms.Control = Me.luePatient
			point = New Global.System.Drawing.Point(809, 12)
			luePatient.Location = point
			Me.luePatient.Name = "luePatient"
			Me.luePatient.Properties.Appearance.Font = New Global.System.Drawing.Font("Tahoma", 8.25F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.luePatient.Properties.Appearance.Options.UseFont = True
			Me.luePatient.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.luePatient.Properties.NullText = ""
			Me.luePatient.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim luePatient2 As Global.System.Windows.Forms.Control = Me.luePatient
			size = New Global.System.Drawing.Size(220, 20)
			luePatient2.Size = size
			Me.luePatient.TabIndex = 1
			Dim txtPrescriptionCode As Global.System.Windows.Forms.Control = Me.txtPrescriptionCode
			point = New Global.System.Drawing.Point(572, 44)
			txtPrescriptionCode.Location = point
			Me.txtPrescriptionCode.Name = "txtPrescriptionCode"
			Me.txtPrescriptionCode.Properties.[ReadOnly] = True
			Me.txtPrescriptionCode.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim txtPrescriptionCode2 As Global.System.Windows.Forms.Control = Me.txtPrescriptionCode
			size = New Global.System.Drawing.Size(100, 20)
			txtPrescriptionCode2.Size = size
			Me.txtPrescriptionCode.TabIndex = 7
			Me.LabelControl2.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl2.Appearance.Options.UseFont = True
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl2
			point = New Global.System.Drawing.Point(636, 10)
			labelControl3.Location = point
			Me.LabelControl2.Name = "LabelControl2"
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl2
			size = New Global.System.Drawing.Size(75, 23)
			labelControl4.Size = size
			Me.LabelControl2.TabIndex = 9
			Me.LabelControl2.Text = ": التاريخ والوقت"
			Me.LabelControl3.Appearance.Font = New Global.System.Drawing.Font("Cairo", 10F)
			Me.LabelControl3.Appearance.Options.UseFont = True
			Dim labelControl5 As Global.System.Windows.Forms.Control = Me.LabelControl3
			point = New Global.System.Drawing.Point(697, 38)
			labelControl5.Location = point
			Me.LabelControl3.Name = "LabelControl3"
			Dim labelControl6 As Global.System.Windows.Forms.Control = Me.LabelControl3
			size = New Global.System.Drawing.Size(131, 26)
			labelControl6.Size = size
			Me.LabelControl3.TabIndex = 10
			Me.LabelControl3.Text = ": تفاصيل الروشتـــــــــة"
			Me.LabelControl4.Appearance.Font = New Global.System.Drawing.Font("Cairo", 10F)
			Me.LabelControl4.Appearance.Options.UseFont = True
			Dim labelControl7 As Global.System.Windows.Forms.Control = Me.LabelControl4
			point = New Global.System.Drawing.Point(707, 280)
			labelControl7.Location = point
			Me.LabelControl4.Name = "LabelControl4"
			Dim labelControl8 As Global.System.Windows.Forms.Control = Me.LabelControl4
			size = New Global.System.Drawing.Size(121, 26)
			labelControl8.Size = size
			Me.LabelControl4.TabIndex = 11
			Me.LabelControl4.Text = ": ملاحظـــات عامـــــة"
			Dim memoGeneralNotes As Global.System.Windows.Forms.Control = Me.memoGeneralNotes
			point = New Global.System.Drawing.Point(10, 315)
			memoGeneralNotes.Location = point
			Me.memoGeneralNotes.Name = "memoGeneralNotes"
			Dim memoGeneralNotes2 As Global.System.Windows.Forms.Control = Me.memoGeneralNotes
			size = New Global.System.Drawing.Size(1452, 112)
			memoGeneralNotes2.Size = size
			Me.memoGeneralNotes.TabIndex = 12
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(1474, 495)
			Me.ClientSize = size
			Me.Controls.Add(Me.memoGeneralNotes)
			Me.Controls.Add(Me.LabelControl4)
			Me.Controls.Add(Me.LabelControl3)
			Me.Controls.Add(Me.LabelControl2)
			Me.Controls.Add(Me.txtPrescriptionCode)
			Me.Controls.Add(Me.btnPrintPrescription)
			Me.Controls.Add(Me.btnSavePrescription)
			Me.Controls.Add(Me.gcPrescription)
			Me.Controls.Add(Me.dtPrescriptionDate)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.luePatient)
			Me.Name = "frmPrescription"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.Text = "كتابة روشتة"
			CType(Me.dtPrescriptionDate.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.dtPrescriptionDate.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gcPrescription, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gvPrescription, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.luePatient.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtPrescriptionCode.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.memoGeneralNotes.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x0400007A RID: 122
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
