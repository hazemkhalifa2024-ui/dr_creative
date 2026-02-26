Namespace Dr.Creative
	' Token: 0x02000011 RID: 17
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class frmPrescriptionsList
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000118 RID: 280 RVA: 0x000281DC File Offset: 0x000265DC
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000119 RID: 281 RVA: 0x00028214 File Offset: 0x00026614
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Me.gcPrescriptions = New Global.DevExpress.XtraGrid.GridControl()
			Me.gvPrescriptions = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.gcPrescriptionDetails = New Global.DevExpress.XtraGrid.GridControl()
			Me.gvPrescriptionDetails = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.btnPrint = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnWhatsapp = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnEdit = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnSavePDF = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.LabelControl4 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl3 = New Global.DevExpress.XtraEditors.LabelControl()
			CType(Me.gcPrescriptions, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gvPrescriptions, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gcPrescriptionDetails, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gvPrescriptionDetails, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim gcPrescriptions As Global.System.Windows.Forms.Control = Me.gcPrescriptions
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(12, 44)
			gcPrescriptions.Location = point
			Me.gcPrescriptions.MainView = Me.gvPrescriptions
			Me.gcPrescriptions.Name = "gcPrescriptions"
			Me.gcPrescriptions.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim gcPrescriptions2 As Global.System.Windows.Forms.Control = Me.gcPrescriptions
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(970, 200)
			gcPrescriptions2.Size = size
			Me.gcPrescriptions.TabIndex = 0
			Me.gcPrescriptions.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.gvPrescriptions })
			Me.gvPrescriptions.GridControl = Me.gcPrescriptions
			Me.gvPrescriptions.Name = "gvPrescriptions"
			Dim gcPrescriptionDetails As Global.System.Windows.Forms.Control = Me.gcPrescriptionDetails
			point = New Global.System.Drawing.Point(12, 295)
			gcPrescriptionDetails.Location = point
			Me.gcPrescriptionDetails.MainView = Me.gvPrescriptionDetails
			Me.gcPrescriptionDetails.Name = "gcPrescriptionDetails"
			Me.gcPrescriptionDetails.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim gcPrescriptionDetails2 As Global.System.Windows.Forms.Control = Me.gcPrescriptionDetails
			size = New Global.System.Drawing.Size(970, 483)
			gcPrescriptionDetails2.Size = size
			Me.gcPrescriptionDetails.TabIndex = 1
			Me.gcPrescriptionDetails.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.gvPrescriptionDetails })
			Me.gvPrescriptionDetails.GridControl = Me.gcPrescriptionDetails
			Me.gvPrescriptionDetails.Name = "gvPrescriptionDetails"
			Dim btnPrint As Global.System.Windows.Forms.Control = Me.btnPrint
			point = New Global.System.Drawing.Point(374, 795)
			btnPrint.Location = point
			Me.btnPrint.Name = "btnPrint"
			Dim btnPrint2 As Global.System.Windows.Forms.Control = Me.btnPrint
			size = New Global.System.Drawing.Size(75, 23)
			btnPrint2.Size = size
			Me.btnPrint.TabIndex = 2
			Me.btnPrint.Text = "SimpleButton1"
			Dim btnWhatsapp As Global.System.Windows.Forms.Control = Me.btnWhatsapp
			point = New Global.System.Drawing.Point(503, 795)
			btnWhatsapp.Location = point
			Me.btnWhatsapp.Name = "btnWhatsapp"
			Dim btnWhatsapp2 As Global.System.Windows.Forms.Control = Me.btnWhatsapp
			size = New Global.System.Drawing.Size(75, 23)
			btnWhatsapp2.Size = size
			Me.btnWhatsapp.TabIndex = 3
			Me.btnWhatsapp.Text = "SimpleButton2"
			Dim btnEdit As Global.System.Windows.Forms.Control = Me.btnEdit
			point = New Global.System.Drawing.Point(643, 795)
			btnEdit.Location = point
			Me.btnEdit.Name = "btnEdit"
			Dim btnEdit2 As Global.System.Windows.Forms.Control = Me.btnEdit
			size = New Global.System.Drawing.Size(75, 23)
			btnEdit2.Size = size
			Me.btnEdit.TabIndex = 4
			Me.btnEdit.Text = "SimpleButton3"
			Dim btnSavePDF As Global.System.Windows.Forms.Control = Me.btnSavePDF
			point = New Global.System.Drawing.Point(221, 795)
			btnSavePDF.Location = point
			Me.btnSavePDF.Name = "btnSavePDF"
			Dim btnSavePDF2 As Global.System.Windows.Forms.Control = Me.btnSavePDF
			size = New Global.System.Drawing.Size(75, 23)
			btnSavePDF2.Size = size
			Me.btnSavePDF.TabIndex = 5
			Me.btnSavePDF.Text = "SimpleButton1"
			Me.LabelControl4.Appearance.Font = New Global.System.Drawing.Font("Cairo", 10F)
			Me.LabelControl4.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl4
			point = New Global.System.Drawing.Point(432, 263)
			labelControl.Location = point
			Me.LabelControl4.Name = "LabelControl4"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl4
			size = New Global.System.Drawing.Size(115, 26)
			labelControl2.Size = size
			Me.LabelControl4.TabIndex = 13
			Me.LabelControl4.Text = ": تفاصيل الروشتـــــة"
			Me.LabelControl3.Appearance.Font = New Global.System.Drawing.Font("Cairo", 10F)
			Me.LabelControl3.Appearance.Options.UseFont = True
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl3
			point = New Global.System.Drawing.Point(430, 12)
			labelControl3.Location = point
			Me.LabelControl3.Name = "LabelControl3"
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl3
			size = New Global.System.Drawing.Size(117, 26)
			labelControl4.Size = size
			Me.LabelControl3.TabIndex = 12
			Me.LabelControl3.Text = ": اختيار الروشتـــــــــة"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(993, 830)
			Me.ClientSize = size
			Me.Controls.Add(Me.LabelControl4)
			Me.Controls.Add(Me.LabelControl3)
			Me.Controls.Add(Me.btnSavePDF)
			Me.Controls.Add(Me.btnEdit)
			Me.Controls.Add(Me.btnWhatsapp)
			Me.Controls.Add(Me.btnPrint)
			Me.Controls.Add(Me.gcPrescriptionDetails)
			Me.Controls.Add(Me.gcPrescriptions)
			Me.Name = "frmPrescriptionsList"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "عرض الروشتات"
			CType(Me.gcPrescriptions, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gvPrescriptions, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gcPrescriptionDetails, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gvPrescriptionDetails, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x0400006E RID: 110
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
