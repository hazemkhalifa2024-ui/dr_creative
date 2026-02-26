Namespace Dr.Creative
	' Token: 0x0200001F RID: 31
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class SearchPatientForm
		Inherits Global.DevExpress.XtraBars.Ribbon.RibbonForm

		' Token: 0x060002E2 RID: 738 RVA: 0x000374BC File Offset: 0x000358BC
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x060002E3 RID: 739 RVA: 0x000374F4 File Offset: 0x000358F4
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.SearchPatientForm))
			Me.dgvPatients = New Global.DevExpress.XtraGrid.GridControl()
			Me.gvPatients = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.GroupControl3 = New Global.DevExpress.XtraEditors.GroupControl()
			Me.btnexcel = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnRefresh = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnprint = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnDelete = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnEdit = New Global.DevExpress.XtraEditors.SimpleButton()
			CType(Me.dgvPatients, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gvPatients, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.GroupControl3.SuspendLayout()
			Me.SuspendLayout()
			Dim embeddedNavigator As Global.System.Windows.Forms.Control = Me.dgvPatients.EmbeddedNavigator
			Dim padding As Global.System.Windows.Forms.Padding = New Global.System.Windows.Forms.Padding(3, 5, 3, 5)
			embeddedNavigator.Margin = padding
			Me.dgvPatients.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Dim dgvPatients As Global.System.Windows.Forms.Control = Me.dgvPatients
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(0, 120)
			dgvPatients.Location = point
			Me.dgvPatients.MainView = Me.gvPatients
			Dim dgvPatients2 As Global.System.Windows.Forms.Control = Me.dgvPatients
			padding = New Global.System.Windows.Forms.Padding(3, 5, 3, 5)
			dgvPatients2.Margin = padding
			Me.dgvPatients.Name = "dgvPatients"
			Me.dgvPatients.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim dgvPatients3 As Global.System.Windows.Forms.Control = Me.dgvPatients
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(1938, 979)
			dgvPatients3.Size = size
			Me.dgvPatients.TabIndex = 2
			Me.dgvPatients.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.gvPatients })
			Me.gvPatients.BorderStyle = Global.DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
			Me.gvPatients.DetailHeight = 619
			Me.gvPatients.FixedLineWidth = 4
			Me.gvPatients.GridControl = Me.dgvPatients
			Me.gvPatients.Name = "gvPatients"
			Me.gvPatients.OptionsBehavior.EditingMode = Global.DevExpress.XtraGrid.Views.Grid.GridEditingMode.EditFormInplaceHideCurrentRow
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
			Me.GroupControl3.TabIndex = 10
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
			Me.Appearance.Options.UseFont = True
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 23F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(1938, 1099)
			Me.ClientSize = size
			Me.Controls.Add(Me.GroupControl3)
			Me.Controls.Add(Me.dgvPatients)
			Me.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			padding = New Global.System.Windows.Forms.Padding(3, 5, 3, 5)
			Me.Margin = padding
			Me.Name = "SearchPatientForm"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "بيانات المرضى"
			Me.WindowState = Global.System.Windows.Forms.FormWindowState.Maximized
			CType(Me.dgvPatients, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gvPatients, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.GroupControl3.ResumeLayout(False)
			Me.ResumeLayout(False)
		End Sub

		' Token: 0x04000130 RID: 304
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
