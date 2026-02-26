Namespace Dr.Creative
	' Token: 0x02000021 RID: 33
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class RevenueForm
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000324 RID: 804 RVA: 0x00039E88 File Offset: 0x00038288
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000325 RID: 805 RVA: 0x00039EC0 File Offset: 0x000382C0
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.RevenueForm))
			Me.GridControl1 = New Global.DevExpress.XtraGrid.GridControl()
			Me.GridView1 = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.GroupControl3 = New Global.DevExpress.XtraEditors.GroupControl()
			Me.btnexcel = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnRefresh = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnprint = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnDelete = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnEdit = New Global.DevExpress.XtraEditors.SimpleButton()
			CType(Me.GridControl1, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.GridView1, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.GroupControl3.SuspendLayout()
			Me.SuspendLayout()
			Dim gridControl As Global.System.Windows.Forms.Control = Me.GridControl1
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(12, 132)
			gridControl.Location = point
			Me.GridControl1.MainView = Me.GridView1
			Me.GridControl1.Name = "GridControl1"
			Dim gridControl2 As Global.System.Windows.Forms.Control = Me.GridControl1
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(1914, 479)
			gridControl2.Size = size
			Me.GridControl1.TabIndex = 0
			Me.GridControl1.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.GridView1 })
			Me.GridView1.GridControl = Me.GridControl1
			Me.GridView1.Name = "GridView1"
			Me.GroupControl3.Controls.Add(Me.btnexcel)
			Me.GroupControl3.Controls.Add(Me.btnRefresh)
			Me.GroupControl3.Controls.Add(Me.btnprint)
			Me.GroupControl3.Controls.Add(Me.btnDelete)
			Me.GroupControl3.Controls.Add(Me.btnEdit)
			Dim groupControl As Global.System.Windows.Forms.Control = Me.GroupControl3
			point = New Global.System.Drawing.Point(12, 12)
			groupControl.Location = point
			Me.GroupControl3.Name = "GroupControl3"
			Dim groupControl2 As Global.System.Windows.Forms.Control = Me.GroupControl3
			size = New Global.System.Drawing.Size(580, 100)
			groupControl2.Size = size
			Me.GroupControl3.TabIndex = 9
			Me.GroupControl3.Text = "الإجراءات"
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
			size = New Global.System.Drawing.Size(1938, 614)
			Me.ClientSize = size
			Me.Controls.Add(Me.GroupControl3)
			Me.Controls.Add(Me.GridControl1)
			Me.Name = "RevenueForm"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.Text = "حركة النقدية"
			CType(Me.GridControl1, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.GridView1, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.GroupControl3.ResumeLayout(False)
			Me.ResumeLayout(False)
		End Sub

		' Token: 0x04000149 RID: 329
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
