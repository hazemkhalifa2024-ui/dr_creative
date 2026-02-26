Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Dr.Creative.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000017 RID: 23
	<DesignerGenerated()>
	Public Partial Class AddNewUserForm
		Inherits XtraForm

		' Token: 0x060001CD RID: 461 RVA: 0x0002DE5C File Offset: 0x0002C25C
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.AddNewUserForm_Load
			AddNewUserForm.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.InitializeComponent()
		End Sub

		' Token: 0x060001CE RID: 462 RVA: 0x0002DE94 File Offset: 0x0002C294
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = AddNewUserForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = AddNewUserForm.__ENCList.Count = AddNewUserForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = AddNewUserForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = AddNewUserForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								AddNewUserForm.__ENCList(num) = AddNewUserForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					AddNewUserForm.__ENCList.RemoveRange(num, AddNewUserForm.__ENCList.Count - num)
					AddNewUserForm.__ENCList.Capacity = AddNewUserForm.__ENCList.Count
				End If
				AddNewUserForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x1700009E RID: 158
		' (get) Token: 0x060001D1 RID: 465 RVA: 0x0002EC34 File Offset: 0x0002D034
		' (set) Token: 0x060001D2 RID: 466 RVA: 0x0002EC4C File Offset: 0x0002D04C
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

		' Token: 0x1700009F RID: 159
		' (get) Token: 0x060001D3 RID: 467 RVA: 0x0002EC58 File Offset: 0x0002D058
		' (set) Token: 0x060001D4 RID: 468 RVA: 0x0002EC70 File Offset: 0x0002D070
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

		' Token: 0x170000A0 RID: 160
		' (get) Token: 0x060001D5 RID: 469 RVA: 0x0002EC7C File Offset: 0x0002D07C
		' (set) Token: 0x060001D6 RID: 470 RVA: 0x0002EC94 File Offset: 0x0002D094
		Friend Overridable Property txtConfirmPassword As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtConfirmPassword
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtConfirmPassword = value
			End Set
		End Property

		' Token: 0x170000A1 RID: 161
		' (get) Token: 0x060001D7 RID: 471 RVA: 0x0002ECA0 File Offset: 0x0002D0A0
		' (set) Token: 0x060001D8 RID: 472 RVA: 0x0002ECB8 File Offset: 0x0002D0B8
		Friend Overridable Property cboRole As ComboBoxEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._cboRole
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As ComboBoxEdit)
				Me._cboRole = value
			End Set
		End Property

		' Token: 0x170000A2 RID: 162
		' (get) Token: 0x060001D9 RID: 473 RVA: 0x0002ECC4 File Offset: 0x0002D0C4
		' (set) Token: 0x060001DA RID: 474 RVA: 0x0002ECDC File Offset: 0x0002D0DC
		Friend Overridable Property DateEdit1 As DateEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._DateEdit1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As DateEdit)
				Me._DateEdit1 = value
			End Set
		End Property

		' Token: 0x170000A3 RID: 163
		' (get) Token: 0x060001DB RID: 475 RVA: 0x0002ECE8 File Offset: 0x0002D0E8
		' (set) Token: 0x060001DC RID: 476 RVA: 0x0002ED00 File Offset: 0x0002D100
		Friend Overridable Property txtmac As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtmac
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Dim eventHandler As EventHandler = AddressOf Me.txtmac_EditValueChanged
				Dim flag As Boolean = Me._txtmac IsNot Nothing
				If flag Then
					RemoveHandler Me._txtmac.EditValueChanged, eventHandler
				End If
				Me._txtmac = value
				flag = Me._txtmac IsNot Nothing
				If flag Then
					AddHandler Me._txtmac.EditValueChanged, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000A4 RID: 164
		' (get) Token: 0x060001DD RID: 477 RVA: 0x0002ED60 File Offset: 0x0002D160
		' (set) Token: 0x060001DE RID: 478 RVA: 0x0002ED78 File Offset: 0x0002D178
		Friend Overridable Property btnLoginShow As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnLoginShow
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton1_Click
				Dim flag As Boolean = Me._btnLoginShow IsNot Nothing
				If flag Then
					RemoveHandler Me._btnLoginShow.Click, eventHandler
				End If
				Me._btnLoginShow = value
				flag = Me._btnLoginShow IsNot Nothing
				If flag Then
					AddHandler Me._btnLoginShow.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000A5 RID: 165
		' (get) Token: 0x060001DF RID: 479 RVA: 0x0002EDD8 File Offset: 0x0002D1D8
		' (set) Token: 0x060001E0 RID: 480 RVA: 0x0002EDF0 File Offset: 0x0002D1F0
		Friend Overridable Property btnAddUser As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnAddUser
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnAddUser_Click
				Dim flag As Boolean = Me._btnAddUser IsNot Nothing
				If flag Then
					RemoveHandler Me._btnAddUser.Click, eventHandler
				End If
				Me._btnAddUser = value
				flag = Me._btnAddUser IsNot Nothing
				If flag Then
					AddHandler Me._btnAddUser.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000A6 RID: 166
		' (get) Token: 0x060001E1 RID: 481 RVA: 0x0002EE50 File Offset: 0x0002D250
		' (set) Token: 0x060001E2 RID: 482 RVA: 0x0002EE68 File Offset: 0x0002D268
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

		' Token: 0x170000A7 RID: 167
		' (get) Token: 0x060001E3 RID: 483 RVA: 0x0002EE74 File Offset: 0x0002D274
		' (set) Token: 0x060001E4 RID: 484 RVA: 0x0002EE8C File Offset: 0x0002D28C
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

		' Token: 0x170000A8 RID: 168
		' (get) Token: 0x060001E5 RID: 485 RVA: 0x0002EE98 File Offset: 0x0002D298
		' (set) Token: 0x060001E6 RID: 486 RVA: 0x0002EEB0 File Offset: 0x0002D2B0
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

		' Token: 0x170000A9 RID: 169
		' (get) Token: 0x060001E7 RID: 487 RVA: 0x0002EEBC File Offset: 0x0002D2BC
		' (set) Token: 0x060001E8 RID: 488 RVA: 0x0002EED4 File Offset: 0x0002D2D4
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

		' Token: 0x170000AA RID: 170
		' (get) Token: 0x060001E9 RID: 489 RVA: 0x0002EEE0 File Offset: 0x0002D2E0
		' (set) Token: 0x060001EA RID: 490 RVA: 0x0002EEF8 File Offset: 0x0002D2F8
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

		' Token: 0x060001EB RID: 491 RVA: 0x0002EF04 File Offset: 0x0002D304
		Private Sub btnAddUser_Click(sender As Object, e As EventArgs)
			Dim flag As Boolean = (Operators.CompareString(Me.txtUsername.Text, "", False) = 0) Or (Operators.CompareString(Me.txtPassword.Text, "", False) = 0) Or (Operators.CompareString(Me.txtConfirmPassword.Text, "", False) = 0)
			If flag Then
				Interaction.MsgBox("من فضلك أدخل جميع البيانات المطلوبة", MsgBoxStyle.OkOnly, "تحذير")
			Else
				flag = Operators.CompareString(Me.txtPassword.Text, Me.txtConfirmPassword.Text, False) <> 0
				If flag Then
					Interaction.MsgBox("كلمتا المرور غير متطابقتين، يرجى التحقق.", MsgBoxStyle.OkOnly, "خطأ")
				Else
					Dim username As String = Me.txtUsername.Text.Trim()
					Dim password As String = Me.txtPassword.Text.Trim()
					Dim hashedPassword As String = Me.ComputeSha256Hash(password)
					Dim macAddress As String = Me.txtmac.Text.Trim()
					Try
						Me.sqlconn.Open()
						Dim insertUserQuery As String = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)"
						Dim insertUserCmd As SqlCommand = New SqlCommand(insertUserQuery, Me.sqlconn)
						Try
							insertUserCmd.Parameters.AddWithValue("@Username", username)
							insertUserCmd.Parameters.AddWithValue("@Password", hashedPassword)
							insertUserCmd.Parameters.AddWithValue("@Role", Me.cboRole.Text)
							insertUserCmd.ExecuteNonQuery()
							Interaction.MsgBox("تم إضافة المستخدم بنجاح!", MsgBoxStyle.OkOnly, "نجاح")
						Finally
							flag = insertUserCmd IsNot Nothing
							If flag Then
								CType(insertUserCmd, IDisposable).Dispose()
							End If
						End Try
					Catch ex As Exception
						Interaction.MsgBox("حدث خطأ أثناء إضافة المستخدم: " + ex.Message, MsgBoxStyle.OkOnly, "خطأ")
					End Try
				End If
			End If
		End Sub

		' Token: 0x060001EC RID: 492 RVA: 0x0002F0E4 File Offset: 0x0002D4E4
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

		' Token: 0x060001ED RID: 493 RVA: 0x0002F180 File Offset: 0x0002D580
		Private Sub SimpleButton1_Click(sender As Object, e As EventArgs)
			Me.Hide()
			MyProject.Forms.LoginForm.Show()
		End Sub

		' Token: 0x060001EE RID: 494 RVA: 0x0002F19C File Offset: 0x0002D59C
		Private Sub txtmac_EditValueChanged(sender As Object, e As EventArgs)
		End Sub

		' Token: 0x060001EF RID: 495 RVA: 0x0002F1A0 File Offset: 0x0002D5A0
		Private Sub AddNewUserForm_Load(sender As Object, e As EventArgs)
			Me.btnAddUser.Enabled = False
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) = 0
			If flag Then
				Me.btnAddUser.Enabled = True
			Else
				Me.btnAddUser.Enabled = False
			End If
		End Sub

		' Token: 0x040000BD RID: 189
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x040000BF RID: 191
		<AccessedThroughProperty("txtUsername")>
		Private _txtUsername As TextEdit

		' Token: 0x040000C0 RID: 192
		<AccessedThroughProperty("txtPassword")>
		Private _txtPassword As TextEdit

		' Token: 0x040000C1 RID: 193
		<AccessedThroughProperty("txtConfirmPassword")>
		Private _txtConfirmPassword As TextEdit

		' Token: 0x040000C2 RID: 194
		<AccessedThroughProperty("cboRole")>
		Private _cboRole As ComboBoxEdit

		' Token: 0x040000C3 RID: 195
		<AccessedThroughProperty("DateEdit1")>
		Private _DateEdit1 As DateEdit

		' Token: 0x040000C4 RID: 196
		<AccessedThroughProperty("txtmac")>
		Private _txtmac As TextEdit

		' Token: 0x040000C5 RID: 197
		<AccessedThroughProperty("btnLoginShow")>
		Private _btnLoginShow As SimpleButton

		' Token: 0x040000C6 RID: 198
		<AccessedThroughProperty("btnAddUser")>
		Private _btnAddUser As SimpleButton

		' Token: 0x040000C7 RID: 199
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x040000C8 RID: 200
		<AccessedThroughProperty("LabelControl2")>
		Private _LabelControl2 As LabelControl

		' Token: 0x040000C9 RID: 201
		<AccessedThroughProperty("LabelControl3")>
		Private _LabelControl3 As LabelControl

		' Token: 0x040000CA RID: 202
		<AccessedThroughProperty("LabelControl4")>
		Private _LabelControl4 As LabelControl

		' Token: 0x040000CB RID: 203
		<AccessedThroughProperty("LabelControl5")>
		Private _LabelControl5 As LabelControl

		' Token: 0x040000CC RID: 204
		Private sqlconn As SqlConnection
	End Class
End Namespace
