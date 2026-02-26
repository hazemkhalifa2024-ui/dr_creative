Namespace Dr.Creative
	' Token: 0x02000020 RID: 32
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class IncomeFRM
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000301 RID: 769 RVA: 0x00038A90 File Offset: 0x00036E90
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000302 RID: 770 RVA: 0x00038AC8 File Offset: 0x00036EC8
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.IncomeFRM))
			Me.gcIncome = New Global.DevExpress.XtraGrid.GridControl()
			Me.gvIncome = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.GroupControl3 = New Global.DevExpress.XtraEditors.GroupControl()
			Me.btnexcel = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnRefresh = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnprint = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnDelete = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnNew = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnEdit = New Global.DevExpress.XtraEditors.SimpleButton()
			CType(Me.gcIncome, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gvIncome, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.GroupControl3.SuspendLayout()
			Me.SuspendLayout()
			Dim gcIncome As Global.System.Windows.Forms.Control = Me.gcIncome
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(12, 103)
			gcIncome.Location = point
			Me.gcIncome.MainView = Me.gvIncome
			Me.gcIncome.Name = "gcIncome"
			Dim gcIncome2 As Global.System.Windows.Forms.Control = Me.gcIncome
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(1914, 552)
			gcIncome2.Size = size
			Me.gcIncome.TabIndex = 0
			Me.gcIncome.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.gvIncome })
			Me.gvIncome.GridControl = Me.gcIncome
			Me.gvIncome.Name = "gvIncome"
			Me.GroupControl3.Controls.Add(Me.btnexcel)
			Me.GroupControl3.Controls.Add(Me.btnRefresh)
			Me.GroupControl3.Controls.Add(Me.btnprint)
			Me.GroupControl3.Controls.Add(Me.btnDelete)
			Me.GroupControl3.Controls.Add(Me.btnNew)
			Me.GroupControl3.Controls.Add(Me.btnEdit)
			Dim groupControl As Global.System.Windows.Forms.Control = Me.GroupControl3
			point = New Global.System.Drawing.Point(12, 2)
			groupControl.Location = point
			Me.GroupControl3.Name = "GroupControl3"
			Dim groupControl2 As Global.System.Windows.Forms.Control = Me.GroupControl3
			size = New Global.System.Drawing.Size(593, 100)
			groupControl2.Size = size
			Me.GroupControl3.TabIndex = 9
			Me.GroupControl3.Text = "الإجراءات"
			Me.btnexcel.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnexcel.Appearance.Options.UseFont = True
			Me.btnexcel.ImageOptions.Image = CType(resources.GetObject("btnexcel.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnexcel As Global.System.Windows.Forms.Control = Me.btnexcel
			point = New Global.System.Drawing.Point(29, 26)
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
			point = New Global.System.Drawing.Point(513, 26)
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
			size = New Global.System.Drawing.Size(86, 69)
			btnEdit2.Size = size
			Me.btnEdit.TabIndex = 1
			Me.btnEdit.Text = "تعديل"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(1938, 657)
			Me.ClientSize = size
			Me.Controls.Add(Me.GroupControl3)
			Me.Controls.Add(Me.gcIncome)
			Me.Name = "IncomeFRM"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.Text = "سجل الدخل"
			CType(Me.gcIncome, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gvIncome, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.GroupControl3, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.GroupControl3.ResumeLayout(False)
			Me.ResumeLayout(False)
		End Sub

		' Token: 0x0400013C RID: 316
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
