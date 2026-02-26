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
	' Token: 0x02000016 RID: 22
	<DesignerGenerated()>
	Public Partial Class ExpensesForm
		Inherits RibbonForm

		' Token: 0x06000198 RID: 408 RVA: 0x0002C3FC File Offset: 0x0002A7FC
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.ExpensesForm_Load
			ExpensesForm.__ENCAddToList(Me)
			Me.components = Nothing
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.dt = New DataTable()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000199 RID: 409 RVA: 0x0002C450 File Offset: 0x0002A850
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = ExpensesForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = ExpensesForm.__ENCList.Count = ExpensesForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = ExpensesForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = ExpensesForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								ExpensesForm.__ENCList(num) = ExpensesForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					ExpensesForm.__ENCList.RemoveRange(num, ExpensesForm.__ENCList.Count - num)
					ExpensesForm.__ENCList.Capacity = ExpensesForm.__ENCList.Count
				End If
				ExpensesForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x1700008A RID: 138
		' (get) Token: 0x0600019C RID: 412 RVA: 0x0002D0F0 File Offset: 0x0002B4F0
		' (set) Token: 0x0600019D RID: 413 RVA: 0x0002D108 File Offset: 0x0002B508
		Private Overridable Property dgvExpenses As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._dgvExpenses
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._dgvExpenses = value
			End Set
		End Property

		' Token: 0x1700008B RID: 139
		' (get) Token: 0x0600019E RID: 414 RVA: 0x0002D114 File Offset: 0x0002B514
		' (set) Token: 0x0600019F RID: 415 RVA: 0x0002D12C File Offset: 0x0002B52C
		Private Overridable Property gvExpenses As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._gvExpenses
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Me._gvExpenses = value
			End Set
		End Property

		' Token: 0x1700008C RID: 140
		' (get) Token: 0x060001A0 RID: 416 RVA: 0x0002D138 File Offset: 0x0002B538
		' (set) Token: 0x060001A1 RID: 417 RVA: 0x0002D150 File Offset: 0x0002B550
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

		' Token: 0x1700008D RID: 141
		' (get) Token: 0x060001A2 RID: 418 RVA: 0x0002D15C File Offset: 0x0002B55C
		' (set) Token: 0x060001A3 RID: 419 RVA: 0x0002D174 File Offset: 0x0002B574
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

		' Token: 0x1700008E RID: 142
		' (get) Token: 0x060001A4 RID: 420 RVA: 0x0002D180 File Offset: 0x0002B580
		' (set) Token: 0x060001A5 RID: 421 RVA: 0x0002D198 File Offset: 0x0002B598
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

		' Token: 0x1700008F RID: 143
		' (get) Token: 0x060001A6 RID: 422 RVA: 0x0002D1A4 File Offset: 0x0002B5A4
		' (set) Token: 0x060001A7 RID: 423 RVA: 0x0002D1BC File Offset: 0x0002B5BC
		Private Overridable Property bbiPrintPreview As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiPrintPreview
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.bbiPrintPreview_ItemClick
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

		' Token: 0x17000090 RID: 144
		' (get) Token: 0x060001A8 RID: 424 RVA: 0x0002D21C File Offset: 0x0002B61C
		' (set) Token: 0x060001A9 RID: 425 RVA: 0x0002D234 File Offset: 0x0002B634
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

		' Token: 0x17000091 RID: 145
		' (get) Token: 0x060001AA RID: 426 RVA: 0x0002D240 File Offset: 0x0002B640
		' (set) Token: 0x060001AB RID: 427 RVA: 0x0002D258 File Offset: 0x0002B658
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

		' Token: 0x17000092 RID: 146
		' (get) Token: 0x060001AC RID: 428 RVA: 0x0002D264 File Offset: 0x0002B664
		' (set) Token: 0x060001AD RID: 429 RVA: 0x0002D27C File Offset: 0x0002B67C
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

		' Token: 0x17000093 RID: 147
		' (get) Token: 0x060001AE RID: 430 RVA: 0x0002D288 File Offset: 0x0002B688
		' (set) Token: 0x060001AF RID: 431 RVA: 0x0002D2A0 File Offset: 0x0002B6A0
		Private Overridable Property bbiNew As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiNew
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.bbiNew_ItemClick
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

		' Token: 0x17000094 RID: 148
		' (get) Token: 0x060001B0 RID: 432 RVA: 0x0002D300 File Offset: 0x0002B700
		' (set) Token: 0x060001B1 RID: 433 RVA: 0x0002D318 File Offset: 0x0002B718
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

		' Token: 0x17000095 RID: 149
		' (get) Token: 0x060001B2 RID: 434 RVA: 0x0002D378 File Offset: 0x0002B778
		' (set) Token: 0x060001B3 RID: 435 RVA: 0x0002D390 File Offset: 0x0002B790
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

		' Token: 0x17000096 RID: 150
		' (get) Token: 0x060001B4 RID: 436 RVA: 0x0002D3F0 File Offset: 0x0002B7F0
		' (set) Token: 0x060001B5 RID: 437 RVA: 0x0002D408 File Offset: 0x0002B808
		Private Overridable Property bbiRefresh As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiRefresh
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.bbiRefresh_ItemClick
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

		' Token: 0x17000097 RID: 151
		' (get) Token: 0x060001B6 RID: 438 RVA: 0x0002D468 File Offset: 0x0002B868
		' (set) Token: 0x060001B7 RID: 439 RVA: 0x0002D480 File Offset: 0x0002B880
		Friend Overridable Property BarEditItem1 As BarEditItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarEditItem1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarEditItem)
				Me._BarEditItem1 = value
			End Set
		End Property

		' Token: 0x17000098 RID: 152
		' (get) Token: 0x060001B8 RID: 440 RVA: 0x0002D48C File Offset: 0x0002B88C
		' (set) Token: 0x060001B9 RID: 441 RVA: 0x0002D4A4 File Offset: 0x0002B8A4
		Friend Overridable Property RepositoryItemDateEdit1 As RepositoryItemDateEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._RepositoryItemDateEdit1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RepositoryItemDateEdit)
				Me._RepositoryItemDateEdit1 = value
			End Set
		End Property

		' Token: 0x17000099 RID: 153
		' (get) Token: 0x060001BA RID: 442 RVA: 0x0002D4B0 File Offset: 0x0002B8B0
		' (set) Token: 0x060001BB RID: 443 RVA: 0x0002D4C8 File Offset: 0x0002B8C8
		Friend Overridable Property BarEditItem2 As BarEditItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarEditItem2
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarEditItem)
				Me._BarEditItem2 = value
			End Set
		End Property

		' Token: 0x1700009A RID: 154
		' (get) Token: 0x060001BC RID: 444 RVA: 0x0002D4D4 File Offset: 0x0002B8D4
		' (set) Token: 0x060001BD RID: 445 RVA: 0x0002D4EC File Offset: 0x0002B8EC
		Friend Overridable Property RepositoryItemDateEdit2 As RepositoryItemDateEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._RepositoryItemDateEdit2
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RepositoryItemDateEdit)
				Me._RepositoryItemDateEdit2 = value
			End Set
		End Property

		' Token: 0x1700009B RID: 155
		' (get) Token: 0x060001BE RID: 446 RVA: 0x0002D4F8 File Offset: 0x0002B8F8
		' (set) Token: 0x060001BF RID: 447 RVA: 0x0002D510 File Offset: 0x0002B910
		Friend Overridable Property BarEditItem3 As BarEditItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarEditItem3
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarEditItem)
				Me._BarEditItem3 = value
			End Set
		End Property

		' Token: 0x1700009C RID: 156
		' (get) Token: 0x060001C0 RID: 448 RVA: 0x0002D51C File Offset: 0x0002B91C
		' (set) Token: 0x060001C1 RID: 449 RVA: 0x0002D534 File Offset: 0x0002B934
		Friend Overridable Property RepositoryItemTextEdit1 As RepositoryItemTextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._RepositoryItemTextEdit1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RepositoryItemTextEdit)
				Me._RepositoryItemTextEdit1 = value
			End Set
		End Property

		' Token: 0x1700009D RID: 157
		' (get) Token: 0x060001C2 RID: 450 RVA: 0x0002D540 File Offset: 0x0002B940
		' (set) Token: 0x060001C3 RID: 451 RVA: 0x0002D558 File Offset: 0x0002B958
		Friend Overridable Property bbiexcel As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._bbiexcel
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.bbiexcel_ItemClick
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

		' Token: 0x060001C4 RID: 452 RVA: 0x0002D5B8 File Offset: 0x0002B9B8
		Private Sub ExpensesForm_Load(sender As Object, e As EventArgs)
			Me.LoadData("", "", "")
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Reception", False) = 0
			If flag Then
				Me.bbiDelete.Enabled = False
				Me.bbiEdit.Enabled = False
			Else
				flag = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Doctor", False) = 0
				If flag Then
					Me.bbiDelete.Enabled = False
					Me.bbiEdit.Enabled = False
				End If
			End If
		End Sub

		' Token: 0x060001C5 RID: 453 RVA: 0x0002D660 File Offset: 0x0002BA60
		Private Sub LoadData(Optional filter As String = "", Optional fromDate As String = "", Optional toDate As String = "")
			Try
				Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
				Try
					Dim flag As Boolean = sqlconn.State = ConnectionState.Closed
					If flag Then
						sqlconn.Open()
					End If
					Dim query As String = "SELECT * FROM Expenses WHERE 1=1"
					flag = Not String.IsNullOrEmpty(filter)
					If flag Then
						query += " AND (Expense LIKE @Filter OR ExpenseCategory LIKE @Filter)"
					End If
					flag = Not String.IsNullOrEmpty(fromDate) AndAlso Not String.IsNullOrEmpty(toDate)
					If flag Then
						query += " AND DateTime BETWEEN @FromDate AND @ToDate"
					End If
					query += " ORDER BY DateTime DESC"
					Dim cmd As SqlCommand = New SqlCommand(query, sqlconn)
					Try
						flag = Not String.IsNullOrEmpty(filter)
						If flag Then
							cmd.Parameters.AddWithValue("@Filter", "%" + filter + "%")
						End If
						flag = Not String.IsNullOrEmpty(fromDate) AndAlso Not String.IsNullOrEmpty(toDate)
						If flag Then
							cmd.Parameters.AddWithValue("@FromDate", fromDate)
							cmd.Parameters.AddWithValue("@ToDate", toDate)
						End If
						Dim adapter As SqlDataAdapter = New SqlDataAdapter(cmd)
						Me.dt.Clear()
						adapter.Fill(Me.dt)
						Me.dgvExpenses.DataSource = Me.dt
						Me.gvExpenses.Columns("ID").Caption = "م"
						Me.gvExpenses.Columns("Expense").Caption = "المصروف"
						Me.gvExpenses.Columns("ExpenseCategory").Caption = "فئة المصروف"
						Me.gvExpenses.Columns("Paid").Caption = "المدفوع"
						Me.gvExpenses.Columns("DateTime").Caption = "التاريخ والوقت"
						Me.gvExpenses.Columns("UserName").Caption = "اسم المستخدم"
						Me.gvExpenses.Columns("ID").OptionsColumn.[ReadOnly] = True
						Me.gvExpenses.Columns("UserName").OptionsColumn.[ReadOnly] = True
						Dim paidEditor As RepositoryItemSpinEdit = New RepositoryItemSpinEdit()
						paidEditor.IsFloatValue = True
						paidEditor.EditMask = "n2"
						paidEditor.MaxValue = Decimal.MaxValue
						paidEditor.MinValue = 0D
						Me.dgvExpenses.RepositoryItems.Add(paidEditor)
						Me.gvExpenses.Columns("Paid").ColumnEdit = paidEditor
						Dim dateEditor As RepositoryItemDateEdit = New RepositoryItemDateEdit()
						dateEditor.DisplayFormat.FormatType = FormatType.DateTime
						dateEditor.DisplayFormat.FormatString = "yyyy-MM-dd HH:mm"
						dateEditor.EditMask = "yyyy-MM-dd HH:mm"
						dateEditor.VistaDisplayMode = CType((-1), DefaultBoolean)
						dateEditor.VistaEditTime = CType((-1), DefaultBoolean)
						Me.dgvExpenses.RepositoryItems.Add(dateEditor)
						Me.gvExpenses.Columns("DateTime").ColumnEdit = dateEditor
						Dim categoryEditor As RepositoryItemComboBox = New RepositoryItemComboBox()
						categoryEditor.TextEditStyle = TextEditStyles.DisableTextEditor
						Dim categoriesTable As DataTable = New DataTable()
						Dim catCmd As SqlCommand = New SqlCommand("SELECT DISTINCT ExpenseCategory FROM Expenses WHERE ExpenseCategory IS NOT NULL AND ExpenseCategory <> ''", sqlconn)
						Try
							categoriesTable.Load(catCmd.ExecuteReader())
						Finally
							flag = catCmd IsNot Nothing
							If flag Then
								CType(catCmd, IDisposable).Dispose()
							End If
						End Try
						Try
							For Each obj As Object In categoriesTable.Rows
								Dim row As DataRow = CType(obj, DataRow)
								categoryEditor.Items.Add(row("ExpenseCategory").ToString())
							Next
						Finally
							Dim enumerator As IEnumerator
							flag = TypeOf enumerator Is IDisposable
							If flag Then
								TryCast(enumerator, IDisposable).Dispose()
							End If
						End Try
						Me.dgvExpenses.RepositoryItems.Add(categoryEditor)
						Me.gvExpenses.Columns("ExpenseCategory").ColumnEdit = categoryEditor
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
				Interaction.MsgBox("خطأ في جلب البيانات: " + ex.Message, MsgBoxStyle.Critical, "خطأ")
			End Try
		End Sub

		' Token: 0x060001C6 RID: 454 RVA: 0x0002DB5C File Offset: 0x0002BF5C
		Private Sub btnSave_Click(sender As Object, e As EventArgs)
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim adapter As SqlDataAdapter = New SqlDataAdapter("SELECT ID, Expense, ExpenseCategory, Paid, DateTime, UserName FROM Expenses", Me.sqlconn)
				adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey
				Dim builder As SqlCommandBuilder = New SqlCommandBuilder(adapter)
				adapter.Update(Me.dt)
				Interaction.MsgBox("تم حفظ التعديلات بنجاح", MsgBoxStyle.Information, "نجاح")
				Me.LoadData("", "", "")
			Catch ex As Exception
				Interaction.MsgBox("حدث خطأ أثناء الحفظ: " + ex.Message, MsgBoxStyle.Critical, "خطأ")
			End Try
		End Sub

		' Token: 0x060001C7 RID: 455 RVA: 0x0002DC20 File Offset: 0x0002C020
		Private Sub btnDelete_Click(sender As Object, e As EventArgs)
			Dim rowHandle As Integer = Me.gvExpenses.FocusedRowHandle
			Dim flag As Boolean = rowHandle < 0
			If flag Then
				Interaction.MsgBox("يرجى تحديد الصف المراد حذفه", MsgBoxStyle.Exclamation, "تحذير")
			Else
				Dim expenseID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.gvExpenses.GetRowCellValue(rowHandle, "ID")))
				Dim result As DialogResult = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا الصف؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
				flag = result = DialogResult.No
				If Not flag Then
					Try
						flag = Me.sqlconn.State = ConnectionState.Closed
						If flag Then
							Me.sqlconn.Open()
						End If
						Dim query As String = "DELETE FROM Expenses WHERE ID = @ID"
						Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
						Try
							cmd.Parameters.AddWithValue("@ID", expenseID)
							cmd.ExecuteNonQuery()
						Finally
							flag = cmd IsNot Nothing
							If flag Then
								CType(cmd, IDisposable).Dispose()
							End If
						End Try
						Me.gvExpenses.DeleteRow(rowHandle)
						Interaction.MsgBox("تم حذف الصف بنجاح", MsgBoxStyle.Information, "نجاح")
					Catch ex As Exception
						Interaction.MsgBox("حدث خطأ أثناء الحذف: " + ex.Message, MsgBoxStyle.Critical, "خطأ")
					End Try
				End If
			End If
		End Sub

		' Token: 0x060001C8 RID: 456 RVA: 0x0002DD7C File Offset: 0x0002C17C
		Private Sub bbiNew_ItemClick(sender As Object, e As ItemClickEventArgs)
			Me.Hide()
			MyProject.Forms.AddNewExpenseForm.Show()
		End Sub

		' Token: 0x060001C9 RID: 457 RVA: 0x0002DD98 File Offset: 0x0002C198
		Private Sub bbiRefresh_ItemClick(sender As Object, e As ItemClickEventArgs)
			Me.LoadData("", "", "")
		End Sub

		' Token: 0x060001CA RID: 458 RVA: 0x0002DDB4 File Offset: 0x0002C1B4
		Private Sub bbiexcel_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim saveFileDialog As SaveFileDialog = New SaveFileDialog()
			saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
			saveFileDialog.Title = "تصدير إلى Excel"
			saveFileDialog.FileName = "المصروفات_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx"
			Dim flag As Boolean = saveFileDialog.ShowDialog() = DialogResult.OK
			If flag Then
				Me.dgvExpenses.ExportToXlsx(saveFileDialog.FileName)
				MessageBox.Show("تم التصدير بنجاح إلى Excel", "تم", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
			End If
		End Sub

		' Token: 0x060001CB RID: 459 RVA: 0x0002DE3C File Offset: 0x0002C23C
		Private Sub bbiPrintPreview_ItemClick(sender As Object, e As ItemClickEventArgs)
			Me.dgvExpenses.ShowPrintPreview()
		End Sub

		' Token: 0x040000A5 RID: 165
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x040000A7 RID: 167
		<AccessedThroughProperty("dgvExpenses")>
		Private _dgvExpenses As GridControl

		' Token: 0x040000A8 RID: 168
		<AccessedThroughProperty("gvExpenses")>
		Private _gvExpenses As GridView

		' Token: 0x040000A9 RID: 169
		<AccessedThroughProperty("ribbonControl")>
		Private _ribbonControl As RibbonControl

		' Token: 0x040000AA RID: 170
		<AccessedThroughProperty("ribbonPage1")>
		Private _ribbonPage1 As RibbonPage

		' Token: 0x040000AB RID: 171
		<AccessedThroughProperty("ribbonPageGroup1")>
		Private _ribbonPageGroup1 As RibbonPageGroup

		' Token: 0x040000AC RID: 172
		<AccessedThroughProperty("bbiPrintPreview")>
		Private _bbiPrintPreview As BarButtonItem

		' Token: 0x040000AD RID: 173
		<AccessedThroughProperty("ribbonPageGroup2")>
		Private _ribbonPageGroup2 As RibbonPageGroup

		' Token: 0x040000AE RID: 174
		<AccessedThroughProperty("ribbonStatusBar")>
		Private _ribbonStatusBar As RibbonStatusBar

		' Token: 0x040000AF RID: 175
		<AccessedThroughProperty("bsiRecordsCount")>
		Private _bsiRecordsCount As BarStaticItem

		' Token: 0x040000B0 RID: 176
		<AccessedThroughProperty("bbiNew")>
		Private _bbiNew As BarButtonItem

		' Token: 0x040000B1 RID: 177
		<AccessedThroughProperty("bbiEdit")>
		Private _bbiEdit As BarButtonItem

		' Token: 0x040000B2 RID: 178
		<AccessedThroughProperty("bbiDelete")>
		Private _bbiDelete As BarButtonItem

		' Token: 0x040000B3 RID: 179
		<AccessedThroughProperty("bbiRefresh")>
		Private _bbiRefresh As BarButtonItem

		' Token: 0x040000B4 RID: 180
		<AccessedThroughProperty("BarEditItem1")>
		Private _BarEditItem1 As BarEditItem

		' Token: 0x040000B5 RID: 181
		<AccessedThroughProperty("RepositoryItemDateEdit1")>
		Private _RepositoryItemDateEdit1 As RepositoryItemDateEdit

		' Token: 0x040000B6 RID: 182
		<AccessedThroughProperty("BarEditItem2")>
		Private _BarEditItem2 As BarEditItem

		' Token: 0x040000B7 RID: 183
		<AccessedThroughProperty("RepositoryItemDateEdit2")>
		Private _RepositoryItemDateEdit2 As RepositoryItemDateEdit

		' Token: 0x040000B8 RID: 184
		<AccessedThroughProperty("BarEditItem3")>
		Private _BarEditItem3 As BarEditItem

		' Token: 0x040000B9 RID: 185
		<AccessedThroughProperty("RepositoryItemTextEdit1")>
		Private _RepositoryItemTextEdit1 As RepositoryItemTextEdit

		' Token: 0x040000BA RID: 186
		<AccessedThroughProperty("bbiexcel")>
		Private _bbiexcel As BarButtonItem

		' Token: 0x040000BB RID: 187
		Private sqlconn As SqlConnection

		' Token: 0x040000BC RID: 188
		Private dt As DataTable
	End Class
End Namespace
