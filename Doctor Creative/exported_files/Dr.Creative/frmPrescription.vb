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
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000012 RID: 18
	<DesignerGenerated()>
	Friend Partial Class frmPrescription
		Inherits XtraForm

		' Token: 0x06000134 RID: 308 RVA: 0x00028D18 File Offset: 0x00027118
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.frmPrescription_Load
			frmPrescription.__ENCAddToList(Me)
			Me.dtPrescriptionItems = New DataTable()
			Me.riDrugLookup = New RepositoryItemSearchLookUpEdit()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000135 RID: 309 RVA: 0x00028D68 File Offset: 0x00027168
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = frmPrescription.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = frmPrescription.__ENCList.Count = frmPrescription.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = frmPrescription.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = frmPrescription.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								frmPrescription.__ENCList(num) = frmPrescription.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					frmPrescription.__ENCList.RemoveRange(num, frmPrescription.__ENCList.Count - num)
					frmPrescription.__ENCList.Capacity = frmPrescription.__ENCList.Count
				End If
				frmPrescription.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000068 RID: 104
		' (get) Token: 0x06000138 RID: 312 RVA: 0x000298C0 File Offset: 0x00027CC0
		' (set) Token: 0x06000139 RID: 313 RVA: 0x000298D8 File Offset: 0x00027CD8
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

		' Token: 0x17000069 RID: 105
		' (get) Token: 0x0600013A RID: 314 RVA: 0x000298E4 File Offset: 0x00027CE4
		' (set) Token: 0x0600013B RID: 315 RVA: 0x000298FC File Offset: 0x00027CFC
		Friend Overridable Property dtPrescriptionDate As DateEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._dtPrescriptionDate
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As DateEdit)
				Me._dtPrescriptionDate = value
			End Set
		End Property

		' Token: 0x1700006A RID: 106
		' (get) Token: 0x0600013C RID: 316 RVA: 0x00029908 File Offset: 0x00027D08
		' (set) Token: 0x0600013D RID: 317 RVA: 0x00029920 File Offset: 0x00027D20
		Friend Overridable Property gcPrescription As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._gcPrescription
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._gcPrescription = value
			End Set
		End Property

		' Token: 0x1700006B RID: 107
		' (get) Token: 0x0600013E RID: 318 RVA: 0x0002992C File Offset: 0x00027D2C
		' (set) Token: 0x0600013F RID: 319 RVA: 0x00029944 File Offset: 0x00027D44
		Friend Overridable Property gvPrescription As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._gvPrescription
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Me._gvPrescription = value
			End Set
		End Property

		' Token: 0x1700006C RID: 108
		' (get) Token: 0x06000140 RID: 320 RVA: 0x00029950 File Offset: 0x00027D50
		' (set) Token: 0x06000141 RID: 321 RVA: 0x00029968 File Offset: 0x00027D68
		Friend Overridable Property btnSavePrescription As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnSavePrescription
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnSavePrescription_Click
				Dim flag As Boolean = Me._btnSavePrescription IsNot Nothing
				If flag Then
					RemoveHandler Me._btnSavePrescription.Click, eventHandler
				End If
				Me._btnSavePrescription = value
				flag = Me._btnSavePrescription IsNot Nothing
				If flag Then
					AddHandler Me._btnSavePrescription.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x1700006D RID: 109
		' (get) Token: 0x06000142 RID: 322 RVA: 0x000299C8 File Offset: 0x00027DC8
		' (set) Token: 0x06000143 RID: 323 RVA: 0x000299E0 File Offset: 0x00027DE0
		Friend Overridable Property btnPrintPrescription As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnPrintPrescription
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnPrintPrescription_Click
				Dim flag As Boolean = Me._btnPrintPrescription IsNot Nothing
				If flag Then
					RemoveHandler Me._btnPrintPrescription.Click, eventHandler
				End If
				Me._btnPrintPrescription = value
				flag = Me._btnPrintPrescription IsNot Nothing
				If flag Then
					AddHandler Me._btnPrintPrescription.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x1700006E RID: 110
		' (get) Token: 0x06000144 RID: 324 RVA: 0x00029A40 File Offset: 0x00027E40
		' (set) Token: 0x06000145 RID: 325 RVA: 0x00029A58 File Offset: 0x00027E58
		Friend Overridable Property luePatient As LookUpEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._luePatient
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LookUpEdit)
				Me._luePatient = value
			End Set
		End Property

		' Token: 0x1700006F RID: 111
		' (get) Token: 0x06000146 RID: 326 RVA: 0x00029A64 File Offset: 0x00027E64
		' (set) Token: 0x06000147 RID: 327 RVA: 0x00029A7C File Offset: 0x00027E7C
		Friend Overridable Property txtPrescriptionCode As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtPrescriptionCode
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtPrescriptionCode = value
			End Set
		End Property

		' Token: 0x17000070 RID: 112
		' (get) Token: 0x06000148 RID: 328 RVA: 0x00029A88 File Offset: 0x00027E88
		' (set) Token: 0x06000149 RID: 329 RVA: 0x00029AA0 File Offset: 0x00027EA0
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

		' Token: 0x17000071 RID: 113
		' (get) Token: 0x0600014A RID: 330 RVA: 0x00029AAC File Offset: 0x00027EAC
		' (set) Token: 0x0600014B RID: 331 RVA: 0x00029AC4 File Offset: 0x00027EC4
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

		' Token: 0x17000072 RID: 114
		' (get) Token: 0x0600014C RID: 332 RVA: 0x00029AD0 File Offset: 0x00027ED0
		' (set) Token: 0x0600014D RID: 333 RVA: 0x00029AE8 File Offset: 0x00027EE8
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

		' Token: 0x17000073 RID: 115
		' (get) Token: 0x0600014E RID: 334 RVA: 0x00029AF4 File Offset: 0x00027EF4
		' (set) Token: 0x0600014F RID: 335 RVA: 0x00029B0C File Offset: 0x00027F0C
		Friend Overridable Property memoGeneralNotes As MemoEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._memoGeneralNotes
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As MemoEdit)
				Me._memoGeneralNotes = value
			End Set
		End Property

		' Token: 0x06000150 RID: 336 RVA: 0x00029B18 File Offset: 0x00027F18
		Private Sub frmPrescription_Load(sender As Object, e As EventArgs)
			Me.dtPrescriptionDate.EditValue = DateTime.Now
			Me.LoadPatients()
			Me.PreparePrescriptionTable()
			Me.SetupDrugLookup()
			Me.AddNewRowWithStar()
			Me.GeneratePrescriptionID()
		End Sub

		' Token: 0x06000151 RID: 337 RVA: 0x00029B58 File Offset: 0x00027F58
		Private Sub LoadClinicSettings()
			Dim conn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Dim cmd As SqlCommand = New SqlCommand("SELECT ClinicName, DoctorName, LogoPath, HeaderText, FooterText FROM ClinicSettings", conn)
				conn.Open()
				Dim reader As SqlDataReader = cmd.ExecuteReader()
				Try
					Dim flag As Boolean = reader.Read()
					If flag Then
						writesession.clinicName = reader("ClinicName").ToString()
						writesession.doctorName = reader("DoctorName").ToString()
						writesession.logoPath = reader("LogoPath").ToString()
						writesession.clinicDetails = reader("HeaderText").ToString()
						writesession.footer = reader("FooterText").ToString()
					End If
				Finally
					Dim flag As Boolean = reader IsNot Nothing
					If flag Then
						CType(reader, IDisposable).Dispose()
					End If
				End Try
			Finally
				Dim flag As Boolean = conn IsNot Nothing
				If flag Then
					CType(conn, IDisposable).Dispose()
				End If
			End Try
		End Sub

		' Token: 0x06000152 RID: 338 RVA: 0x00029C50 File Offset: 0x00028050
		Private Sub LoadPatients()
			Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Dim dt As DataTable = New DataTable()
				Dim da As SqlDataAdapter = New SqlDataAdapter("SELECT ID, FullName, PhoneNumber FROM Patients", sqlconn)
				da.Fill(dt)
				dt.Columns.Add("DisplayName", GetType(String), "'كود: ' + Convert([ID], 'System.String') + ' - ' + [FullName] + ' - ' + [PhoneNumber]")
				Me.luePatient.Properties.DataSource = dt
				Me.luePatient.Properties.DisplayMember = "FullName"
				Me.luePatient.Properties.ValueMember = "ID"
				Me.luePatient.Properties.NullText = "اختر المريض"
				Me.luePatient.Properties.Columns.Clear()
				Me.luePatient.Properties.Columns.Add(New LookUpColumnInfo("ID", "الكود"))
				Me.luePatient.Properties.Columns.Add(New LookUpColumnInfo("FullName", "اسم المريض"))
				Me.luePatient.Properties.Columns.Add(New LookUpColumnInfo("PhoneNumber", "رقم التليفون"))
			Finally
				Dim flag As Boolean = sqlconn IsNot Nothing
				If flag Then
					CType(sqlconn, IDisposable).Dispose()
				End If
			End Try
		End Sub

		' Token: 0x06000153 RID: 339 RVA: 0x00029DB0 File Offset: 0x000281B0
		Private Sub PreparePrescriptionTable()
			Me.dtPrescriptionItems.Columns.Add("اسم الدواء")
			Me.dtPrescriptionItems.Columns.Add("التركيز")
			Me.dtPrescriptionItems.Columns.Add("الشركة")
			Me.dtPrescriptionItems.Columns.Add("النوع")
			Me.dtPrescriptionItems.Columns.Add("الجرعة")
			Me.dtPrescriptionItems.Columns.Add("أوقات الاستخدام")
			Me.dtPrescriptionItems.Columns.Add("المدة")
			Me.dtPrescriptionItems.Columns.Add("ملاحظات")
			Me.gcPrescription.DataSource = Me.dtPrescriptionItems
		End Sub

		' Token: 0x06000154 RID: 340 RVA: 0x00029E84 File Offset: 0x00028284
		Private Sub SetupDrugLookup()
			Dim conn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Dim dtDrugs As DataTable = New DataTable()
				Dim da As SqlDataAdapter = New SqlDataAdapter("SELECT MedicineName, Strength, Company, DosageDetails, Type, UsageTimes, Duration, Notes FROM Medicines", conn)
				da.Fill(dtDrugs)
				Me.riDrugLookup.DataSource = dtDrugs
				Me.riDrugLookup.DisplayMember = "MedicineName"
				Me.riDrugLookup.ValueMember = "MedicineName"
				Me.riDrugLookup.NullText = ""
				AddHandler Me.riDrugLookup.EditValueChanged, AddressOf Me.DrugSelected
				Me.gvPrescription.Columns("اسم الدواء").ColumnEdit = Me.riDrugLookup
			Finally
				Dim flag As Boolean = conn IsNot Nothing
				If flag Then
					CType(conn, IDisposable).Dispose()
				End If
			End Try
		End Sub

		' Token: 0x06000155 RID: 341 RVA: 0x00029F58 File Offset: 0x00028358
		Private Sub DrugSelected(sender As Object, e As EventArgs)
			Dim editor As SearchLookUpEdit = TryCast(sender, SearchLookUpEdit)
			Dim flag As Boolean = editor Is Nothing
			If Not flag Then
				Dim selectedRow As DataRowView = TryCast(editor.Properties.GetRowByKeyValue(RuntimeHelpers.GetObjectValue(editor.EditValue)), DataRowView)
				flag = selectedRow Is Nothing
				If Not flag Then
					Dim viewRowHandle As Integer = Me.gvPrescription.FocusedRowHandle
					Me.gvPrescription.SetRowCellValue(viewRowHandle, "التركيز", selectedRow("Strength").ToString())
					Me.gvPrescription.SetRowCellValue(viewRowHandle, "الشركة", selectedRow("Company").ToString())
					Me.gvPrescription.SetRowCellValue(viewRowHandle, "النوع", selectedRow("Type").ToString())
					Me.gvPrescription.SetRowCellValue(viewRowHandle, "الجرعة", selectedRow("DosageDetails").ToString())
					Me.gvPrescription.SetRowCellValue(viewRowHandle, "أوقات الاستخدام", selectedRow("UsageTimes").ToString())
					Me.gvPrescription.SetRowCellValue(viewRowHandle, "المدة", selectedRow("Duration").ToString())
					Me.gvPrescription.SetRowCellValue(viewRowHandle, "ملاحظات", selectedRow("Notes").ToString())
				End If
			End If
		End Sub

		' Token: 0x06000156 RID: 342 RVA: 0x0002A0A0 File Offset: 0x000284A0
		Private Sub AddNewRowWithStar()
			Me.gvPrescription.OptionsView.NewItemRowPosition = NewItemRowPosition.Bottom
		End Sub

		' Token: 0x06000157 RID: 343 RVA: 0x0002A0B8 File Offset: 0x000284B8
		Private Sub GeneratePrescriptionID()
			Dim conn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				conn.Open()
				Dim cmd As SqlCommand = New SqlCommand("SELECT ISNULL(MAX(ID), 0) + 1 FROM Prescriptions", conn)
				Dim nextID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmd.ExecuteScalar()))
				Me.txtPrescriptionCode.Text = nextID.ToString()
			Finally
				Dim flag As Boolean = conn IsNot Nothing
				If flag Then
					CType(conn, IDisposable).Dispose()
				End If
			End Try
		End Sub

		' Token: 0x06000158 RID: 344 RVA: 0x0002A130 File Offset: 0x00028530
		Private Sub btnSavePrescription_Click(sender As Object, e As EventArgs)
			Dim flag As Boolean = Me.luePatient.EditValue Is Nothing
			If flag Then
				XtraMessageBox.Show("من فضلك اختر المريض", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
			Else
				flag = Me.dtPrescriptionItems.Rows.Count = 0
				If flag Then
					XtraMessageBox.Show("يجب إدخال بند واحد على الأقل في الروشتة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
				Else
					Dim patientRow As DataRowView = TryCast(Me.luePatient.GetSelectedDataRow(), DataRowView)
					Dim patientName As String = patientRow("FullName").ToString()
					Dim patientPhone As String = patientRow("PhoneNumber").ToString()
					Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
					Try
						sqlconn.Open()
						Dim cmd As SqlCommand = New SqlCommand("INSERT INTO Prescriptions (PatientID, PatientName, PatientPhone, PrescriptionDate, Notes) VALUES (@PatientID, @PatientName, @PatientPhone, @Date, @Notes)", sqlconn)
						cmd.Parameters.AddWithValue("@PatientID", RuntimeHelpers.GetObjectValue(Me.luePatient.EditValue))
						cmd.Parameters.AddWithValue("@PatientName", patientName)
						cmd.Parameters.AddWithValue("@PatientPhone", patientPhone)
						cmd.Parameters.AddWithValue("@Date", DateTime.Now)
						cmd.Parameters.AddWithValue("@Notes", Me.memoGeneralNotes.Text)
						cmd.ExecuteNonQuery()
						Try
							For Each obj As Object In Me.dtPrescriptionItems.Rows
								Dim row As DataRow = CType(obj, DataRow)
								flag = String.IsNullOrWhiteSpace(row("اسم الدواء").ToString())
								If Not flag Then
									Dim cmdItem As SqlCommand = New SqlCommand("INSERT INTO PrescriptionDetails (PrescriptionID, MedicineName, Dosage, Duration, Instructions) VALUES (@PrescriptionID, @MedicineName, @Dosage, @Duration, @Instructions)", sqlconn)
									cmdItem.Parameters.AddWithValue("@PrescriptionID", Convert.ToInt32(Me.txtPrescriptionCode.Text))
									cmdItem.Parameters.AddWithValue("@MedicineName", row("اسم الدواء").ToString())
									cmdItem.Parameters.AddWithValue("@Dosage", row("الجرعة").ToString())
									cmdItem.Parameters.AddWithValue("@Duration", row("المدة").ToString())
									cmdItem.Parameters.AddWithValue("@Instructions", row("أوقات الاستخدام").ToString())
									cmdItem.ExecuteNonQuery()
								End If
							Next
						Finally
							Dim enumerator As IEnumerator
							flag = TypeOf enumerator Is IDisposable
							If flag Then
								TryCast(enumerator, IDisposable).Dispose()
							End If
						End Try
						XtraMessageBox.Show("تم حفظ الروشتة بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
						Me.ClearForm()
					Finally
						flag = sqlconn IsNot Nothing
						If flag Then
							CType(sqlconn, IDisposable).Dispose()
						End If
					End Try
				End If
			End If
		End Sub

		' Token: 0x06000159 RID: 345 RVA: 0x0002A428 File Offset: 0x00028828
		Private Sub ClearForm()
			Me.memoGeneralNotes.Text = ""
			Me.luePatient.EditValue = Nothing
			Me.dtPrescriptionDate.EditValue = DateTime.Now
			Me.dtPrescriptionItems.Clear()
			Me.GeneratePrescriptionID()
		End Sub

		' Token: 0x0600015A RID: 346 RVA: 0x0002A480 File Offset: 0x00028880
		Private Sub btnPrintPrescription_Click(sender As Object, e As EventArgs)
			Dim flag As Boolean = Me.luePatient.EditValue Is Nothing
			If flag Then
				XtraMessageBox.Show("من فضلك اختر المريض", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
			Else
				flag = Me.dtPrescriptionItems.Rows.Count = 0
				If flag Then
					XtraMessageBox.Show("يجب إدخال بند واحد على الأقل في الروشتة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
				Else
					Dim patientRow As DataRowView = TryCast(Me.luePatient.GetSelectedDataRow(), DataRowView)
					Dim patientName As String = patientRow("FullName").ToString()
					Dim prescriptionDate As DateTime = Me.dtPrescriptionDate.DateTime
					Dim dtPrintItems As DataTable = Me.dtPrescriptionItems.Clone()
					Try
						For Each obj As Object In Me.dtPrescriptionItems.Rows
							Dim row As DataRow = CType(obj, DataRow)
							flag = Not String.IsNullOrWhiteSpace(row("اسم الدواء").ToString())
							If flag Then
								dtPrintItems.ImportRow(row)
							End If
						Next
					Finally
						Dim enumerator As IEnumerator
						flag = TypeOf enumerator Is IDisposable
						If flag Then
							TryCast(enumerator, IDisposable).Dispose()
						End If
					End Try
					Dim report As PrescriptionReport = New PrescriptionReport(patientName, prescriptionDate, dtPrintItems, Me.memoGeneralNotes.Text)
					Dim tool As ReportPrintTool = New ReportPrintTool(report, False)
					tool.ShowPreviewDialog()
				End If
			End If
		End Sub

		' Token: 0x04000079 RID: 121
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x0400007B RID: 123
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x0400007C RID: 124
		<AccessedThroughProperty("dtPrescriptionDate")>
		Private _dtPrescriptionDate As DateEdit

		' Token: 0x0400007D RID: 125
		<AccessedThroughProperty("gcPrescription")>
		Private _gcPrescription As GridControl

		' Token: 0x0400007E RID: 126
		<AccessedThroughProperty("gvPrescription")>
		Private _gvPrescription As GridView

		' Token: 0x0400007F RID: 127
		<AccessedThroughProperty("btnSavePrescription")>
		Private _btnSavePrescription As SimpleButton

		' Token: 0x04000080 RID: 128
		<AccessedThroughProperty("btnPrintPrescription")>
		Private _btnPrintPrescription As SimpleButton

		' Token: 0x04000081 RID: 129
		<AccessedThroughProperty("luePatient")>
		Private _luePatient As LookUpEdit

		' Token: 0x04000082 RID: 130
		<AccessedThroughProperty("txtPrescriptionCode")>
		Private _txtPrescriptionCode As TextEdit

		' Token: 0x04000083 RID: 131
		<AccessedThroughProperty("LabelControl2")>
		Private _LabelControl2 As LabelControl

		' Token: 0x04000084 RID: 132
		<AccessedThroughProperty("LabelControl3")>
		Private _LabelControl3 As LabelControl

		' Token: 0x04000085 RID: 133
		<AccessedThroughProperty("LabelControl4")>
		Private _LabelControl4 As LabelControl

		' Token: 0x04000086 RID: 134
		<AccessedThroughProperty("memoGeneralNotes")>
		Private _memoGeneralNotes As MemoEdit

		' Token: 0x04000087 RID: 135
		Private dtPrescriptionItems As DataTable

		' Token: 0x04000088 RID: 136
		Private riDrugLookup As RepositoryItemSearchLookUpEdit
	End Class
End Namespace
