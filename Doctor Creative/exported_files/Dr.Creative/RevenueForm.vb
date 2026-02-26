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
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Dr.Creative.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000021 RID: 33
	<DesignerGenerated()>
	Public Partial Class RevenueForm
		Inherits XtraForm

		' Token: 0x06000322 RID: 802 RVA: 0x00039D28 File Offset: 0x00038128
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.RevenueForm_Load
			RevenueForm.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.dt = New DataTable()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000323 RID: 803 RVA: 0x00039D78 File Offset: 0x00038178
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = RevenueForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = RevenueForm.__ENCList.Count = RevenueForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = RevenueForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = RevenueForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								RevenueForm.__ENCList(num) = RevenueForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					RevenueForm.__ENCList.RemoveRange(num, RevenueForm.__ENCList.Count - num)
					RevenueForm.__ENCList.Capacity = RevenueForm.__ENCList.Count
				End If
				RevenueForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x1700010C RID: 268
		' (get) Token: 0x06000326 RID: 806 RVA: 0x0003A58C File Offset: 0x0003898C
		' (set) Token: 0x06000327 RID: 807 RVA: 0x0003A5A4 File Offset: 0x000389A4
		Friend Overridable Property GridControl1 As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._GridControl1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._GridControl1 = value
			End Set
		End Property

		' Token: 0x1700010D RID: 269
		' (get) Token: 0x06000328 RID: 808 RVA: 0x0003A5B0 File Offset: 0x000389B0
		' (set) Token: 0x06000329 RID: 809 RVA: 0x0003A5C8 File Offset: 0x000389C8
		Friend Overridable Property GridView1 As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._GridView1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Dim rowStyleEventHandler As RowStyleEventHandler = AddressOf Me.GridView1_RowStyle
				Dim eventHandler As EventHandler = AddressOf Me.GridView1_ShownEditor
				Dim flag As Boolean = Me._GridView1 IsNot Nothing
				If flag Then
					RemoveHandler Me._GridView1.RowStyle, rowStyleEventHandler
					RemoveHandler Me._GridView1.ShownEditor, eventHandler
				End If
				Me._GridView1 = value
				flag = Me._GridView1 IsNot Nothing
				If flag Then
					AddHandler Me._GridView1.RowStyle, rowStyleEventHandler
					AddHandler Me._GridView1.ShownEditor, eventHandler
				End If
			End Set
		End Property

		' Token: 0x1700010E RID: 270
		' (get) Token: 0x0600032A RID: 810 RVA: 0x0003A650 File Offset: 0x00038A50
		' (set) Token: 0x0600032B RID: 811 RVA: 0x0003A668 File Offset: 0x00038A68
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

		' Token: 0x1700010F RID: 271
		' (get) Token: 0x0600032C RID: 812 RVA: 0x0003A674 File Offset: 0x00038A74
		' (set) Token: 0x0600032D RID: 813 RVA: 0x0003A68C File Offset: 0x00038A8C
		Friend Overridable Property btnexcel As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnexcel
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnExportExcel_Click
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

		' Token: 0x17000110 RID: 272
		' (get) Token: 0x0600032E RID: 814 RVA: 0x0003A6EC File Offset: 0x00038AEC
		' (set) Token: 0x0600032F RID: 815 RVA: 0x0003A704 File Offset: 0x00038B04
		Friend Overridable Property btnRefresh As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnRefresh
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Me._btnRefresh = value
			End Set
		End Property

		' Token: 0x17000111 RID: 273
		' (get) Token: 0x06000330 RID: 816 RVA: 0x0003A710 File Offset: 0x00038B10
		' (set) Token: 0x06000331 RID: 817 RVA: 0x0003A728 File Offset: 0x00038B28
		Friend Overridable Property btnprint As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnprint
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnPrint_Click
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

		' Token: 0x17000112 RID: 274
		' (get) Token: 0x06000332 RID: 818 RVA: 0x0003A788 File Offset: 0x00038B88
		' (set) Token: 0x06000333 RID: 819 RVA: 0x0003A7A0 File Offset: 0x00038BA0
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

		' Token: 0x17000113 RID: 275
		' (get) Token: 0x06000334 RID: 820 RVA: 0x0003A800 File Offset: 0x00038C00
		' (set) Token: 0x06000335 RID: 821 RVA: 0x0003A818 File Offset: 0x00038C18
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

		' Token: 0x06000336 RID: 822 RVA: 0x0003A878 File Offset: 0x00038C78
		Private Sub RevenueForm_Load(sender As Object, e As EventArgs)
			Me.LoadTransactions()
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

		' Token: 0x06000337 RID: 823 RVA: 0x0003A914 File Offset: 0x00038D14
		Private Sub LoadTransactions()
			Dim query As String = "SELECT ID AS RecordID, Expense AS Description, ExpenseCategory AS Category, Paid AS Amount, DateTime AS RecordDate, UserName, 'مصروف' AS RecordType FROM Expenses UNION ALL SELECT PaymentID AS RecordID, Notes AS Description, 'دفعة موعد' AS Category, Amount, PaymentDate AS RecordDate, NULL AS UserName, 'موعد' AS RecordType FROM AppointmentPayments ORDER BY RecordDate DESC"
			Try
				Me.sqlconn.Open()
				Me.cmd = New SqlCommand(query, Me.sqlconn)
				Me.da = New SqlDataAdapter(Me.cmd)
				Me.dt.Clear()
				Me.da.Fill(Me.dt)
				Me.GridControl1.DataSource = Me.dt
				Dim gridView As GridView = Me.GridView1
				gridView.Columns("RecordID").OptionsColumn.AllowEdit = False
				gridView.Columns("RecordType").OptionsColumn.AllowEdit = False
				gridView.Columns("UserName").OptionsColumn.AllowEdit = False
				Dim gridView2 As GridView = Me.GridView1
				gridView2.Columns("RecordID").Caption = "رقم السجل"
				gridView2.Columns("Description").Caption = "الوصف"
				gridView2.Columns("Category").Caption = "التصنيف"
				gridView2.Columns("Amount").Caption = "المبلغ"
				gridView2.Columns("RecordDate").Caption = "تاريخ السجل"
				gridView2.Columns("UserName").Caption = "اسم المستخدم"
				gridView2.Columns("RecordType").Caption = "نوع السجل"
			Catch ex As Exception
				MessageBox.Show("Error loading transactions: " + ex.Message)
			Finally
				Me.sqlconn.Close()
			End Try
		End Sub

		' Token: 0x06000338 RID: 824 RVA: 0x0003AB18 File Offset: 0x00038F18
		Private Sub ExampleSelectCase(revenueType As String)
			Dim flag As Boolean = Operators.CompareString(revenueType, "Cash", False) = 0
			If flag Then
				MessageBox.Show("You selected Cash")
			Else
				flag = Operators.CompareString(revenueType, "Credit", False) = 0
				If flag Then
					MessageBox.Show("You selected Credit")
				Else
					MessageBox.Show("Unknown type")
				End If
			End If
		End Sub

		' Token: 0x06000339 RID: 825 RVA: 0x0003AB7C File Offset: 0x00038F7C
		Private Sub GridView1_RowStyle(sender As Object, e As RowStyleEventArgs)
			Dim flag As Boolean = e.RowHandle >= 0
			If flag Then
				Dim view As GridView = CType(sender, GridView)
				Dim recordType As String = view.GetRowCellValue(e.RowHandle, "RecordType").ToString()
				flag = Operators.CompareString(recordType, "Expense", False) = 0
				If flag Then
					e.Appearance.BackColor = Color.LightCoral
				Else
					flag = Operators.CompareString(recordType, "Appointment", False) = 0
					If flag Then
						e.Appearance.BackColor = Color.LightGreen
					End If
				End If
			End If
		End Sub

		' Token: 0x0600033A RID: 826 RVA: 0x0003AC08 File Offset: 0x00039008
		Private Sub GridView1_ShownEditor(sender As Object, e As EventArgs)
			Dim flag As Boolean = Operators.CompareString(Me.GridView1.FocusedColumn.FieldName, "RecordID", False) = 0
			If flag Then
				Me.GridView1.ActiveEditor.Properties.[ReadOnly] = True
			End If
		End Sub

		' Token: 0x0600033B RID: 827 RVA: 0x0003AC54 File Offset: 0x00039054
		Private Sub btnSave_Click(sender As Object, e As EventArgs)
			Dim row As DataRow = Me.GridView1.GetFocusedDataRow()
			Dim flag As Boolean = row IsNot Nothing
			If flag Then
				Dim recordType As String = row("RecordType").ToString()
				Dim id As Integer = Conversions.ToInteger(row("RecordID"))
				Dim description As String = row("Description").ToString()
				Dim category As String = row("Category").ToString()
				Dim amount As Decimal = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row("Amount")))
				Dim dateTime As DateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row("RecordDate")))
				Try
					Me.sqlconn.Open()
					flag = Operators.CompareString(recordType, "Expense", False) = 0
					If flag Then
						Dim query As String = "UPDATE Expenses SET Expense = @Description, ExpenseCategory = @Category, Paid = @Amount, DateTime = @DateTime WHERE ID = @ID"
						Me.cmd = New SqlCommand(query, Me.sqlconn)
						Me.cmd.Parameters.AddWithValue("@Description", description)
						Me.cmd.Parameters.AddWithValue("@Category", category)
						Me.cmd.Parameters.AddWithValue("@Amount", amount)
						Me.cmd.Parameters.AddWithValue("@DateTime", dateTime)
						Me.cmd.Parameters.AddWithValue("@ID", id)
						Me.cmd.ExecuteNonQuery()
					Else
						flag = Operators.CompareString(recordType, "Appointment", False) = 0
						If flag Then
							Dim oldAmountCmd As SqlCommand = New SqlCommand("SELECT Amount, AppointmentID FROM AppointmentPayments WHERE PaymentID = @ID", Me.sqlconn)
							oldAmountCmd.Parameters.AddWithValue("@ID", id)
							Dim reader As SqlDataReader = oldAmountCmd.ExecuteReader()
							Dim oldAmount As Decimal = 0D
							Dim appointmentId As Integer = 0
							flag = reader.Read()
							If flag Then
								oldAmount = Conversions.ToDecimal(reader("Amount"))
								appointmentId = Conversions.ToInteger(reader("AppointmentID"))
							End If
							reader.Close()
							Dim bookingAmountCmd As SqlCommand = New SqlCommand("SELECT BookingAmount, PaidAmount FROM Appointments WHERE AppointmentID = @AppID", Me.sqlconn)
							bookingAmountCmd.Parameters.AddWithValue("@AppID", appointmentId)
							Dim bookingAmount As Decimal = 0D
							Dim currentPaidAmount As Decimal = 0D
							Dim rdr As SqlDataReader = bookingAmountCmd.ExecuteReader()
							flag = rdr.Read()
							If flag Then
								bookingAmount = Conversions.ToDecimal(rdr("BookingAmount"))
								currentPaidAmount = Conversions.ToDecimal(If(Information.IsDBNull(RuntimeHelpers.GetObjectValue(rdr("PaidAmount"))), 0, rdr("PaidAmount")))
							End If
							rdr.Close()
							Dim diff As Decimal = Decimal.Subtract(amount, oldAmount)
							Dim newPaidAmount As Decimal = Decimal.Add(currentPaidAmount, diff)
							flag = Decimal.Compare(newPaidAmount, bookingAmount) > 0
							If flag Then
								MessageBox.Show("خطأ: لا يمكن أن يكون المبلغ المدفوع أكبر من قيمة الحجز الأصلية.")
								Return
							End If
							flag = Decimal.Compare(newPaidAmount, 0D) < 0
							If flag Then
								MessageBox.Show("خطأ: لا يمكن أن يكون المبلغ المدفوع أقل من صفر.")
								Return
							End If
							Dim query As String = "UPDATE AppointmentPayments SET Notes = @Description, Amount = @Amount, PaymentDate = @DateTime WHERE PaymentID = @ID"
							Me.cmd = New SqlCommand(query, Me.sqlconn)
							Me.cmd.Parameters.AddWithValue("@Description", description)
							Me.cmd.Parameters.AddWithValue("@Amount", amount)
							Me.cmd.Parameters.AddWithValue("@DateTime", dateTime)
							Me.cmd.Parameters.AddWithValue("@ID", id)
							Me.cmd.ExecuteNonQuery()
							Dim updateAppointment As SqlCommand = New SqlCommand("UPDATE Appointments SET PaidAmount = @NewPaidAmount WHERE AppointmentID = @AppID", Me.sqlconn)
							updateAppointment.Parameters.AddWithValue("@NewPaidAmount", newPaidAmount)
							updateAppointment.Parameters.AddWithValue("@AppID", appointmentId)
							updateAppointment.ExecuteNonQuery()
						End If
					End If
					MessageBox.Show("تم حفظ التعديلات بنجاح.")
				Catch ex As Exception
					MessageBox.Show("خطأ أثناء الحفظ: " + ex.Message)
				Finally
					Me.sqlconn.Close()
					Me.LoadTransactions()
				End Try
			End If
		End Sub

		' Token: 0x0600033C RID: 828 RVA: 0x0003B0C4 File Offset: 0x000394C4
		Private Sub btnDelete_Click(sender As Object, e As EventArgs)
			Dim row As DataRow = Me.GridView1.GetFocusedDataRow()
			Dim flag As Boolean = row IsNot Nothing
			If flag Then
				Dim recordType As String = row("RecordType").ToString()
				Dim id As Integer = Conversions.ToInteger(row("RecordID"))
				flag = MessageBox.Show("هل أنت متأكد من حذف هذا السجل؟", "تأكيد الحذف", MessageBoxButtons.YesNo) = DialogResult.Yes
				If flag Then
					Try
						Me.sqlconn.Open()
						flag = Operators.CompareString(recordType, "Expense", False) = 0
						If flag Then
							Dim query As String = "DELETE FROM Expenses WHERE ID = @ID"
							Me.cmd = New SqlCommand(query, Me.sqlconn)
							Me.cmd.Parameters.AddWithValue("@ID", id)
							Me.cmd.ExecuteNonQuery()
						Else
							flag = Operators.CompareString(recordType, "Appointment", False) = 0
							If flag Then
								Dim oldAmountCmd As SqlCommand = New SqlCommand("SELECT Amount, AppointmentID FROM AppointmentPayments WHERE PaymentID = @ID", Me.sqlconn)
								oldAmountCmd.Parameters.AddWithValue("@ID", id)
								Dim reader As SqlDataReader = oldAmountCmd.ExecuteReader()
								Dim oldAmount As Decimal = 0D
								Dim appointmentId As Integer = 0
								flag = reader.Read()
								If flag Then
									oldAmount = Conversions.ToDecimal(reader("Amount"))
									appointmentId = Conversions.ToInteger(reader("AppointmentID"))
								End If
								reader.Close()
								Dim bookingAmountCmd As SqlCommand = New SqlCommand("SELECT BookingAmount, PaidAmount FROM Appointments WHERE AppointmentID = @AppID", Me.sqlconn)
								bookingAmountCmd.Parameters.AddWithValue("@AppID", appointmentId)
								Dim bookingAmount As Decimal = 0D
								Dim currentPaidAmount As Decimal = 0D
								Dim rdr As SqlDataReader = bookingAmountCmd.ExecuteReader()
								flag = rdr.Read()
								If flag Then
									bookingAmount = Conversions.ToDecimal(rdr("BookingAmount"))
									currentPaidAmount = Conversions.ToDecimal(If(Information.IsDBNull(RuntimeHelpers.GetObjectValue(rdr("PaidAmount"))), 0, rdr("PaidAmount")))
								End If
								rdr.Close()
								Dim newPaidAmount As Decimal = Decimal.Subtract(currentPaidAmount, oldAmount)
								flag = Decimal.Compare(newPaidAmount, 0D) < 0
								If flag Then
									newPaidAmount = 0D
								End If
								Dim query2 As String = "DELETE FROM AppointmentPayments WHERE PaymentID = @ID"
								Me.cmd = New SqlCommand(query2, Me.sqlconn)
								Me.cmd.Parameters.AddWithValue("@ID", id)
								Me.cmd.ExecuteNonQuery()
								Dim updateAppointment As SqlCommand = New SqlCommand("UPDATE Appointments SET PaidAmount = @NewPaidAmount WHERE AppointmentID = @AppID", Me.sqlconn)
								updateAppointment.Parameters.AddWithValue("@NewPaidAmount", newPaidAmount)
								updateAppointment.Parameters.AddWithValue("@AppID", appointmentId)
								updateAppointment.ExecuteNonQuery()
							End If
						End If
						MessageBox.Show("تم حذف السجل بنجاح.")
					Catch ex As Exception
						MessageBox.Show("خطأ أثناء الحذف: " + ex.Message)
					Finally
						Me.sqlconn.Close()
						Me.LoadTransactions()
					End Try
				End If
			End If
		End Sub

		' Token: 0x0600033D RID: 829 RVA: 0x0003B400 File Offset: 0x00039800
		Private Sub btnExportExcel_Click(sender As Object, e As EventArgs)
			Dim saveFileDialog As SaveFileDialog = New SaveFileDialog()
			saveFileDialog.Filter = "Excel Files|*.xlsx"
			Dim flag As Boolean = saveFileDialog.ShowDialog() = DialogResult.OK
			If flag Then
				Me.GridView1.ExportToXlsx(saveFileDialog.FileName)
				MessageBox.Show("تم تصدير البيانات إلى Excel بنجاح.")
			End If
		End Sub

		' Token: 0x0600033E RID: 830 RVA: 0x0003B44C File Offset: 0x0003984C
		Private Sub btnPrint_Click(sender As Object, e As EventArgs)
			Me.GridControl1.ShowPrintPreview()
		End Sub

		' Token: 0x0600033F RID: 831 RVA: 0x0003B45C File Offset: 0x0003985C
		Private Sub btnNew_Click(sender As Object, e As EventArgs)
		End Sub

		' Token: 0x04000148 RID: 328
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x0400014A RID: 330
		<AccessedThroughProperty("GridControl1")>
		Private _GridControl1 As GridControl

		' Token: 0x0400014B RID: 331
		<AccessedThroughProperty("GridView1")>
		Private _GridView1 As GridView

		' Token: 0x0400014C RID: 332
		<AccessedThroughProperty("GroupControl3")>
		Private _GroupControl3 As GroupControl

		' Token: 0x0400014D RID: 333
		<AccessedThroughProperty("btnexcel")>
		Private _btnexcel As SimpleButton

		' Token: 0x0400014E RID: 334
		<AccessedThroughProperty("btnRefresh")>
		Private _btnRefresh As SimpleButton

		' Token: 0x0400014F RID: 335
		<AccessedThroughProperty("btnprint")>
		Private _btnprint As SimpleButton

		' Token: 0x04000150 RID: 336
		<AccessedThroughProperty("btnDelete")>
		Private _btnDelete As SimpleButton

		' Token: 0x04000151 RID: 337
		<AccessedThroughProperty("btnEdit")>
		Private _btnEdit As SimpleButton

		' Token: 0x04000152 RID: 338
		Private sqlconn As SqlConnection

		' Token: 0x04000153 RID: 339
		Private dt As DataTable

		' Token: 0x04000154 RID: 340
		Private da As SqlDataAdapter

		' Token: 0x04000155 RID: 341
		Private cmd As SqlCommand
	End Class
End Namespace
