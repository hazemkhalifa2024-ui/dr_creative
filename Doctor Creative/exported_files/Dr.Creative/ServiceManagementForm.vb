Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000024 RID: 36
	<DesignerGenerated()>
	Public Partial Class ServiceManagementForm
		Inherits RibbonForm

		' Token: 0x06000388 RID: 904 RVA: 0x0003DBD4 File Offset: 0x0003BFD4
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.ServicesFRM_Load
			ServiceManagementForm.__ENCAddToList(Me)
			Me.components = Nothing
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.table = New DataTable()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000389 RID: 905 RVA: 0x0003DC28 File Offset: 0x0003C028
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = ServiceManagementForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = ServiceManagementForm.__ENCList.Count = ServiceManagementForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = ServiceManagementForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = ServiceManagementForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								ServiceManagementForm.__ENCList(num) = ServiceManagementForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					ServiceManagementForm.__ENCList.RemoveRange(num, ServiceManagementForm.__ENCList.Count - num)
					ServiceManagementForm.__ENCList.Capacity = ServiceManagementForm.__ENCList.Count
				End If
				ServiceManagementForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x1700012B RID: 299
		' (get) Token: 0x0600038C RID: 908 RVA: 0x0003E52C File Offset: 0x0003C92C
		' (set) Token: 0x0600038D RID: 909 RVA: 0x0003E544 File Offset: 0x0003C944
		Friend Overridable Property gvservices As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._gvservices
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Me._gvservices = value
			End Set
		End Property

		' Token: 0x1700012C RID: 300
		' (get) Token: 0x0600038E RID: 910 RVA: 0x0003E550 File Offset: 0x0003C950
		' (set) Token: 0x0600038F RID: 911 RVA: 0x0003E568 File Offset: 0x0003C968
		Friend Overridable Property dgvservices As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._dgvservices
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._dgvservices = value
			End Set
		End Property

		' Token: 0x1700012D RID: 301
		' (get) Token: 0x06000390 RID: 912 RVA: 0x0003E574 File Offset: 0x0003C974
		' (set) Token: 0x06000391 RID: 913 RVA: 0x0003E58C File Offset: 0x0003C98C
		Friend Overridable Property GroupControl3 As GroupControl
			<DebuggerNonUserCode()>
			Get
				Return Me._GroupControl3
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GroupControl)
				Me._GroupControl3 = value
			End Set
		End Property

		' Token: 0x1700012E RID: 302
		' (get) Token: 0x06000392 RID: 914 RVA: 0x0003E598 File Offset: 0x0003C998
		' (set) Token: 0x06000393 RID: 915 RVA: 0x0003E5B0 File Offset: 0x0003C9B0
		Friend Overridable Property btnexcel As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnexcel
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.bbiexcel_ItemClick
				Dim flag As Boolean = Me._btnexcel IsNot Nothing
				If flag Then
					RemoveHandler Me._btnexcel.Click, eventHandler
				End If
				Me._btnexcel = value
				flag = Me._btnexcel IsNot Nothing
				If flag Then
					AddHandler Me._btnexcel.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x1700012F RID: 303
		' (get) Token: 0x06000394 RID: 916 RVA: 0x0003E610 File Offset: 0x0003CA10
		' (set) Token: 0x06000395 RID: 917 RVA: 0x0003E628 File Offset: 0x0003CA28
		Friend Overridable Property btnRefresh As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnRefresh
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.bbiRefresh_ItemClick
				Dim flag As Boolean = Me._btnRefresh IsNot Nothing
				If flag Then
					RemoveHandler Me._btnRefresh.Click, eventHandler
				End If
				Me._btnRefresh = value
				flag = Me._btnRefresh IsNot Nothing
				If flag Then
					AddHandler Me._btnRefresh.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000130 RID: 304
		' (get) Token: 0x06000396 RID: 918 RVA: 0x0003E688 File Offset: 0x0003CA88
		' (set) Token: 0x06000397 RID: 919 RVA: 0x0003E6A0 File Offset: 0x0003CAA0
		Friend Overridable Property btnprint As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnprint
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.bbiPrintPreview_ItemClick
				Dim flag As Boolean = Me._btnprint IsNot Nothing
				If flag Then
					RemoveHandler Me._btnprint.Click, eventHandler
				End If
				Me._btnprint = value
				flag = Me._btnprint IsNot Nothing
				If flag Then
					AddHandler Me._btnprint.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000131 RID: 305
		' (get) Token: 0x06000398 RID: 920 RVA: 0x0003E700 File Offset: 0x0003CB00
		' (set) Token: 0x06000399 RID: 921 RVA: 0x0003E718 File Offset: 0x0003CB18
		Friend Overridable Property btnDelete As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnDelete
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnDeleteRow_Click
				Dim flag As Boolean = Me._btnDelete IsNot Nothing
				If flag Then
					RemoveHandler Me._btnDelete.Click, eventHandler
				End If
				Me._btnDelete = value
				flag = Me._btnDelete IsNot Nothing
				If flag Then
					AddHandler Me._btnDelete.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000132 RID: 306
		' (get) Token: 0x0600039A RID: 922 RVA: 0x0003E778 File Offset: 0x0003CB78
		' (set) Token: 0x0600039B RID: 923 RVA: 0x0003E790 File Offset: 0x0003CB90
		Friend Overridable Property btnEdit As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnEdit
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Me._btnEdit = value
			End Set
		End Property

		' Token: 0x17000133 RID: 307
		' (get) Token: 0x0600039C RID: 924 RVA: 0x0003E79C File Offset: 0x0003CB9C
		' (set) Token: 0x0600039D RID: 925 RVA: 0x0003E7B4 File Offset: 0x0003CBB4
		Friend Overridable Property SimpleButton1 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnAddNewRow_Click
				Dim flag As Boolean = Me._SimpleButton1 IsNot Nothing
				If flag Then
					RemoveHandler Me._SimpleButton1.Click, eventHandler
				End If
				Me._SimpleButton1 = value
				flag = Me._SimpleButton1 IsNot Nothing
				If flag Then
					AddHandler Me._SimpleButton1.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x0600039E RID: 926 RVA: 0x0003E814 File Offset: 0x0003CC14
		Private Sub LoadData()
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim query As String = "SELECT ID, Service, Price FROM Services"
				Me.adapter = New SqlDataAdapter(query, Me.sqlconn)
				Dim builder As SqlCommandBuilder = New SqlCommandBuilder(Me.adapter)
				Me.table.Clear()
				Me.adapter.Fill(Me.table)
				Me.table.PrimaryKey = New DataColumn() { Me.table.Columns("ID") }
				flag = Me.dgvservices.InvokeRequired
				If flag Then
					Me.dgvservices.Invoke(New VB$AnonymousDelegate_0(Sub()
						Me.dgvservices.DataSource = Me.table
					End Sub))
				Else
					Me.dgvservices.DataSource = Me.table
				End If
				Dim view As GridView = CType(Me.dgvservices.MainView, GridView)
				view.Columns("ID").Caption = "م."
				view.Columns("Service").Caption = "الخدمة"
				view.Columns("Price").Caption = "السعر"
				view.Columns("ID").OptionsColumn.AllowEdit = False
				view.Columns("ID").OptionsColumn.[ReadOnly] = True
				Dim numericRepo As RepositoryItemSpinEdit = New RepositoryItemSpinEdit()
				numericRepo.IsFloatValue = True
				numericRepo.MinValue = 0D
				view.Columns("Price").ColumnEdit = numericRepo
			Catch ex As Exception
				MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message)
			Finally
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag Then
					Me.sqlconn.Close()
				End If
			End Try
		End Sub

		' Token: 0x0600039F RID: 927 RVA: 0x0003EA44 File Offset: 0x0003CE44
		Private Sub btnSave_Click(sender As Object, e As ItemClickEventArgs)
			Try
				Dim view As GridView = TryCast(Me.dgvservices.MainView, GridView)
				view.CloseEditor()
				view.UpdateCurrentRow()
				Dim flag2 As Boolean
				Try
					For Each obj As Object In Me.table.Rows
						Dim row As DataRow = CType(obj, DataRow)
						Dim flag As Boolean = row.RowState <> DataRowState.Deleted
						If flag Then
							flag2 = String.IsNullOrWhiteSpace(row("Service").ToString())
							If flag2 Then
								MessageBox.Show("اسم الخدمة مطلوب ولا يمكن تركه فارغًا.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
								Return
							End If
						End If
					Next
				Finally
					Dim enumerator As IEnumerator
					flag2 = TypeOf enumerator Is IDisposable
					If flag2 Then
						TryCast(enumerator, IDisposable).Dispose()
					End If
				End Try
				flag2 = Me.sqlconn.State = ConnectionState.Closed
				If flag2 Then
					Me.sqlconn.Open()
				End If
				Dim builder As SqlCommandBuilder = New SqlCommandBuilder(Me.adapter)
				Me.adapter.UpdateCommand = builder.GetUpdateCommand()
				Me.adapter.InsertCommand = builder.GetInsertCommand()
				Me.adapter.DeleteCommand = builder.GetDeleteCommand()
				Me.adapter.Update(Me.table)
				MessageBox.Show("تم الحفظ بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
			Catch ex As Exception
				MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message)
			Finally
				Dim flag2 As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag2 Then
					Me.sqlconn.Close()
				End If
				Me.LoadData()
			End Try
		End Sub

		' Token: 0x060003A0 RID: 928 RVA: 0x0003EC34 File Offset: 0x0003D034
		Private Function GetNextID() As Integer
			Dim nextId As Integer = 1
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim cmd As SqlCommand = New SqlCommand("SELECT ISNULL(MAX(ID), 0) + 1 FROM Services", Me.sqlconn)
				nextId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmd.ExecuteScalar()))
			Catch ex As Exception
				MessageBox.Show("خطأ في توليد رقم الخدمة: " + ex.Message)
			Finally
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag Then
					Me.sqlconn.Close()
				End If
			End Try
			Return nextId
		End Function

		' Token: 0x060003A1 RID: 929 RVA: 0x0003ECF4 File Offset: 0x0003D0F4
		Private Sub btnAddNewRow_Click(sender As Object, e As EventArgs)
			Dim newRow As DataRow = Me.table.NewRow()
			newRow("ID") = Me.GetNextID()
			newRow("Service") = ""
			newRow("Price") = 0
			Me.table.Rows.Add(newRow)
		End Sub

		' Token: 0x060003A2 RID: 930 RVA: 0x0003ED5C File Offset: 0x0003D15C
		Private Sub btnDeleteRow_Click(sender As Object, e As EventArgs)
			Dim view As GridView = TryCast(Me.dgvservices.MainView, GridView)
			Dim flag As Boolean = view.FocusedRowHandle >= 0
			If flag Then
				view.DeleteRow(view.FocusedRowHandle)
			End If
		End Sub

		' Token: 0x060003A3 RID: 931 RVA: 0x0003ED9C File Offset: 0x0003D19C
		Private Sub ServicesFRM_Load(sender As Object, e As EventArgs)
			Me.LoadData()
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Reception", False) = 0
			If flag Then
				Me.btnDelete.Enabled = False
				Me.btnEdit.Enabled = False
			Else
				flag = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Doctor", False) = 0
				If flag Then
					Me.btnDelete.Enabled = False
					Me.btnEdit.Enabled = False
				End If
			End If
		End Sub

		' Token: 0x060003A4 RID: 932 RVA: 0x0003EE38 File Offset: 0x0003D238
		Private Sub bbiRefresh_ItemClick(sender As Object, e As EventArgs)
			Me.LoadData()
		End Sub

		' Token: 0x060003A5 RID: 933 RVA: 0x0003EE44 File Offset: 0x0003D244
		Private Sub bbiPrintPreview_ItemClick(sender As Object, e As EventArgs)
			Me.gvservices.ShowPrintPreview()
		End Sub

		' Token: 0x060003A6 RID: 934 RVA: 0x0003EE54 File Offset: 0x0003D254
		Private Sub bbiexcel_ItemClick(sender As Object, e As EventArgs)
			Dim saveFileDialog As SaveFileDialog = New SaveFileDialog()
			saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
			saveFileDialog.Title = "تصدير إلى Excel"
			saveFileDialog.FileName = "الخدمات_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx"
			Dim flag As Boolean = saveFileDialog.ShowDialog() = DialogResult.OK
			If flag Then
				Me.gvservices.ExportToXlsx(saveFileDialog.FileName)
				MessageBox.Show("تم التصدير بنجاح إلى Excel", "تم", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
			End If
		End Sub

		' Token: 0x04000175 RID: 373
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000177 RID: 375
		<AccessedThroughProperty("gvservices")>
		Private _gvservices As GridView

		' Token: 0x04000178 RID: 376
		<AccessedThroughProperty("dgvservices")>
		Private _dgvservices As GridControl

		' Token: 0x04000179 RID: 377
		<AccessedThroughProperty("GroupControl3")>
		Private _GroupControl3 As GroupControl

		' Token: 0x0400017A RID: 378
		<AccessedThroughProperty("btnexcel")>
		Private _btnexcel As SimpleButton

		' Token: 0x0400017B RID: 379
		<AccessedThroughProperty("btnRefresh")>
		Private _btnRefresh As SimpleButton

		' Token: 0x0400017C RID: 380
		<AccessedThroughProperty("btnprint")>
		Private _btnprint As SimpleButton

		' Token: 0x0400017D RID: 381
		<AccessedThroughProperty("btnDelete")>
		Private _btnDelete As SimpleButton

		' Token: 0x0400017E RID: 382
		<AccessedThroughProperty("btnEdit")>
		Private _btnEdit As SimpleButton

		' Token: 0x0400017F RID: 383
		<AccessedThroughProperty("SimpleButton1")>
		Private _SimpleButton1 As SimpleButton

		' Token: 0x04000180 RID: 384
		Private sqlconn As SqlConnection

		' Token: 0x04000181 RID: 385
		Private table As DataTable

		' Token: 0x04000182 RID: 386
		Private adapter As SqlDataAdapter
	End Class
End Namespace
