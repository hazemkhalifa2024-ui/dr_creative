Namespace Dr.Creative
	' Token: 0x0200001C RID: 28
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class UsersManagement
		Inherits Global.DevExpress.XtraBars.Ribbon.RibbonForm

		' Token: 0x06000242 RID: 578 RVA: 0x00031C1C File Offset: 0x0003001C
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000243 RID: 579 RVA: 0x00031C54 File Offset: 0x00030054
		Private Sub InitializeComponent()
			Me.gcUsers = New Global.DevExpress.XtraGrid.GridControl()
			Me.gvUsers = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.ribbonControl = New Global.DevExpress.XtraBars.Ribbon.RibbonControl()
			Me.bbiPrintPreview = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.bsiRecordsCount = New Global.DevExpress.XtraBars.BarStaticItem()
			Me.bbiNew = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.bbiEdit = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.bbiDelete = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.bbiRefresh = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.bbiexcel = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.BarCheckItem1 = New Global.DevExpress.XtraBars.BarCheckItem()
			Me.bbiChangePassword = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.ribbonPage1 = New Global.DevExpress.XtraBars.Ribbon.RibbonPage()
			Me.ribbonPageGroup1 = New Global.DevExpress.XtraBars.Ribbon.RibbonPageGroup()
			Me.ribbonPageGroup2 = New Global.DevExpress.XtraBars.Ribbon.RibbonPageGroup()
			Me.ribbonStatusBar = New Global.DevExpress.XtraBars.Ribbon.RibbonStatusBar()
			CType(Me.gcUsers, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gvUsers, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.ribbonControl, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Me.gcUsers.Dock = Global.System.Windows.Forms.DockStyle.Fill
			Dim gcUsers As Global.System.Windows.Forms.Control = Me.gcUsers
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(0, 158)
			gcUsers.Location = point
			Me.gcUsers.MainView = Me.gvUsers
			Me.gcUsers.MenuManager = Me.ribbonControl
			Me.gcUsers.Name = "gcUsers"
			Dim gcUsers2 As Global.System.Windows.Forms.Control = Me.gcUsers
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(1347, 505)
			gcUsers2.Size = size
			Me.gcUsers.TabIndex = 2
			Me.gcUsers.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.gvUsers })
			Me.gvUsers.BorderStyle = Global.DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
			Me.gvUsers.GridControl = Me.gcUsers
			Me.gvUsers.Name = "gvUsers"
			Me.gvUsers.OptionsBehavior.EditingMode = Global.DevExpress.XtraGrid.Views.Grid.GridEditingMode.Inplace
			Me.ribbonControl.ExpandCollapseItem.Id = 0
			Me.ribbonControl.Items.AddRange(New Global.DevExpress.XtraBars.BarItem() { Me.ribbonControl.ExpandCollapseItem, Me.ribbonControl.SearchEditItem, Me.bbiPrintPreview, Me.bsiRecordsCount, Me.bbiNew, Me.bbiEdit, Me.bbiDelete, Me.bbiRefresh, Me.bbiexcel, Me.BarCheckItem1, Me.bbiChangePassword })
			Dim ribbonControl As Global.System.Windows.Forms.Control = Me.ribbonControl
			point = New Global.System.Drawing.Point(0, 0)
			ribbonControl.Location = point
			Me.ribbonControl.MaxItemId = 23
			Me.ribbonControl.Name = "ribbonControl"
			Me.ribbonControl.Pages.AddRange(New Global.DevExpress.XtraBars.Ribbon.RibbonPage() { Me.ribbonPage1 })
			Me.ribbonControl.RibbonStyle = Global.DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2013
			Me.ribbonControl.ShowApplicationButton = Global.DevExpress.Utils.DefaultBoolean.[False]
			Dim ribbonControl2 As Global.System.Windows.Forms.Control = Me.ribbonControl
			size = New Global.System.Drawing.Size(1347, 158)
			ribbonControl2.Size = size
			Me.ribbonControl.StatusBar = Me.ribbonStatusBar
			Me.ribbonControl.ToolbarLocation = Global.DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden
			Me.bbiPrintPreview.Caption = "طباعة"
			Me.bbiPrintPreview.Id = 14
			Me.bbiPrintPreview.ImageOptions.ImageUri.Uri = "Preview"
			Me.bbiPrintPreview.Name = "bbiPrintPreview"
			Me.bsiRecordsCount.Caption = "RECORDS : 0"
			Me.bsiRecordsCount.Id = 15
			Me.bsiRecordsCount.Name = "bsiRecordsCount"
			Me.bbiNew.Caption = "جديد"
			Me.bbiNew.Id = 16
			Me.bbiNew.ImageOptions.ImageUri.Uri = "New"
			Me.bbiNew.Name = "bbiNew"
			Me.bbiEdit.Caption = "حفظ التعديلات"
			Me.bbiEdit.Id = 17
			Me.bbiEdit.ImageOptions.ImageUri.Uri = "Edit"
			Me.bbiEdit.Name = "bbiEdit"
			Me.bbiDelete.Caption = "حذف"
			Me.bbiDelete.Id = 18
			Me.bbiDelete.ImageOptions.ImageUri.Uri = "Delete"
			Me.bbiDelete.Name = "bbiDelete"
			Me.bbiRefresh.Caption = "تحديث"
			Me.bbiRefresh.Id = 19
			Me.bbiRefresh.ImageOptions.ImageUri.Uri = "Refresh"
			Me.bbiRefresh.Name = "bbiRefresh"
			Me.bbiexcel.Caption = "تصدير كـ إكسل"
			Me.bbiexcel.Id = 20
			Me.bbiexcel.Name = "bbiexcel"
			Me.BarCheckItem1.Caption = "bbiChangePassword"
			Me.BarCheckItem1.Id = 21
			Me.BarCheckItem1.Name = "BarCheckItem1"
			Me.bbiChangePassword.Caption = "تغيير كلمة المرور"
			Me.bbiChangePassword.Id = 22
			Me.bbiChangePassword.Name = "bbiChangePassword"
			Me.ribbonPage1.Groups.AddRange(New Global.DevExpress.XtraBars.Ribbon.RibbonPageGroup() { Me.ribbonPageGroup1, Me.ribbonPageGroup2 })
			Me.ribbonPage1.MergeOrder = 0
			Me.ribbonPage1.Name = "ribbonPage1"
			Me.ribbonPageGroup1.AllowTextClipping = False
			Me.ribbonPageGroup1.CaptionButtonVisible = Global.DevExpress.Utils.DefaultBoolean.[False]
			Me.ribbonPageGroup1.ItemLinks.Add(Me.bbiNew)
			Me.ribbonPageGroup1.ItemLinks.Add(Me.bbiEdit)
			Me.ribbonPageGroup1.ItemLinks.Add(Me.bbiDelete)
			Me.ribbonPageGroup1.ItemLinks.Add(Me.bbiRefresh)
			Me.ribbonPageGroup1.Name = "ribbonPageGroup1"
			Me.ribbonPageGroup1.Text = "الإجراءات"
			Me.ribbonPageGroup2.AllowTextClipping = False
			Me.ribbonPageGroup2.CaptionButtonVisible = Global.DevExpress.Utils.DefaultBoolean.[False]
			Me.ribbonPageGroup2.ItemLinks.Add(Me.bbiPrintPreview)
			Me.ribbonPageGroup2.ItemLinks.Add(Me.bbiexcel)
			Me.ribbonPageGroup2.ItemLinks.Add(Me.bbiChangePassword)
			Me.ribbonPageGroup2.Name = "ribbonPageGroup2"
			Me.ribbonPageGroup2.Text = "تصدير البيانات"
			Dim ribbonStatusBar As Global.System.Windows.Forms.Control = Me.ribbonStatusBar
			point = New Global.System.Drawing.Point(0, 639)
			ribbonStatusBar.Location = point
			Me.ribbonStatusBar.Name = "ribbonStatusBar"
			Me.ribbonStatusBar.Ribbon = Me.ribbonControl
			Dim ribbonStatusBar2 As Global.System.Windows.Forms.Control = Me.ribbonStatusBar
			size = New Global.System.Drawing.Size(1347, 24)
			ribbonStatusBar2.Size = size
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(1347, 663)
			Me.ClientSize = size
			Me.Controls.Add(Me.ribbonStatusBar)
			Me.Controls.Add(Me.gcUsers)
			Me.Controls.Add(Me.ribbonControl)
			Me.Name = "UsersManagement"
			Me.Ribbon = Me.ribbonControl
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StatusBar = Me.ribbonStatusBar
			CType(Me.gcUsers, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gvUsers, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.ribbonControl, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x040000EC RID: 236
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
