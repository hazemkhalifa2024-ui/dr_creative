Namespace Dr.Creative
	' Token: 0x02000016 RID: 22
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class ExpensesForm
		Inherits Global.DevExpress.XtraBars.Ribbon.RibbonForm

		' Token: 0x0600019A RID: 410 RVA: 0x0002C560 File Offset: 0x0002A960
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x0600019B RID: 411 RVA: 0x0002C598 File Offset: 0x0002A998
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.ExpensesForm))
			Me.dgvExpenses = New Global.DevExpress.XtraGrid.GridControl()
			Me.gvExpenses = New Global.DevExpress.XtraGrid.Views.Grid.GridView()
			Me.ribbonControl = New Global.DevExpress.XtraBars.Ribbon.RibbonControl()
			Me.bbiPrintPreview = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.bsiRecordsCount = New Global.DevExpress.XtraBars.BarStaticItem()
			Me.bbiNew = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.bbiEdit = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.bbiDelete = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.bbiRefresh = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.BarEditItem1 = New Global.DevExpress.XtraBars.BarEditItem()
			Me.RepositoryItemDateEdit1 = New Global.DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
			Me.BarEditItem2 = New Global.DevExpress.XtraBars.BarEditItem()
			Me.RepositoryItemDateEdit2 = New Global.DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
			Me.BarEditItem3 = New Global.DevExpress.XtraBars.BarEditItem()
			Me.RepositoryItemTextEdit1 = New Global.DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
			Me.bbiexcel = New Global.DevExpress.XtraBars.BarButtonItem()
			Me.ribbonPage1 = New Global.DevExpress.XtraBars.Ribbon.RibbonPage()
			Me.ribbonPageGroup1 = New Global.DevExpress.XtraBars.Ribbon.RibbonPageGroup()
			Me.ribbonPageGroup2 = New Global.DevExpress.XtraBars.Ribbon.RibbonPageGroup()
			Me.ribbonStatusBar = New Global.DevExpress.XtraBars.Ribbon.RibbonStatusBar()
			CType(Me.dgvExpenses, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.gvExpenses, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.ribbonControl, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.RepositoryItemDateEdit1, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.RepositoryItemDateEdit1.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.RepositoryItemDateEdit2, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.RepositoryItemDateEdit2.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.RepositoryItemTextEdit1, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Me.dgvExpenses.Dock = Global.System.Windows.Forms.DockStyle.Fill
			Me.dgvExpenses.Font = New Global.System.Drawing.Font("Cairo", 9F)
			Dim dgvExpenses As Global.System.Windows.Forms.Control = Me.dgvExpenses
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(0, 158)
			dgvExpenses.Location = point
			Me.dgvExpenses.MainView = Me.gvExpenses
			Me.dgvExpenses.MenuManager = Me.ribbonControl
			Me.dgvExpenses.Name = "dgvExpenses"
			Me.dgvExpenses.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Dim dgvExpenses2 As Global.System.Windows.Forms.Control = Me.dgvExpenses
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(1938, 941)
			dgvExpenses2.Size = size
			Me.dgvExpenses.TabIndex = 2
			Me.dgvExpenses.ViewCollection.AddRange(New Global.DevExpress.XtraGrid.Views.Base.BaseView() { Me.gvExpenses })
			Me.gvExpenses.BorderStyle = Global.DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
			Me.gvExpenses.GridControl = Me.dgvExpenses
			Me.gvExpenses.Name = "gvExpenses"
			Me.gvExpenses.OptionsBehavior.EditingMode = Global.DevExpress.XtraGrid.Views.Grid.GridEditingMode.EditFormInplaceHideCurrentRow
			Me.gvExpenses.OptionsView.ShowFooter = True
			Me.ribbonControl.ExpandCollapseItem.Id = 0
			Me.ribbonControl.Items.AddRange(New Global.DevExpress.XtraBars.BarItem() { Me.ribbonControl.ExpandCollapseItem, Me.ribbonControl.SearchEditItem, Me.bbiPrintPreview, Me.bsiRecordsCount, Me.bbiNew, Me.bbiEdit, Me.bbiDelete, Me.bbiRefresh, Me.BarEditItem1, Me.BarEditItem2, Me.BarEditItem3, Me.bbiexcel })
			Dim ribbonControl As Global.System.Windows.Forms.Control = Me.ribbonControl
			point = New Global.System.Drawing.Point(0, 0)
			ribbonControl.Location = point
			Me.ribbonControl.MaxItemId = 24
			Me.ribbonControl.Name = "ribbonControl"
			Me.ribbonControl.Pages.AddRange(New Global.DevExpress.XtraBars.Ribbon.RibbonPage() { Me.ribbonPage1 })
			Me.ribbonControl.RepositoryItems.AddRange(New Global.DevExpress.XtraEditors.Repository.RepositoryItem() { Me.RepositoryItemDateEdit1, Me.RepositoryItemDateEdit2, Me.RepositoryItemTextEdit1 })
			Me.ribbonControl.RibbonStyle = Global.DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2013
			Me.ribbonControl.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.ribbonControl.ShowApplicationButton = Global.DevExpress.Utils.DefaultBoolean.[False]
			Dim ribbonControl2 As Global.System.Windows.Forms.Control = Me.ribbonControl
			size = New Global.System.Drawing.Size(1938, 158)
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
			Me.BarEditItem1.Caption = "من"
			Me.BarEditItem1.Edit = Me.RepositoryItemDateEdit1
			Me.BarEditItem1.Id = 20
			Me.BarEditItem1.Name = "BarEditItem1"
			Me.RepositoryItemDateEdit1.AutoHeight = False
			Me.RepositoryItemDateEdit1.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.RepositoryItemDateEdit1.CalendarTimeProperties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.RepositoryItemDateEdit1.Name = "RepositoryItemDateEdit1"
			Me.BarEditItem2.Caption = "إلى"
			Me.BarEditItem2.Edit = Me.RepositoryItemDateEdit2
			Me.BarEditItem2.Id = 21
			Me.BarEditItem2.Name = "BarEditItem2"
			Me.RepositoryItemDateEdit2.AutoHeight = False
			Me.RepositoryItemDateEdit2.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.RepositoryItemDateEdit2.CalendarTimeProperties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.RepositoryItemDateEdit2.Name = "RepositoryItemDateEdit2"
			Me.BarEditItem3.Caption = "ادخل كلمة للبحث"
			Me.BarEditItem3.CaptionAlignment = Global.DevExpress.Utils.HorzAlignment.Center
			Me.BarEditItem3.Edit = Me.RepositoryItemTextEdit1
			Me.BarEditItem3.Id = 22
			Me.BarEditItem3.Name = "BarEditItem3"
			Me.RepositoryItemTextEdit1.AutoHeight = False
			Me.RepositoryItemTextEdit1.Name = "RepositoryItemTextEdit1"
			Me.bbiexcel.Caption = "تصدير كـ إكسل"
			Me.bbiexcel.Id = 23
			Me.bbiexcel.ImageOptions.Image = CType(resources.GetObject("bbiexcel.ImageOptions.Image"), Global.System.Drawing.Image)
			Me.bbiexcel.ImageOptions.LargeImage = CType(resources.GetObject("bbiexcel.ImageOptions.LargeImage"), Global.System.Drawing.Image)
			Me.bbiexcel.Name = "bbiexcel"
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
			Me.ribbonPageGroup2.Name = "ribbonPageGroup2"
			Me.ribbonPageGroup2.Text = "تصدير البيانات"
			Me.ribbonStatusBar.ItemLinks.Add(Me.bsiRecordsCount)
			Dim ribbonStatusBar As Global.System.Windows.Forms.Control = Me.ribbonStatusBar
			point = New Global.System.Drawing.Point(0, 1075)
			ribbonStatusBar.Location = point
			Me.ribbonStatusBar.Name = "ribbonStatusBar"
			Me.ribbonStatusBar.Ribbon = Me.ribbonControl
			Dim ribbonStatusBar2 As Global.System.Windows.Forms.Control = Me.ribbonStatusBar
			size = New Global.System.Drawing.Size(1938, 24)
			ribbonStatusBar2.Size = size
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(1938, 1099)
			Me.ClientSize = size
			Me.Controls.Add(Me.ribbonStatusBar)
			Me.Controls.Add(Me.dgvExpenses)
			Me.Controls.Add(Me.ribbonControl)
			Me.Name = "ExpensesForm"
			Me.Ribbon = Me.ribbonControl
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.StatusBar = Me.ribbonStatusBar
			Me.Text = "المصروفــات"
			Me.WindowState = Global.System.Windows.Forms.FormWindowState.Maximized
			CType(Me.dgvExpenses, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.gvExpenses, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.ribbonControl, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.RepositoryItemDateEdit1.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.RepositoryItemDateEdit1, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.RepositoryItemDateEdit2.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.RepositoryItemDateEdit2, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.RepositoryItemTextEdit1, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x040000A6 RID: 166
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
