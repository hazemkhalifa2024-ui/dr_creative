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
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Mask
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Views.Grid
Imports Dr.Creative.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200000D RID: 13
	<DesignerGenerated()>
	Public Partial Class QuickBookingForm
		Inherits XtraForm

		' Token: 0x06000094 RID: 148 RVA: 0x000238FC File Offset: 0x00021CFC
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.QuickBookingForm_Load
			QuickBookingForm.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.cbopatientView = New GridView()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000095 RID: 149 RVA: 0x0002394C File Offset: 0x00021D4C
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = QuickBookingForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = QuickBookingForm.__ENCList.Count = QuickBookingForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = QuickBookingForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = QuickBookingForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								QuickBookingForm.__ENCList(num) = QuickBookingForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					QuickBookingForm.__ENCList.RemoveRange(num, QuickBookingForm.__ENCList.Count - num)
					QuickBookingForm.__ENCList.Capacity = QuickBookingForm.__ENCList.Count
				End If
				QuickBookingForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000031 RID: 49
		' (get) Token: 0x06000098 RID: 152 RVA: 0x00024CC4 File Offset: 0x000230C4
		' (set) Token: 0x06000099 RID: 153 RVA: 0x00024CDC File Offset: 0x000230DC
		Friend Overridable Property btnAddPatient As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnAddPatient
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnAddPatient_Click
				Dim flag As Boolean = Me._btnAddPatient IsNot Nothing
				If flag Then
					RemoveHandler Me._btnAddPatient.Click, eventHandler
				End If
				Me._btnAddPatient = value
				flag = Me._btnAddPatient IsNot Nothing
				If flag Then
					AddHandler Me._btnAddPatient.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000032 RID: 50
		' (get) Token: 0x0600009A RID: 154 RVA: 0x00024D3C File Offset: 0x0002313C
		' (set) Token: 0x0600009B RID: 155 RVA: 0x00024D54 File Offset: 0x00023154
		Friend Overridable Property txtAppointmentDateTime As DateEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtAppointmentDateTime
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As DateEdit)
				Me._txtAppointmentDateTime = value
			End Set
		End Property

		' Token: 0x17000033 RID: 51
		' (get) Token: 0x0600009C RID: 156 RVA: 0x00024D60 File Offset: 0x00023160
		' (set) Token: 0x0600009D RID: 157 RVA: 0x00024D78 File Offset: 0x00023178
		Friend Overridable Property txtStatus As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtStatus
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtStatus = value
			End Set
		End Property

		' Token: 0x17000034 RID: 52
		' (get) Token: 0x0600009E RID: 158 RVA: 0x00024D84 File Offset: 0x00023184
		' (set) Token: 0x0600009F RID: 159 RVA: 0x00024D9C File Offset: 0x0002319C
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

		' Token: 0x17000035 RID: 53
		' (get) Token: 0x060000A0 RID: 160 RVA: 0x00024DA8 File Offset: 0x000231A8
		' (set) Token: 0x060000A1 RID: 161 RVA: 0x00024DC0 File Offset: 0x000231C0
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

		' Token: 0x17000036 RID: 54
		' (get) Token: 0x060000A2 RID: 162 RVA: 0x00024DCC File Offset: 0x000231CC
		' (set) Token: 0x060000A3 RID: 163 RVA: 0x00024DE4 File Offset: 0x000231E4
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

		' Token: 0x17000037 RID: 55
		' (get) Token: 0x060000A4 RID: 164 RVA: 0x00024DF0 File Offset: 0x000231F0
		' (set) Token: 0x060000A5 RID: 165 RVA: 0x00024E08 File Offset: 0x00023208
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

		' Token: 0x17000038 RID: 56
		' (get) Token: 0x060000A6 RID: 166 RVA: 0x00024E14 File Offset: 0x00023214
		' (set) Token: 0x060000A7 RID: 167 RVA: 0x00024E2C File Offset: 0x0002322C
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

		' Token: 0x17000039 RID: 57
		' (get) Token: 0x060000A8 RID: 168 RVA: 0x00024E38 File Offset: 0x00023238
		' (set) Token: 0x060000A9 RID: 169 RVA: 0x00024E50 File Offset: 0x00023250
		Friend Overridable Property LabelControl6 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl6
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl6 = value
			End Set
		End Property

		' Token: 0x1700003A RID: 58
		' (get) Token: 0x060000AA RID: 170 RVA: 0x00024E5C File Offset: 0x0002325C
		' (set) Token: 0x060000AB RID: 171 RVA: 0x00024E74 File Offset: 0x00023274
		Friend Overridable Property txtPatientID As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtPatientID
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtPatientID = value
			End Set
		End Property

		' Token: 0x1700003B RID: 59
		' (get) Token: 0x060000AC RID: 172 RVA: 0x00024E80 File Offset: 0x00023280
		' (set) Token: 0x060000AD RID: 173 RVA: 0x00024E98 File Offset: 0x00023298
		Friend Overridable Property txtAppointmentid As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtAppointmentid
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtAppointmentid = value
			End Set
		End Property

		' Token: 0x1700003C RID: 60
		' (get) Token: 0x060000AE RID: 174 RVA: 0x00024EA4 File Offset: 0x000232A4
		' (set) Token: 0x060000AF RID: 175 RVA: 0x00024EBC File Offset: 0x000232BC
		Friend Overridable Property txtNotes As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtNotes
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtNotes = value
			End Set
		End Property

		' Token: 0x1700003D RID: 61
		' (get) Token: 0x060000B0 RID: 176 RVA: 0x00024EC8 File Offset: 0x000232C8
		' (set) Token: 0x060000B1 RID: 177 RVA: 0x00024EE0 File Offset: 0x000232E0
		Friend Overridable Property cboPatient As SearchLookUpEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._cboPatient
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SearchLookUpEdit)
				Dim eventHandler As EventHandler = AddressOf Me.cbopatient_EditValueChanged
				Dim flag As Boolean = Me._cboPatient IsNot Nothing
				If flag Then
					RemoveHandler Me._cboPatient.EditValueChanged, eventHandler
				End If
				Me._cboPatient = value
				flag = Me._cboPatient IsNot Nothing
				If flag Then
					AddHandler Me._cboPatient.EditValueChanged, eventHandler
				End If
			End Set
		End Property

		' Token: 0x1700003E RID: 62
		' (get) Token: 0x060000B2 RID: 178 RVA: 0x00024F40 File Offset: 0x00023340
		' (set) Token: 0x060000B3 RID: 179 RVA: 0x00024F58 File Offset: 0x00023358
		Friend Overridable Property SearchLookUpEdit1View As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._SearchLookUpEdit1View
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Me._SearchLookUpEdit1View = value
			End Set
		End Property

		' Token: 0x1700003F RID: 63
		' (get) Token: 0x060000B4 RID: 180 RVA: 0x00024F64 File Offset: 0x00023364
		' (set) Token: 0x060000B5 RID: 181 RVA: 0x00024F7C File Offset: 0x0002337C
		Friend Overridable Property btnBookAppointment As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnBookAppointment
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnBookAppointment_Click_1
				Dim flag As Boolean = Me._btnBookAppointment IsNot Nothing
				If flag Then
					RemoveHandler Me._btnBookAppointment.Click, eventHandler
				End If
				Me._btnBookAppointment = value
				flag = Me._btnBookAppointment IsNot Nothing
				If flag Then
					AddHandler Me._btnBookAppointment.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000040 RID: 64
		' (get) Token: 0x060000B6 RID: 182 RVA: 0x00024FDC File Offset: 0x000233DC
		' (set) Token: 0x060000B7 RID: 183 RVA: 0x00024FF4 File Offset: 0x000233F4
		Friend Overridable Property txtBookingAmount As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtBookingAmount
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Dim eventHandler As EventHandler = AddressOf Me.txtBookingAmount_EditValueChanged
				Dim flag As Boolean = Me._txtBookingAmount IsNot Nothing
				If flag Then
					RemoveHandler Me._txtBookingAmount.Leave, eventHandler
				End If
				Me._txtBookingAmount = value
				flag = Me._txtBookingAmount IsNot Nothing
				If flag Then
					AddHandler Me._txtBookingAmount.Leave, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000041 RID: 65
		' (get) Token: 0x060000B8 RID: 184 RVA: 0x00025054 File Offset: 0x00023454
		' (set) Token: 0x060000B9 RID: 185 RVA: 0x0002506C File Offset: 0x0002346C
		Friend Overridable Property txtPaidAmount As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtPaidAmount
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Dim eventHandler As EventHandler = AddressOf Me.txtPaidAmount_EditValueChanged
				Dim flag As Boolean = Me._txtPaidAmount IsNot Nothing
				If flag Then
					RemoveHandler Me._txtPaidAmount.EditValueChanged, eventHandler
				End If
				Me._txtPaidAmount = value
				flag = Me._txtPaidAmount IsNot Nothing
				If flag Then
					AddHandler Me._txtPaidAmount.EditValueChanged, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000042 RID: 66
		' (get) Token: 0x060000BA RID: 186 RVA: 0x000250CC File Offset: 0x000234CC
		' (set) Token: 0x060000BB RID: 187 RVA: 0x000250E4 File Offset: 0x000234E4
		Friend Overridable Property txtoutstand As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtoutstand
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtoutstand = value
			End Set
		End Property

		' Token: 0x17000043 RID: 67
		' (get) Token: 0x060000BC RID: 188 RVA: 0x000250F0 File Offset: 0x000234F0
		' (set) Token: 0x060000BD RID: 189 RVA: 0x00025108 File Offset: 0x00023508
		Friend Overridable Property LabelControl7 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl7
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl7 = value
			End Set
		End Property

		' Token: 0x17000044 RID: 68
		' (get) Token: 0x060000BE RID: 190 RVA: 0x00025114 File Offset: 0x00023514
		' (set) Token: 0x060000BF RID: 191 RVA: 0x0002512C File Offset: 0x0002352C
		Friend Overridable Property LabelControl8 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl8
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl8 = value
			End Set
		End Property

		' Token: 0x17000045 RID: 69
		' (get) Token: 0x060000C0 RID: 192 RVA: 0x00025138 File Offset: 0x00023538
		' (set) Token: 0x060000C1 RID: 193 RVA: 0x00025150 File Offset: 0x00023550
		Friend Overridable Property LabelControl9 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl9
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl9 = value
			End Set
		End Property

		' Token: 0x060000C2 RID: 194 RVA: 0x0002515C File Offset: 0x0002355C
		Private Sub QuickBookingForm_Load(sender As Object, e As EventArgs)
			Me.LoadPatients()
			Me.GenerateAppointmentID()
			Me.txtAppointmentDateTime.Properties.Mask.MaskType = MaskType.DateTime
			Me.txtAppointmentDateTime.Properties.Mask.EditMask = "dd/MM/yyyy HH:mm"
			Me.txtAppointmentDateTime.Properties.Mask.UseMaskAsDisplayFormat = True
			Me.txtAppointmentDateTime.Properties.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm"
			Me.txtAppointmentDateTime.Properties.DisplayFormat.FormatType = FormatType.DateTime
			Me.txtAppointmentDateTime.Properties.EditFormat.FormatString = "dd/MM/yyyy HH:mm"
			Me.txtAppointmentDateTime.Properties.EditFormat.FormatType = FormatType.DateTime
			Me.txtAppointmentDateTime.EditValue = DateTime.Now
		End Sub

		' Token: 0x060000C3 RID: 195 RVA: 0x0002523C File Offset: 0x0002363C
		Private Sub LoadPatients()
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim query As String = "SELECT ID, FullName, PhoneNumber, (CAST(ID AS NVARCHAR) + ' - ' + FullName + ' - ' + PhoneNumber) AS DisplayName FROM Patients"
				Dim adapter As SqlDataAdapter = New SqlDataAdapter(query, Me.sqlconn)
				Dim dt As DataTable = New DataTable()
				adapter.Fill(dt)
				Me.cboPatient.Properties.PopupView = Me.cbopatientView
				Dim properties As RepositoryItemSearchLookUpEdit = Me.cboPatient.Properties
				properties.DataSource = dt
				properties.DisplayMember = "DisplayName"
				properties.ValueMember = "ID"
				properties.NullText = "اختر مريض..."
				Dim gridView As GridView = Me.cbopatientView
				gridView.Columns.Clear()
				gridView.Columns.AddVisible("ID", "الكود")
				gridView.Columns.AddVisible("FullName", "الاسم")
				gridView.Columns.AddVisible("PhoneNumber", "الموبايل")
				gridView.OptionsView.ShowGroupPanel = False
			Catch ex As Exception
				MessageBox.Show("حدث خطأ أثناء جلب بيانات المرضى: " + ex.Message)
			Finally
				Me.sqlconn.Close()
			End Try
		End Sub

		' Token: 0x060000C4 RID: 196 RVA: 0x000253BC File Offset: 0x000237BC
		Private Sub cbopatient_EditValueChanged(sender As Object, e As EventArgs)
			Dim flag As Boolean = Me.cboPatient.EditValue IsNot Nothing
			If flag Then
				Dim selectedRow As DataRowView = TryCast(Me.cboPatient.GetSelectedDataRow(), DataRowView)
				flag = selectedRow IsNot Nothing
				If flag Then
					Me.txtPatientID.Text = selectedRow("ID").ToString()
				End If
			End If
		End Sub

		' Token: 0x060000C5 RID: 197 RVA: 0x0002541C File Offset: 0x0002381C
		Private Sub GenerateAppointmentID()
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim query As String = "SELECT ISNULL(MAX(Appointmentid), 0) + 1 FROM Appointments"
				Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
				Dim newID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmd.ExecuteScalar()))
				Me.txtAppointmentid.Text = newID.ToString()
			Catch ex As Exception
				Clipboard.SetText(ex.ToString())
				MessageBox.Show("حدث خطأ أثناء توليد رقم الحجز: " + ex.Message)
			Finally
				Me.sqlconn.Close()
			End Try
		End Sub

		' Token: 0x060000C6 RID: 198 RVA: 0x000254E4 File Offset: 0x000238E4
		Private Sub btnBookAppointment_Click_1(sender As Object, e As EventArgs)
			Dim flag As Boolean = Operators.CompareString(Me.cboPatient.Text, "", False) = 0
			If flag Then
				Interaction.MsgBox("من فضلك أدخل جميع البيانات المطلوبة", MsgBoxStyle.OkOnly, "تحذير")
			Else
				Dim appointmentDate As DateTime
				flag = Not DateTime.TryParse(Me.txtAppointmentDateTime.EditValue.ToString(), appointmentDate)
				Dim flag2 As Boolean
				If flag Then
					flag2 = Not DateTime.TryParse(Me.txtAppointmentDateTime.Text, appointmentDate)
					If flag2 Then
						Interaction.MsgBox("تاريخ الموعد غير صحيح. يرجى إدخال التاريخ والوقت معاً", MsgBoxStyle.Exclamation, "خطأ")
						Me.txtAppointmentDateTime.Focus()
						Return
					End If
				End If
				flag2 = appointmentDate.TimeOfDay = TimeSpan.Zero
				If flag2 Then
					appointmentDate = appointmentDate.Add(DateTime.Now.TimeOfDay)
				End If
				Try
					flag2 = Me.sqlconn.State = ConnectionState.Closed
					If flag2 Then
						Me.sqlconn.Open()
					End If
					Dim checkQuery As String = "SELECT COUNT(*) FROM Appointments WHERE DATEDIFF(minute, AppointmentDateTime, @AppointmentDateTime) = 0"
					Dim checkCmd As SqlCommand = New SqlCommand(checkQuery, Me.sqlconn)
					Try
						checkCmd.Parameters.Add("@AppointmentDateTime", SqlDbType.DateTime).Value = appointmentDate
						Dim count As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(checkCmd.ExecuteScalar()))
						flag2 = count > 0
						If flag2 Then
							flag = MessageBox.Show("يوجد حجز آخر في نفس الوقت. هل تريد المتابعة؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No
							If flag Then
								Return
							End If
						End If
					Finally
						flag2 = checkCmd IsNot Nothing
						If flag2 Then
							CType(checkCmd, IDisposable).Dispose()
						End If
					End Try
					Dim bookingAmount As Decimal = If(String.IsNullOrEmpty(Me.txtBookingAmount.Text), 0D, Decimal.Parse(Me.txtBookingAmount.Text))
					Dim paidAmount As Decimal = If(String.IsNullOrEmpty(Me.txtPaidAmount.Text), 0D, Decimal.Parse(Me.txtPaidAmount.Text))
					Dim outstandingAmount As Decimal = Decimal.Subtract(bookingAmount, paidAmount)
					Dim InsertQuery As String = "INSERT INTO Appointments (Appointmentid, PatientName, PatientID, AppointmentDateTime, Status, Notes, BookingAmount, PaidAmount) VALUES (@Appointmentid, @PatientName, @PatientID, @AppointmentDateTime, @Status, @Notes, @BookingAmount, @PaidAmount)"
					Dim comm As SqlCommand = New SqlCommand(InsertQuery, Me.sqlconn)
					Try
						comm.Parameters.Add("@Appointmentid", SqlDbType.Int).Value = Convert.ToInt32(Me.txtAppointmentid.Text)
						comm.Parameters.Add("@PatientID", SqlDbType.NVarChar).Value = Me.txtPatientID.Text
						comm.Parameters.Add("@AppointmentDateTime", SqlDbType.DateTime).Value = appointmentDate
						comm.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Me.txtStatus.Text
						comm.Parameters.Add("@Notes", SqlDbType.NVarChar).Value = Me.txtNotes.Text
						comm.Parameters.Add("@BookingAmount", SqlDbType.[Decimal]).Value = bookingAmount
						comm.Parameters.Add("@PaidAmount", SqlDbType.[Decimal]).Value = paidAmount
						Dim selectedRow As DataRowView = TryCast(Me.cboPatient.GetSelectedDataRow(), DataRowView)
						flag2 = selectedRow IsNot Nothing
						If flag2 Then
							comm.Parameters.Add("@PatientName", SqlDbType.NVarChar).Value = selectedRow("FullName").ToString()
						Else
							comm.Parameters.Add("@PatientName", SqlDbType.NVarChar).Value = Me.cboPatient.Text
						End If
						comm.ExecuteNonQuery()
						Dim insertPaymentQuery As String = "INSERT INTO AppointmentPayments (AppointmentID, Amount, Notes, PaymentDate) VALUES (@AppointmentID, @Amount, @Notes, @PaymentDate)"
						Dim paymentCmd As SqlCommand = New SqlCommand(insertPaymentQuery, Me.sqlconn)
						Try
							paymentCmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = Convert.ToInt32(Me.txtAppointmentid.Text)
							paymentCmd.Parameters.Add("@Amount", SqlDbType.[Decimal]).Value = paidAmount
							paymentCmd.Parameters.Add("@Notes", SqlDbType.NVarChar).Value = "دفعة عند الحجز"
							paymentCmd.Parameters.Add("@PaymentDate", SqlDbType.DateTime).Value = appointmentDate
							paymentCmd.ExecuteNonQuery()
						Finally
							flag2 = paymentCmd IsNot Nothing
							If flag2 Then
								CType(paymentCmd, IDisposable).Dispose()
							End If
						End Try
						Interaction.MsgBox("تم إضافة السجل بنجاح", MsgBoxStyle.OkOnly, "نجاح")
					Finally
						flag2 = comm IsNot Nothing
						If flag2 Then
							CType(comm, IDisposable).Dispose()
						End If
					End Try
					Me.GenerateAppointmentID()
				Catch ex As Exception
					Clipboard.SetText(ex.ToString())
					Interaction.MsgBox("حدث خطأ: " + ex.Message, MsgBoxStyle.OkOnly, "خطأ")
				Finally
					flag2 = Me.sqlconn.State = ConnectionState.Open
					If flag2 Then
						Me.sqlconn.Close()
					End If
				End Try
				Me.txtPatientID.Text = ""
				Me.txtNotes.Text = ""
				Me.txtStatus.Text = ""
				Me.cboPatient.Text = "اختر مريض .."
				Me.txtPatientID.Focus()
				Me.txtBookingAmount.Text = ""
				Me.txtPaidAmount.Text = ""
				Me.txtoutstand.Text = ""
			End If
		End Sub

		' Token: 0x060000C7 RID: 199 RVA: 0x00025AA4 File Offset: 0x00023EA4
		Private Sub btnAddPatient_Click(sender As Object, e As EventArgs)
			MyProject.Forms.AddPatientForm.Show()
		End Sub

		' Token: 0x060000C8 RID: 200 RVA: 0x00025AB8 File Offset: 0x00023EB8
		Private Sub txtPaidAmount_EditValueChanged(sender As Object, e As EventArgs)
			Try
				Dim bookingAmount As Decimal = If(String.IsNullOrEmpty(Me.txtBookingAmount.Text), 0D, Decimal.Parse(Me.txtBookingAmount.Text))
				Dim paidAmount As Decimal = If(String.IsNullOrEmpty(Me.txtPaidAmount.Text), 0D, Decimal.Parse(Me.txtPaidAmount.Text))
				Dim outstandingAmount As Decimal = Decimal.Subtract(bookingAmount, paidAmount)
				Me.txtoutstand.Text = outstandingAmount.ToString("N2")
			Catch ex As Exception
				Me.txtoutstand.Text = "0.00"
				Interaction.MsgBox("خطأ في حساب المبلغ المتبقي: " + ex.Message, MsgBoxStyle.Exclamation, "خطأ")
			End Try
		End Sub

		' Token: 0x060000C9 RID: 201 RVA: 0x00025B8C File Offset: 0x00023F8C
		Private Sub txtBookingAmount_EditValueChanged(sender As Object, e As EventArgs)
			Me.txtPaidAmount.Text = Me.txtBookingAmount.Text
		End Sub

		' Token: 0x04000037 RID: 55
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000039 RID: 57
		<AccessedThroughProperty("btnAddPatient")>
		Private _btnAddPatient As SimpleButton

		' Token: 0x0400003A RID: 58
		<AccessedThroughProperty("txtAppointmentDateTime")>
		Private _txtAppointmentDateTime As DateEdit

		' Token: 0x0400003B RID: 59
		<AccessedThroughProperty("txtStatus")>
		Private _txtStatus As TextEdit

		' Token: 0x0400003C RID: 60
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x0400003D RID: 61
		<AccessedThroughProperty("LabelControl2")>
		Private _LabelControl2 As LabelControl

		' Token: 0x0400003E RID: 62
		<AccessedThroughProperty("LabelControl3")>
		Private _LabelControl3 As LabelControl

		' Token: 0x0400003F RID: 63
		<AccessedThroughProperty("LabelControl4")>
		Private _LabelControl4 As LabelControl

		' Token: 0x04000040 RID: 64
		<AccessedThroughProperty("LabelControl5")>
		Private _LabelControl5 As LabelControl

		' Token: 0x04000041 RID: 65
		<AccessedThroughProperty("LabelControl6")>
		Private _LabelControl6 As LabelControl

		' Token: 0x04000042 RID: 66
		<AccessedThroughProperty("txtPatientID")>
		Private _txtPatientID As TextEdit

		' Token: 0x04000043 RID: 67
		<AccessedThroughProperty("txtAppointmentid")>
		Private _txtAppointmentid As TextEdit

		' Token: 0x04000044 RID: 68
		<AccessedThroughProperty("txtNotes")>
		Private _txtNotes As TextEdit

		' Token: 0x04000045 RID: 69
		<AccessedThroughProperty("cboPatient")>
		Private _cboPatient As SearchLookUpEdit

		' Token: 0x04000046 RID: 70
		<AccessedThroughProperty("SearchLookUpEdit1View")>
		Private _SearchLookUpEdit1View As GridView

		' Token: 0x04000047 RID: 71
		<AccessedThroughProperty("btnBookAppointment")>
		Private _btnBookAppointment As SimpleButton

		' Token: 0x04000048 RID: 72
		<AccessedThroughProperty("txtBookingAmount")>
		Private _txtBookingAmount As TextEdit

		' Token: 0x04000049 RID: 73
		<AccessedThroughProperty("txtPaidAmount")>
		Private _txtPaidAmount As TextEdit

		' Token: 0x0400004A RID: 74
		<AccessedThroughProperty("txtoutstand")>
		Private _txtoutstand As TextEdit

		' Token: 0x0400004B RID: 75
		<AccessedThroughProperty("LabelControl7")>
		Private _LabelControl7 As LabelControl

		' Token: 0x0400004C RID: 76
		<AccessedThroughProperty("LabelControl8")>
		Private _LabelControl8 As LabelControl

		' Token: 0x0400004D RID: 77
		<AccessedThroughProperty("LabelControl9")>
		Private _LabelControl9 As LabelControl

		' Token: 0x0400004E RID: 78
		Private sqlconn As SqlConnection

		' Token: 0x0400004F RID: 79
		Private cbopatientView As GridView
	End Class
End Namespace
