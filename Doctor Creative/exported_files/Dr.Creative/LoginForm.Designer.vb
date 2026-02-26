Namespace Dr.Creative
	' Token: 0x02000019 RID: 25
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class LoginForm
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x06000214 RID: 532 RVA: 0x0003056C File Offset: 0x0002E96C
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000215 RID: 533 RVA: 0x000305A4 File Offset: 0x0002E9A4
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.LoginForm))
			Me.txtUsername = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtPassword = New Global.DevExpress.XtraEditors.TextEdit()
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl2 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.btnLogin = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.txtmac = New Global.DevExpress.XtraEditors.TextEdit()
			Me.btnNewUser = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnActivate = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnDB = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.SeparatorControl1 = New Global.DevExpress.XtraEditors.SeparatorControl()
			CType(Me.txtUsername.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtPassword.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtmac.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.SeparatorControl1, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim txtUsername As Global.System.Windows.Forms.Control = Me.txtUsername
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(12, 12)
			txtUsername.Location = point
			Me.txtUsername.Name = "txtUsername"
			Me.txtUsername.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtUsername.Properties.Appearance.Options.UseFont = True
			Dim txtUsername2 As Global.System.Windows.Forms.Control = Me.txtUsername
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(218, 30)
			txtUsername2.Size = size
			Me.txtUsername.TabIndex = 0
			Dim txtPassword As Global.System.Windows.Forms.Control = Me.txtPassword
			point = New Global.System.Drawing.Point(12, 57)
			txtPassword.Location = point
			Me.txtPassword.Name = "txtPassword"
			Me.txtPassword.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtPassword.Properties.Appearance.Options.UseFont = True
			Me.txtPassword.Properties.UseSystemPasswordChar = True
			Dim txtPassword2 As Global.System.Windows.Forms.Control = Me.txtPassword
			size = New Global.System.Drawing.Size(218, 30)
			txtPassword2.Size = size
			Me.txtPassword.TabIndex = 1
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl1
			point = New Global.System.Drawing.Point(236, 15)
			labelControl.Location = point
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl1
			size = New Global.System.Drawing.Size(73, 23)
			labelControl2.Size = size
			Me.LabelControl1.TabIndex = 2
			Me.LabelControl1.Text = "اسم المستخدم"
			Me.LabelControl2.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl2.Appearance.Options.UseFont = True
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl2
			point = New Global.System.Drawing.Point(252, 60)
			labelControl3.Location = point
			Me.LabelControl2.Name = "LabelControl2"
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl2
			size = New Global.System.Drawing.Size(57, 23)
			labelControl4.Size = size
			Me.LabelControl2.TabIndex = 3
			Me.LabelControl2.Text = "كلمة المرور"
			Me.btnLogin.Appearance.Font = New Global.System.Drawing.Font("Cairo", 12F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnLogin.Appearance.Options.UseFont = True
			Me.btnLogin.ImageOptions.Image = CType(resources.GetObject("btnLogin.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnLogin As Global.System.Windows.Forms.Control = Me.btnLogin
			point = New Global.System.Drawing.Point(71, 102)
			btnLogin.Location = point
			Me.btnLogin.Name = "btnLogin"
			Dim btnLogin2 As Global.System.Windows.Forms.Control = Me.btnLogin
			size = New Global.System.Drawing.Size(164, 56)
			btnLogin2.Size = size
			Me.btnLogin.TabIndex = 4
			Me.btnLogin.Text = "تسجيل الدخول"
			Dim txtmac As Global.System.Windows.Forms.Control = Me.txtmac
			point = New Global.System.Drawing.Point(11, 109)
			txtmac.Location = point
			Me.txtmac.Name = "txtmac"
			Dim txtmac2 As Global.System.Windows.Forms.Control = Me.txtmac
			size = New Global.System.Drawing.Size(64, 20)
			txtmac2.Size = size
			Me.txtmac.TabIndex = 6
			Me.txtmac.Visible = False
			Me.btnNewUser.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnNewUser.Appearance.Options.UseFont = True
			Me.btnNewUser.ImageOptions.Image = CType(resources.GetObject("btnNewUser.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnNewUser As Global.System.Windows.Forms.Control = Me.btnNewUser
			point = New Global.System.Drawing.Point(71, 193)
			btnNewUser.Location = point
			Me.btnNewUser.Name = "btnNewUser"
			Dim btnNewUser2 As Global.System.Windows.Forms.Control = Me.btnNewUser
			size = New Global.System.Drawing.Size(164, 56)
			btnNewUser2.Size = size
			Me.btnNewUser.TabIndex = 7
			Me.btnNewUser.Text = "تسجيل مستخدم جديد"
			Me.btnActivate.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnActivate.Appearance.Options.UseFont = True
			Me.btnActivate.ImageOptions.SvgImage = CType(resources.GetObject("btnActivate.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnActivate As Global.System.Windows.Forms.Control = Me.btnActivate
			point = New Global.System.Drawing.Point(192, 255)
			btnActivate.Location = point
			Me.btnActivate.Name = "btnActivate"
			Dim btnActivate2 As Global.System.Windows.Forms.Control = Me.btnActivate
			size = New Global.System.Drawing.Size(117, 48)
			btnActivate2.Size = size
			Me.btnActivate.TabIndex = 8
			Me.btnActivate.Text = "ترخيص النظام"
			Me.btnDB.Appearance.Font = New Global.System.Drawing.Font("Cairo", 9.749999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnDB.Appearance.Options.UseFont = True
			Me.btnDB.ImageOptions.SvgImage = CType(resources.GetObject("btnDB.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnDB As Global.System.Windows.Forms.Control = Me.btnDB
			point = New Global.System.Drawing.Point(12, 255)
			btnDB.Location = point
			Me.btnDB.Name = "btnDB"
			Dim btnDB2 As Global.System.Windows.Forms.Control = Me.btnDB
			size = New Global.System.Drawing.Size(174, 48)
			btnDB2.Size = size
			Me.btnDB.TabIndex = 9
			Me.btnDB.Text = "إعدادات قاعدة البيانات"
			Dim separatorControl As Global.System.Windows.Forms.Control = Me.SeparatorControl1
			point = New Global.System.Drawing.Point(12, 164)
			separatorControl.Location = point
			Me.SeparatorControl1.Name = "SeparatorControl1"
			Dim separatorControl2 As Global.System.Windows.Forms.Control = Me.SeparatorControl1
			size = New Global.System.Drawing.Size(303, 23)
			separatorControl2.Size = size
			Me.SeparatorControl1.TabIndex = 10
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(321, 322)
			Me.ClientSize = size
			Me.Controls.Add(Me.SeparatorControl1)
			Me.Controls.Add(Me.btnDB)
			Me.Controls.Add(Me.btnActivate)
			Me.Controls.Add(Me.btnNewUser)
			Me.Controls.Add(Me.txtmac)
			Me.Controls.Add(Me.btnLogin)
			Me.Controls.Add(Me.LabelControl2)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.txtPassword)
			Me.Controls.Add(Me.txtUsername)
			Me.Name = "LoginForm"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "تسجيل الدخول"
			CType(Me.txtUsername.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtPassword.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtmac.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.SeparatorControl1, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x040000DC RID: 220
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
