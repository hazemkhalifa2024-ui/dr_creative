Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000018 RID: 24
	<DesignerGenerated()>
	Public Partial Class DatabaseConfiguration
		Inherits XtraForm

		' Token: 0x060001F1 RID: 497 RVA: 0x0002F210 File Offset: 0x0002D610
		<DebuggerNonUserCode()>
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.frm_db_Load
			DatabaseConfiguration.__ENCAddToList(Me)
			Me.InitializeComponent()
		End Sub

		' Token: 0x060001F2 RID: 498 RVA: 0x0002F23C File Offset: 0x0002D63C
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = DatabaseConfiguration.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = DatabaseConfiguration.__ENCList.Count = DatabaseConfiguration.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = DatabaseConfiguration.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = DatabaseConfiguration.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								DatabaseConfiguration.__ENCList(num) = DatabaseConfiguration.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					DatabaseConfiguration.__ENCList.RemoveRange(num, DatabaseConfiguration.__ENCList.Count - num)
					DatabaseConfiguration.__ENCList.Capacity = DatabaseConfiguration.__ENCList.Count
				End If
				DatabaseConfiguration.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x170000AB RID: 171
		' (get) Token: 0x060001F5 RID: 501 RVA: 0x0002FE34 File Offset: 0x0002E234
		' (set) Token: 0x060001F6 RID: 502 RVA: 0x0002FE4C File Offset: 0x0002E24C
		Friend Overridable Property txtServer As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtServer
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtServer = value
			End Set
		End Property

		' Token: 0x170000AC RID: 172
		' (get) Token: 0x060001F7 RID: 503 RVA: 0x0002FE58 File Offset: 0x0002E258
		' (set) Token: 0x060001F8 RID: 504 RVA: 0x0002FE70 File Offset: 0x0002E270
		Friend Overridable Property txtDatabase As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtDatabase
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtDatabase = value
			End Set
		End Property

		' Token: 0x170000AD RID: 173
		' (get) Token: 0x060001F9 RID: 505 RVA: 0x0002FE7C File Offset: 0x0002E27C
		' (set) Token: 0x060001FA RID: 506 RVA: 0x0002FE94 File Offset: 0x0002E294
		Friend Overridable Property cmbAuthentication As ComboBoxEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._cmbAuthentication
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As ComboBoxEdit)
				Me._cmbAuthentication = value
			End Set
		End Property

		' Token: 0x170000AE RID: 174
		' (get) Token: 0x060001FB RID: 507 RVA: 0x0002FEA0 File Offset: 0x0002E2A0
		' (set) Token: 0x060001FC RID: 508 RVA: 0x0002FEB8 File Offset: 0x0002E2B8
		Friend Overridable Property txtUsername As TextEdit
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

		' Token: 0x170000AF RID: 175
		' (get) Token: 0x060001FD RID: 509 RVA: 0x0002FEC4 File Offset: 0x0002E2C4
		' (set) Token: 0x060001FE RID: 510 RVA: 0x0002FEDC File Offset: 0x0002E2DC
		Friend Overridable Property txtPassword As TextEdit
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

		' Token: 0x170000B0 RID: 176
		' (get) Token: 0x060001FF RID: 511 RVA: 0x0002FEE8 File Offset: 0x0002E2E8
		' (set) Token: 0x06000200 RID: 512 RVA: 0x0002FF00 File Offset: 0x0002E300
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

		' Token: 0x170000B1 RID: 177
		' (get) Token: 0x06000201 RID: 513 RVA: 0x0002FF0C File Offset: 0x0002E30C
		' (set) Token: 0x06000202 RID: 514 RVA: 0x0002FF24 File Offset: 0x0002E324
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

		' Token: 0x170000B2 RID: 178
		' (get) Token: 0x06000203 RID: 515 RVA: 0x0002FF30 File Offset: 0x0002E330
		' (set) Token: 0x06000204 RID: 516 RVA: 0x0002FF48 File Offset: 0x0002E348
		Friend Overridable Property LabelControl3 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl3
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl3 = value
			End Set
		End Property

		' Token: 0x170000B3 RID: 179
		' (get) Token: 0x06000205 RID: 517 RVA: 0x0002FF54 File Offset: 0x0002E354
		' (set) Token: 0x06000206 RID: 518 RVA: 0x0002FF6C File Offset: 0x0002E36C
		Friend Overridable Property LabelControl4 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl4
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl4 = value
			End Set
		End Property

		' Token: 0x170000B4 RID: 180
		' (get) Token: 0x06000207 RID: 519 RVA: 0x0002FF78 File Offset: 0x0002E378
		' (set) Token: 0x06000208 RID: 520 RVA: 0x0002FF90 File Offset: 0x0002E390
		Friend Overridable Property LabelControl5 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl5
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl5 = value
			End Set
		End Property

		' Token: 0x170000B5 RID: 181
		' (get) Token: 0x06000209 RID: 521 RVA: 0x0002FF9C File Offset: 0x0002E39C
		' (set) Token: 0x0600020A RID: 522 RVA: 0x0002FFB4 File Offset: 0x0002E3B4
		Friend Overridable Property btnsave As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnsave
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnsave_click
				Dim flag As Boolean = Me._btnsave IsNot Nothing
				If flag Then
					RemoveHandler Me._btnsave.Click, eventHandler
				End If
				Me._btnsave = value
				flag = Me._btnsave IsNot Nothing
				If flag Then
					AddHandler Me._btnsave.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000B6 RID: 182
		' (get) Token: 0x0600020B RID: 523 RVA: 0x00030014 File Offset: 0x0002E414
		' (set) Token: 0x0600020C RID: 524 RVA: 0x0003002C File Offset: 0x0002E42C
		Friend Overridable Property btnTestConnection As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnTestConnection
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnTestConnection_Click
				Dim flag As Boolean = Me._btnTestConnection IsNot Nothing
				If flag Then
					RemoveHandler Me._btnTestConnection.Click, eventHandler
				End If
				Me._btnTestConnection = value
				flag = Me._btnTestConnection IsNot Nothing
				If flag Then
					AddHandler Me._btnTestConnection.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x0600020D RID: 525 RVA: 0x0003008C File Offset: 0x0002E48C
		Private Function BuildConnectionString() As String
			Dim server As String = Me.txtServer.Text.Trim()
			Dim database As String = Me.txtDatabase.Text.Trim()
			Dim username As String = Me.txtUsername.Text.Trim()
			Dim password As String = Me.txtPassword.Text.Trim()
			Dim flag As Boolean = String.IsNullOrEmpty(server) OrElse String.IsNullOrEmpty(database)
			Dim BuildConnectionString As String
			If flag Then
				MessageBox.Show("يرجى إدخال اسم الخادم واسم قاعدة البيانات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
				BuildConnectionString = String.Empty
			Else
				flag = String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password)
				Dim connString As String
				If flag Then
					connString = String.Concat(New String() { "Server=", server, ";Database=", database, ";Integrated Security=True;" })
				Else
					connString = String.Concat(New String() { "Server=", server, ";Database=", database, ";User Id=", username, ";Password=", password, ";" })
				End If
				BuildConnectionString = connString
			End If
			Return BuildConnectionString
		End Function

		' Token: 0x0600020E RID: 526 RVA: 0x000301D8 File Offset: 0x0002E5D8
		Private Sub btnsave_click(sender As Object, e As EventArgs)
			Dim connString As String = Me.BuildConnectionString()
			Dim flag As Boolean = String.IsNullOrEmpty(connString)
			If Not flag Then
				MySettingsProperty.Settings.ConnectionString = connString
				MySettingsProperty.Settings.Save()
				MessageBox.Show("تم حفظ الإعدادات بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
			End If
		End Sub

		' Token: 0x0600020F RID: 527 RVA: 0x00030228 File Offset: 0x0002E628
		Private Sub btnTestConnection_Click(sender As Object, e As EventArgs)
			Dim connString As String = Me.BuildConnectionString()
			Dim flag As Boolean = String.IsNullOrEmpty(connString)
			If Not flag Then
				Try
					Dim conn As SqlConnection = New SqlConnection(connString)
					Try
						conn.Open()
						MessageBox.Show("تم الاتصال بقاعدة البيانات بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
					Finally
						flag = conn IsNot Nothing
						If flag Then
							CType(conn, IDisposable).Dispose()
						End If
					End Try
				Catch ex As Exception
					MessageBox.Show("فشل الاتصال بقاعدة البيانات. تأكد من الإعدادات." & vbCrLf + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				End Try
			End If
		End Sub

		' Token: 0x06000210 RID: 528 RVA: 0x000302D4 File Offset: 0x0002E6D4
		Private Sub frm_db_Load(sender As Object, e As EventArgs)
			Dim flag As Boolean = Not String.IsNullOrEmpty(MySettingsProperty.Settings.ConnectionString)
			If flag Then
				Dim parts As String() = MySettingsProperty.Settings.ConnectionString.Split(New Char() { ";"c })
				For Each part As String In parts
					flag = part.StartsWith("Server=")
					If flag Then
						Me.txtServer.Text = part.Replace("Server=", "").Trim()
					Else
						flag = part.StartsWith("Database=")
						If flag Then
							Me.txtDatabase.Text = part.Replace("Database=", "").Trim()
						Else
							flag = part.StartsWith("User Id=")
							If flag Then
								Me.txtUsername.Text = part.Replace("User Id=", "").Trim()
							Else
								flag = part.StartsWith("Password=")
								If flag Then
									Me.txtPassword.Text = part.Replace("Password=", "").Trim()
								End If
							End If
						End If
					End If
				Next
			End If
		End Sub

		' Token: 0x040000CD RID: 205
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x040000CF RID: 207
		<AccessedThroughProperty("txtServer")>
		Private _txtServer As TextEdit

		' Token: 0x040000D0 RID: 208
		<AccessedThroughProperty("txtDatabase")>
		Private _txtDatabase As TextEdit

		' Token: 0x040000D1 RID: 209
		<AccessedThroughProperty("cmbAuthentication")>
		Private _cmbAuthentication As ComboBoxEdit

		' Token: 0x040000D2 RID: 210
		<AccessedThroughProperty("txtUsername")>
		Private _txtUsername As TextEdit

		' Token: 0x040000D3 RID: 211
		<AccessedThroughProperty("txtPassword")>
		Private _txtPassword As TextEdit

		' Token: 0x040000D4 RID: 212
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x040000D5 RID: 213
		<AccessedThroughProperty("LabelControl2")>
		Private _LabelControl2 As LabelControl

		' Token: 0x040000D6 RID: 214
		<AccessedThroughProperty("LabelControl3")>
		Private _LabelControl3 As LabelControl

		' Token: 0x040000D7 RID: 215
		<AccessedThroughProperty("LabelControl4")>
		Private _LabelControl4 As LabelControl

		' Token: 0x040000D8 RID: 216
		<AccessedThroughProperty("LabelControl5")>
		Private _LabelControl5 As LabelControl

		' Token: 0x040000D9 RID: 217
		<AccessedThroughProperty("btnsave")>
		Private _btnsave As SimpleButton

		' Token: 0x040000DA RID: 218
		<AccessedThroughProperty("btnTestConnection")>
		Private _btnTestConnection As SimpleButton
	End Class
End Namespace
