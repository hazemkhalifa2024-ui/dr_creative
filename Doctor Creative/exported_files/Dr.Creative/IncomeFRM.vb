Imports System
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
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraBars
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Dr.Creative.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000020 RID: 32
	<DesignerGenerated()>
	Public Partial Class IncomeFRM
		Inherits XtraForm

		' Token: 0x060002FF RID: 767 RVA: 0x00038930 File Offset: 0x00036D30
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.ExpensesForm_Load
			IncomeFRM.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.dt = New DataTable()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000300 RID: 768 RVA: 0x00038980 File Offset: 0x00036D80
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = IncomeFRM.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = IncomeFRM.__ENCList.Count = IncomeFRM.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = IncomeFRM.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = IncomeFRM.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								IncomeFRM.__ENCList(num) = IncomeFRM.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					IncomeFRM.__ENCList.RemoveRange(num, IncomeFRM.__ENCList.Count - num)
					IncomeFRM.__ENCList.Capacity = IncomeFRM.__ENCList.Count
				End If
				IncomeFRM.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000103 RID: 259
		' (get) Token: 0x06000303 RID: 771 RVA: 0x00039270 File Offset: 0x00037670
		' (set) Token: 0x06000304 RID: 772 RVA: 0x00039288 File Offset: 0x00037688
		Friend Overridable Property gcIncome As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._gcIncome
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._gcIncome = value
			End Set
		End Property

		' Token: 0x17000104 RID: 260
		' (get) Token: 0x06000305 RID: 773 RVA: 0x00039294 File Offset: 0x00037694
		' (set) Token: 0x06000306 RID: 774 RVA: 0x000392AC File Offset: 0x000376AC
		Friend Overridable Property gvIncome As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._gvIncome
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Me._gvIncome = value
			End Set
		End Property

		' Token: 0x17000105 RID: 261
		' (get) Token: 0x06000307 RID: 775 RVA: 0x000392B8 File Offset: 0x000376B8
		' (set) Token: 0x06000308 RID: 776 RVA: 0x000392D0 File Offset: 0x000376D0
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

		' Token: 0x17000106 RID: 262
		' (get) Token: 0x06000309 RID: 777 RVA: 0x000392DC File Offset: 0x000376DC
		' (set) Token: 0x0600030A RID: 778 RVA: 0x000392F4 File Offset: 0x000376F4
		Friend Overridable Property btnexcel As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnexcel
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = Sub(a0 As Object, a1 As EventArgs)
					Me.bbiexcel_ItemClick(RuntimeHelpers.GetObjectValue(a0), CType(a1, ItemClickEventArgs))
				End Sub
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

		' Token: 0x17000107 RID: 263
		' (get) Token: 0x0600030B RID: 779 RVA: 0x00039354 File Offset: 0x00037754
		' (set) Token: 0x0600030C RID: 780 RVA: 0x0003936C File Offset: 0x0003776C
		Friend Overridable Property btnRefresh As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnRefresh
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = Sub(a0 As Object, a1 As EventArgs)
					Me.bbiRefresh_ItemClick(RuntimeHelpers.GetObjectValue(a0), CType(a1, ItemClickEventArgs))
				End Sub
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

		' Token: 0x17000108 RID: 264
		' (get) Token: 0x0600030D RID: 781 RVA: 0x000393CC File Offset: 0x000377CC
		' (set) Token: 0x0600030E RID: 782 RVA: 0x000393E4 File Offset: 0x000377E4
		Friend Overridable Property btnprint As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnprint
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = Sub(a0 As Object, a1 As EventArgs)
					Me.bbiPrintPreview_ItemClick(RuntimeHelpers.GetObjectValue(a0), CType(a1, ItemClickEventArgs))
				End Sub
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

		' Token: 0x17000109 RID: 265
		' (get) Token: 0x0600030F RID: 783 RVA: 0x00039444 File Offset: 0x00037844
		' (set) Token: 0x06000310 RID: 784 RVA: 0x0003945C File Offset: 0x0003785C
		Friend Overridable Property btnDelete As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnDelete
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnDelete_Click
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

		' Token: 0x1700010A RID: 266
		' (get) Token: 0x06000311 RID: 785 RVA: 0x000394BC File Offset: 0x000378BC
		' (set) Token: 0x06000312 RID: 786 RVA: 0x000394D4 File Offset: 0x000378D4
		Friend Overridable Property btnNew As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnNew
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = Sub(a0 As Object, a1 As EventArgs)
					Me.bbiNew_ItemClick(RuntimeHelpers.GetObjectValue(a0), CType(a1, ItemClickEventArgs))
				End Sub
				Dim flag As Boolean = Me._btnNew IsNot Nothing
				If flag Then
					RemoveHandler Me._btnNew.Click, eventHandler
				End If
				Me._btnNew = value
				flag = Me._btnNew IsNot Nothing
				If flag Then
					AddHandler Me._btnNew.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x1700010B RID: 267
		' (get) Token: 0x06000313 RID: 787 RVA: 0x00039534 File Offset: 0x00037934
		' (set) Token: 0x06000314 RID: 788 RVA: 0x0003954C File Offset: 0x0003794C
		Friend Overridable Property btnEdit As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnEdit
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnSave_Click
				Dim flag As Boolean = Me._btnEdit IsNot Nothing
				If flag Then
					RemoveHandler Me._btnEdit.Click, eventHandler
				End If
				Me._btnEdit = value
				flag = Me._btnEdit IsNot Nothing
				If flag Then
					AddHandler Me._btnEdit.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x06000315 RID: 789 RVA: 0x000395AC File Offset: 0x000379AC
		Private Sub ExpensesForm_Load(sender As Object, e As EventArgs)
			Me.LoadData("", "", "")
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

		' Token: 0x06000316 RID: 790 RVA: 0x00039654 File Offset: 0x00037A54
		Private Sub LoadData(Optional filter As String = "", Optional fromDate As String = "", Optional toDate As String = "")
			Try
				Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
				Try
					Dim flag As Boolean = sqlconn.State = ConnectionState.Closed
					If flag Then
						sqlconn.Open()
					End If
					Dim query As String = "SELECT * FROM AppointmentPayments WHERE 1=1"
					flag = Not String.IsNullOrEmpty(filter)
					If flag Then
						query += " AND (Notes LIKE @Filter OR UserName LIKE @Filter)"
					End If
					flag = Not String.IsNullOrEmpty(fromDate) AndAlso Not String.IsNullOrEmpty(toDate)
					If flag Then
						query += " AND PaymentDate BETWEEN @FromDate AND @ToDate"
					End If
					query += " ORDER BY PaymentDate DESC"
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
						Me.gcIncome.DataSource = Me.dt
						Me.gvIncome.Columns("PaymentID").Caption = "م"
						Me.gvIncome.Columns("AppointmentID").Caption = "رقم الموعد"
						Me.gvIncome.Columns("PaymentDate").Caption = "تاريخ الدفع"
						Me.gvIncome.Columns("Amount").Caption = "المبلغ"
						Me.gvIncome.Columns("Notes").Caption = "ملاحظات"
						Me.gvIncome.Columns("UserName").Caption = "اسم المستخدم"
						Me.gvIncome.Columns("PaymentID").OptionsColumn.[ReadOnly] = True
						Me.gvIncome.Columns("UserName").OptionsColumn.[ReadOnly] = True
						Dim amountEditor As RepositoryItemSpinEdit = New RepositoryItemSpinEdit()
						amountEditor.IsFloatValue = True
						amountEditor.EditMask = "n2"
						amountEditor.MaxValue = Decimal.MaxValue
						amountEditor.MinValue = 0D
						Me.gcIncome.RepositoryItems.Add(amountEditor)
						Me.gvIncome.Columns("Amount").ColumnEdit = amountEditor
						Dim dateEditor As RepositoryItemDateEdit = New RepositoryItemDateEdit()
						dateEditor.DisplayFormat.FormatType = FormatType.DateTime
						dateEditor.DisplayFormat.FormatString = "yyyy-MM-dd HH:mm"
						dateEditor.EditMask = "yyyy-MM-dd HH:mm"
						dateEditor.VistaDisplayMode = CType((-1), DefaultBoolean)
						dateEditor.VistaEditTime = CType((-1), DefaultBoolean)
						Me.gcIncome.RepositoryItems.Add(dateEditor)
						Me.gvIncome.Columns("PaymentDate").ColumnEdit = dateEditor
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

		' Token: 0x06000317 RID: 791 RVA: 0x00039A30 File Offset: 0x00037E30
		Private Sub btnSave_Click(sender As Object, e As EventArgs)
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim adapter As SqlDataAdapter = New SqlDataAdapter("SELECT PaymentID, AppointmentID, PaymentDate, Amount, Notes, UserName FROM AppointmentPayments", Me.sqlconn)
				adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey
				Dim builder As SqlCommandBuilder = New SqlCommandBuilder(adapter)
				adapter.Update(Me.dt)
				Interaction.MsgBox("تم حفظ التعديلات بنجاح", MsgBoxStyle.Information, "نجاح")
				Me.LoadData("", "", "")
			Catch ex As Exception
				Interaction.MsgBox("حدث خطأ أثناء الحفظ: " + ex.Message, MsgBoxStyle.Critical, "خطأ")
			End Try
		End Sub

		' Token: 0x06000318 RID: 792 RVA: 0x00039AF4 File Offset: 0x00037EF4
		Private Sub btnDelete_Click(sender As Object, e As EventArgs)
			Dim rowHandle As Integer = Me.gvIncome.FocusedRowHandle
			Dim flag As Boolean = rowHandle < 0
			If flag Then
				Interaction.MsgBox("يرجى تحديد الصف المراد حذفه", MsgBoxStyle.Exclamation, "تحذير")
			Else
				Dim paymentID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.gvIncome.GetRowCellValue(rowHandle, "PaymentID")))
				Dim result As DialogResult = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا الصف؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
				flag = result = DialogResult.No
				If Not flag Then
					Try
						flag = Me.sqlconn.State = ConnectionState.Closed
						If flag Then
							Me.sqlconn.Open()
						End If
						Dim query As String = "DELETE FROM AppointmentPayments WHERE PaymentID = @ID"
						Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
						Try
							cmd.Parameters.AddWithValue("@ID", paymentID)
							cmd.ExecuteNonQuery()
						Finally
							flag = cmd IsNot Nothing
							If flag Then
								CType(cmd, IDisposable).Dispose()
							End If
						End Try
						Me.gvIncome.DeleteRow(rowHandle)
						Interaction.MsgBox("تم حذف الصف بنجاح", MsgBoxStyle.Information, "نجاح")
					Catch ex As Exception
						Interaction.MsgBox("حدث خطأ أثناء الحذف: " + ex.Message, MsgBoxStyle.Critical, "خطأ")
					End Try
				End If
			End If
		End Sub

		' Token: 0x06000319 RID: 793 RVA: 0x00039C50 File Offset: 0x00038050
		Private Sub bbiNew_ItemClick(sender As Object, e As ItemClickEventArgs)
			MyProject.Forms.Payment.Show()
		End Sub

		' Token: 0x0600031A RID: 794 RVA: 0x00039C64 File Offset: 0x00038064
		Private Sub bbiRefresh_ItemClick(sender As Object, e As ItemClickEventArgs)
			Me.LoadData("", "", "")
		End Sub

		' Token: 0x0600031B RID: 795 RVA: 0x00039C80 File Offset: 0x00038080
		Private Sub bbiexcel_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim saveFileDialog As SaveFileDialog = New SaveFileDialog()
			saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
			saveFileDialog.Title = "تصدير إلى Excel"
			saveFileDialog.FileName = "المدفوعات_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx"
			Dim flag As Boolean = saveFileDialog.ShowDialog() = DialogResult.OK
			If flag Then
				Me.gcIncome.ExportToXlsx(saveFileDialog.FileName)
				MessageBox.Show("تم التصدير بنجاح إلى Excel", "تم", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
			End If
		End Sub

		' Token: 0x0600031C RID: 796 RVA: 0x00039D08 File Offset: 0x00038108
		Private Sub bbiPrintPreview_ItemClick(sender As Object, e As ItemClickEventArgs)
			Me.gcIncome.ShowPrintPreview()
		End Sub

		' Token: 0x0400013B RID: 315
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x0400013D RID: 317
		<AccessedThroughProperty("gcIncome")>
		Private _gcIncome As GridControl

		' Token: 0x0400013E RID: 318
		<AccessedThroughProperty("gvIncome")>
		Private _gvIncome As GridView

		' Token: 0x0400013F RID: 319
		<AccessedThroughProperty("GroupControl3")>
		Private _GroupControl3 As GroupControl

		' Token: 0x04000140 RID: 320
		<AccessedThroughProperty("btnexcel")>
		Private _btnexcel As SimpleButton

		' Token: 0x04000141 RID: 321
		<AccessedThroughProperty("btnRefresh")>
		Private _btnRefresh As SimpleButton

		' Token: 0x04000142 RID: 322
		<AccessedThroughProperty("btnprint")>
		Private _btnprint As SimpleButton

		' Token: 0x04000143 RID: 323
		<AccessedThroughProperty("btnDelete")>
		Private _btnDelete As SimpleButton

		' Token: 0x04000144 RID: 324
		<AccessedThroughProperty("btnNew")>
		Private _btnNew As SimpleButton

		' Token: 0x04000145 RID: 325
		<AccessedThroughProperty("btnEdit")>
		Private _btnEdit As SimpleButton

		' Token: 0x04000146 RID: 326
		Private sqlconn As SqlConnection

		' Token: 0x04000147 RID: 327
		Private dt As DataTable
	End Class
End Namespace
