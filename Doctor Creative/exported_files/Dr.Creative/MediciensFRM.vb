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
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000023 RID: 35
	<DesignerGenerated()>
	Public Partial Class MediciensFRM
		Inherits RibbonForm

		' Token: 0x06000368 RID: 872 RVA: 0x0003C7EC File Offset: 0x0003ABEC
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.MediciensFRM_Load
			MediciensFRM.__ENCAddToList(Me)
			Me.components = Nothing
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.table = New DataTable()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000369 RID: 873 RVA: 0x0003C840 File Offset: 0x0003AC40
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = MediciensFRM.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = MediciensFRM.__ENCList.Count = MediciensFRM.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = MediciensFRM.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = MediciensFRM.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								MediciensFRM.__ENCList(num) = MediciensFRM.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					MediciensFRM.__ENCList.RemoveRange(num, MediciensFRM.__ENCList.Count - num)
					MediciensFRM.__ENCList.Capacity = MediciensFRM.__ENCList.Count
				End If
				MediciensFRM.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000122 RID: 290
		' (get) Token: 0x0600036C RID: 876 RVA: 0x0003D194 File Offset: 0x0003B594
		' (set) Token: 0x0600036D RID: 877 RVA: 0x0003D1AC File Offset: 0x0003B5AC
		Private Overridable Property dgvmed As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._dgvmed
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._dgvmed = value
			End Set
		End Property

		' Token: 0x17000123 RID: 291
		' (get) Token: 0x0600036E RID: 878 RVA: 0x0003D1B8 File Offset: 0x0003B5B8
		' (set) Token: 0x0600036F RID: 879 RVA: 0x0003D1D0 File Offset: 0x0003B5D0
		Private Overridable Property gridView As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._gridView
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Me._gridView = value
			End Set
		End Property

		' Token: 0x17000124 RID: 292
		' (get) Token: 0x06000370 RID: 880 RVA: 0x0003D1DC File Offset: 0x0003B5DC
		' (set) Token: 0x06000371 RID: 881 RVA: 0x0003D1F4 File Offset: 0x0003B5F4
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

		' Token: 0x17000125 RID: 293
		' (get) Token: 0x06000372 RID: 882 RVA: 0x0003D200 File Offset: 0x0003B600
		' (set) Token: 0x06000373 RID: 883 RVA: 0x0003D218 File Offset: 0x0003B618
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

		' Token: 0x17000126 RID: 294
		' (get) Token: 0x06000374 RID: 884 RVA: 0x0003D278 File Offset: 0x0003B678
		' (set) Token: 0x06000375 RID: 885 RVA: 0x0003D290 File Offset: 0x0003B690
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

		' Token: 0x17000127 RID: 295
		' (get) Token: 0x06000376 RID: 886 RVA: 0x0003D2F0 File Offset: 0x0003B6F0
		' (set) Token: 0x06000377 RID: 887 RVA: 0x0003D308 File Offset: 0x0003B708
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

		' Token: 0x17000128 RID: 296
		' (get) Token: 0x06000378 RID: 888 RVA: 0x0003D368 File Offset: 0x0003B768
		' (set) Token: 0x06000379 RID: 889 RVA: 0x0003D380 File Offset: 0x0003B780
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

		' Token: 0x17000129 RID: 297
		' (get) Token: 0x0600037A RID: 890 RVA: 0x0003D3E0 File Offset: 0x0003B7E0
		' (set) Token: 0x0600037B RID: 891 RVA: 0x0003D3F8 File Offset: 0x0003B7F8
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

		' Token: 0x1700012A RID: 298
		' (get) Token: 0x0600037C RID: 892 RVA: 0x0003D458 File Offset: 0x0003B858
		' (set) Token: 0x0600037D RID: 893 RVA: 0x0003D470 File Offset: 0x0003B870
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

		' Token: 0x0600037E RID: 894 RVA: 0x0003D47C File Offset: 0x0003B87C
		Private Sub LoadData()
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim query As String = "SELECT MedicineID, MedicineName, Company, DosageDetails, Type, UsageTimes, Notes FROM Medicines"
				Me.adapter = New SqlDataAdapter(query, Me.sqlconn)
				Dim builder As SqlCommandBuilder = New SqlCommandBuilder(Me.adapter)
				Me.table.Clear()
				Me.adapter.Fill(Me.table)
				Me.table.PrimaryKey = New DataColumn() { Me.table.Columns("MedicineID") }
				Me.dgvmed.DataSource = Me.table
				Dim view As GridView = CType(Me.dgvmed.MainView, GridView)
				view.Columns("MedicineID").Caption = "م."
				view.Columns("MedicineName").Caption = "اسم الدواء"
				view.Columns("Company").Caption = "الشركة"
				view.Columns("DosageDetails").Caption = "الجرعة"
				view.Columns("Type").Caption = "النوع"
				view.Columns("UsageTimes").Caption = "عدد مرات الاستخدام"
				view.Columns("Notes").Caption = "ملاحظات"
				view.Columns("MedicineID").OptionsColumn.AllowEdit = False
				view.Columns("MedicineID").OptionsColumn.[ReadOnly] = True
				Dim numericRepo As RepositoryItemSpinEdit = New RepositoryItemSpinEdit()
				numericRepo.IsFloatValue = False
				numericRepo.MinValue = 0D
				view.Columns("UsageTimes").ColumnEdit = numericRepo
			Catch ex As Exception
				MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message)
			Finally
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag Then
					Me.sqlconn.Close()
				End If
			End Try
		End Sub

		' Token: 0x0600037F RID: 895 RVA: 0x0003D6E8 File Offset: 0x0003BAE8
		Private Sub btnSave_Click(sender As Object, e As ItemClickEventArgs)
			Try
				Dim view As GridView = TryCast(Me.dgvmed.MainView, GridView)
				view.CloseEditor()
				view.UpdateCurrentRow()
				Dim flag2 As Boolean
				Try
					For Each obj As Object In Me.table.Rows
						Dim row As DataRow = CType(obj, DataRow)
						Dim flag As Boolean = row.RowState <> DataRowState.Deleted
						If flag Then
							flag2 = String.IsNullOrWhiteSpace(row("MedicineName").ToString())
							If flag2 Then
								MessageBox.Show("اسم الدواء مطلوب ولا يمكن تركه فارغًا.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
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

		' Token: 0x06000380 RID: 896 RVA: 0x0003D8D8 File Offset: 0x0003BCD8
		Private Function GetNextID() As Integer
			Dim nextId As Integer = 1
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim cmd As SqlCommand = New SqlCommand("SELECT ISNULL(MAX(MedicineID), 0) + 1 FROM Medicines", Me.sqlconn)
				nextId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmd.ExecuteScalar()))
			Catch ex As Exception
				MessageBox.Show("خطأ في توليد رقم الدواء: " + ex.Message)
			Finally
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag Then
					Me.sqlconn.Close()
				End If
			End Try
			Return nextId
		End Function

		' Token: 0x06000381 RID: 897 RVA: 0x0003D998 File Offset: 0x0003BD98
		Private Sub btnAddNewRow_Click(sender As Object, e As EventArgs)
			Dim newRow As DataRow = Me.table.NewRow()
			newRow("MedicineID") = Me.GetNextID()
			newRow("MedicineName") = ""
			newRow("Company") = ""
			newRow("DosageDetails") = ""
			newRow("Type") = ""
			newRow("UsageTimes") = 0
			newRow("Notes") = ""
			Me.table.Rows.Add(newRow)
		End Sub

		' Token: 0x06000382 RID: 898 RVA: 0x0003DA44 File Offset: 0x0003BE44
		Private Sub btnDeleteRow_Click(sender As Object, e As EventArgs)
			Dim view As GridView = TryCast(Me.dgvmed.MainView, GridView)
			Dim flag As Boolean = view.FocusedRowHandle >= 0
			If flag Then
				view.DeleteRow(view.FocusedRowHandle)
			End If
		End Sub

		' Token: 0x06000383 RID: 899 RVA: 0x0003DA84 File Offset: 0x0003BE84
		Private Sub MediciensFRM_Load(sender As Object, e As EventArgs)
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

		' Token: 0x06000384 RID: 900 RVA: 0x0003DB20 File Offset: 0x0003BF20
		Private Sub bbiRefresh_ItemClick(sender As Object, e As EventArgs)
			Me.LoadData()
		End Sub

		' Token: 0x06000385 RID: 901 RVA: 0x0003DB2C File Offset: 0x0003BF2C
		Private Sub bbiPrintPreview_ItemClick(sender As Object, e As EventArgs)
			Me.dgvmed.ShowPrintPreview()
		End Sub

		' Token: 0x06000386 RID: 902 RVA: 0x0003DB3C File Offset: 0x0003BF3C
		Private Sub bbiexcel_ItemClick(sender As Object, e As EventArgs)
			Dim saveFileDialog As SaveFileDialog = New SaveFileDialog()
			saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
			saveFileDialog.Title = "تصدير إلى Excel"
			saveFileDialog.FileName = "الحجوزات_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx"
			Dim flag As Boolean = saveFileDialog.ShowDialog() = DialogResult.OK
			If flag Then
				Me.dgvmed.ExportToXlsx(saveFileDialog.FileName)
				MessageBox.Show("تم التصدير بنجاح إلى Excel", "تم", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
			End If
		End Sub

		' Token: 0x04000167 RID: 359
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000169 RID: 361
		<AccessedThroughProperty("dgvmed")>
		Private _dgvmed As GridControl

		' Token: 0x0400016A RID: 362
		<AccessedThroughProperty("gridView")>
		Private _gridView As GridView

		' Token: 0x0400016B RID: 363
		<AccessedThroughProperty("GroupControl3")>
		Private _GroupControl3 As GroupControl

		' Token: 0x0400016C RID: 364
		<AccessedThroughProperty("SimpleButton1")>
		Private _SimpleButton1 As SimpleButton

		' Token: 0x0400016D RID: 365
		<AccessedThroughProperty("btnexcel")>
		Private _btnexcel As SimpleButton

		' Token: 0x0400016E RID: 366
		<AccessedThroughProperty("btnRefresh")>
		Private _btnRefresh As SimpleButton

		' Token: 0x0400016F RID: 367
		<AccessedThroughProperty("btnprint")>
		Private _btnprint As SimpleButton

		' Token: 0x04000170 RID: 368
		<AccessedThroughProperty("btnDelete")>
		Private _btnDelete As SimpleButton

		' Token: 0x04000171 RID: 369
		<AccessedThroughProperty("btnEdit")>
		Private _btnEdit As SimpleButton

		' Token: 0x04000172 RID: 370
		Private sqlconn As SqlConnection

		' Token: 0x04000173 RID: 371
		Private table As DataTable

		' Token: 0x04000174 RID: 372
		Private adapter As SqlDataAdapter
	End Class
End Namespace
