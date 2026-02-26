Namespace Dr.Creative
	' Token: 0x02000024 RID: 36
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class ServiceManagementForm
		Inherits Global.DevExpress.XtraBars.Ribbon.RibbonForm

		' Token: 0x0600038A RID: 906 RVA: 0x0003DD38 File Offset: 0x0003C138
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x0600038B RID: 907 RVA: 0x0003DD70 File Offset: 0x0003C170
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.ServiceManagementForm))
			Me.gvservices = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.dgvservices = New Global.DevExpress.XtraGrid.GridControl()
			Me.GroupControl3 = New Global.DevExpress.XtraEditors.GroupControl()
			Me.SimpleButton1 = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnexcel = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnRefresh = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnprint = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnDelete = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnEdit = New Global.DevExpress.XtraEditors.SimpleButton()
			CType(Me.gvservices, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.dgvservices, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.GroupControl3.SuspendLayout()
			Me.SuspendLayout()
			Me.gvservices.GridControl = Me.dgvservices
			Me.gvservices.Name = "gvservices"
			Dim dgvservices As Global.System.Windows.Forms.Control = Me.dgvservices
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(0, 107)
			dgvservices.Location = point
			Me.dgvservices.MainView = Me.gvservices
			Me.dgvservices.Name = "dgvservices"
			Me.dgvservices.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim dgvservices2 As Global.System.Windows.Forms.Control = Me.dgvservices
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(1919, 549)
			dgvservices2.Size = size
			Me.dgvservices.TabIndex = 4
			Me.dgvservices.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.gvservices })
			Me.GroupControl3.Controls.Add(Me.SimpleButton1)
			Me.GroupControl3.Controls.Add(Me.btnexcel)
			Me.GroupControl3.Controls.Add(Me.btnRefresh)
			Me.GroupControl3.Controls.Add(Me.btnprint)
			Me.GroupControl3.Controls.Add(Me.btnDelete)
			Me.GroupControl3.Controls.Add(Me.btnEdit)
			Dim groupControl As Global.System.Windows.Forms.Control = Me.GroupControl3
			point = New Global.System.Drawing.Point(12, 1)
			groupControl.Location = point
			Me.GroupControl3.Name = "GroupControl3"
			Dim groupControl2 As Global.System.Windows.Forms.Control = Me.GroupControl3
			size = New Global.System.Drawing.Size(737, 100)
			groupControl2.Size = size
			Me.GroupControl3.TabIndex = 11
			Me.GroupControl3.Text = "الإجراءات"
			Me.SimpleButton1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.SimpleButton1.Appearance.Options.UseFont = True
			Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim simpleButton As Global.System.Windows.Forms.Control = Me.SimpleButton1
			point = New Global.System.Drawing.Point(572, 26)
			simpleButton.Location = point
			Me.SimpleButton1.Name = "SimpleButton1"
			Dim simpleButton2 As Global.System.Windows.Forms.Control = Me.SimpleButton1
			size = New Global.System.Drawing.Size(150, 69)
			simpleButton2.Size = size
			Me.SimpleButton1.TabIndex = 11
			Me.SimpleButton1.Text = "سطر جديد"
			Me.btnexcel.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnexcel.Appearance.Options.UseFont = True
			Me.btnexcel.ImageOptions.Image = CType(resources.GetObject("btnexcel.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnexcel As Global.System.Windows.Forms.Control = Me.btnexcel
			point = New Global.System.Drawing.Point(16, 26)
			btnexcel.Location = point
			Me.btnexcel.Name = "btnexcel"
			Dim btnexcel2 As Global.System.Windows.Forms.Control = Me.btnexcel
			size = New Global.System.Drawing.Size(128, 69)
			btnexcel2.Size = size
			Me.btnexcel.TabIndex = 10
			Me.btnexcel.Text = "تصدير كـإكسل"
			Me.btnRefresh.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnRefresh.Appearance.Options.UseFont = True
			Me.btnRefresh.ImageOptions.SvgImage = CType(resources.GetObject("btnRefresh.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnRefresh As Global.System.Windows.Forms.Control = Me.btnRefresh
			point = New Global.System.Drawing.Point(246, 26)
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
			point = New Global.System.Drawing.Point(150, 26)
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
			point = New Global.System.Drawing.Point(327, 26)
			btnDelete.Location = point
			Me.btnDelete.Name = "btnDelete"
			Dim btnDelete2 As Global.System.Windows.Forms.Control = Me.btnDelete
			size = New Global.System.Drawing.Size(75, 69)
			btnDelete2.Size = size
			Me.btnDelete.TabIndex = 2
			Me.btnDelete.Text = "حذف"
			Me.btnEdit.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnEdit.Appearance.Options.UseFont = True
			Me.btnEdit.ImageOptions.SvgImage = CType(resources.GetObject("btnEdit.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnEdit As Global.System.Windows.Forms.Control = Me.btnEdit
			point = New Global.System.Drawing.Point(408, 26)
			btnEdit.Location = point
			Me.btnEdit.Name = "btnEdit"
			Dim btnEdit2 As Global.System.Windows.Forms.Control = Me.btnEdit
			size = New Global.System.Drawing.Size(158, 69)
			btnEdit2.Size = size
			Me.btnEdit.TabIndex = 1
			Me.btnEdit.Text = "حفظ التعديلات"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(1919, 654)
			Me.ClientSize = size
			Me.Controls.Add(Me.GroupControl3)
			Me.Controls.Add(Me.dgvservices)
			Me.Name = "ServiceManagementForm"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.Text = "إدارة الخدمات"
			CType(Me.gvservices, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.dgvservices, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.GroupControl3.ResumeLayout(False)
			Me.ResumeLayout(False)
		End Sub

		' Token: 0x04000176 RID: 374
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
