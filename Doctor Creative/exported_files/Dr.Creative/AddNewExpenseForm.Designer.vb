Namespace Dr.Creative
	' Token: 0x02000015 RID: 21
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class AddNewExpenseForm
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000174 RID: 372 RVA: 0x0002AE84 File Offset: 0x00029284
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000175 RID: 373 RVA: 0x0002AEBC File Offset: 0x000292BC
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.AddNewExpenseForm))
			Me.txtID = New Global.DevExpress.XtraEditors.TextEdit()
			Me.cmbCategory = New Global.DevExpress.XtraEditors.ComboBoxEdit()
			Me.txtExpense = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtPaid = New Global.DevExpress.XtraEditors.TextEdit()
			Me.TxtDateTime = New Global.DevExpress.XtraEditors.DateEdit()
			Me.TxtUserName = New Global.DevExpress.XtraEditors.TextEdit()
			Me.btnAddExpensesCategory = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl2 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl3 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl4 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl5 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl6 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.BtnAddExpense = New Global.DevExpress.XtraEditors.SimpleButton()
			CType(Me.txtID.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.cmbCategory.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtExpense.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtPaid.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.TxtDateTime.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.TxtDateTime.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.TxtUserName.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim txtID As Global.System.Windows.Forms.Control = Me.txtID
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(12, 12)
			txtID.Location = point
			Me.txtID.Name = "txtID"
			Me.txtID.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtID.Properties.Appearance.Options.UseFont = True
			Me.txtID.Properties.Mask.BeepOnError = True
			Me.txtID.Properties.Mask.EditMask = "n"
			Me.txtID.Properties.Mask.MaskType = Global.DevExpress.XtraEditors.Mask.MaskType.Numeric
			Me.txtID.Properties.[ReadOnly] = True
			Dim txtID2 As Global.System.Windows.Forms.Control = Me.txtID
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(176, 30)
			txtID2.Size = size
			Me.txtID.TabIndex = 0
			Dim cmbCategory As Global.System.Windows.Forms.Control = Me.cmbCategory
			point = New Global.System.Drawing.Point(12, 48)
			cmbCategory.Location = point
			Me.cmbCategory.Name = "cmbCategory"
			Me.cmbCategory.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.cmbCategory.Properties.Appearance.Options.UseFont = True
			Me.cmbCategory.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.cmbCategory.Properties.Sorted = True
			Dim cmbCategory2 As Global.System.Windows.Forms.Control = Me.cmbCategory
			size = New Global.System.Drawing.Size(129, 30)
			cmbCategory2.Size = size
			Me.cmbCategory.TabIndex = 1
			Dim txtExpense As Global.System.Windows.Forms.Control = Me.txtExpense
			point = New Global.System.Drawing.Point(12, 86)
			txtExpense.Location = point
			Me.txtExpense.Name = "txtExpense"
			Me.txtExpense.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtExpense.Properties.Appearance.Options.UseFont = True
			Dim txtExpense2 As Global.System.Windows.Forms.Control = Me.txtExpense
			size = New Global.System.Drawing.Size(176, 30)
			txtExpense2.Size = size
			Me.txtExpense.TabIndex = 2
			Dim txtPaid As Global.System.Windows.Forms.Control = Me.txtPaid
			point = New Global.System.Drawing.Point(12, 122)
			txtPaid.Location = point
			Me.txtPaid.Name = "txtPaid"
			Me.txtPaid.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtPaid.Properties.Appearance.Options.UseFont = True
			Me.txtPaid.Properties.Mask.BeepOnError = True
			Me.txtPaid.Properties.Mask.EditMask = "c"
			Me.txtPaid.Properties.Mask.MaskType = Global.DevExpress.XtraEditors.Mask.MaskType.Numeric
			Dim txtPaid2 As Global.System.Windows.Forms.Control = Me.txtPaid
			size = New Global.System.Drawing.Size(176, 30)
			txtPaid2.Size = size
			Me.txtPaid.TabIndex = 3
			Me.TxtDateTime.EditValue = Nothing
			Dim txtDateTime As Global.System.Windows.Forms.Control = Me.TxtDateTime
			point = New Global.System.Drawing.Point(12, 157)
			txtDateTime.Location = point
			Me.TxtDateTime.Name = "TxtDateTime"
			Me.TxtDateTime.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.TxtDateTime.Properties.Appearance.Options.UseFont = True
			Me.TxtDateTime.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.TxtDateTime.Properties.CalendarTimeProperties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Dim txtDateTime2 As Global.System.Windows.Forms.Control = Me.TxtDateTime
			size = New Global.System.Drawing.Size(176, 30)
			txtDateTime2.Size = size
			Me.TxtDateTime.TabIndex = 4
			Dim txtUserName As Global.System.Windows.Forms.Control = Me.TxtUserName
			point = New Global.System.Drawing.Point(12, 193)
			txtUserName.Location = point
			Me.TxtUserName.Name = "TxtUserName"
			Me.TxtUserName.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.TxtUserName.Properties.Appearance.Options.UseFont = True
			Me.TxtUserName.Properties.[ReadOnly] = True
			Dim txtUserName2 As Global.System.Windows.Forms.Control = Me.TxtUserName
			size = New Global.System.Drawing.Size(176, 30)
			txtUserName2.Size = size
			Me.TxtUserName.TabIndex = 5
			Me.btnAddExpensesCategory.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Bold, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnAddExpensesCategory.Appearance.Options.UseFont = True
			Dim btnAddExpensesCategory As Global.System.Windows.Forms.Control = Me.btnAddExpensesCategory
			point = New Global.System.Drawing.Point(147, 48)
			btnAddExpensesCategory.Location = point
			Me.btnAddExpensesCategory.Name = "btnAddExpensesCategory"
			Dim btnAddExpensesCategory2 As Global.System.Windows.Forms.Control = Me.btnAddExpensesCategory
			size = New Global.System.Drawing.Size(41, 31)
			btnAddExpensesCategory2.Size = size
			Me.btnAddExpensesCategory.TabIndex = 6
			Me.btnAddExpensesCategory.Text = "+"
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl1
			point = New Global.System.Drawing.Point(255, 15)
			labelControl.Location = point
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl1
			size = New Global.System.Drawing.Size(11, 23)
			labelControl2.Size = size
			Me.LabelControl1.TabIndex = 7
			Me.LabelControl1.Text = ".م"
			Me.LabelControl2.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl2.Appearance.Options.UseFont = True
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl2
			point = New Global.System.Drawing.Point(199, 51)
			labelControl3.Location = point
			Me.LabelControl2.Name = "LabelControl2"
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl2
			size = New Global.System.Drawing.Size(67, 23)
			labelControl4.Size = size
			Me.LabelControl2.TabIndex = 8
			Me.LabelControl2.Text = "فئة المصروف"
			Me.LabelControl3.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl3.Appearance.Options.UseFont = True
			Dim labelControl5 As Global.System.Windows.Forms.Control = Me.LabelControl3
			point = New Global.System.Drawing.Point(220, 89)
			labelControl5.Location = point
			Me.LabelControl3.Name = "LabelControl3"
			Dim labelControl6 As Global.System.Windows.Forms.Control = Me.LabelControl3
			size = New Global.System.Drawing.Size(46, 23)
			labelControl6.Size = size
			Me.LabelControl3.TabIndex = 9
			Me.LabelControl3.Text = "المصروف"
			Me.LabelControl4.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl4.Appearance.Options.UseFont = True
			Dim labelControl7 As Global.System.Windows.Forms.Control = Me.LabelControl4
			point = New Global.System.Drawing.Point(236, 125)
			labelControl7.Location = point
			Me.LabelControl4.Name = "LabelControl4"
			Dim labelControl8 As Global.System.Windows.Forms.Control = Me.LabelControl4
			size = New Global.System.Drawing.Size(30, 23)
			labelControl8.Size = size
			Me.LabelControl4.TabIndex = 10
			Me.LabelControl4.Text = "المبلغ"
			Me.LabelControl5.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl5.Appearance.Options.UseFont = True
			Dim labelControl9 As Global.System.Windows.Forms.Control = Me.LabelControl5
			point = New Global.System.Drawing.Point(197, 160)
			labelControl9.Location = point
			Me.LabelControl5.Name = "LabelControl5"
			Dim labelControl10 As Global.System.Windows.Forms.Control = Me.LabelControl5
			size = New Global.System.Drawing.Size(69, 23)
			labelControl10.Size = size
			Me.LabelControl5.TabIndex = 11
			Me.LabelControl5.Text = "التاريخ والوقت"
			Me.LabelControl6.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl6.Appearance.Options.UseFont = True
			Dim labelControl11 As Global.System.Windows.Forms.Control = Me.LabelControl6
			point = New Global.System.Drawing.Point(217, 196)
			labelControl11.Location = point
			Me.LabelControl6.Name = "LabelControl6"
			Dim labelControl12 As Global.System.Windows.Forms.Control = Me.LabelControl6
			size = New Global.System.Drawing.Size(49, 23)
			labelControl12.Size = size
			Me.LabelControl6.TabIndex = 12
			Me.LabelControl6.Text = "المستخدم"
			Me.BtnAddExpense.Appearance.Font = New Global.System.Drawing.Font("Cairo", 11.25F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.BtnAddExpense.Appearance.Options.UseFont = True
			Me.BtnAddExpense.ImageOptions.SvgImage = CType(resources.GetObject("BtnAddExpense.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnAddExpense As Global.System.Windows.Forms.Control = Me.BtnAddExpense
			point = New Global.System.Drawing.Point(12, 229)
			btnAddExpense.Location = point
			Me.BtnAddExpense.Name = "BtnAddExpense"
			Dim btnAddExpense2 As Global.System.Windows.Forms.Control = Me.BtnAddExpense
			size = New Global.System.Drawing.Size(257, 37)
			btnAddExpense2.Size = size
			Me.BtnAddExpense.TabIndex = 14
			Me.BtnAddExpense.Text = "تسجيل المصروف"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(280, 276)
			Me.ClientSize = size
			Me.Controls.Add(Me.BtnAddExpense)
			Me.Controls.Add(Me.LabelControl6)
			Me.Controls.Add(Me.LabelControl5)
			Me.Controls.Add(Me.LabelControl4)
			Me.Controls.Add(Me.LabelControl3)
			Me.Controls.Add(Me.LabelControl2)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.btnAddExpensesCategory)
			Me.Controls.Add(Me.TxtUserName)
			Me.Controls.Add(Me.TxtDateTime)
			Me.Controls.Add(Me.txtPaid)
			Me.Controls.Add(Me.txtExpense)
			Me.Controls.Add(Me.cmbCategory)
			Me.Controls.Add(Me.txtID)
			Me.Name = "AddNewExpenseForm"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "تسجيل مصروف جديد"
			CType(Me.txtID.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.cmbCategory.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtExpense.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtPaid.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.TxtDateTime.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.TxtDateTime.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.TxtUserName.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x04000095 RID: 149
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
