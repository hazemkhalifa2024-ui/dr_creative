Namespace Dr.Creative
	' Token: 0x02000022 RID: 34
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class FRMSettings
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000343 RID: 835 RVA: 0x0003B5B8 File Offset: 0x000399B8
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000344 RID: 836 RVA: 0x0003B5F0 File Offset: 0x000399F0
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.FRMSettings))
			Me.txtclinic = New Global.DevExpress.XtraEditors.TextEdit()
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl2 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl3 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.txtheader = New Global.DevExpress.XtraEditors.MemoEdit()
			Me.LabelControl4 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.txtfooter = New Global.DevExpress.XtraEditors.MemoEdit()
			Me.LabelControl5 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.txtdoctor = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtlogo = New Global.DevExpress.XtraEditors.TextEdit()
			Me.btnAddPatient = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.PictureBox1 = New Global.System.Windows.Forms.PictureBox()
			Me.LabelControl6 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.txtcategory = New Global.DevExpress.XtraEditors.ComboBoxEdit()
			CType(Me.txtclinic.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtheader.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtfooter.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtdoctor.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtlogo.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.PictureBox1, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtcategory.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim txtclinic As Global.System.Windows.Forms.Control = Me.txtclinic
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(81, 4)
			txtclinic.Location = point
			Me.txtclinic.Name = "txtclinic"
			Dim txtclinic2 As Global.System.Windows.Forms.Control = Me.txtclinic
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(228, 20)
			txtclinic2.Size = size
			Me.txtclinic.TabIndex = 0
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl1
			point = New Global.System.Drawing.Point(12, 1)
			labelControl.Location = point
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl1
			size = New Global.System.Drawing.Size(63, 24)
			labelControl2.Size = size
			Me.LabelControl1.TabIndex = 2
			Me.LabelControl1.Text = "اسم العيادة"
			Me.LabelControl2.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl2.Appearance.Options.UseFont = True
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl2
			point = New Global.System.Drawing.Point(324, 1)
			labelControl3.Location = point
			Me.LabelControl2.Name = "LabelControl2"
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl2
			size = New Global.System.Drawing.Size(34, 24)
			labelControl4.Size = size
			Me.LabelControl2.TabIndex = 3
			Me.LabelControl2.Text = "اللوجو"
			Me.LabelControl3.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl3.Appearance.Options.UseFont = True
			Dim labelControl5 As Global.System.Windows.Forms.Control = Me.LabelControl3
			point = New Global.System.Drawing.Point(300, 33)
			labelControl5.Location = point
			Me.LabelControl3.Name = "LabelControl3"
			Dim labelControl6 As Global.System.Windows.Forms.Control = Me.LabelControl3
			size = New Global.System.Drawing.Size(30, 24)
			labelControl6.Size = size
			Me.LabelControl3.TabIndex = 4
			Me.LabelControl3.Text = "الهيدر"
			Dim txtheader As Global.System.Windows.Forms.Control = Me.txtheader
			point = New Global.System.Drawing.Point(12, 63)
			txtheader.Location = point
			Me.txtheader.Name = "txtheader"
			Dim txtheader2 As Global.System.Windows.Forms.Control = Me.txtheader
			size = New Global.System.Drawing.Size(580, 120)
			txtheader2.Size = size
			Me.txtheader.TabIndex = 1
			Me.LabelControl4.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl4.Appearance.Options.UseFont = True
			Dim labelControl7 As Global.System.Windows.Forms.Control = Me.LabelControl4
			point = New Global.System.Drawing.Point(300, 189)
			labelControl7.Location = point
			Me.LabelControl4.Name = "LabelControl4"
			Dim labelControl8 As Global.System.Windows.Forms.Control = Me.LabelControl4
			size = New Global.System.Drawing.Size(30, 24)
			labelControl8.Size = size
			Me.LabelControl4.TabIndex = 6
			Me.LabelControl4.Text = "الفوتر"
			Dim txtfooter As Global.System.Windows.Forms.Control = Me.txtfooter
			point = New Global.System.Drawing.Point(12, 216)
			txtfooter.Location = point
			Me.txtfooter.Name = "txtfooter"
			Dim txtfooter2 As Global.System.Windows.Forms.Control = Me.txtfooter
			size = New Global.System.Drawing.Size(580, 120)
			txtfooter2.Size = size
			Me.txtfooter.TabIndex = 5
			Me.LabelControl5.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl5.Appearance.Options.UseFont = True
			Dim labelControl9 As Global.System.Windows.Forms.Control = Me.LabelControl5
			point = New Global.System.Drawing.Point(12, 341)
			labelControl9.Location = point
			Me.LabelControl5.Name = "LabelControl5"
			Dim labelControl10 As Global.System.Windows.Forms.Control = Me.LabelControl5
			size = New Global.System.Drawing.Size(36, 24)
			labelControl10.Size = size
			Me.LabelControl5.TabIndex = 8
			Me.LabelControl5.Text = "الطبيب"
			Dim txtdoctor As Global.System.Windows.Forms.Control = Me.txtdoctor
			point = New Global.System.Drawing.Point(54, 345)
			txtdoctor.Location = point
			Me.txtdoctor.Name = "txtdoctor"
			Dim txtdoctor2 As Global.System.Windows.Forms.Control = Me.txtdoctor
			size = New Global.System.Drawing.Size(538, 20)
			txtdoctor2.Size = size
			Me.txtdoctor.TabIndex = 7
			Dim txtlogo As Global.System.Windows.Forms.Control = Me.txtlogo
			point = New Global.System.Drawing.Point(364, 4)
			txtlogo.Location = point
			Me.txtlogo.Name = "txtlogo"
			Dim txtlogo2 As Global.System.Windows.Forms.Control = Me.txtlogo
			size = New Global.System.Drawing.Size(228, 20)
			txtlogo2.Size = size
			Me.txtlogo.TabIndex = 9
			Me.btnAddPatient.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnAddPatient.Appearance.Options.UseFont = True
			Me.btnAddPatient.ImageOptions.SvgImage = CType(resources.GetObject("btnAddPatient.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnAddPatient As Global.System.Windows.Forms.Control = Me.btnAddPatient
			point = New Global.System.Drawing.Point(12, 401)
			btnAddPatient.Location = point
			Me.btnAddPatient.Name = "btnAddPatient"
			Dim btnAddPatient2 As Global.System.Windows.Forms.Control = Me.btnAddPatient
			size = New Global.System.Drawing.Size(580, 55)
			btnAddPatient2.Size = size
			Me.btnAddPatient.TabIndex = 40
			Me.btnAddPatient.Text = "حفظ"
			Dim pictureBox As Global.System.Windows.Forms.Control = Me.PictureBox1
			point = New Global.System.Drawing.Point(598, 7)
			pictureBox.Location = point
			Me.PictureBox1.Name = "PictureBox1"
			Dim pictureBox2 As Global.System.Windows.Forms.Control = Me.PictureBox1
			size = New Global.System.Drawing.Size(364, 449)
			pictureBox2.Size = size
			Me.PictureBox1.SizeMode = Global.System.Windows.Forms.PictureBoxSizeMode.CenterImage
			Me.PictureBox1.TabIndex = 42
			Me.PictureBox1.TabStop = False
			Me.LabelControl6.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl6.Appearance.Options.UseFont = True
			Dim labelControl11 As Global.System.Windows.Forms.Control = Me.LabelControl6
			point = New Global.System.Drawing.Point(12, 371)
			labelControl11.Location = point
			Me.LabelControl6.Name = "LabelControl6"
			Dim labelControl12 As Global.System.Windows.Forms.Control = Me.LabelControl6
			size = New Global.System.Drawing.Size(78, 24)
			labelControl12.Size = size
			Me.LabelControl6.TabIndex = 44
			Me.LabelControl6.Text = "تخصص العيادة"
			Dim txtcategory As Global.System.Windows.Forms.Control = Me.txtcategory
			point = New Global.System.Drawing.Point(96, 375)
			txtcategory.Location = point
			Me.txtcategory.Name = "txtcategory"
			Me.txtcategory.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.txtcategory.Properties.Items.AddRange(New Object() { "عام", "عظام", "أسنان", "باطنة وقلب", "جلدية" })
			Dim txtcategory2 As Global.System.Windows.Forms.Control = Me.txtcategory
			size = New Global.System.Drawing.Size(496, 20)
			txtcategory2.Size = size
			Me.txtcategory.TabIndex = 43
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(974, 476)
			Me.ClientSize = size
			Me.Controls.Add(Me.LabelControl6)
			Me.Controls.Add(Me.PictureBox1)
			Me.Controls.Add(Me.btnAddPatient)
			Me.Controls.Add(Me.txtlogo)
			Me.Controls.Add(Me.LabelControl5)
			Me.Controls.Add(Me.txtdoctor)
			Me.Controls.Add(Me.LabelControl4)
			Me.Controls.Add(Me.txtfooter)
			Me.Controls.Add(Me.LabelControl3)
			Me.Controls.Add(Me.LabelControl2)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.txtclinic)
			Me.Controls.Add(Me.txtheader)
			Me.Controls.Add(Me.txtcategory)
			Me.Name = "FRMSettings"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "الإعدادات"
			CType(Me.txtclinic.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtheader.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtfooter.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtdoctor.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtlogo.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.PictureBox1, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtcategory.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x04000157 RID: 343
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
