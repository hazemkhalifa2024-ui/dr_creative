Namespace Dr.Creative
	' Token: 0x02000017 RID: 23
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class AddNewUserForm
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x060001CF RID: 463 RVA: 0x0002DFA4 File Offset: 0x0002C3A4
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x060001D0 RID: 464 RVA: 0x0002DFDC File Offset: 0x0002C3DC
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.AddNewUserForm))
			Me.txtUsername = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtPassword = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtConfirmPassword = New Global.DevExpress.XtraEditors.TextEdit()
			Me.cboRole = New Global.DevExpress.XtraEditors.ComboBoxEdit()
			Me.DateEdit1 = New Global.DevExpress.XtraEditors.DateEdit()
			Me.txtmac = New Global.DevExpress.XtraEditors.TextEdit()
			Me.btnLoginShow = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnAddUser = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl2 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl3 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl4 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl5 = New Global.DevExpress.XtraEditors.LabelControl()
			CType(Me.txtUsername.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtPassword.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtConfirmPassword.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.cboRole.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.DateEdit1.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.DateEdit1.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtmac.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim txtUsername As Global.System.Windows.Forms.Control = Me.txtUsername
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(12, 15)
			txtUsername.Location = point
			Dim txtUsername2 As Global.System.Windows.Forms.Control = Me.txtUsername
			Dim padding As Global.System.Windows.Forms.Padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			txtUsername2.Margin = padding
			Me.txtUsername.Name = "txtUsername"
			Dim txtUsername3 As Global.System.Windows.Forms.Control = Me.txtUsername
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(152, 20)
			txtUsername3.Size = size
			Me.txtUsername.TabIndex = 0
			Dim txtPassword As Global.System.Windows.Forms.Control = Me.txtPassword
			point = New Global.System.Drawing.Point(12, 43)
			txtPassword.Location = point
			Dim txtPassword2 As Global.System.Windows.Forms.Control = Me.txtPassword
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			txtPassword2.Margin = padding
			Me.txtPassword.Name = "txtPassword"
			Me.txtPassword.Properties.UseSystemPasswordChar = True
			Dim txtPassword3 As Global.System.Windows.Forms.Control = Me.txtPassword
			size = New Global.System.Drawing.Size(152, 20)
			txtPassword3.Size = size
			Me.txtPassword.TabIndex = 1
			Dim txtConfirmPassword As Global.System.Windows.Forms.Control = Me.txtConfirmPassword
			point = New Global.System.Drawing.Point(12, 75)
			txtConfirmPassword.Location = point
			Dim txtConfirmPassword2 As Global.System.Windows.Forms.Control = Me.txtConfirmPassword
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			txtConfirmPassword2.Margin = padding
			Me.txtConfirmPassword.Name = "txtConfirmPassword"
			Me.txtConfirmPassword.Properties.UseSystemPasswordChar = True
			Dim txtConfirmPassword3 As Global.System.Windows.Forms.Control = Me.txtConfirmPassword
			size = New Global.System.Drawing.Size(152, 20)
			txtConfirmPassword3.Size = size
			Me.txtConfirmPassword.TabIndex = 2
			Dim cboRole As Global.System.Windows.Forms.Control = Me.cboRole
			point = New Global.System.Drawing.Point(12, 107)
			cboRole.Location = point
			Dim cboRole2 As Global.System.Windows.Forms.Control = Me.cboRole
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			cboRole2.Margin = padding
			Me.cboRole.Name = "cboRole"
			Me.cboRole.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.cboRole.Properties.Items.AddRange(New Object() { "", "المدير", "الطبيب", "الإستقبال" })
			Dim cboRole3 As Global.System.Windows.Forms.Control = Me.cboRole
			size = New Global.System.Drawing.Size(152, 20)
			cboRole3.Size = size
			Me.cboRole.TabIndex = 4
			Me.DateEdit1.EditValue = Nothing
			Dim dateEdit As Global.System.Windows.Forms.Control = Me.DateEdit1
			point = New Global.System.Drawing.Point(12, 139)
			dateEdit.Location = point
			Dim dateEdit2 As Global.System.Windows.Forms.Control = Me.DateEdit1
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			dateEdit2.Margin = padding
			Me.DateEdit1.Name = "DateEdit1"
			Me.DateEdit1.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.DateEdit1.Properties.CalendarTimeProperties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Dim dateEdit3 As Global.System.Windows.Forms.Control = Me.DateEdit1
			size = New Global.System.Drawing.Size(152, 20)
			dateEdit3.Size = size
			Me.DateEdit1.TabIndex = 5
			Dim txtmac As Global.System.Windows.Forms.Control = Me.txtmac
			point = New Global.System.Drawing.Point(139, 186)
			txtmac.Location = point
			Dim txtmac2 As Global.System.Windows.Forms.Control = Me.txtmac
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			txtmac2.Margin = padding
			Me.txtmac.Name = "txtmac"
			Dim txtmac3 As Global.System.Windows.Forms.Control = Me.txtmac
			size = New Global.System.Drawing.Size(152, 20)
			txtmac3.Size = size
			Me.txtmac.TabIndex = 6
			Me.txtmac.Visible = False
			Me.btnLoginShow.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnLoginShow.Appearance.Options.UseFont = True
			Me.btnLoginShow.ImageOptions.Image = CType(resources.GetObject("btnLoginShow.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnLoginShow As Global.System.Windows.Forms.Control = Me.btnLoginShow
			point = New Global.System.Drawing.Point(12, 241)
			btnLoginShow.Location = point
			Dim btnLoginShow2 As Global.System.Windows.Forms.Control = Me.btnLoginShow
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			btnLoginShow2.Margin = padding
			Me.btnLoginShow.Name = "btnLoginShow"
			Dim btnLoginShow3 As Global.System.Windows.Forms.Control = Me.btnLoginShow
			size = New Global.System.Drawing.Size(248, 40)
			btnLoginShow3.Size = size
			Me.btnLoginShow.TabIndex = 7
			Me.btnLoginShow.Text = "شاشة تسجيل الدخول"
			Me.btnAddUser.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnAddUser.Appearance.Options.UseFont = True
			Me.btnAddUser.ImageOptions.Image = CType(resources.GetObject("btnAddUser.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnAddUser As Global.System.Windows.Forms.Control = Me.btnAddUser
			point = New Global.System.Drawing.Point(12, 189)
			btnAddUser.Location = point
			Dim btnAddUser2 As Global.System.Windows.Forms.Control = Me.btnAddUser
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			btnAddUser2.Margin = padding
			Me.btnAddUser.Name = "btnAddUser"
			Dim btnAddUser3 As Global.System.Windows.Forms.Control = Me.btnAddUser
			size = New Global.System.Drawing.Size(248, 40)
			btnAddUser3.Size = size
			Me.btnAddUser.TabIndex = 8
			Me.btnAddUser.Text = "إنشاء مستخدم جديد"
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.25F)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl1
			point = New Global.System.Drawing.Point(195, 18)
			labelControl.Location = point
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl1
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			labelControl2.Margin = padding
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl1
			size = New Global.System.Drawing.Size(80, 24)
			labelControl3.Size = size
			Me.LabelControl1.TabIndex = 9
			Me.LabelControl1.Text = "اسم المستخدم"
			Me.LabelControl2.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.25F)
			Me.LabelControl2.Appearance.Options.UseFont = True
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl2
			point = New Global.System.Drawing.Point(213, 46)
			labelControl4.Location = point
			Dim labelControl5 As Global.System.Windows.Forms.Control = Me.LabelControl2
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			labelControl5.Margin = padding
			Me.LabelControl2.Name = "LabelControl2"
			Dim labelControl6 As Global.System.Windows.Forms.Control = Me.LabelControl2
			size = New Global.System.Drawing.Size(62, 24)
			labelControl6.Size = size
			Me.LabelControl2.TabIndex = 10
			Me.LabelControl2.Text = "كلمة المرور"
			Me.LabelControl3.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.25F)
			Me.LabelControl3.Appearance.Options.UseFont = True
			Dim labelControl7 As Global.System.Windows.Forms.Control = Me.LabelControl3
			point = New Global.System.Drawing.Point(184, 78)
			labelControl7.Location = point
			Dim labelControl8 As Global.System.Windows.Forms.Control = Me.LabelControl3
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			labelControl8.Margin = padding
			Me.LabelControl3.Name = "LabelControl3"
			Dim labelControl9 As Global.System.Windows.Forms.Control = Me.LabelControl3
			size = New Global.System.Drawing.Size(91, 24)
			labelControl9.Size = size
			Me.LabelControl3.TabIndex = 11
			Me.LabelControl3.Text = "تأكيد كلمة المرور"
			Me.LabelControl4.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.25F)
			Me.LabelControl4.Appearance.Options.UseFont = True
			Dim labelControl10 As Global.System.Windows.Forms.Control = Me.LabelControl4
			point = New Global.System.Drawing.Point(229, 110)
			labelControl10.Location = point
			Dim labelControl11 As Global.System.Windows.Forms.Control = Me.LabelControl4
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			labelControl11.Margin = padding
			Me.LabelControl4.Name = "LabelControl4"
			Dim labelControl12 As Global.System.Windows.Forms.Control = Me.LabelControl4
			size = New Global.System.Drawing.Size(46, 24)
			labelControl12.Size = size
			Me.LabelControl4.TabIndex = 12
			Me.LabelControl4.Text = "الصلاحية"
			Me.LabelControl5.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.25F)
			Me.LabelControl5.Appearance.Options.UseFont = True
			Dim labelControl13 As Global.System.Windows.Forms.Control = Me.LabelControl5
			point = New Global.System.Drawing.Point(245, 142)
			labelControl13.Location = point
			Dim labelControl14 As Global.System.Windows.Forms.Control = Me.LabelControl5
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			labelControl14.Margin = padding
			Me.LabelControl5.Name = "LabelControl5"
			Dim labelControl15 As Global.System.Windows.Forms.Control = Me.LabelControl5
			size = New Global.System.Drawing.Size(30, 24)
			labelControl15.Size = size
			Me.LabelControl5.TabIndex = 13
			Me.LabelControl5.Text = "التاريخ"
			Me.Appearance.Options.UseFont = True
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 23F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(303, 304)
			Me.ClientSize = size
			Me.Controls.Add(Me.LabelControl5)
			Me.Controls.Add(Me.LabelControl4)
			Me.Controls.Add(Me.LabelControl3)
			Me.Controls.Add(Me.LabelControl2)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.btnAddUser)
			Me.Controls.Add(Me.btnLoginShow)
			Me.Controls.Add(Me.txtmac)
			Me.Controls.Add(Me.DateEdit1)
			Me.Controls.Add(Me.cboRole)
			Me.Controls.Add(Me.txtConfirmPassword)
			Me.Controls.Add(Me.txtPassword)
			Me.Controls.Add(Me.txtUsername)
			Me.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			padding = New Global.System.Windows.Forms.Padding(3, 6, 3, 6)
			Me.Margin = padding
			Me.Name = "AddNewUserForm"
			Me.RightToLeftLayout = True
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "تسجيل مستخدم جديد"
			CType(Me.txtUsername.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtPassword.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtConfirmPassword.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.cboRole.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.DateEdit1.Properties.CalendarTimeProperties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.DateEdit1.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtmac.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x040000BE RID: 190
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
