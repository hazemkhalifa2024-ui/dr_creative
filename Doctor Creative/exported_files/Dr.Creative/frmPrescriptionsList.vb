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
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000011 RID: 17
	<DesignerGenerated()>
	Public Partial Class frmPrescriptionsList
		Inherits XtraForm

		' Token: 0x06000116 RID: 278 RVA: 0x000280A0 File Offset: 0x000264A0
		<DebuggerNonUserCode()>
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.frmPrescriptionsList_Load
			frmPrescriptionsList.__ENCAddToList(Me)
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000117 RID: 279 RVA: 0x000280CC File Offset: 0x000264CC
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = frmPrescriptionsList.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = frmPrescriptionsList.__ENCList.Count = frmPrescriptionsList.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = frmPrescriptionsList.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = frmPrescriptionsList.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								frmPrescriptionsList.__ENCList(num) = frmPrescriptionsList.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					frmPrescriptionsList.__ENCList.RemoveRange(num, frmPrescriptionsList.__ENCList.Count - num)
					frmPrescriptionsList.__ENCList.Capacity = frmPrescriptionsList.__ENCList.Count
				End If
				frmPrescriptionsList.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x1700005E RID: 94
		' (get) Token: 0x0600011A RID: 282 RVA: 0x00028864 File Offset: 0x00026C64
		' (set) Token: 0x0600011B RID: 283 RVA: 0x0002887C File Offset: 0x00026C7C
		Friend Overridable Property gcPrescriptions As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._gcPrescriptions
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._gcPrescriptions = value
			End Set
		End Property

		' Token: 0x1700005F RID: 95
		' (get) Token: 0x0600011C RID: 284 RVA: 0x00028888 File Offset: 0x00026C88
		' (set) Token: 0x0600011D RID: 285 RVA: 0x000288A0 File Offset: 0x00026CA0
		Friend Overridable Property gvPrescriptions As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._gvPrescriptions
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Dim focusedRowChangedEventHandler As FocusedRowChangedEventHandler = AddressOf Me.gvPrescriptions_FocusedRowChanged
				Dim flag As Boolean = Me._gvPrescriptions IsNot Nothing
				If flag Then
					RemoveHandler Me._gvPrescriptions.FocusedRowChanged, focusedRowChangedEventHandler
				End If
				Me._gvPrescriptions = value
				flag = Me._gvPrescriptions IsNot Nothing
				If flag Then
					AddHandler Me._gvPrescriptions.FocusedRowChanged, focusedRowChangedEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000060 RID: 96
		' (get) Token: 0x0600011E RID: 286 RVA: 0x00028900 File Offset: 0x00026D00
		' (set) Token: 0x0600011F RID: 287 RVA: 0x00028918 File Offset: 0x00026D18
		Friend Overridable Property gcPrescriptionDetails As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._gcPrescriptionDetails
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._gcPrescriptionDetails = value
			End Set
		End Property

		' Token: 0x17000061 RID: 97
		' (get) Token: 0x06000120 RID: 288 RVA: 0x00028924 File Offset: 0x00026D24
		' (set) Token: 0x06000121 RID: 289 RVA: 0x0002893C File Offset: 0x00026D3C
		Friend Overridable Property gvPrescriptionDetails As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._gvPrescriptionDetails
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Me._gvPrescriptionDetails = value
			End Set
		End Property

		' Token: 0x17000062 RID: 98
		' (get) Token: 0x06000122 RID: 290 RVA: 0x00028948 File Offset: 0x00026D48
		' (set) Token: 0x06000123 RID: 291 RVA: 0x00028960 File Offset: 0x00026D60
		Friend Overridable Property btnPrint As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnPrint
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Me._btnPrint = value
			End Set
		End Property

		' Token: 0x17000063 RID: 99
		' (get) Token: 0x06000124 RID: 292 RVA: 0x0002896C File Offset: 0x00026D6C
		' (set) Token: 0x06000125 RID: 293 RVA: 0x00028984 File Offset: 0x00026D84
		Friend Overridable Property btnWhatsapp As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnWhatsapp
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnWhatsapp_Click
				Dim flag As Boolean = Me._btnWhatsapp IsNot Nothing
				If flag Then
					RemoveHandler Me._btnWhatsapp.Click, eventHandler
				End If
				Me._btnWhatsapp = value
				flag = Me._btnWhatsapp IsNot Nothing
				If flag Then
					AddHandler Me._btnWhatsapp.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000064 RID: 100
		' (get) Token: 0x06000126 RID: 294 RVA: 0x000289E4 File Offset: 0x00026DE4
		' (set) Token: 0x06000127 RID: 295 RVA: 0x000289FC File Offset: 0x00026DFC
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

		' Token: 0x17000065 RID: 101
		' (get) Token: 0x06000128 RID: 296 RVA: 0x00028A08 File Offset: 0x00026E08
		' (set) Token: 0x06000129 RID: 297 RVA: 0x00028A20 File Offset: 0x00026E20
		Friend Overridable Property btnSavePDF As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnSavePDF
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Me._btnSavePDF = value
			End Set
		End Property

		' Token: 0x17000066 RID: 102
		' (get) Token: 0x0600012A RID: 298 RVA: 0x00028A2C File Offset: 0x00026E2C
		' (set) Token: 0x0600012B RID: 299 RVA: 0x00028A44 File Offset: 0x00026E44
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

		' Token: 0x17000067 RID: 103
		' (get) Token: 0x0600012C RID: 300 RVA: 0x00028A50 File Offset: 0x00026E50
		' (set) Token: 0x0600012D RID: 301 RVA: 0x00028A68 File Offset: 0x00026E68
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

		' Token: 0x0600012E RID: 302 RVA: 0x00028A74 File Offset: 0x00026E74
		Private Sub frmPrescriptionsList_Load(sender As Object, e As EventArgs)
			Me.LoadPrescriptions()
		End Sub

		' Token: 0x0600012F RID: 303 RVA: 0x00028A80 File Offset: 0x00026E80
		Private Sub LoadPrescriptions()
			Dim conn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Dim dt As DataTable = New DataTable()
				Dim da As SqlDataAdapter = New SqlDataAdapter("SELECT ID, PatientName AS [اسم المريض], PatientPhone AS [رقم الهاتف], PrescriptionDate AS [تاريخ الروشتة], Notes AS [ملاحظات] FROM Prescriptions ORDER BY PrescriptionDate DESC", conn)
				da.Fill(dt)
				Me.gcPrescriptions.DataSource = dt
			Finally
				Dim flag As Boolean = conn IsNot Nothing
				If flag Then
					CType(conn, IDisposable).Dispose()
				End If
			End Try
		End Sub

		' Token: 0x06000130 RID: 304 RVA: 0x00028AE8 File Offset: 0x00026EE8
		Private Sub gvPrescriptions_FocusedRowChanged(sender As Object, e As FocusedRowChangedEventArgs)
			Dim view As GridView = CType(sender, GridView)
			Dim selectedRowHandle As Integer = view.FocusedRowHandle
			Dim flag As Boolean = selectedRowHandle >= 0
			If flag Then
				Dim prescriptionID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(view.GetRowCellValue(selectedRowHandle, "ID")))
				Me.LoadPrescriptionDetails(prescriptionID)
			End If
		End Sub

		' Token: 0x06000131 RID: 305 RVA: 0x00028B30 File Offset: 0x00026F30
		Private Sub LoadPrescriptionDetails(prescriptionID As Integer)
			Dim conn As SqlConnection = DatabaseHelper.GetConnection()
			Try
				Dim dt As DataTable = New DataTable()
				Dim query As String = "SELECT MedicineName AS [اسم الدواء], Dosage AS [الجرعة], Duration AS [المدة], Instructions AS [أوقات الاستخدام] FROM PrescriptionDetails WHERE PrescriptionID = @PrescriptionID"
				Dim cmd As SqlCommand = New SqlCommand(query, conn)
				cmd.Parameters.AddWithValue("@PrescriptionID", prescriptionID)
				Dim da As SqlDataAdapter = New SqlDataAdapter(cmd)
				da.Fill(dt)
				Me.gcPrescriptionDetails.DataSource = dt
			Finally
				Dim flag As Boolean = conn IsNot Nothing
				If flag Then
					CType(conn, IDisposable).Dispose()
				End If
			End Try
		End Sub

		' Token: 0x06000132 RID: 306 RVA: 0x00028BBC File Offset: 0x00026FBC
		Private Sub btnWhatsapp_Click(sender As Object, e As EventArgs)
			Dim rowHandle As Integer = Me.gvPrescriptions.FocusedRowHandle
			Dim flag As Boolean = rowHandle >= 0
			If flag Then
				Dim phone_number As String = Me.gvPrescriptions.GetRowCellValue(rowHandle, "رقم الهاتف").ToString().Trim()
				phone_number = phone_number.Replace("+", "").Replace(" ", "")
				flag = phone_number.StartsWith("0")
				If flag Then
					phone_number = "2" + phone_number
				End If
				Dim patientName As String = Me.gvPrescriptions.GetRowCellValue(rowHandle, "اسم المريض").ToString()
				Dim prescriptionID As String = Me.gvPrescriptions.GetRowCellValue(rowHandle, "ID").ToString()
				Dim dateStr As String = Me.gvPrescriptions.GetRowCellValue(rowHandle, "تاريخ الروشتة").ToString()
				Dim message As String = "أهلاً {patientName}، هذه تفاصيل الروشتة رقم {prescriptionID} بتاريخ {dateStr}. نتمنى لك الصحة والعافية."
				Dim encodedMessage As String = Uri.EscapeDataString(message)
				Dim url As String = "https://wa.me/" + phone_number + "?text=" + encodedMessage
				Try
					Process.Start(url)
				Catch ex As Exception
					MessageBox.Show("تعذر فتح واتساب. تأكد من الاتصال بالإنترنت.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				End Try
			Else
				MessageBox.Show("يرجى اختيار روشتة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
			End If
		End Sub

		' Token: 0x0400006D RID: 109
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x0400006F RID: 111
		<AccessedThroughProperty("gcPrescriptions")>
		Private _gcPrescriptions As GridControl

		' Token: 0x04000070 RID: 112
		<AccessedThroughProperty("gvPrescriptions")>
		Private _gvPrescriptions As GridView

		' Token: 0x04000071 RID: 113
		<AccessedThroughProperty("gcPrescriptionDetails")>
		Private _gcPrescriptionDetails As GridControl

		' Token: 0x04000072 RID: 114
		<AccessedThroughProperty("gvPrescriptionDetails")>
		Private _gvPrescriptionDetails As GridView

		' Token: 0x04000073 RID: 115
		<AccessedThroughProperty("btnPrint")>
		Private _btnPrint As SimpleButton

		' Token: 0x04000074 RID: 116
		<AccessedThroughProperty("btnWhatsapp")>
		Private _btnWhatsapp As SimpleButton

		' Token: 0x04000075 RID: 117
		<AccessedThroughProperty("btnEdit")>
		Private _btnEdit As SimpleButton

		' Token: 0x04000076 RID: 118
		<AccessedThroughProperty("btnSavePDF")>
		Private _btnSavePDF As SimpleButton

		' Token: 0x04000077 RID: 119
		<AccessedThroughProperty("LabelControl4")>
		Private _LabelControl4 As LabelControl

		' Token: 0x04000078 RID: 120
		<AccessedThroughProperty("LabelControl3")>
		Private _LabelControl3 As LabelControl
	End Class
End Namespace
