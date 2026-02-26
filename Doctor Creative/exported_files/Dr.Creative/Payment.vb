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
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200001E RID: 30
	<DesignerGenerated()>
	Public Partial Class Payment
		Inherits XtraForm

		' Token: 0x060002B3 RID: 691 RVA: 0x00035A20 File Offset: 0x00033E20
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.Payment_Load
			Payment.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.InitializeComponent()
		End Sub

		' Token: 0x060002B4 RID: 692 RVA: 0x00035A58 File Offset: 0x00033E58
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = Payment.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = Payment.__ENCList.Count = Payment.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = Payment.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = Payment.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								Payment.__ENCList(num) = Payment.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					Payment.__ENCList.RemoveRange(num, Payment.__ENCList.Count - num)
					Payment.__ENCList.Capacity = Payment.__ENCList.Count
				End If
				Payment.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x170000EA RID: 234
		' (get) Token: 0x060002B7 RID: 695 RVA: 0x00036960 File Offset: 0x00034D60
		' (set) Token: 0x060002B8 RID: 696 RVA: 0x00036978 File Offset: 0x00034D78
		Friend Overridable Property txtname As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtname
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtname = value
			End Set
		End Property

		' Token: 0x170000EB RID: 235
		' (get) Token: 0x060002B9 RID: 697 RVA: 0x00036984 File Offset: 0x00034D84
		' (set) Token: 0x060002BA RID: 698 RVA: 0x0003699C File Offset: 0x00034D9C
		Friend Overridable Property txtamount As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtamount
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtamount = value
			End Set
		End Property

		' Token: 0x170000EC RID: 236
		' (get) Token: 0x060002BB RID: 699 RVA: 0x000369A8 File Offset: 0x00034DA8
		' (set) Token: 0x060002BC RID: 700 RVA: 0x000369C0 File Offset: 0x00034DC0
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

		' Token: 0x170000ED RID: 237
		' (get) Token: 0x060002BD RID: 701 RVA: 0x000369CC File Offset: 0x00034DCC
		' (set) Token: 0x060002BE RID: 702 RVA: 0x000369E4 File Offset: 0x00034DE4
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

		' Token: 0x170000EE RID: 238
		' (get) Token: 0x060002BF RID: 703 RVA: 0x000369F0 File Offset: 0x00034DF0
		' (set) Token: 0x060002C0 RID: 704 RVA: 0x00036A08 File Offset: 0x00034E08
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

		' Token: 0x170000EF RID: 239
		' (get) Token: 0x060002C1 RID: 705 RVA: 0x00036A14 File Offset: 0x00034E14
		' (set) Token: 0x060002C2 RID: 706 RVA: 0x00036A2C File Offset: 0x00034E2C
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

		' Token: 0x170000F0 RID: 240
		' (get) Token: 0x060002C3 RID: 707 RVA: 0x00036A38 File Offset: 0x00034E38
		' (set) Token: 0x060002C4 RID: 708 RVA: 0x00036A50 File Offset: 0x00034E50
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

		' Token: 0x170000F1 RID: 241
		' (get) Token: 0x060002C5 RID: 709 RVA: 0x00036A5C File Offset: 0x00034E5C
		' (set) Token: 0x060002C6 RID: 710 RVA: 0x00036A74 File Offset: 0x00034E74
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

		' Token: 0x170000F2 RID: 242
		' (get) Token: 0x060002C7 RID: 711 RVA: 0x00036A80 File Offset: 0x00034E80
		' (set) Token: 0x060002C8 RID: 712 RVA: 0x00036A98 File Offset: 0x00034E98
		Friend Overridable Property txtoldpaid As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtoldpaid
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtoldpaid = value
			End Set
		End Property

		' Token: 0x170000F3 RID: 243
		' (get) Token: 0x060002C9 RID: 713 RVA: 0x00036AA4 File Offset: 0x00034EA4
		' (set) Token: 0x060002CA RID: 714 RVA: 0x00036ABC File Offset: 0x00034EBC
		Friend Overridable Property txtpaid As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtpaid
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Dim eventHandler As EventHandler = AddressOf Me.txtPaid_EditValueChanged
				Dim flag As Boolean = Me._txtpaid IsNot Nothing
				If flag Then
					RemoveHandler Me._txtpaid.EditValueChanged, eventHandler
				End If
				Me._txtpaid = value
				flag = Me._txtpaid IsNot Nothing
				If flag Then
					AddHandler Me._txtpaid.EditValueChanged, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000F4 RID: 244
		' (get) Token: 0x060002CB RID: 715 RVA: 0x00036B1C File Offset: 0x00034F1C
		' (set) Token: 0x060002CC RID: 716 RVA: 0x00036B34 File Offset: 0x00034F34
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

		' Token: 0x170000F5 RID: 245
		' (get) Token: 0x060002CD RID: 717 RVA: 0x00036B40 File Offset: 0x00034F40
		' (set) Token: 0x060002CE RID: 718 RVA: 0x00036B58 File Offset: 0x00034F58
		Friend Overridable Property SimpleButton1 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnSave_Click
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

		' Token: 0x170000F6 RID: 246
		' (get) Token: 0x060002CF RID: 719 RVA: 0x00036BB8 File Offset: 0x00034FB8
		' (set) Token: 0x060002D0 RID: 720 RVA: 0x00036BD0 File Offset: 0x00034FD0
		Friend Overridable Property txtdate As DateEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtdate
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As DateEdit)
				Me._txtdate = value
			End Set
		End Property

		' Token: 0x170000F7 RID: 247
		' (get) Token: 0x060002D1 RID: 721 RVA: 0x00036BDC File Offset: 0x00034FDC
		' (set) Token: 0x060002D2 RID: 722 RVA: 0x00036BF4 File Offset: 0x00034FF4
		Friend Overridable Property cmbAppointments As LookUpEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._cmbAppointments
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LookUpEdit)
				Dim eventHandler As EventHandler = AddressOf Me.cmbAppointments_EditValueChanged
				Dim flag As Boolean = Me._cmbAppointments IsNot Nothing
				If flag Then
					RemoveHandler Me._cmbAppointments.EditValueChanged, eventHandler
				End If
				Me._cmbAppointments = value
				flag = Me._cmbAppointments IsNot Nothing
				If flag Then
					AddHandler Me._cmbAppointments.EditValueChanged, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000F8 RID: 248
		' (get) Token: 0x060002D3 RID: 723 RVA: 0x00036C54 File Offset: 0x00035054
		' (set) Token: 0x060002D4 RID: 724 RVA: 0x00036C6C File Offset: 0x0003506C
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

		' Token: 0x170000F9 RID: 249
		' (get) Token: 0x060002D5 RID: 725 RVA: 0x00036C78 File Offset: 0x00035078
		' (set) Token: 0x060002D6 RID: 726 RVA: 0x00036C90 File Offset: 0x00035090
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

		' Token: 0x170000FA RID: 250
		' (get) Token: 0x060002D7 RID: 727 RVA: 0x00036C9C File Offset: 0x0003509C
		' (set) Token: 0x060002D8 RID: 728 RVA: 0x00036CB4 File Offset: 0x000350B4
		Friend Overridable Property txtnotes As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtnotes
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtnotes = value
			End Set
		End Property

		' Token: 0x060002D9 RID: 729 RVA: 0x00036CC0 File Offset: 0x000350C0
		Private Sub Payment_Load(sender As Object, e As EventArgs)
			Me.txtoldpaid.[ReadOnly] = True
			Me.txtamount.[ReadOnly] = True
			Me.txtoutstand.[ReadOnly] = True
			Me.LoadAppointmentsCombo()
			Me.txtdate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
		End Sub

		' Token: 0x060002DA RID: 730 RVA: 0x00036D1C File Offset: 0x0003511C
		Private Sub LoadAppointmentsCombo()
			Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Me.dtAppointments = New DataTable()
				Dim query As String = "SELECT AppointmentID, PatientName, AppointmentDateTime, paidamount, BookingAmount FROM Appointments WHERE paidamount <> BookingAmount ORDER BY AppointmentID"
				Dim da As SqlDataAdapter = New SqlDataAdapter(query, sqlconn)
				da.Fill(Me.dtAppointments)
				Me.cmbAppointments.Properties.DataSource = Me.dtAppointments
				Me.cmbAppointments.Properties.DisplayMember = "AppointmentID"
				Me.cmbAppointments.Properties.ValueMember = "AppointmentID"
				Me.cmbAppointments.Properties.NullText = "اختر رقم الحجز أو اكتب للبحث..."
				Me.cmbAppointments.Properties.TextEditStyle = TextEditStyles.Standard
				Me.cmbAppointments.Properties.SearchMode = SearchMode.AutoComplete
				Me.cmbAppointments.Properties.Columns.Clear()
				Me.cmbAppointments.Properties.Columns.Add(New LookUpColumnInfo("AppointmentID", "رقم الحجز"))
				Me.cmbAppointments.Properties.Columns.Add(New LookUpColumnInfo("PatientName", "اسم المريض"))
				Me.cmbAppointments.Properties.Columns.Add(New LookUpColumnInfo("AppointmentDateTime", "تاريخ الحجز"))
			Finally
				Dim flag As Boolean = sqlconn IsNot Nothing
				If flag Then
					CType(sqlconn, IDisposable).Dispose()
				End If
			End Try
		End Sub

		' Token: 0x060002DB RID: 731 RVA: 0x00036E90 File Offset: 0x00035290
		Private Sub cmbAppointments_EditValueChanged(sender As Object, e As EventArgs)
			Dim flag As Boolean = Me.dtAppointments Is Nothing
			If flag Then
				Me.ClearFields()
			Else
				Dim selectedID As Object = RuntimeHelpers.GetObjectValue(Me.cmbAppointments.EditValue)
				flag = selectedID Is Nothing OrElse String.IsNullOrEmpty(selectedID.ToString())
				If flag Then
					Me.ClearFields()
				Else
					Dim filterExpression As String = "AppointmentID = " + selectedID.ToString()
					Dim rows As DataRow() = Me.dtAppointments.[Select](filterExpression)
					flag = rows.Length > 0
					If flag Then
						Dim row As DataRow = rows(0)
						Me.txtoldpaid.Text = row("paidamount").ToString()
						Me.txtamount.Text = row("BookingAmount").ToString()
						Me.txtpaid.Text = Decimal.Subtract(Decimal.Parse(Me.txtamount.Text), Decimal.Parse(Me.txtoldpaid.Text)).ToString()
						Me.txtname.Text = row("PatientName").ToString()
					Else
						Me.ClearFields()
					End If
				End If
			End If
		End Sub

		' Token: 0x060002DC RID: 732 RVA: 0x00036FC0 File Offset: 0x000353C0
		Private Sub ClearFields()
			Me.cmbAppointments.Text = ""
			Me.txtoldpaid.Text = ""
			Me.txtamount.Text = ""
			Me.txtpaid.Text = ""
			Me.txtoutstand.Text = ""
			Me.txtname.Text = ""
			Me.txtnotes.Text = ""
		End Sub

		' Token: 0x060002DD RID: 733 RVA: 0x00037048 File Offset: 0x00035448
		Private Sub txtPaid_EditValueChanged(sender As Object, e As EventArgs)
			Dim amount As Decimal = 0D
			Dim oldPaid As Decimal = 0D
			Dim paid As Decimal = 0D
			Dim username As String = MyProject.Forms.Form1.lblusername.Text
			Decimal.TryParse(Me.txtamount.Text, amount)
			Decimal.TryParse(Me.txtoldpaid.Text, oldPaid)
			Decimal.TryParse(Me.txtpaid.Text, paid)
			Me.txtoutstand.Text = Decimal.Subtract(amount, Decimal.Add(oldPaid, paid)).ToString()
		End Sub

		' Token: 0x060002DE RID: 734 RVA: 0x000370E0 File Offset: 0x000354E0
		Private Sub btnSave_Click(sender As Object, e As EventArgs)
			Dim flag As Boolean = Me.cmbAppointments.EditValue Is Nothing
			If flag Then
				MessageBox.Show("الرجاء اختيار رقم الحجز.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
			Else
				Dim appointmentID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.cmbAppointments.EditValue))
				Dim username As String = MyProject.Forms.Form1.lblusername.Text
				Dim oldPaid As Decimal
				Dim paidNew As Decimal
				flag = Not Decimal.TryParse(Me.txtoldpaid.Text, oldPaid) OrElse Not Decimal.TryParse(Me.txtpaid.Text, paidNew)
				If flag Then
					MessageBox.Show("تأكد من صحة المبالغ المدخلة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				Else
					Dim paidAmount As Decimal = Decimal.Add(oldPaid, paidNew)
					Dim conn As SqlConnection = DatabaseHelper.GetConnection()
					Try
						conn.Open()
						Dim transaction As SqlTransaction = conn.BeginTransaction()
						Try
							Dim updateCmd As SqlCommand = New SqlCommand("UPDATE Appointments SET paidamount = @paidamount WHERE AppointmentID = @id", conn, transaction)
							updateCmd.Parameters.AddWithValue("@paidamount", paidAmount)
							updateCmd.Parameters.AddWithValue("@id", appointmentID)
							updateCmd.ExecuteNonQuery()
							Dim insertCmd As SqlCommand = New SqlCommand("INSERT INTO AppointmentPayments (AppointmentID, Amount, PaymentDate,UserName) VALUES (@id, @paid, @date, @UserName)", conn, transaction)
							insertCmd.Parameters.AddWithValue("@id", appointmentID)
							insertCmd.Parameters.AddWithValue("@paid", paidNew)
							insertCmd.Parameters.AddWithValue("@date", DateTime.Now)
							insertCmd.Parameters.AddWithValue("@UserName", username)
							insertCmd.ExecuteNonQuery()
							transaction.Commit()
							MessageBox.Show("تم حفظ الدفع بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
							Me.LoadAppointmentsCombo()
							Me.ClearFields()
							Me.txtdate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
						Catch ex As Exception
							transaction.Rollback()
							MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
						End Try
					Finally
						flag = conn IsNot Nothing
						If flag Then
							CType(conn, IDisposable).Dispose()
						End If
					End Try
				End If
			End If
		End Sub

		' Token: 0x0400011A RID: 282
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x0400011C RID: 284
		<AccessedThroughProperty("txtname")>
		Private _txtname As TextEdit

		' Token: 0x0400011D RID: 285
		<AccessedThroughProperty("txtamount")>
		Private _txtamount As TextEdit

		' Token: 0x0400011E RID: 286
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x0400011F RID: 287
		<AccessedThroughProperty("LabelControl2")>
		Private _LabelControl2 As LabelControl

		' Token: 0x04000120 RID: 288
		<AccessedThroughProperty("LabelControl4")>
		Private _LabelControl4 As LabelControl

		' Token: 0x04000121 RID: 289
		<AccessedThroughProperty("LabelControl5")>
		Private _LabelControl5 As LabelControl

		' Token: 0x04000122 RID: 290
		<AccessedThroughProperty("LabelControl6")>
		Private _LabelControl6 As LabelControl

		' Token: 0x04000123 RID: 291
		<AccessedThroughProperty("LabelControl7")>
		Private _LabelControl7 As LabelControl

		' Token: 0x04000124 RID: 292
		<AccessedThroughProperty("txtoldpaid")>
		Private _txtoldpaid As TextEdit

		' Token: 0x04000125 RID: 293
		<AccessedThroughProperty("txtpaid")>
		Private _txtpaid As TextEdit

		' Token: 0x04000126 RID: 294
		<AccessedThroughProperty("txtoutstand")>
		Private _txtoutstand As TextEdit

		' Token: 0x04000127 RID: 295
		<AccessedThroughProperty("SimpleButton1")>
		Private _SimpleButton1 As SimpleButton

		' Token: 0x04000128 RID: 296
		<AccessedThroughProperty("txtdate")>
		Private _txtdate As DateEdit

		' Token: 0x04000129 RID: 297
		<AccessedThroughProperty("cmbAppointments")>
		Private _cmbAppointments As LookUpEdit

		' Token: 0x0400012A RID: 298
		<AccessedThroughProperty("LabelControl8")>
		Private _LabelControl8 As LabelControl

		' Token: 0x0400012B RID: 299
		<AccessedThroughProperty("LabelControl9")>
		Private _LabelControl9 As LabelControl

		' Token: 0x0400012C RID: 300
		<AccessedThroughProperty("txtnotes")>
		Private _txtnotes As TextEdit

		' Token: 0x0400012D RID: 301
		Private sqlconn As SqlConnection

		' Token: 0x0400012E RID: 302
		Private dtAppointments As DataTable
	End Class
End Namespace
