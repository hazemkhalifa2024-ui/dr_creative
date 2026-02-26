Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.Utils
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Dr.Creative.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200001C RID: 28
	<DesignerGenerated()>
	Public Partial Class UsersManagement
		Inherits RibbonForm

		' Token: 0x06000240 RID: 576 RVA: 0x00031AB0 File Offset: 0x0002FEB0
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.UsersManagement_Load
			UsersManagement.__ENCAddToList(Me)
			Me.components = Nothing
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.dt = New DataTable()
			Me.isPasswordChanged = False
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000241 RID: 577 RVA: 0x00031B0C File Offset: 0x0002FF0C
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = UsersManagement.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = UsersManagement.__ENCList.Count = UsersManagement.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = UsersManagement.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = UsersManagement.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								UsersManagement.__ENCList(num) = UsersManagement.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					UsersManagement.__ENCList.RemoveRange(num, UsersManagement.__ENCList.Count - num)
					UsersManagement.__ENCList.Capacity = UsersManagement.__ENCList.Count
				End If
				UsersManagement.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x170000C4 RID: 196
		' (get) Token: 0x06000244 RID: 580 RVA: 0x0003247C File Offset: 0x0003087C
		' (set) Token: 0x06000245 RID: 581 RVA: 0x00032494 File Offset: 0x00030894
		Private Overridable Property gcUsers As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._gcUsers
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._gcUsers = value
			End Set
		End Property

		' Token: 0x170000C5 RID: 197
		' (get) Token: 0x06000246 RID: 582 RVA: 0x000324A0 File Offset: 0x000308A0
		' (set) Token: 0x06000247 RID: 583 RVA: 0x000324B8 File Offset: 0x000308B8
		Private Overridable Property gvUsers As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._gvUsers
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Me._gvUsers = value
			End Set
		End Property

		' Token: 0x170000C6 RID: 198
		' (get) Token: 0x06000248 RID: 584 RVA: 0x000324C4 File Offset: 0x000308C4
		' (set) Token: 0x06000249 RID: 585 RVA: 0x000324DC File Offset: 0x000308DC
		Private Overridable Property ribbonStatusBar As RibbonStatusBar
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonStatusBar
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonStatusBar)
				Me._ribbonStatusBar = value
			End Set
		End Property

		' Token: 0x170000C7 RID: 199
		' (get) Token: 0x0600024A RID: 586 RVA: 0x000324E8 File Offset: 0x000308E8
		' (set) Token: 0x0600024B RID: 587 RVA: 0x00032500 File Offset: 0x00030900
		Private Overridable Property ribbonControl As RibbonControl
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonControl
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonControl)
				Me._ribbonControl = value
			End Set
		End Property

		' Token: 0x170000C8 RID: 200
		' (get) Token: 0x0600024C RID: 588 RVA: 0x0003250C File Offset: 0x0003090C
		' (set) Token: 0x0600024D RID: 589 RVA: 0x00032524 File Offset: 0x00030924
		Private Overridable Property bbiPrintPreview As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiPrintPreview
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.btnPrint_Click
				Dim flag As Boolean = Me._bbiPrintPreview IsNot Nothing
				If flag Then
					RemoveHandler Me._bbiPrintPreview.ItemClick, itemClickEventHandler
				End If
				Me._bbiPrintPreview = value
				flag = Me._bbiPrintPreview IsNot Nothing
				If flag Then
					AddHandler Me._bbiPrintPreview.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x170000C9 RID: 201
		' (get) Token: 0x0600024E RID: 590 RVA: 0x00032584 File Offset: 0x00030984
		' (set) Token: 0x0600024F RID: 591 RVA: 0x0003259C File Offset: 0x0003099C
		Private Overridable Property bsiRecordsCount As BarStaticItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bsiRecordsCount
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarStaticItem)
				Me._bsiRecordsCount = value
			End Set
		End Property

		' Token: 0x170000CA RID: 202
		' (get) Token: 0x06000250 RID: 592 RVA: 0x000325A8 File Offset: 0x000309A8
		' (set) Token: 0x06000251 RID: 593 RVA: 0x000325C0 File Offset: 0x000309C0
		Private Overridable Property bbiNew As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiNew
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.btnNew_Click
				Dim flag As Boolean = Me._bbiNew IsNot Nothing
				If flag Then
					RemoveHandler Me._bbiNew.ItemClick, itemClickEventHandler
				End If
				Me._bbiNew = value
				flag = Me._bbiNew IsNot Nothing
				If flag Then
					AddHandler Me._bbiNew.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x170000CB RID: 203
		' (get) Token: 0x06000252 RID: 594 RVA: 0x00032620 File Offset: 0x00030A20
		' (set) Token: 0x06000253 RID: 595 RVA: 0x00032638 File Offset: 0x00030A38
		Private Overridable Property bbiEdit As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiEdit
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.btnSave_Click
				Dim flag As Boolean = Me._bbiEdit IsNot Nothing
				If flag Then
					RemoveHandler Me._bbiEdit.ItemClick, itemClickEventHandler
				End If
				Me._bbiEdit = value
				flag = Me._bbiEdit IsNot Nothing
				If flag Then
					AddHandler Me._bbiEdit.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x170000CC RID: 204
		' (get) Token: 0x06000254 RID: 596 RVA: 0x00032698 File Offset: 0x00030A98
		' (set) Token: 0x06000255 RID: 597 RVA: 0x000326B0 File Offset: 0x00030AB0
		Private Overridable Property bbiDelete As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiDelete
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.btnDelete_Click
				Dim flag As Boolean = Me._bbiDelete IsNot Nothing
				If flag Then
					RemoveHandler Me._bbiDelete.ItemClick, itemClickEventHandler
				End If
				Me._bbiDelete = value
				flag = Me._bbiDelete IsNot Nothing
				If flag Then
					AddHandler Me._bbiDelete.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x170000CD RID: 205
		' (get) Token: 0x06000256 RID: 598 RVA: 0x00032710 File Offset: 0x00030B10
		' (set) Token: 0x06000257 RID: 599 RVA: 0x00032728 File Offset: 0x00030B28
		Private Overridable Property bbiRefresh As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiRefresh
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.btnRefresh_Click
				Dim flag As Boolean = Me._bbiRefresh IsNot Nothing
				If flag Then
					RemoveHandler Me._bbiRefresh.ItemClick, itemClickEventHandler
				End If
				Me._bbiRefresh = value
				flag = Me._bbiRefresh IsNot Nothing
				If flag Then
					AddHandler Me._bbiRefresh.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x170000CE RID: 206
		' (get) Token: 0x06000258 RID: 600 RVA: 0x00032788 File Offset: 0x00030B88
		' (set) Token: 0x06000259 RID: 601 RVA: 0x000327A0 File Offset: 0x00030BA0
		Friend Overridable Property bbiexcel As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiexcel
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.btnExport_Click
				Dim flag As Boolean = Me._bbiexcel IsNot Nothing
				If flag Then
					RemoveHandler Me._bbiexcel.ItemClick, itemClickEventHandler
				End If
				Me._bbiexcel = value
				flag = Me._bbiexcel IsNot Nothing
				If flag Then
					AddHandler Me._bbiexcel.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x170000CF RID: 207
		' (get) Token: 0x0600025A RID: 602 RVA: 0x00032800 File Offset: 0x00030C00
		' (set) Token: 0x0600025B RID: 603 RVA: 0x00032818 File Offset: 0x00030C18
		Private Overridable Property ribbonPage1 As RibbonPage
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonPage1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPage)
				Me._ribbonPage1 = value
			End Set
		End Property

		' Token: 0x170000D0 RID: 208
		' (get) Token: 0x0600025C RID: 604 RVA: 0x00032824 File Offset: 0x00030C24
		' (set) Token: 0x0600025D RID: 605 RVA: 0x0003283C File Offset: 0x00030C3C
		Private Overridable Property ribbonPageGroup1 As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonPageGroup1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._ribbonPageGroup1 = value
			End Set
		End Property

		' Token: 0x170000D1 RID: 209
		' (get) Token: 0x0600025E RID: 606 RVA: 0x00032848 File Offset: 0x00030C48
		' (set) Token: 0x0600025F RID: 607 RVA: 0x00032860 File Offset: 0x00030C60
		Private Overridable Property ribbonPageGroup2 As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonPageGroup2
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._ribbonPageGroup2 = value
			End Set
		End Property

		' Token: 0x170000D2 RID: 210
		' (get) Token: 0x06000260 RID: 608 RVA: 0x0003286C File Offset: 0x00030C6C
		' (set) Token: 0x06000261 RID: 609 RVA: 0x00032884 File Offset: 0x00030C84
		Friend Overridable Property BarCheckItem1 As BarCheckItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarCheckItem1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarCheckItem)
				Me._BarCheckItem1 = value
			End Set
		End Property

		' Token: 0x170000D3 RID: 211
		' (get) Token: 0x06000262 RID: 610 RVA: 0x00032890 File Offset: 0x00030C90
		' (set) Token: 0x06000263 RID: 611 RVA: 0x000328A8 File Offset: 0x00030CA8
		Friend Overridable Property bbiChangePassword As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiChangePassword
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.btnChangePassword_Click
				Dim flag As Boolean = Me._bbiChangePassword IsNot Nothing
				If flag Then
					RemoveHandler Me._bbiChangePassword.ItemClick, itemClickEventHandler
				End If
				Me._bbiChangePassword = value
				flag = Me._bbiChangePassword IsNot Nothing
				If flag Then
					AddHandler Me._bbiChangePassword.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x06000264 RID: 612 RVA: 0x00032908 File Offset: 0x00030D08
		Private Sub UsersManagement_Load(sender As Object, e As EventArgs)
			Me.LoadData("")
			Me.ApplyRoleBasedPermissions()
		End Sub

		' Token: 0x06000265 RID: 613 RVA: 0x00032920 File Offset: 0x00030D20
		Private Sub ApplyRoleBasedPermissions()
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) <> 0
			If flag Then
				Me.bbiEdit.Enabled = False
				Me.bbiDelete.Enabled = False
				Me.bbiChangePassword.Enabled = True
				Me.gvUsers.OptionsBehavior.Editable = False
			End If
		End Sub

		' Token: 0x06000266 RID: 614 RVA: 0x00032994 File Offset: 0x00030D94
		Private Sub LoadData(Optional filter As String = "")
			Try
				Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
				Try
					Dim flag As Boolean = sqlconn.State = ConnectionState.Closed
					If flag Then
						sqlconn.Open()
					End If
					Dim query As String = "SELECT id, username, password, role FROM Users WHERE 1=1"
					flag = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) <> 0
					If flag Then
						query += " AND username = @CurrentUser"
					End If
					flag = Not String.IsNullOrEmpty(filter)
					If flag Then
						query += " AND (username LIKE @Filter OR role LIKE @Filter)"
					End If
					query += " ORDER BY username ASC"
					Dim cmd As SqlCommand = New SqlCommand(query, sqlconn)
					Try
						flag = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) <> 0
						If flag Then
							cmd.Parameters.AddWithValue("@CurrentUser", MyProject.Forms.Form1.lblusername.Text)
						End If
						flag = Not String.IsNullOrEmpty(filter)
						If flag Then
							cmd.Parameters.AddWithValue("@Filter", "%" + filter + "%")
						End If
						Dim adapter As SqlDataAdapter = New SqlDataAdapter(cmd)
						Me.dt.Clear()
						adapter.Fill(Me.dt)
						Me.gcUsers.DataSource = Me.dt
						Me.SetupGridColumns()
					Finally
						flag = cmd IsNot Nothing
						If flag Then
							CType(cmd, IDisposable).Dispose()
						End If
					End Try
				Finally
					Dim flag As Boolean = sqlconn IsNot Nothing
					If flag Then
						CType(sqlconn, IDisposable).Dispose()
					End If
				End Try
			Catch ex As Exception
				MessageBox.Show("خطأ في جلب البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
			End Try
		End Sub

		' Token: 0x06000267 RID: 615 RVA: 0x00032BA0 File Offset: 0x00030FA0
		Private Sub SetupGridColumns()
			Me.gvUsers.Columns("id").Caption = "ID"
			Me.gvUsers.Columns("username").Caption = "اسم المستخدم"
			Me.gvUsers.Columns("password").Caption = "كلمة المرور"
			Me.gvUsers.Columns("role").Caption = "الصلاحية"
			Me.gvUsers.Columns("id").OptionsColumn.[ReadOnly] = True
			Me.gvUsers.Columns("username").OptionsColumn.[ReadOnly] = True
			Dim passwordEditor As RepositoryItemTextEdit = New RepositoryItemTextEdit()
			passwordEditor.UseSystemPasswordChar = True
			passwordEditor.ValidateOnEnterKey = True
			AddHandler passwordEditor.EditValueChanged, AddressOf Me.Password_EditValueChanged
			Me.gcUsers.RepositoryItems.Add(passwordEditor)
			Me.gvUsers.Columns("password").ColumnEdit = passwordEditor
			Dim roleEditor As RepositoryItemComboBox = New RepositoryItemComboBox()
			roleEditor.Items.AddRange(New Object() { "Admin", "Doctor", "Reception" })
			roleEditor.TextEditStyle = TextEditStyles.DisableTextEditor
			Me.gcUsers.RepositoryItems.Add(roleEditor)
			Me.gvUsers.Columns("role").ColumnEdit = roleEditor
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) <> 0
			If flag Then
				Me.gvUsers.Columns("password").Visible = False
			End If
		End Sub

		' Token: 0x06000268 RID: 616 RVA: 0x00032D7C File Offset: 0x0003117C
		Private Sub Password_EditValueChanged(sender As Object, e As EventArgs)
			Me.isPasswordChanged = True
		End Sub

		' Token: 0x06000269 RID: 617 RVA: 0x00032D88 File Offset: 0x00031188
		Private Sub btnSave_Click(sender As Object, e As EventArgs)
			Dim currentPassword As String = Interaction.InputBox("الرجاء إدخال كلمة المرور الحالية للتأكيد:", "تأكيد الهوية", "", -1, -1)
			Dim flag As Boolean = String.IsNullOrEmpty(currentPassword)
			If Not flag Then
				flag = Not Me.VerifyPassword(currentPassword, Me.GetUserPassword(MyProject.Forms.Form1.lblusername.Text))
				If flag Then
					MessageBox.Show("كلمة المرور غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				Else
					Try
						flag = Me.sqlconn.State = ConnectionState.Closed
						If flag Then
							Me.sqlconn.Open()
						End If
						Dim adapter As SqlDataAdapter = New SqlDataAdapter("SELECT id, username, password, role FROM Users", Me.sqlconn)
						adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey
						Dim builder As SqlCommandBuilder = New SqlCommandBuilder(adapter)
						flag = Me.isPasswordChanged
						If flag Then
							Try
								For Each obj As Object In Me.dt.Rows
									Dim row As DataRow = CType(obj, DataRow)
									Dim flag2 As Boolean = row.RowState = DataRowState.Modified
									If flag2 Then
										Dim newPassword As String = row("password").ToString()
										flag2 = Not Me.IsHashed(newPassword)
										If flag2 Then
											row("password") = Me.ComputeSha256Hash(newPassword)
										End If
									End If
								Next
							Finally
								Dim enumerator As IEnumerator
								Dim flag2 As Boolean = TypeOf enumerator Is IDisposable
								If flag2 Then
									TryCast(enumerator, IDisposable).Dispose()
								End If
							End Try
						End If
						adapter.Update(Me.dt)
						Me.isPasswordChanged = False
						MessageBox.Show("تم حفظ التعديلات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
						Me.LoadData("")
					Catch ex As Exception
						MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
					End Try
				End If
			End If
		End Sub

		' Token: 0x0600026A RID: 618 RVA: 0x00032F8C File Offset: 0x0003138C
		Private Sub btnDelete_Click(sender As Object, e As EventArgs)
			Dim rowHandle As Integer = Me.gvUsers.FocusedRowHandle
			Dim flag As Boolean = rowHandle < 0
			If flag Then
				MessageBox.Show("يرجى تحديد المستخدم المراد حذفه", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
			Else
				Dim userID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.gvUsers.GetRowCellValue(rowHandle, "id")))
				Dim username As String = Me.gvUsers.GetRowCellValue(rowHandle, "username").ToString()
				flag = Operators.CompareString(username, MyProject.Forms.Form1.lblusername.Text, False) = 0
				If flag Then
					MessageBox.Show("لا يمكن حذف المستخدم الحالي", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
				Else
					Dim currentPassword As String = Interaction.InputBox("الرجاء إدخال كلمة المرور الحالية للتأكيد:", "تأكيد الهوية", "", -1, -1)
					flag = String.IsNullOrEmpty(currentPassword)
					If Not flag Then
						flag = Not Me.VerifyPassword(currentPassword, Me.GetUserPassword(MyProject.Forms.Form1.lblusername.Text))
						If flag Then
							MessageBox.Show("كلمة المرور غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
						Else
							Dim result As DialogResult = MessageBox.Show("هل أنت متأكد أنك تريد حذف المستخدم ؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
							flag = result = DialogResult.No
							If Not flag Then
								Try
									flag = Me.sqlconn.State = ConnectionState.Closed
									If flag Then
										Me.sqlconn.Open()
									End If
									Dim query As String = "DELETE FROM Users WHERE id = @ID"
									Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
									Try
										cmd.Parameters.AddWithValue("@ID", userID)
										cmd.ExecuteNonQuery()
									Finally
										flag = cmd IsNot Nothing
										If flag Then
											CType(cmd, IDisposable).Dispose()
										End If
									End Try
									Me.gvUsers.DeleteRow(rowHandle)
									MessageBox.Show("تم حذف المستخدم بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
								Catch ex As Exception
									MessageBox.Show("حدث خطأ أثناء الحذف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
								End Try
							End If
						End If
					End If
				End If
			End If
		End Sub

		' Token: 0x0600026B RID: 619 RVA: 0x000331B4 File Offset: 0x000315B4
		Private Sub btnNew_Click(sender As Object, e As EventArgs)
			Dim newUserForm As AddNewUserForm = New AddNewUserForm()
			Dim flag As Boolean = newUserForm.ShowDialog() = DialogResult.OK
			If flag Then
				Me.LoadData("")
			End If
		End Sub

		' Token: 0x0600026C RID: 620 RVA: 0x000331E4 File Offset: 0x000315E4
		Private Sub btnRefresh_Click(sender As Object, e As EventArgs)
			Me.LoadData("")
		End Sub

		' Token: 0x0600026D RID: 621 RVA: 0x000331F4 File Offset: 0x000315F4
		Private Sub btnExport_Click(sender As Object, e As EventArgs)
			Dim saveFileDialog As SaveFileDialog = New SaveFileDialog()
			saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
			saveFileDialog.Title = "تصدير إلى Excel"
			saveFileDialog.FileName = "المستخدمين_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx"
			Dim flag As Boolean = saveFileDialog.ShowDialog() = DialogResult.OK
			If flag Then
				Me.gcUsers.ExportToXlsx(saveFileDialog.FileName)
				MessageBox.Show("تم التصدير بنجاح إلى Excel", "تم", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
			End If
		End Sub

		' Token: 0x0600026E RID: 622 RVA: 0x0003327C File Offset: 0x0003167C
		Private Sub btnPrint_Click(sender As Object, e As EventArgs)
			Me.gcUsers.ShowPrintPreview()
		End Sub

		' Token: 0x0600026F RID: 623 RVA: 0x0003328C File Offset: 0x0003168C
		Private Sub btnChangePassword_Click(sender As Object, e As EventArgs)
			Dim rowHandle As Integer = Me.gvUsers.FocusedRowHandle
			Dim flag As Boolean = rowHandle < 0
			If flag Then
				MessageBox.Show("يرجى تحديد المستخدم لتغيير كلمة المرور", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
			Else
				Dim username As String = Me.gvUsers.GetRowCellValue(rowHandle, "username").ToString()
				Dim currentRole As String = MyProject.Forms.Form1.lbluserrole.Text
				flag = Operators.CompareString(currentRole, "Admin", False) <> 0 AndAlso Operators.CompareString(username, MyProject.Forms.Form1.lblusername.Text, False) <> 0
				If flag Then
					MessageBox.Show("ليس لديك صلاحية تغيير كلمة مرور هذا المستخدم", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
				Else
					Dim currentPassword As String = Interaction.InputBox("الرجاء إدخال كلمة المرور الحالية:", "تأكيد الهوية", "", -1, -1)
					flag = String.IsNullOrEmpty(currentPassword)
					If Not flag Then
						flag = Operators.CompareString(currentRole, "Admin", False) <> 0
						If flag Then
							Dim storedPassword As String = Me.GetUserPassword(MyProject.Forms.Form1.lblusername.Text)
							flag = Not Me.VerifyPassword(currentPassword, storedPassword)
							If flag Then
								MessageBox.Show("كلمة المرور غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
								Return
							End If
						End If
						Dim newPassword As String = Interaction.InputBox("الرجاء إدخال كلمة المرور الجديدة:", "كلمة المرور الجديدة", "", -1, -1)
						flag = String.IsNullOrEmpty(newPassword)
						If Not flag Then
							Dim confirmPassword As String = Interaction.InputBox("الرجاء تأكيد كلمة المرور الجديدة:", "تأكيد كلمة المرور", "", -1, -1)
							flag = Operators.CompareString(newPassword, confirmPassword, False) <> 0
							If flag Then
								MessageBox.Show("كلمة المرور غير متطابقة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
							Else
								Try
									flag = Me.sqlconn.State = ConnectionState.Closed
									If flag Then
										Me.sqlconn.Open()
									End If
									Dim query As String = "UPDATE Users SET password = @Password WHERE username = @Username"
									Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
									Try
										cmd.Parameters.AddWithValue("@Password", Me.ComputeSha256Hash(newPassword))
										cmd.Parameters.AddWithValue("@Username", username)
										cmd.ExecuteNonQuery()
									Finally
										flag = cmd IsNot Nothing
										If flag Then
											CType(cmd, IDisposable).Dispose()
										End If
									End Try
									Me.gvUsers.SetRowCellValue(rowHandle, "password", Me.ComputeSha256Hash(newPassword))
									MessageBox.Show("تم تغيير كلمة المرور بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
								Catch ex As Exception
									MessageBox.Show("حدث خطأ أثناء تغيير كلمة المرور: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
								End Try
							End If
						End If
					End If
				End If
			End If
		End Sub

		' Token: 0x06000270 RID: 624 RVA: 0x0003354C File Offset: 0x0003194C
		Private Function IsHashed(input As String) As Boolean
			Return input.Length = 64 AndAlso Regex.IsMatch(input, "^[a-f0-9]+$")
		End Function

		' Token: 0x06000271 RID: 625 RVA: 0x0003357C File Offset: 0x0003197C
		Private Function GetUserPassword(username As String) As String
			Dim GetUserPassword As String
			Try
				Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
				Try
					Dim query As String = "SELECT password FROM Users WHERE username = @Username"
					Dim cmd As SqlCommand = New SqlCommand(query, sqlconn)
					Try
						cmd.Parameters.AddWithValue("@Username", username)
						sqlconn.Open()
						Dim result As Object = RuntimeHelpers.GetObjectValue(cmd.ExecuteScalar())
						GetUserPassword = If((result IsNot Nothing), result.ToString(), String.Empty)
					Finally
						Dim flag As Boolean = cmd IsNot Nothing
						If flag Then
							CType(cmd, IDisposable).Dispose()
						End If
					End Try
				Finally
					Dim flag As Boolean = sqlconn IsNot Nothing
					If flag Then
						CType(sqlconn, IDisposable).Dispose()
					End If
				End Try
			Catch ex As Exception
				MessageBox.Show("حدث خطأ أثناء جلب كلمة المرور: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				GetUserPassword = String.Empty
			End Try
			Return GetUserPassword
		End Function

		' Token: 0x06000272 RID: 626 RVA: 0x0003367C File Offset: 0x00031A7C
		Private Function VerifyPassword(inputPassword As String, storedPassword As String) As Boolean
			Dim hash As String = Me.ComputeSha256Hash(inputPassword)
			Return Operators.CompareString(hash, storedPassword, False) = 0
		End Function

		' Token: 0x06000273 RID: 627 RVA: 0x000336A4 File Offset: 0x00031AA4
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

		' Token: 0x040000EB RID: 235
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x040000ED RID: 237
		<AccessedThroughProperty("gcUsers")>
		Private _gcUsers As GridControl

		' Token: 0x040000EE RID: 238
		<AccessedThroughProperty("gvUsers")>
		Private _gvUsers As GridView

		' Token: 0x040000EF RID: 239
		<AccessedThroughProperty("ribbonStatusBar")>
		Private _ribbonStatusBar As RibbonStatusBar

		' Token: 0x040000F0 RID: 240
		<AccessedThroughProperty("ribbonControl")>
		Private _ribbonControl As RibbonControl

		' Token: 0x040000F1 RID: 241
		<AccessedThroughProperty("bbiPrintPreview")>
		Private _bbiPrintPreview As BarButtonItem

		' Token: 0x040000F2 RID: 242
		<AccessedThroughProperty("bsiRecordsCount")>
		Private _bsiRecordsCount As BarStaticItem

		' Token: 0x040000F3 RID: 243
		<AccessedThroughProperty("bbiNew")>
		Private _bbiNew As BarButtonItem

		' Token: 0x040000F4 RID: 244
		<AccessedThroughProperty("bbiEdit")>
		Private _bbiEdit As BarButtonItem

		' Token: 0x040000F5 RID: 245
		<AccessedThroughProperty("bbiDelete")>
		Private _bbiDelete As BarButtonItem

		' Token: 0x040000F6 RID: 246
		<AccessedThroughProperty("bbiRefresh")>
		Private _bbiRefresh As BarButtonItem

		' Token: 0x040000F7 RID: 247
		<AccessedThroughProperty("bbiexcel")>
		Private _bbiexcel As BarButtonItem

		' Token: 0x040000F8 RID: 248
		<AccessedThroughProperty("ribbonPage1")>
		Private _ribbonPage1 As RibbonPage

		' Token: 0x040000F9 RID: 249
		<AccessedThroughProperty("ribbonPageGroup1")>
		Private _ribbonPageGroup1 As RibbonPageGroup

		' Token: 0x040000FA RID: 250
		<AccessedThroughProperty("ribbonPageGroup2")>
		Private _ribbonPageGroup2 As RibbonPageGroup

		' Token: 0x040000FB RID: 251
		<AccessedThroughProperty("BarCheckItem1")>
		Private _BarCheckItem1 As BarCheckItem

		' Token: 0x040000FC RID: 252
		<AccessedThroughProperty("bbiChangePassword")>
		Private _bbiChangePassword As BarButtonItem

		' Token: 0x040000FD RID: 253
		Private sqlconn As SqlConnection

		' Token: 0x040000FE RID: 254
		Private dt As DataTable

		' Token: 0x040000FF RID: 255
		Private isPasswordChanged As Boolean
	End Class
End Namespace
