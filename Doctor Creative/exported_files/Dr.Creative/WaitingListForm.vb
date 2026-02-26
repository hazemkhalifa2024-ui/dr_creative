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
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Dr.Creative.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200000F RID: 15
	<DesignerGenerated()>
	Public Partial Class WaitingListForm
		Inherits RibbonForm

		' Token: 0x060000D7 RID: 215 RVA: 0x00026080 File Offset: 0x00024480
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.WaitingListForm_Load
			AddHandler MyBase.Load, AddressOf Me.AppointmentWaitingForm_Load
			WaitingListForm.__ENCAddToList(Me)
			Me.components = Nothing
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.InitializeComponent()
		End Sub

		' Token: 0x060000D8 RID: 216 RVA: 0x000260E0 File Offset: 0x000244E0
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = WaitingListForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = WaitingListForm.__ENCList.Count = WaitingListForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = WaitingListForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = WaitingListForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								WaitingListForm.__ENCList(num) = WaitingListForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					WaitingListForm.__ENCList.RemoveRange(num, WaitingListForm.__ENCList.Count - num)
					WaitingListForm.__ENCList.Capacity = WaitingListForm.__ENCList.Count
				End If
				WaitingListForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000049 RID: 73
		' (get) Token: 0x060000DB RID: 219 RVA: 0x000270D4 File Offset: 0x000254D4
		' (set) Token: 0x060000DC RID: 220 RVA: 0x000270EC File Offset: 0x000254EC
		Private Overridable Property dgvAppointments As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._dgvAppointments
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._dgvAppointments = value
			End Set
		End Property

		' Token: 0x1700004A RID: 74
		' (get) Token: 0x060000DD RID: 221 RVA: 0x000270F8 File Offset: 0x000254F8
		' (set) Token: 0x060000DE RID: 222 RVA: 0x00027110 File Offset: 0x00025510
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

		' Token: 0x1700004B RID: 75
		' (get) Token: 0x060000DF RID: 223 RVA: 0x0002711C File Offset: 0x0002551C
		' (set) Token: 0x060000E0 RID: 224 RVA: 0x00027134 File Offset: 0x00025534
		Friend Overridable Property Timer1 As Global.System.Windows.Forms.Timer
			<DebuggerNonUserCode()>
			Get
				Return Me._Timer1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As Global.System.Windows.Forms.Timer)
				Dim eventHandler As EventHandler = AddressOf Me.Timer1_Tick
				Dim flag As Boolean = Me._Timer1 IsNot Nothing
				If flag Then
					RemoveHandler Me._Timer1.Tick, eventHandler
				End If
				Me._Timer1 = value
				flag = Me._Timer1 IsNot Nothing
				If flag Then
					AddHandler Me._Timer1.Tick, eventHandler
				End If
			End Set
		End Property

		' Token: 0x1700004C RID: 76
		' (get) Token: 0x060000E1 RID: 225 RVA: 0x00027194 File Offset: 0x00025594
		' (set) Token: 0x060000E2 RID: 226 RVA: 0x000271AC File Offset: 0x000255AC
		Friend Overridable Property GroupControl1 As GroupControl
			<DebuggerNonUserCode()>
			Get
				Return Me._GroupControl1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GroupControl)
				Me._GroupControl1 = value
			End Set
		End Property

		' Token: 0x1700004D RID: 77
		' (get) Token: 0x060000E3 RID: 227 RVA: 0x000271B8 File Offset: 0x000255B8
		' (set) Token: 0x060000E4 RID: 228 RVA: 0x000271D0 File Offset: 0x000255D0
		Friend Overridable Property lblNextAppointment As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._lblNextAppointment
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._lblNextAppointment = value
			End Set
		End Property

		' Token: 0x1700004E RID: 78
		' (get) Token: 0x060000E5 RID: 229 RVA: 0x000271DC File Offset: 0x000255DC
		' (set) Token: 0x060000E6 RID: 230 RVA: 0x000271F4 File Offset: 0x000255F4
		Friend Overridable Property lblCurrentAppointment As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._lblCurrentAppointment
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._lblCurrentAppointment = value
			End Set
		End Property

		' Token: 0x1700004F RID: 79
		' (get) Token: 0x060000E7 RID: 231 RVA: 0x00027200 File Offset: 0x00025600
		' (set) Token: 0x060000E8 RID: 232 RVA: 0x00027218 File Offset: 0x00025618
		Friend Overridable Property GroupControl2 As GroupControl
			<DebuggerNonUserCode()>
			Get
				Return Me._GroupControl2
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GroupControl)
				Me._GroupControl2 = value
			End Set
		End Property

		' Token: 0x17000050 RID: 80
		' (get) Token: 0x060000E9 RID: 233 RVA: 0x00027224 File Offset: 0x00025624
		' (set) Token: 0x060000EA RID: 234 RVA: 0x0002723C File Offset: 0x0002563C
		Friend Overridable Property btnPostpone As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnPostpone
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnPostpone_Click
				Dim flag As Boolean = Me._btnPostpone IsNot Nothing
				If flag Then
					RemoveHandler Me._btnPostpone.Click, eventHandler
				End If
				Me._btnPostpone = value
				flag = Me._btnPostpone IsNot Nothing
				If flag Then
					AddHandler Me._btnPostpone.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000051 RID: 81
		' (get) Token: 0x060000EB RID: 235 RVA: 0x0002729C File Offset: 0x0002569C
		' (set) Token: 0x060000EC RID: 236 RVA: 0x000272B4 File Offset: 0x000256B4
		Friend Overridable Property btnWaitingForm As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnWaitingForm
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnWaitingForm_Click
				Dim flag As Boolean = Me._btnWaitingForm IsNot Nothing
				If flag Then
					RemoveHandler Me._btnWaitingForm.Click, eventHandler
				End If
				Me._btnWaitingForm = value
				flag = Me._btnWaitingForm IsNot Nothing
				If flag Then
					AddHandler Me._btnWaitingForm.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000052 RID: 82
		' (get) Token: 0x060000ED RID: 237 RVA: 0x00027314 File Offset: 0x00025714
		' (set) Token: 0x060000EE RID: 238 RVA: 0x0002732C File Offset: 0x0002572C
		Friend Overridable Property btnDoctorEntry As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnDoctorEntry
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnDoctorEntry_Click
				Dim flag As Boolean = Me._btnDoctorEntry IsNot Nothing
				If flag Then
					RemoveHandler Me._btnDoctorEntry.Click, eventHandler
				End If
				Me._btnDoctorEntry = value
				flag = Me._btnDoctorEntry IsNot Nothing
				If flag Then
					AddHandler Me._btnDoctorEntry.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000053 RID: 83
		' (get) Token: 0x060000EF RID: 239 RVA: 0x0002738C File Offset: 0x0002578C
		' (set) Token: 0x060000F0 RID: 240 RVA: 0x000273A4 File Offset: 0x000257A4
		Friend Overridable Property btnMarkDone As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnMarkDone
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnMarkDone_Click
				Dim flag As Boolean = Me._btnMarkDone IsNot Nothing
				If flag Then
					RemoveHandler Me._btnMarkDone.Click, eventHandler
				End If
				Me._btnMarkDone = value
				flag = Me._btnMarkDone IsNot Nothing
				If flag Then
					AddHandler Me._btnMarkDone.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000054 RID: 84
		' (get) Token: 0x060000F1 RID: 241 RVA: 0x00027404 File Offset: 0x00025804
		' (set) Token: 0x060000F2 RID: 242 RVA: 0x0002741C File Offset: 0x0002581C
		Friend Overridable Property btnExportExcel As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._btnExportExcel
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._btnExportExcel = value
			End Set
		End Property

		' Token: 0x17000055 RID: 85
		' (get) Token: 0x060000F3 RID: 243 RVA: 0x00027428 File Offset: 0x00025828
		' (set) Token: 0x060000F4 RID: 244 RVA: 0x00027440 File Offset: 0x00025840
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

		' Token: 0x17000056 RID: 86
		' (get) Token: 0x060000F5 RID: 245 RVA: 0x0002744C File Offset: 0x0002584C
		' (set) Token: 0x060000F6 RID: 246 RVA: 0x00027464 File Offset: 0x00025864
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

		' Token: 0x17000057 RID: 87
		' (get) Token: 0x060000F7 RID: 247 RVA: 0x00027470 File Offset: 0x00025870
		' (set) Token: 0x060000F8 RID: 248 RVA: 0x00027488 File Offset: 0x00025888
		Friend Overridable Property btnDelete As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnDelete
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Me._btnDelete = value
			End Set
		End Property

		' Token: 0x17000058 RID: 88
		' (get) Token: 0x060000F9 RID: 249 RVA: 0x00027494 File Offset: 0x00025894
		' (set) Token: 0x060000FA RID: 250 RVA: 0x000274AC File Offset: 0x000258AC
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

		' Token: 0x17000059 RID: 89
		' (get) Token: 0x060000FB RID: 251 RVA: 0x000274B8 File Offset: 0x000258B8
		' (set) Token: 0x060000FC RID: 252 RVA: 0x000274D0 File Offset: 0x000258D0
		Friend Overridable Property btnNew As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnNew
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Me._btnNew = value
			End Set
		End Property

		' Token: 0x1700005A RID: 90
		' (get) Token: 0x060000FD RID: 253 RVA: 0x000274DC File Offset: 0x000258DC
		' (set) Token: 0x060000FE RID: 254 RVA: 0x000274F4 File Offset: 0x000258F4
		Friend Overridable Property btnexcel As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnexcel
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton2_Click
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

		' Token: 0x1700005B RID: 91
		' (get) Token: 0x060000FF RID: 255 RVA: 0x00027554 File Offset: 0x00025954
		' (set) Token: 0x06000100 RID: 256 RVA: 0x0002756C File Offset: 0x0002596C
		Friend Overridable Property btnprint As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnprint
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Me._btnprint = value
			End Set
		End Property

		' Token: 0x06000101 RID: 257 RVA: 0x00027578 File Offset: 0x00025978
		Private Sub AppointmentWaitingForm_Load(sender As Object, e As EventArgs)
			Me.Timer1.Interval = 30000
			Me.Timer1.Start()
			Me.LoadBookings()
			Me.UpdateAppointmentLabelsFromGrid()
			Me.btnDelete.Enabled = False
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) = 0
			If flag Then
				Me.btnDelete.Enabled = True
			Else
				Me.btnDelete.Enabled = False
			End If
		End Sub

		' Token: 0x06000102 RID: 258 RVA: 0x00027604 File Offset: 0x00025A04
		Private Sub Timer1_Tick(sender As Object, e As EventArgs)
			Me.LoadBookings()
			Me.UpdateAppointmentLabelsFromGrid()
		End Sub

		' Token: 0x06000103 RID: 259 RVA: 0x00027618 File Offset: 0x00025A18
		Private Sub LoadBookings()
			Try
				Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
				Try
					Dim flag As Boolean = sqlconn.State = ConnectionState.Closed
					If flag Then
						sqlconn.Open()
					End If
					Dim query As String = "SELECT Appointmentid AS [رقم الحجز], ROW_NUMBER() OVER (ORDER BY AppointmentDateTime) AS [م], PatientName AS [اسم المريض], PatientID AS [كود المريض], AppointmentDateTime AS [تاريخ ووقت الحجز], Status AS [الحالة], BookingAmount AS [مبلغ الحجز], PaidAmount AS [المبلغ المدفوع], Notes AS [ملاحظات] FROM Appointments WHERE CONVERT(date, AppointmentDateTime) = CONVERT(date, GETDATE()) AND Status <> 'تم' ORDER BY CASE            WHEN Status = 'دخول' THEN 0            WHEN Status = 'تأجيل' THEN 2            ELSE 1 END, AppointmentDateTime ASC"
					Dim adapter As SqlDataAdapter = New SqlDataAdapter(query, sqlconn)
					Dim dt As DataTable = New DataTable()
					adapter.Fill(dt)
					Me.dgvAppointments.DataSource = dt
					Dim view As GridView = CType(Me.dgvAppointments.MainView, GridView)
					view.Columns("مبلغ الحجز").OptionsColumn.AllowEdit = False
					view.Columns("المبلغ المدفوع").OptionsColumn.AllowEdit = False
				Finally
					Dim flag As Boolean = sqlconn IsNot Nothing
					If flag Then
						CType(sqlconn, IDisposable).Dispose()
					End If
				End Try
			Catch ex As Exception
				MessageBox.Show("حدث خطأ أثناء تحميل الحجوزات: " + ex.Message)
			Finally
				Me.sqlconn.Close()
			End Try
		End Sub

		' Token: 0x06000104 RID: 260 RVA: 0x00027738 File Offset: 0x00025B38
		Private Sub UpdateAppointmentLabelsFromGrid()
			Dim view As GridView = TryCast(Me.dgvAppointments.MainView, GridView)
			Dim flag As Boolean = view Is Nothing OrElse view.RowCount = 0
			If flag Then
				MyProject.Forms.Waitingform.lblCurrentAppointment.Text = "الحجز الحالي: لا يوجد"
				MyProject.Forms.Waitingform.lblNextAppointment.Text = "الحجز التالي: لا يوجد"
				Me.lblCurrentAppointment.Text = "الحجز الحالي: لا يوجد"
				Me.lblNextAppointment.Text = "الحجز التالي: لا يوجد"
			Else
				Dim currentRow As DataRow = view.GetDataRow(0)
				Dim current As String = "الحجز الحالي: " + currentRow("رقم الحجز").ToString()
				Me.lblCurrentAppointment.Text = current
				MyProject.Forms.Waitingform.lblCurrentAppointment.Text = current
				flag = view.RowCount > 1
				If flag Then
					Dim nextRow As DataRow = view.GetDataRow(1)
					Dim neext As String = "الحجز التالي: " + nextRow("رقم الحجز").ToString()
					Me.lblNextAppointment.Text = neext
					MyProject.Forms.Waitingform.lblNextAppointment.Text = neext
				Else
					Me.lblNextAppointment.Text = "الحجز التالي: لا يوجد"
					MyProject.Forms.Waitingform.lblNextAppointment.Text = "الحجز التالي: لا يوجد"
				End If
			End If
		End Sub

		' Token: 0x06000105 RID: 261 RVA: 0x00027898 File Offset: 0x00025C98
		Private Sub dgvAppointments_FocusedRowChanged(sender As Object, e As FocusedRowChangedEventArgs)
			Dim view As GridView = TryCast(Me.dgvAppointments.MainView, GridView)
			Dim hasSelection As Boolean = view IsNot Nothing AndAlso view.FocusedRowHandle >= 0
			Me.btnDoctorEntry.Enabled = hasSelection
			Me.btnPostpone.Enabled = hasSelection
			Me.btnMarkDone.Enabled = hasSelection
		End Sub

		' Token: 0x06000106 RID: 262 RVA: 0x000278F4 File Offset: 0x00025CF4
		Private Sub btnDoctorEntry_Click(sender As Object, e As EventArgs)
			Dim view As GridView = TryCast(Me.dgvAppointments.MainView, GridView)
			Dim flag As Boolean = view Is Nothing OrElse view.FocusedRowHandle < 0
			If flag Then
				MessageBox.Show("الرجاء اختيار حجز")
			Else
				Dim appointmentID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(view.GetRowCellValue(view.FocusedRowHandle, "Appointmentid")))
				Try
					flag = Me.sqlconn.State = ConnectionState.Closed
					If flag Then
						Me.sqlconn.Open()
					End If
					Dim query As String = "UPDATE Appointments SET Status = 'دخول' WHERE Appointmentid = @Appointmentid"
					Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
					cmd.Parameters.AddWithValue("@Appointmentid", appointmentID)
					cmd.ExecuteNonQuery()
					MessageBox.Show("تم تحديث الحالة إلى 'دخول'")
				Catch ex As Exception
					MessageBox.Show("حدث خطأ أثناء التحديث: " + ex.Message)
				Finally
					Me.sqlconn.Close()
				End Try
				Me.LoadBookings()
				Me.UpdateAppointmentLabelsFromGrid()
			End If
		End Sub

		' Token: 0x06000107 RID: 263 RVA: 0x00027A18 File Offset: 0x00025E18
		Private Sub btnPostpone_Click(sender As Object, e As EventArgs)
			Dim view As GridView = TryCast(Me.dgvAppointments.MainView, GridView)
			Dim flag As Boolean = view Is Nothing OrElse view.FocusedRowHandle < 0
			If flag Then
				MessageBox.Show("الرجاء اختيار حجز")
			Else
				Dim appointmentID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(view.GetRowCellValue(view.FocusedRowHandle, "Appointmentid")))
				Try
					flag = Me.sqlconn.State = ConnectionState.Closed
					If flag Then
						Me.sqlconn.Open()
					End If
					Dim query As String = "UPDATE Appointments SET Status = 'تأجيل' WHERE Appointmentid = @Appointmentid"
					Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
					cmd.Parameters.AddWithValue("@Appointmentid", appointmentID)
					cmd.ExecuteNonQuery()
					MessageBox.Show("تم تأجيل الحجز")
				Catch ex As Exception
					MessageBox.Show("حدث خطأ أثناء التأجيل: " + ex.Message)
				Finally
					Me.sqlconn.Close()
				End Try
				Me.LoadBookings()
				Me.UpdateAppointmentLabelsFromGrid()
			End If
		End Sub

		' Token: 0x06000108 RID: 264 RVA: 0x00027B3C File Offset: 0x00025F3C
		Private Sub btnMarkDone_Click(sender As Object, e As EventArgs)
			Dim view As GridView = TryCast(Me.dgvAppointments.MainView, GridView)
			Dim flag As Boolean = view Is Nothing OrElse view.FocusedRowHandle < 0
			If flag Then
				MessageBox.Show("الرجاء اختيار حجز")
			Else
				Dim appointmentID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(view.GetRowCellValue(view.FocusedRowHandle, "Appointmentid")))
				Try
					flag = Me.sqlconn.State = ConnectionState.Closed
					If flag Then
						Me.sqlconn.Open()
					End If
					Dim query As String = "UPDATE Appointments SET Status = 'تم' WHERE Appointmentid = @Appointmentid"
					Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
					cmd.Parameters.AddWithValue("@Appointmentid", appointmentID)
					cmd.ExecuteNonQuery()
					MessageBox.Show("تم تحديث الحالة إلى 'تم ، قم بمراجعة المدفوعات'")
					MyProject.Forms.Payment.Show()
					MyProject.Forms.Payment.cmbAppointments.Text = Conversions.ToString(appointmentID)
				Catch ex As Exception
					MessageBox.Show("حدث خطأ أثناء التحديث: " + ex.Message)
				Finally
					Me.sqlconn.Close()
				End Try
				Me.LoadBookings()
				Me.UpdateAppointmentLabelsFromGrid()
			End If
		End Sub

		' Token: 0x06000109 RID: 265 RVA: 0x00027C8C File Offset: 0x0002608C
		Private Sub btnWaitingForm_Click(sender As Object, e As EventArgs)
			MyProject.Forms.Waitingform.Show()
		End Sub

		' Token: 0x0600010A RID: 266 RVA: 0x00027CA0 File Offset: 0x000260A0
		Private Sub WaitingListForm_Load(sender As Object, e As EventArgs)
			AddHandler CType(Me.dgvAppointments.MainView, GridView).FocusedRowChanged, AddressOf Me.dgvAppointments_FocusedRowChanged
		End Sub

		' Token: 0x0600010B RID: 267 RVA: 0x00027CC8 File Offset: 0x000260C8
		Private Sub bbiNew_ItemClick(sender As Object, e As ItemClickEventArgs)
			MyProject.Forms.QuickBookingForm.Show()
		End Sub

		' Token: 0x0600010C RID: 268 RVA: 0x00027CDC File Offset: 0x000260DC
		Private Sub bbiexcel_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim saveFileDialog As SaveFileDialog = New SaveFileDialog()
			saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
			saveFileDialog.Title = "تصدير إلى Excel"
			saveFileDialog.FileName = "الحجوزات_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx"
			Dim flag As Boolean = saveFileDialog.ShowDialog() = DialogResult.OK
			If flag Then
				Me.dgvAppointments.ExportToXlsx(saveFileDialog.FileName)
				MessageBox.Show("تم التصدير بنجاح إلى Excel", "تم", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
			End If
		End Sub

		' Token: 0x0600010D RID: 269 RVA: 0x00027D64 File Offset: 0x00026164
		Private Sub bbiPrintPreview_ItemClick(sender As Object, e As ItemClickEventArgs)
			Me.dgvAppointments.ShowPrintPreview()
		End Sub

		' Token: 0x0600010E RID: 270 RVA: 0x00027D74 File Offset: 0x00026174
		Private Sub bbiEdit_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim view As GridView = TryCast(Me.dgvAppointments.MainView, GridView)
			Dim flag As Boolean = view Is Nothing OrElse view.FocusedRowHandle < 0
			If flag Then
				MessageBox.Show("الرجاء اختيار حجز للتعديل")
			Else
				Dim appointmentID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(view.GetRowCellValue(view.FocusedRowHandle, "Appointmentid")))
				Dim currentNotes As String = view.GetRowCellValue(view.FocusedRowHandle, "ملاحظات").ToString()
				Dim newNotes As String = Interaction.InputBox("أدخل الملاحظات الجديدة:", "تعديل الملاحظات", currentNotes, -1, -1)
				flag = Operators.CompareString(newNotes, "", False) = 0
				If Not flag Then
					Try
						flag = Me.sqlconn.State = ConnectionState.Closed
						If flag Then
							Me.sqlconn.Open()
						End If
						Dim query As String = "UPDATE Appointments SET Notes = @Notes WHERE Appointmentid = @Appointmentid"
						Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
						cmd.Parameters.AddWithValue("@Notes", newNotes)
						cmd.Parameters.AddWithValue("@Appointmentid", appointmentID)
						cmd.ExecuteNonQuery()
						MessageBox.Show("تم تحديث الملاحظات بنجاح")
					Catch ex As Exception
						MessageBox.Show("حدث خطأ أثناء التعديل: " + ex.Message)
					Finally
						Me.sqlconn.Close()
					End Try
					Me.LoadBookings()
					Me.UpdateAppointmentLabelsFromGrid()
				End If
			End If
		End Sub

		' Token: 0x0600010F RID: 271 RVA: 0x00027EF8 File Offset: 0x000262F8
		Private Sub bbiDelete_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim view As GridView = TryCast(Me.dgvAppointments.MainView, GridView)
			Dim flag As Boolean = view Is Nothing OrElse view.FocusedRowHandle < 0
			If flag Then
				MessageBox.Show("الرجاء اختيار حجز للحذف")
			Else
				Dim result As DialogResult = MessageBox.Show("هل أنت متأكد من حذف هذا الحجز؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
				flag = result = DialogResult.No
				If Not flag Then
					Dim appointmentID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(view.GetRowCellValue(view.FocusedRowHandle, "Appointmentid")))
					Try
						flag = Me.sqlconn.State = ConnectionState.Closed
						If flag Then
							Me.sqlconn.Open()
						End If
						Dim query As String = "DELETE FROM Appointments WHERE Appointmentid = @Appointmentid"
						Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
						cmd.Parameters.AddWithValue("@Appointmentid", appointmentID)
						cmd.ExecuteNonQuery()
						MessageBox.Show("تم حذف الحجز بنجاح")
					Catch ex As Exception
						MessageBox.Show("حدث خطأ أثناء الحذف: " + ex.Message)
					Finally
						Me.sqlconn.Close()
					End Try
					Me.LoadBookings()
					Me.UpdateAppointmentLabelsFromGrid()
				End If
			End If
		End Sub

		' Token: 0x06000110 RID: 272 RVA: 0x00028044 File Offset: 0x00026444
		Private Sub SimpleButton2_Click(sender As Object, e As EventArgs)
		End Sub

		' Token: 0x04000055 RID: 85
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000057 RID: 87
		<AccessedThroughProperty("dgvAppointments")>
		Private _dgvAppointments As GridControl

		' Token: 0x04000058 RID: 88
		<AccessedThroughProperty("gridView")>
		Private _gridView As GridView

		' Token: 0x04000059 RID: 89
		<AccessedThroughProperty("Timer1")>
		Private _Timer1 As Global.System.Windows.Forms.Timer

		' Token: 0x0400005A RID: 90
		<AccessedThroughProperty("GroupControl1")>
		Private _GroupControl1 As GroupControl

		' Token: 0x0400005B RID: 91
		<AccessedThroughProperty("lblNextAppointment")>
		Private _lblNextAppointment As LabelControl

		' Token: 0x0400005C RID: 92
		<AccessedThroughProperty("lblCurrentAppointment")>
		Private _lblCurrentAppointment As LabelControl

		' Token: 0x0400005D RID: 93
		<AccessedThroughProperty("GroupControl2")>
		Private _GroupControl2 As GroupControl

		' Token: 0x0400005E RID: 94
		<AccessedThroughProperty("btnPostpone")>
		Private _btnPostpone As SimpleButton

		' Token: 0x0400005F RID: 95
		<AccessedThroughProperty("btnWaitingForm")>
		Private _btnWaitingForm As SimpleButton

		' Token: 0x04000060 RID: 96
		<AccessedThroughProperty("btnDoctorEntry")>
		Private _btnDoctorEntry As SimpleButton

		' Token: 0x04000061 RID: 97
		<AccessedThroughProperty("btnMarkDone")>
		Private _btnMarkDone As SimpleButton

		' Token: 0x04000062 RID: 98
		<AccessedThroughProperty("btnExportExcel")>
		Private _btnExportExcel As BarButtonItem

		' Token: 0x04000063 RID: 99
		<AccessedThroughProperty("GroupControl3")>
		Private _GroupControl3 As GroupControl

		' Token: 0x04000064 RID: 100
		<AccessedThroughProperty("btnRefresh")>
		Private _btnRefresh As SimpleButton

		' Token: 0x04000065 RID: 101
		<AccessedThroughProperty("btnDelete")>
		Private _btnDelete As SimpleButton

		' Token: 0x04000066 RID: 102
		<AccessedThroughProperty("btnEdit")>
		Private _btnEdit As SimpleButton

		' Token: 0x04000067 RID: 103
		<AccessedThroughProperty("btnNew")>
		Private _btnNew As SimpleButton

		' Token: 0x04000068 RID: 104
		<AccessedThroughProperty("btnexcel")>
		Private _btnexcel As SimpleButton

		' Token: 0x04000069 RID: 105
		<AccessedThroughProperty("btnprint")>
		Private _btnprint As SimpleButton

		' Token: 0x0400006A RID: 106
		Private sqlconn As SqlConnection
	End Class
End Namespace
