Namespace Dr.Creative
	' Token: 0x02000014 RID: 20
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class AddExpenseCategory
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000168 RID: 360 RVA: 0x0002A7D8 File Offset: 0x00028BD8
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000169 RID: 361 RVA: 0x0002A810 File Offset: 0x00028C10
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.AddExpenseCategory))
			Me.txtCategory = New Global.DevExpress.XtraEditors.TextEdit()
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.btnsave = New Global.DevExpress.XtraEditors.SimpleButton()
			CType(Me.txtCategory.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim txtCategory As Global.System.Windows.Forms.Control = Me.txtCategory
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(12, 9)
			txtCategory.Location = point
			Me.txtCategory.Name = "txtCategory"
			Me.txtCategory.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtCategory.Properties.Appearance.Options.UseFont = True
			Dim txtCategory2 As Global.System.Windows.Forms.Control = Me.txtCategory
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(170, 30)
			txtCategory2.Size = size
			Me.txtCategory.TabIndex = 0
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl1
			point = New Global.System.Drawing.Point(188, 12)
			labelControl.Location = point
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl1
			size = New Global.System.Drawing.Size(74, 24)
			labelControl2.Size = size
			Me.LabelControl1.TabIndex = 1
			Me.LabelControl1.Text = "فئة المصروف"
			Me.btnsave.Appearance.Font = New Global.System.Drawing.Font("Cairo", 11.25F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnsave.Appearance.Options.UseFont = True
			Me.btnsave.ImageOptions.SvgImage = CType(resources.GetObject("btnsave.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnsave As Global.System.Windows.Forms.Control = Me.btnsave
			point = New Global.System.Drawing.Point(12, 45)
			btnsave.Location = point
			Me.btnsave.Name = "btnsave"
			Dim btnsave2 As Global.System.Windows.Forms.Control = Me.btnsave
			size = New Global.System.Drawing.Size(250, 34)
			btnsave2.Size = size
			Me.btnsave.TabIndex = 2
			Me.btnsave.Text = "حفظ"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(270, 87)
			Me.ClientSize = size
			Me.Controls.Add(Me.btnsave)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.txtCategory)
			Me.Name = "AddExpenseCategory"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "إضافة فئة مصروف"
			CType(Me.txtCategory.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x0400008F RID: 143
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
