Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraEditors
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000019 RID: 25
	<DesignerGenerated()>
	Public Partial Class LoginForm
		Inherits XtraForm

		' Token: 0x06000212 RID: 530 RVA: 0x00030424 File Offset: 0x0002E824
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.LoginForm_Load
			LoginForm.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000213 RID: 531 RVA: 0x0003045C File Offset: 0x0002E85C
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = LoginForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = LoginForm.__ENCList.Count = LoginForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = LoginForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = LoginForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								LoginForm.__ENCList(num) = LoginForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					LoginForm.__ENCList.RemoveRange(num, LoginForm.__ENCList.Count - num)
					LoginForm.__ENCList.Capacity = LoginForm.__ENCList.Count
				End If
				LoginForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x170000B7 RID: 183
		' (get) Token: 0x06000216 RID: 534 RVA: 0x00030E2C File Offset: 0x0002F22C
		' (set) Token: 0x06000217 RID: 535 RVA: 0x00030E44 File Offset: 0x0002F244
		Friend Overridable Property LabelControl1 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl1 = value
			End Set
		End Property

		' Token: 0x170000B8 RID: 184
		' (get) Token: 0x06000218 RID: 536 RVA: 0x00030E50 File Offset: 0x0002F250
		' (set) Token: 0x06000219 RID: 537 RVA: 0x00030E68 File Offset: 0x0002F268
		Friend Overridable Property LabelControl2 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl2
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl2 = value
			End Set
		End Property

		' Token: 0x170000B9 RID: 185
		' (get) Token: 0x0600021A RID: 538 RVA: 0x00030E74 File Offset: 0x0002F274
		' (set) Token: 0x0600021B RID: 539 RVA: 0x00030E8C File Offset: 0x0002F28C
		Friend Overridable Property btnLogin As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnLogin
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnLogin_Click
				Dim flag As Boolean = Me._btnLogin IsNot Nothing
				If flag Then
					RemoveHandler Me._btnLogin.Click, eventHandler
				End If
				Me._btnLogin = value
				flag = Me._btnLogin IsNot Nothing
				If flag Then
					AddHandler Me._btnLogin.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000BA RID: 186
		' (get) Token: 0x0600021C RID: 540 RVA: 0x00030EEC File Offset: 0x0002F2EC
		' (set) Token: 0x0600021D RID: 541 RVA: 0x00030F04 File Offset: 0x0002F304
		Friend Overridable Property txtmac As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtmac
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtmac = value
			End Set
		End Property

		' Token: 0x170000BB RID: 187
		' (get) Token: 0x0600021E RID: 542 RVA: 0x00030F10 File Offset: 0x0002F310
		' (set) Token: 0x0600021F RID: 543 RVA: 0x00030F28 File Offset: 0x0002F328
		Friend Overridable Property btnNewUser As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnNewUser
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnNewUser_Click
				Dim flag As Boolean = Me._btnNewUser IsNot Nothing
				If flag Then
					RemoveHandler Me._btnNewUser.Click, eventHandler
				End If
				Me._btnNewUser = value
				flag = Me._btnNewUser IsNot Nothing
				If flag Then
					AddHandler Me._btnNewUser.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000BC RID: 188
		' (get) Token: 0x06000220 RID: 544 RVA: 0x00030F88 File Offset: 0x0002F388
		' (set) Token: 0x06000221 RID: 545 RVA: 0x00030FA0 File Offset: 0x0002F3A0
		Friend Overridable Property btnActivate As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnActivate
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnActivate_Click
				Dim flag As Boolean = Me._btnActivate IsNot Nothing
				If flag Then
					RemoveHandler Me._btnActivate.Click, eventHandler
				End If
				Me._btnActivate = value
				flag = Me._btnActivate IsNot Nothing
				If flag Then
					AddHandler Me._btnActivate.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000BD RID: 189
		' (get) Token: 0x06000222 RID: 546 RVA: 0x00031000 File Offset: 0x0002F400
		' (set) Token: 0x06000223 RID: 547 RVA: 0x00031018 File Offset: 0x0002F418
		Friend Overridable Property btnDB As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnDB
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnDB_Click
				Dim flag As Boolean = Me._btnDB IsNot Nothing
				If flag Then
					RemoveHandler Me._btnDB.Click, eventHandler
				End If
				Me._btnDB = value
				flag = Me._btnDB IsNot Nothing
				If flag Then
					AddHandler Me._btnDB.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000BE RID: 190
		' (get) Token: 0x06000224 RID: 548 RVA: 0x00031078 File Offset: 0x0002F478
		' (set) Token: 0x06000225 RID: 549 RVA: 0x00031090 File Offset: 0x0002F490
		Friend Overridable Property SeparatorControl1 As SeparatorControl
			<DebuggerNonUserCode()>
			Get
				Return Me._SeparatorControl1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SeparatorControl)
				Me._SeparatorControl1 = value
			End Set
		End Property

		' Token: 0x170000BF RID: 191
		' (get) Token: 0x06000226 RID: 550 RVA: 0x0003109C File Offset: 0x0002F49C
		' (set) Token: 0x06000227 RID: 551 RVA: 0x000310B4 File Offset: 0x0002F4B4
		Public Overridable Property txtUsername As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtUsername
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtUsername = value
			End Set
		End Property

		' Token: 0x170000C0 RID: 192
		' (get) Token: 0x06000228 RID: 552 RVA: 0x000310C0 File Offset: 0x0002F4C0
		' (set) Token: 0x06000229 RID: 553 RVA: 0x000310D8 File Offset: 0x0002F4D8
		Public Overridable Property txtPassword As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtPassword
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtPassword = value
			End Set
		End Property

		' Token: 0x0600022A RID: 554 RVA: 0x000310E4 File Offset: 0x0002F4E4
		<MethodImpl(MethodImplOptions.NoInlining Or MethodImplOptions.NoOptimization)>
		Private Sub btnLogin_Click(sender As Object, e As EventArgs)
			Dim username As String = Me.txtUsername.Text.Trim()
			Dim password As String = Me.txtPassword.Text.Trim()
			Dim processorId As String = DeviceInfo.GetProcessorId()
			MyProject.Forms.Form1.lblusername.Text = Me.txtUsername.Text
			MyProject.Forms.Form1.lbluserrole.Text = Me.GetRole(Me.txtUsername.Text)
			Dim flag As Boolean = Me.ValidateUsernameAndPassword(username, password)
			If flag Then
				AppSession.CurrentUsername = username
				AppSession.CurrentUserRole = Me.GetRole(username)
				AppSession.IsAuthenticated = True
				Dim savedKey As String = MySettingsProperty.Settings.LicenseKey
				Dim trialCount As Integer = CInt(Math.Round(MySettingsProperty.Settings.TrialRuns))
				flag = Not String.IsNullOrEmpty(savedKey) AndAlso LicenseHelper.ValidateLicenseKey(savedKey)
				If flag Then
					MessageBox.Show("تم تسجيل الدخول بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
					Dim fr As Main_Form = New Main_Form()
					Me.Hide()
					fr.Show()
				Else
					flag = trialCount > 0
					If flag Then
						Dim settings As Settings = MySettingsProperty.Settings
						settings.TrialRuns -= 1.0
						MySettingsProperty.Settings.Save()
						MessageBox.Show("تم تسجيل الدخول باستخدام الفترة التجريبية. عدد مرات التشغيل المتبقية: " + Conversions.ToString(MySettingsProperty.Settings.TrialRuns), "فترة تجريبية", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
						Dim fr2 As Main_Form = New Main_Form()
						Me.Hide()
						fr2.Show()
					Else
						MessageBox.Show("انتهت الفترة التجريبية، يرجى إدخال مفتاح الترخيص." & vbCrLf & "للتواصل : +201023613682", "انتهاء الاشتراك", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
						ProjectData.EndApp()
					End If
				End If
			Else
				MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
			End If
		End Sub

		' Token: 0x0600022B RID: 555 RVA: 0x0003129C File Offset: 0x0002F69C
		Private Function ValidateUsernameAndPassword(username As String, password As String) As Boolean
			Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Dim query As String = "SELECT Password FROM Users WHERE Username = @Username"
				Dim cmd As SqlCommand = New SqlCommand(query, sqlconn)
				cmd.Parameters.AddWithValue("@Username", username)
				Try
					sqlconn.Open()
					Dim reader As SqlDataReader = cmd.ExecuteReader()
					Dim flag As Boolean = reader.Read()
					If flag Then
						Dim storedPassword As String = reader("Password").ToString()
						Return Me.VerifyPassword(password, storedPassword)
					End If
					reader.Close()
				Catch ex As Exception
					MessageBox.Show("خطأ في قاعدة البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				Finally
					sqlconn.Close()
				End Try
			Finally
				Dim flag As Boolean = sqlconn IsNot Nothing
				If flag Then
					CType(sqlconn, IDisposable).Dispose()
				End If
			End Try
			Return False
		End Function

		' Token: 0x0600022C RID: 556 RVA: 0x0003139C File Offset: 0x0002F79C
		Private Function GetRole(username As String) As String
			Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Dim query As String = "SELECT role FROM Users WHERE Username = @Username"
				Dim cmd As SqlCommand = New SqlCommand(query, sqlconn)
				cmd.Parameters.AddWithValue("@Username", username)
				Try
					sqlconn.Open()
					Dim reader As SqlDataReader = cmd.ExecuteReader()
					Dim flag As Boolean = reader.Read()
					If flag Then
						Dim flag2 As Boolean = Not reader.IsDBNull(reader.GetOrdinal("role"))
						If flag2 Then
							Return reader("role").ToString()
						End If
					End If
					reader.Close()
				Catch ex As Exception
					MessageBox.Show("خطأ في قاعدة البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				Finally
					Dim flag2 As Boolean = sqlconn.State = ConnectionState.Open
					If flag2 Then
						sqlconn.Close()
					End If
				End Try
			Finally
				Dim flag2 As Boolean = sqlconn IsNot Nothing
				If flag2 Then
					CType(sqlconn, IDisposable).Dispose()
				End If
			End Try
			Return String.Empty
		End Function

		' Token: 0x0600022D RID: 557 RVA: 0x000314C0 File Offset: 0x0002F8C0
		Private Function ValidateProcessorId(username As String, processorId As String) As Boolean
			Dim conn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Dim query As String = "SELECT ProcessorId FROM Users WHERE Username = @Username"
				Dim cmd As SqlCommand = New SqlCommand(query, conn)
				cmd.Parameters.AddWithValue("@Username", username)
				Try
					conn.Open()
					Dim reader As SqlDataReader = cmd.ExecuteReader()
					Dim flag As Boolean = reader.Read()
					If flag Then
						Dim storedProcessorId As String = reader("ProcessorId").ToString()
						Return Operators.CompareString(processorId, storedProcessorId, False) = 0
					End If
					reader.Close()
				Catch ex As Exception
					MessageBox.Show("خطأ في قاعدة البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				Finally
					conn.Close()
				End Try
			Finally
				Dim flag As Boolean = conn IsNot Nothing
				If flag Then
					CType(conn, IDisposable).Dispose()
				End If
			End Try
			Return False
		End Function

		' Token: 0x0600022E RID: 558 RVA: 0x000315C0 File Offset: 0x0002F9C0
		Private Function ValidateSubscription(processorId As String) As Boolean
			Dim conn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Dim query As String = "SELECT SubscriptionStartDate, SubscriptionDays FROM Subscriptions WHERE ProcessorId = @ProcessorId"
				Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
				cmd.Parameters.AddWithValue("@ProcessorId", processorId)
				Try
					Me.sqlconn.Open()
					Dim reader As SqlDataReader = cmd.ExecuteReader()
					Dim flag As Boolean = reader.Read()
					If flag Then
						Dim subscriptionStart As DateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(reader("SubscriptionStartDate")))
						Dim subscriptionDays As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(reader("SubscriptionDays")))
						Dim subscriptionEnd As DateTime = subscriptionStart.AddDays(CDbl(subscriptionDays))
						Return DateTime.Compare(DateTime.Now, subscriptionEnd) <= 0
					End If
					reader.Close()
				Catch ex As Exception
					MessageBox.Show("خطأ في قاعدة البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				Finally
					Me.sqlconn.Close()
				End Try
			Finally
				Dim flag As Boolean = conn IsNot Nothing
				If flag Then
					CType(conn, IDisposable).Dispose()
				End If
			End Try
			Return False
		End Function

		' Token: 0x0600022F RID: 559 RVA: 0x00031700 File Offset: 0x0002FB00
		Private Function VerifyPassword(inputPassword As String, storedPassword As String) As Boolean
			Dim hash As String = Me.ComputeSha256Hash(inputPassword)
			Return Operators.CompareString(hash, storedPassword, False) = 0
		End Function

		' Token: 0x06000230 RID: 560 RVA: 0x00031728 File Offset: 0x0002FB28
		Private Function ComputeSha256Hash(rawData As String) As String
			Dim sha256Hash As SHA256 = SHA256.Create()
			Dim ComputeSha256Hash As String
			Try
				Dim bytes As Byte() = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData))
				Dim builder As StringBuilder = New StringBuilder()
				For Each t As Byte In bytes
					builder.Append(t.ToString("x2"))
				Next
				ComputeSha256Hash = builder.ToString()
			Finally
				Dim flag As Boolean = sha256Hash IsNot Nothing
				If flag Then
					CType(sha256Hash, IDisposable).Dispose()
				End If
			End Try
			Return ComputeSha256Hash
		End Function

		' Token: 0x06000231 RID: 561 RVA: 0x000317C4 File Offset: 0x0002FBC4
		Private Sub btnNewUser_Click(sender As Object, e As EventArgs)
			MyProject.Forms.AddNewUserForm.Show()
		End Sub

		' Token: 0x06000232 RID: 562 RVA: 0x000317D8 File Offset: 0x0002FBD8
		<MethodImpl(MethodImplOptions.NoInlining Or MethodImplOptions.NoOptimization)>
		Public Sub CheckLicense()
			Dim savedKey As String = MySettingsProperty.Settings.LicenseKey
			Dim flag As Boolean = String.IsNullOrEmpty(savedKey)
			If flag Then
				Dim flag2 As Boolean = MySettingsProperty.Settings.TrialRuns = 0.0
				If flag2 Then
					MySettingsProperty.Settings.TrialRuns = 15.0
					MySettingsProperty.Settings.Save()
				End If
				flag2 = MySettingsProperty.Settings.TrialRuns > 0.0
				If flag2 Then
					Dim settings As Settings = MySettingsProperty.Settings
					settings.TrialRuns -= 1.0
					MySettingsProperty.Settings.Save()
					MessageBox.Show("وضع الفترة التجريبية: تبقى " + Conversions.ToString(MySettingsProperty.Settings.TrialRuns) + " تشغيلات.", "ترخيص غير مفعل", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
				Else
					MessageBox.Show("انتهت الفترة التجريبية، يرجى إدخال مفتاح الترخيص.", "انتهاء الترخيص", MessageBoxButtons.OK, MessageBoxIcon.Hand)
					ProjectData.EndApp()
				End If
			Else
				Dim flag2 As Boolean = LicenseHelper.ValidateLicenseKey(savedKey)
				If flag2 Then
					MessageBox.Show("تم التحقق من الترخيص بنجاح.", "ترخيص صالح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
				Else
					MessageBox.Show("مفتاح الترخيص غير صالح لهذا الجهاز.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Hand)
					ProjectData.EndApp()
				End If
			End If
		End Sub

		' Token: 0x06000233 RID: 563 RVA: 0x00031900 File Offset: 0x0002FD00
		Private Sub LoginForm_Load(sender As Object, e As EventArgs)
		End Sub

		' Token: 0x06000234 RID: 564 RVA: 0x00031904 File Offset: 0x0002FD04
		Private Sub btnActivate_Click(sender As Object, e As EventArgs)
			MyProject.Forms.ActivationForm.Show()
		End Sub

		' Token: 0x06000235 RID: 565 RVA: 0x00031918 File Offset: 0x0002FD18
		Private Sub btnDB_Click(sender As Object, e As EventArgs)
			MyProject.Forms.DatabaseConfiguration.Show()
		End Sub

		' Token: 0x06000236 RID: 566 RVA: 0x0003192C File Offset: 0x0002FD2C
		Private Sub SimpleButton1_Click(sender As Object, e As EventArgs)
			MyProject.Forms.SearchPatientForm.Show()
		End Sub

		' Token: 0x040000DB RID: 219
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x040000DD RID: 221
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x040000DE RID: 222
		<AccessedThroughProperty("LabelControl2")>
		Private _LabelControl2 As LabelControl

		' Token: 0x040000DF RID: 223
		<AccessedThroughProperty("btnLogin")>
		Private _btnLogin As SimpleButton

		' Token: 0x040000E0 RID: 224
		<AccessedThroughProperty("txtmac")>
		Private _txtmac As TextEdit

		' Token: 0x040000E1 RID: 225
		<AccessedThroughProperty("btnNewUser")>
		Private _btnNewUser As SimpleButton

		' Token: 0x040000E2 RID: 226
		<AccessedThroughProperty("btnActivate")>
		Private _btnActivate As SimpleButton

		' Token: 0x040000E3 RID: 227
		<AccessedThroughProperty("btnDB")>
		Private _btnDB As SimpleButton

		' Token: 0x040000E4 RID: 228
		<AccessedThroughProperty("SeparatorControl1")>
		Private _SeparatorControl1 As SeparatorControl

		' Token: 0x040000E5 RID: 229
		<AccessedThroughProperty("txtUsername")>
		Private _txtUsername As TextEdit

		' Token: 0x040000E6 RID: 230
		<AccessedThroughProperty("txtPassword")>
		Private _txtPassword As TextEdit

		' Token: 0x040000E7 RID: 231
		Private sqlconn As SqlConnection
	End Class
End Namespace
