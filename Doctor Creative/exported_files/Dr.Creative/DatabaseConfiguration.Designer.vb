Namespace Dr.Creative
	' Token: 0x02000018 RID: 24
	<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
	Public Partial Class DatabaseConfiguration
		Inherits Global.DevExpress.XtraEditors.XtraForm

		' Token: 0x060001F3 RID: 499 RVA: 0x0002F34C File Offset: 0x0002D74C
		<Global.System.Diagnostics.DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x060001F4 RID: 500 RVA: 0x0002F384 File Offset: 0x0002D784
		<Global.System.Diagnostics.DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Dim resources As Global.System.ComponentModel.ComponentResourceManager = New Global.System.ComponentModel.ComponentResourceManager(GetType(Global.Dr.Creative.DatabaseConfiguration))
			Me.txtServer = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtDatabase = New Global.DevExpress.XtraEditors.TextEdit()
			Me.cmbAuthentication = New Global.DevExpress.XtraEditors.ComboBoxEdit()
			Me.txtUsername = New Global.DevExpress.XtraEditors.TextEdit()
			Me.txtPassword = New Global.DevExpress.XtraEditors.TextEdit()
			Me.LabelControl1 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl2 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl3 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl4 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.LabelControl5 = New Global.DevExpress.XtraEditors.LabelControl()
			Me.btnsave = New Global.DevExpress.XtraEditors.SimpleButton()
			Me.btnTestConnection = New Global.DevExpress.XtraEditors.SimpleButton()
			CType(Me.txtServer.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtDatabase.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.cmbAuthentication.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtUsername.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			CType(Me.txtPassword.Properties, Global.System.ComponentModel.ISupportInitialize).BeginInit()
			Me.SuspendLayout()
			Dim txtServer As Global.System.Windows.Forms.Control = Me.txtServer
			Dim point As Global.System.Drawing.Point = New Global.System.Drawing.Point(12, 12)
			txtServer.Location = point
			Me.txtServer.Name = "txtServer"
			Me.txtServer.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtServer.Properties.Appearance.Options.UseFont = True
			Dim txtServer2 As Global.System.Windows.Forms.Control = Me.txtServer
			Dim size As Global.System.Drawing.Size = New Global.System.Drawing.Size(210, 30)
			txtServer2.Size = size
			Me.txtServer.TabIndex = 0
			Dim txtDatabase As Global.System.Windows.Forms.Control = Me.txtDatabase
			point = New Global.System.Drawing.Point(12, 48)
			txtDatabase.Location = point
			Me.txtDatabase.Name = "txtDatabase"
			Me.txtDatabase.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtDatabase.Properties.Appearance.Options.UseFont = True
			Dim txtDatabase2 As Global.System.Windows.Forms.Control = Me.txtDatabase
			size = New Global.System.Drawing.Size(210, 30)
			txtDatabase2.Size = size
			Me.txtDatabase.TabIndex = 1
			Dim cmbAuthentication As Global.System.Windows.Forms.Control = Me.cmbAuthentication
			point = New Global.System.Drawing.Point(13, 84)
			cmbAuthentication.Location = point
			Me.cmbAuthentication.Name = "cmbAuthentication"
			Me.cmbAuthentication.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.cmbAuthentication.Properties.Appearance.Options.UseFont = True
			Me.cmbAuthentication.Properties.Buttons.AddRange(New Global.DevExpress.XtraEditors.Controls.EditorButton() { New Global.DevExpress.XtraEditors.Controls.EditorButton(Global.DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) })
			Me.cmbAuthentication.Properties.Items.AddRange(New Object() { "Windows Authentication", "SQL Authentication" })
			Dim cmbAuthentication2 As Global.System.Windows.Forms.Control = Me.cmbAuthentication
			size = New Global.System.Drawing.Size(210, 30)
			cmbAuthentication2.Size = size
			Me.cmbAuthentication.TabIndex = 2
			Dim txtUsername As Global.System.Windows.Forms.Control = Me.txtUsername
			point = New Global.System.Drawing.Point(13, 120)
			txtUsername.Location = point
			Me.txtUsername.Name = "txtUsername"
			Me.txtUsername.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtUsername.Properties.Appearance.Options.UseFont = True
			Dim txtUsername2 As Global.System.Windows.Forms.Control = Me.txtUsername
			size = New Global.System.Drawing.Size(210, 30)
			txtUsername2.Size = size
			Me.txtUsername.TabIndex = 3
			Dim txtPassword As Global.System.Windows.Forms.Control = Me.txtPassword
			point = New Global.System.Drawing.Point(12, 156)
			txtPassword.Location = point
			Me.txtPassword.Name = "txtPassword"
			Me.txtPassword.Properties.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.txtPassword.Properties.Appearance.Options.UseFont = True
			Dim txtPassword2 As Global.System.Windows.Forms.Control = Me.txtPassword
			size = New Global.System.Drawing.Size(210, 30)
			txtPassword2.Size = size
			Me.txtPassword.TabIndex = 4
			Me.LabelControl1.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl1.Appearance.Options.UseFont = True
			Dim labelControl As Global.System.Windows.Forms.Control = Me.LabelControl1
			point = New Global.System.Drawing.Point(276, 15)
			labelControl.Location = point
			Me.LabelControl1.Name = "LabelControl1"
			Dim labelControl2 As Global.System.Windows.Forms.Control = Me.LabelControl1
			size = New Global.System.Drawing.Size(58, 23)
			labelControl2.Size = size
			Me.LabelControl1.TabIndex = 5
			Me.LabelControl1.Text = "اسم السيرفر"
			Me.LabelControl2.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl2.Appearance.Options.UseFont = True
			Dim labelControl3 As Global.System.Windows.Forms.Control = Me.LabelControl2
			point = New Global.System.Drawing.Point(242, 51)
			labelControl3.Location = point
			Me.LabelControl2.Name = "LabelControl2"
			Dim labelControl4 As Global.System.Windows.Forms.Control = Me.LabelControl2
			size = New Global.System.Drawing.Size(92, 23)
			labelControl4.Size = size
			Me.LabelControl2.TabIndex = 6
			Me.LabelControl2.Text = "اسم قاعدة البيانات"
			Me.LabelControl3.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl3.Appearance.Options.UseFont = True
			Dim labelControl5 As Global.System.Windows.Forms.Control = Me.LabelControl3
			point = New Global.System.Drawing.Point(266, 87)
			labelControl5.Location = point
			Me.LabelControl3.Name = "LabelControl3"
			Dim labelControl6 As Global.System.Windows.Forms.Control = Me.LabelControl3
			size = New Global.System.Drawing.Size(68, 23)
			labelControl6.Size = size
			Me.LabelControl3.TabIndex = 7
			Me.LabelControl3.Text = "نوع المصادقة"
			Me.LabelControl4.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl4.Appearance.Options.UseFont = True
			Dim labelControl7 As Global.System.Windows.Forms.Control = Me.LabelControl4
			point = New Global.System.Drawing.Point(261, 123)
			labelControl7.Location = point
			Me.LabelControl4.Name = "LabelControl4"
			Dim labelControl8 As Global.System.Windows.Forms.Control = Me.LabelControl4
			size = New Global.System.Drawing.Size(73, 23)
			labelControl8.Size = size
			Me.LabelControl4.TabIndex = 8
			Me.LabelControl4.Text = "اسم المستخدم"
			Me.LabelControl5.Appearance.Font = New Global.System.Drawing.Font("Cairo", 8.999999F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.LabelControl5.Appearance.Options.UseFont = True
			Dim labelControl9 As Global.System.Windows.Forms.Control = Me.LabelControl5
			point = New Global.System.Drawing.Point(277, 159)
			labelControl9.Location = point
			Me.LabelControl5.Name = "LabelControl5"
			Dim labelControl10 As Global.System.Windows.Forms.Control = Me.LabelControl5
			size = New Global.System.Drawing.Size(57, 23)
			labelControl10.Size = size
			Me.LabelControl5.TabIndex = 9
			Me.LabelControl5.Text = "كلمة المرور"
			Me.btnsave.Appearance.Font = New Global.System.Drawing.Font("Cairo", 14.25F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnsave.Appearance.Options.UseFont = True
			Me.btnsave.ImageOptions.SvgImage = CType(resources.GetObject("btnsave.ImageOptions.SvgImage"), Global.DevExpress.Utils.Svg.SvgImage)
			Dim btnsave As Global.System.Windows.Forms.Control = Me.btnsave
			point = New Global.System.Drawing.Point(215, 205)
			btnsave.Location = point
			Me.btnsave.Name = "btnsave"
			Dim btnsave2 As Global.System.Windows.Forms.Control = Me.btnsave
			size = New Global.System.Drawing.Size(136, 42)
			btnsave2.Size = size
			Me.btnsave.TabIndex = 10
			Me.btnsave.Text = "حفظ"
			Me.btnTestConnection.Appearance.Font = New Global.System.Drawing.Font("Cairo", 14.25F, Global.System.Drawing.FontStyle.Regular, Global.System.Drawing.GraphicsUnit.Point, 0)
			Me.btnTestConnection.Appearance.Options.UseFont = True
			Me.btnTestConnection.ImageOptions.Image = CType(resources.GetObject("btnTestConnection.ImageOptions.Image"), Global.System.Drawing.Image)
			Dim btnTestConnection As Global.System.Windows.Forms.Control = Me.btnTestConnection
			point = New Global.System.Drawing.Point(13, 205)
			btnTestConnection.Location = point
			Me.btnTestConnection.Name = "btnTestConnection"
			Dim btnTestConnection2 As Global.System.Windows.Forms.Control = Me.btnTestConnection
			size = New Global.System.Drawing.Size(100, 42)
			btnTestConnection2.Size = size
			Me.btnTestConnection.TabIndex = 11
			Me.btnTestConnection.Text = "إختبار"
			Dim sizeF As Global.System.Drawing.SizeF = New Global.System.Drawing.SizeF(6F, 13F)
			Me.AutoScaleDimensions = sizeF
			Me.AutoScaleMode = Global.System.Windows.Forms.AutoScaleMode.Font
			size = New Global.System.Drawing.Size(370, 261)
			Me.ClientSize = size
			Me.Controls.Add(Me.btnTestConnection)
			Me.Controls.Add(Me.btnsave)
			Me.Controls.Add(Me.LabelControl5)
			Me.Controls.Add(Me.LabelControl4)
			Me.Controls.Add(Me.LabelControl3)
			Me.Controls.Add(Me.LabelControl2)
			Me.Controls.Add(Me.LabelControl1)
			Me.Controls.Add(Me.txtPassword)
			Me.Controls.Add(Me.txtUsername)
			Me.Controls.Add(Me.cmbAuthentication)
			Me.Controls.Add(Me.txtDatabase)
			Me.Controls.Add(Me.txtServer)
			Me.Name = "DatabaseConfiguration"
			Me.RightToLeft = Global.System.Windows.Forms.RightToLeft.Yes
			Me.StartPosition = Global.System.Windows.Forms.FormStartPosition.CenterScreen
			Me.Text = "إعدادات قاعدة البيانات"
			CType(Me.txtServer.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtDatabase.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.cmbAuthentication.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtUsername.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			CType(Me.txtPassword.Properties, Global.System.ComponentModel.ISupportInitialize).EndInit()
			Me.ResumeLayout(False)
			Me.PerformLayout()
		End Sub

		' Token: 0x040000CE RID: 206
		Private components As Global.System.ComponentModel.IContainer
	End Class
End Namespace
