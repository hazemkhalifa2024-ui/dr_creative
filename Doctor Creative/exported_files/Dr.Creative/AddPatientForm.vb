Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Mask
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200001D RID: 29
	<DesignerGenerated()>
	Public Partial Class AddPatientForm
		Inherits XtraForm

		' Token: 0x06000275 RID: 629 RVA: 0x00033750 File Offset: 0x00031B50
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.frmAddPatient_Load
			AddPatientForm.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.isUpdating = False
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000276 RID: 630 RVA: 0x00033790 File Offset: 0x00031B90
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = AddPatientForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = AddPatientForm.__ENCList.Count = AddPatientForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = AddPatientForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = AddPatientForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								AddPatientForm.__ENCList(num) = AddPatientForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					AddPatientForm.__ENCList.RemoveRange(num, AddPatientForm.__ENCList.Count - num)
					AddPatientForm.__ENCList.Capacity = AddPatientForm.__ENCList.Count
				End If
				AddPatientForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x170000D4 RID: 212
		' (get) Token: 0x06000279 RID: 633 RVA: 0x00034DE0 File Offset: 0x000331E0
		' (set) Token: 0x0600027A RID: 634 RVA: 0x00034DF8 File Offset: 0x000331F8
		Friend Overridable Property txtID As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtID
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtID = value
			End Set
		End Property

		' Token: 0x170000D5 RID: 213
		' (get) Token: 0x0600027B RID: 635 RVA: 0x00034E04 File Offset: 0x00033204
		' (set) Token: 0x0600027C RID: 636 RVA: 0x00034E1C File Offset: 0x0003321C
		Friend Overridable Property btnAddPatient As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnAddPatient
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnAddPatient_Click_1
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

		' Token: 0x170000D6 RID: 214
		' (get) Token: 0x0600027D RID: 637 RVA: 0x00034E7C File Offset: 0x0003327C
		' (set) Token: 0x0600027E RID: 638 RVA: 0x00034E94 File Offset: 0x00033294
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

		' Token: 0x170000D7 RID: 215
		' (get) Token: 0x0600027F RID: 639 RVA: 0x00034EA0 File Offset: 0x000332A0
		' (set) Token: 0x06000280 RID: 640 RVA: 0x00034EB8 File Offset: 0x000332B8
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

		' Token: 0x170000D8 RID: 216
		' (get) Token: 0x06000281 RID: 641 RVA: 0x00034EC4 File Offset: 0x000332C4
		' (set) Token: 0x06000282 RID: 642 RVA: 0x00034EDC File Offset: 0x000332DC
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

		' Token: 0x170000D9 RID: 217
		' (get) Token: 0x06000283 RID: 643 RVA: 0x00034EE8 File Offset: 0x000332E8
		' (set) Token: 0x06000284 RID: 644 RVA: 0x00034F00 File Offset: 0x00033300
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

		' Token: 0x170000DA RID: 218
		' (get) Token: 0x06000285 RID: 645 RVA: 0x00034F0C File Offset: 0x0003330C
		' (set) Token: 0x06000286 RID: 646 RVA: 0x00034F24 File Offset: 0x00033324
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

		' Token: 0x170000DB RID: 219
		' (get) Token: 0x06000287 RID: 647 RVA: 0x00034F30 File Offset: 0x00033330
		' (set) Token: 0x06000288 RID: 648 RVA: 0x00034F48 File Offset: 0x00033348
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

		' Token: 0x170000DC RID: 220
		' (get) Token: 0x06000289 RID: 649 RVA: 0x00034F54 File Offset: 0x00033354
		' (set) Token: 0x0600028A RID: 650 RVA: 0x00034F6C File Offset: 0x0003336C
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

		' Token: 0x170000DD RID: 221
		' (get) Token: 0x0600028B RID: 651 RVA: 0x00034F78 File Offset: 0x00033378
		' (set) Token: 0x0600028C RID: 652 RVA: 0x00034F90 File Offset: 0x00033390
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

		' Token: 0x170000DE RID: 222
		' (get) Token: 0x0600028D RID: 653 RVA: 0x00034F9C File Offset: 0x0003339C
		' (set) Token: 0x0600028E RID: 654 RVA: 0x00034FB4 File Offset: 0x000333B4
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

		' Token: 0x170000DF RID: 223
		' (get) Token: 0x0600028F RID: 655 RVA: 0x00034FC0 File Offset: 0x000333C0
		' (set) Token: 0x06000290 RID: 656 RVA: 0x00034FD8 File Offset: 0x000333D8
		Friend Overridable Property txtAddress As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtAddress
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtAddress = value
			End Set
		End Property

		' Token: 0x170000E0 RID: 224
		' (get) Token: 0x06000291 RID: 657 RVA: 0x00034FE4 File Offset: 0x000333E4
		' (set) Token: 0x06000292 RID: 658 RVA: 0x00034FFC File Offset: 0x000333FC
		Friend Overridable Property txtEmail As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtEmail
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Dim eventHandler As EventHandler = AddressOf Me.txtEmail_EditValueChanged
				Dim flag As Boolean = Me._txtEmail IsNot Nothing
				If flag Then
					RemoveHandler Me._txtEmail.Leave, eventHandler
				End If
				Me._txtEmail = value
				flag = Me._txtEmail IsNot Nothing
				If flag Then
					AddHandler Me._txtEmail.Leave, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000E1 RID: 225
		' (get) Token: 0x06000293 RID: 659 RVA: 0x0003505C File Offset: 0x0003345C
		' (set) Token: 0x06000294 RID: 660 RVA: 0x00035074 File Offset: 0x00033474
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

		' Token: 0x170000E2 RID: 226
		' (get) Token: 0x06000295 RID: 661 RVA: 0x00035080 File Offset: 0x00033480
		' (set) Token: 0x06000296 RID: 662 RVA: 0x00035098 File Offset: 0x00033498
		Friend Overridable Property txtPhone As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtPhone
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Dim eventHandler As EventHandler = AddressOf Me.txtPhone_Leave
				Dim keyPressEventHandler As KeyPressEventHandler = AddressOf Me.txtPhone_KeyPress
				Dim flag As Boolean = Me._txtPhone IsNot Nothing
				If flag Then
					RemoveHandler Me._txtPhone.Leave, eventHandler
					RemoveHandler Me._txtPhone.KeyPress, keyPressEventHandler
				End If
				Me._txtPhone = value
				flag = Me._txtPhone IsNot Nothing
				If flag Then
					AddHandler Me._txtPhone.Leave, eventHandler
					AddHandler Me._txtPhone.KeyPress, keyPressEventHandler
				End If
			End Set
		End Property

		' Token: 0x170000E3 RID: 227
		' (get) Token: 0x06000297 RID: 663 RVA: 0x00035120 File Offset: 0x00033520
		' (set) Token: 0x06000298 RID: 664 RVA: 0x00035138 File Offset: 0x00033538
		Friend Overridable Property txtAge As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtAge
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Dim keyPressEventHandler As KeyPressEventHandler = AddressOf Me.txtAge_KeyPress
				Dim eventHandler As EventHandler = AddressOf Me.txtAge_TextChanged
				Dim flag As Boolean = Me._txtAge IsNot Nothing
				If flag Then
					RemoveHandler Me._txtAge.KeyPress, keyPressEventHandler
					RemoveHandler Me._txtAge.TextChanged, eventHandler
				End If
				Me._txtAge = value
				flag = Me._txtAge IsNot Nothing
				If flag Then
					AddHandler Me._txtAge.KeyPress, keyPressEventHandler
					AddHandler Me._txtAge.TextChanged, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000E4 RID: 228
		' (get) Token: 0x06000299 RID: 665 RVA: 0x000351C0 File Offset: 0x000335C0
		' (set) Token: 0x0600029A RID: 666 RVA: 0x000351D8 File Offset: 0x000335D8
		Friend Overridable Property txtFullName As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtFullName
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtFullName = value
			End Set
		End Property

		' Token: 0x170000E5 RID: 229
		' (get) Token: 0x0600029B RID: 667 RVA: 0x000351E4 File Offset: 0x000335E4
		' (set) Token: 0x0600029C RID: 668 RVA: 0x000351FC File Offset: 0x000335FC
		Friend Overridable Property txtBirthDate As DateEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtBirthDate
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As DateEdit)
				Dim eventHandler As EventHandler = AddressOf Me.txtBirthDate_EditValueChanged
				Dim flag As Boolean = Me._txtBirthDate IsNot Nothing
				If flag Then
					RemoveHandler Me._txtBirthDate.EditValueChanged, eventHandler
				End If
				Me._txtBirthDate = value
				flag = Me._txtBirthDate IsNot Nothing
				If flag Then
					AddHandler Me._txtBirthDate.EditValueChanged, eventHandler
				End If
			End Set
		End Property

		' Token: 0x170000E6 RID: 230
		' (get) Token: 0x0600029D RID: 669 RVA: 0x0003525C File Offset: 0x0003365C
		' (set) Token: 0x0600029E RID: 670 RVA: 0x00035274 File Offset: 0x00033674
		Friend Overridable Property txtGender As ComboBoxEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtGender
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As ComboBoxEdit)
				Me._txtGender = value
			End Set
		End Property

		' Token: 0x170000E7 RID: 231
		' (get) Token: 0x0600029F RID: 671 RVA: 0x00035280 File Offset: 0x00033680
		' (set) Token: 0x060002A0 RID: 672 RVA: 0x00035298 File Offset: 0x00033698
		Friend Overridable Property LabelControl10 As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._LabelControl10
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._LabelControl10 = value
			End Set
		End Property

		' Token: 0x170000E8 RID: 232
		' (get) Token: 0x060002A1 RID: 673 RVA: 0x000352A4 File Offset: 0x000336A4
		' (set) Token: 0x060002A2 RID: 674 RVA: 0x000352BC File Offset: 0x000336BC
		Friend Overridable Property txtMedicalHistory As MemoEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtMedicalHistory
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As MemoEdit)
				Me._txtMedicalHistory = value
			End Set
		End Property

		' Token: 0x170000E9 RID: 233
		' (get) Token: 0x060002A3 RID: 675 RVA: 0x000352C8 File Offset: 0x000336C8
		' (set) Token: 0x060002A4 RID: 676 RVA: 0x000352E0 File Offset: 0x000336E0
		Friend Overridable Property txtInsuranceDetails As MemoEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtInsuranceDetails
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As MemoEdit)
				Me._txtInsuranceDetails = value
			End Set
		End Property

		' Token: 0x060002A5 RID: 677 RVA: 0x000352EC File Offset: 0x000336EC
		Private Sub GeneratePatientID()
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim query As String = "SELECT ISNULL(MAX(ID), 0) + 1 FROM Patients"
				Dim cmd As SqlCommand = New SqlCommand(query, Me.sqlconn)
				Dim newID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmd.ExecuteScalar()))
				Me.txtID.Text = newID.ToString()
			Catch ex As Exception
				Interaction.MsgBox("❌ خطأ في توليد رقم المريض: " + ex.Message, MsgBoxStyle.OkOnly, "خطأ")
			Finally
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag Then
					Me.sqlconn.Close()
				End If
			End Try
		End Sub

		' Token: 0x060002A6 RID: 678 RVA: 0x000353C4 File Offset: 0x000337C4
		Private Sub frmAddPatient_Load(sender As Object, e As EventArgs)
			Me.txtBirthDate.EditValue = DateTime.Today
			Me.GeneratePatientID()
		End Sub

		' Token: 0x060002A7 RID: 679 RVA: 0x000353E8 File Offset: 0x000337E8
		Private Function IsValidEmail(email As String) As Boolean
			Dim IsValidEmail As Boolean
			Try
				Dim emailPattern As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"
				IsValidEmail = Regex.IsMatch(email, emailPattern)
			Catch ex As Exception
				IsValidEmail = False
			End Try
			Return IsValidEmail
		End Function

		' Token: 0x060002A8 RID: 680 RVA: 0x00035434 File Offset: 0x00033834
		Private Sub txtEmail_EditValueChanged(sender As Object, e As EventArgs)
			Dim flag As Boolean = Not Me.IsValidEmail(Me.txtEmail.Text)
			If flag Then
				Interaction.MsgBox("⚠ يرجى إدخال بريد إلكتروني صحيح!", MsgBoxStyle.OkOnly, "تحذير")
				Me.txtEmail.Focus()
			End If
		End Sub

		' Token: 0x060002A9 RID: 681 RVA: 0x0003547C File Offset: 0x0003387C
		Private Function GetBirthDateFromAge(age As Integer) As DateTime
			Dim today As DateTime = DateTime.Today
			Dim birthDate As DateTime = today.AddYears(0 - age)
			Dim flag As Boolean = DateTime.Compare(birthDate, today) > 0
			If flag Then
				birthDate = birthDate.AddYears(-1)
			End If
			Return birthDate
		End Function

		' Token: 0x060002AA RID: 682 RVA: 0x000354B8 File Offset: 0x000338B8
		Private Sub txtBirthDate_EditValueChanged(sender As Object, e As EventArgs)
			Dim flag As Boolean = Me.isUpdating
			If Not flag Then
				Dim birthDate As DateTime
				flag = Me.txtBirthDate.EditValue IsNot Nothing AndAlso DateTime.TryParse(Me.txtBirthDate.EditValue.ToString(), birthDate)
				If flag Then
					Dim today As DateTime = DateTime.Today
					Dim age As Integer = today.Year - birthDate.Year
					flag = DateTime.Compare(birthDate, today.AddYears(0 - age)) > 0
					If flag Then
						age -= 1
					End If
					Me.isUpdating = True
					Me.txtAge.Text = age.ToString()
					Me.isUpdating = False
				Else
					Me.isUpdating = True
					Me.txtAge.Text = ""
					Me.isUpdating = False
				End If
			End If
		End Sub

		' Token: 0x060002AB RID: 683 RVA: 0x0003557C File Offset: 0x0003397C
		Private Sub txtAge_TextChanged(sender As Object, e As EventArgs)
			Dim flag As Boolean = Me.isUpdating
			If Not flag Then
				Dim age As Integer
				flag = Integer.TryParse(Me.txtAge.Text, age)
				If flag Then
					Dim flag2 As Boolean = age >= 1 AndAlso age <= 120
					If flag2 Then
						Dim birthDate As DateTime = Me.GetBirthDateFromAge(age)
						Me.isUpdating = True
						Me.txtBirthDate.EditValue = birthDate
						Me.isUpdating = False
					End If
				End If
			End If
		End Sub

		' Token: 0x060002AC RID: 684 RVA: 0x000355EC File Offset: 0x000339EC
		Private Sub txtAge_KeyPress(sender As Object, e As KeyPressEventArgs)
			Dim flag As Boolean = Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> vbBack
			If flag Then
				e.Handled = True
			End If
		End Sub

		' Token: 0x060002AD RID: 685 RVA: 0x00035624 File Offset: 0x00033A24
		Private Sub txtPhone_KeyPress(sender As Object, e As KeyPressEventArgs)
			Dim flag As Boolean = Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> vbBack
			If flag Then
				e.Handled = True
			End If
		End Sub

		' Token: 0x060002AE RID: 686 RVA: 0x0003565C File Offset: 0x00033A5C
		Private Sub txtPhone_Leave(sender As Object, e As EventArgs)
			Dim flag As Boolean = Me.txtPhone.Text.Length <> 11
			If flag Then
				Interaction.MsgBox("⚠ يجب أن يحتوي رقم الهاتف على 11 رقمًا!", MsgBoxStyle.OkOnly, "تحذير")
				Me.txtPhone.Focus()
			End If
		End Sub

		' Token: 0x060002AF RID: 687 RVA: 0x000356A4 File Offset: 0x00033AA4
		Private Sub ClearFields()
			Me.GeneratePatientID()
			Me.txtFullName.Text = ""
			Me.txtAge.Text = ""
			Me.txtBirthDate.Text = Conversions.ToString(DateTime.Today)
			Me.txtPhone.Text = ""
			Me.txtEmail.Text = ""
			Me.txtGender.Text = ""
			Me.txtAddress.Text = ""
			Me.txtNotes.Text = ""
			Me.txtMedicalHistory.Text = ""
			Me.txtInsuranceDetails.Text = ""
		End Sub

		' Token: 0x060002B0 RID: 688 RVA: 0x0003576C File Offset: 0x00033B6C
		Private Sub cmbGender_KeyPress(sender As Object, e As KeyPressEventArgs)
			e.Handled = True
		End Sub

		' Token: 0x060002B1 RID: 689 RVA: 0x00035778 File Offset: 0x00033B78
		Private Sub btnAddPatient_Click_1(sender As Object, e As EventArgs)
			Dim flag As Boolean = (Operators.CompareString(Me.txtFullName.Text, "", False) = 0) Or (Operators.CompareString(Me.txtPhone.Text, "", False) = 0)
			If flag Then
				Interaction.MsgBox("من فضلك أدخل جميع البيانات المطلوبة", MsgBoxStyle.OkOnly, "تحذير")
			Else
				Try
					flag = Me.sqlconn.State = ConnectionState.Closed
					If flag Then
						Me.sqlconn.Open()
					End If
					Dim InsertQuery As String = "INSERT INTO Patients (ID, FullName, BirthDate, Age, Gender, PhoneNumber, Address, Notes, MedicalHistory , InsuranceDetails) VALUES (@ID, @FullName,@BirthDate, @Age, @Gender, @PhoneNumber, @Address, @Notes, @MedicalHistory, @InsuranceDetails)"
					Dim comm As SqlCommand = New SqlCommand(InsertQuery, Me.sqlconn)
					Try
						comm.Parameters.AddWithValue("@ID", Me.txtID.Text)
						comm.Parameters.AddWithValue("@FullName", Me.txtFullName.Text)
						comm.Parameters.AddWithValue("@BirthDate", Me.txtBirthDate.Text)
						comm.Parameters.AddWithValue("@Age", Me.txtAge.Text)
						comm.Parameters.AddWithValue("@Gender", Me.txtGender.Text)
						comm.Parameters.AddWithValue("@PhoneNumber", Me.txtPhone.Text)
						comm.Parameters.AddWithValue("@Address", Me.txtAddress.Text)
						comm.Parameters.AddWithValue("@Notes", Me.txtNotes.Text)
						comm.Parameters.AddWithValue("@MedicalHistory", Me.txtMedicalHistory.Text)
						comm.Parameters.AddWithValue("@InsuranceDetails", Me.txtInsuranceDetails.Text)
						comm.ExecuteNonQuery()
						Interaction.MsgBox("تم إضافة السجل بنجاح", MsgBoxStyle.Information, "نجاح")
					Finally
						flag = comm IsNot Nothing
						If flag Then
							CType(comm, IDisposable).Dispose()
						End If
					End Try
				Catch ex As Exception
					Interaction.MsgBox("حدث خطأ: " + ex.Message, MsgBoxStyle.OkOnly, "خطأ")
					Clipboard.SetText(ex.Message)
				Finally
					flag = Me.sqlconn.State = ConnectionState.Open
					If flag Then
						Me.sqlconn.Close()
					End If
				End Try
			End If
			Me.ClearFields()
			Me.txtFullName.Focus()
		End Sub

		' Token: 0x04000100 RID: 256
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000102 RID: 258
		<AccessedThroughProperty("txtID")>
		Private _txtID As TextEdit

		' Token: 0x04000103 RID: 259
		<AccessedThroughProperty("btnAddPatient")>
		Private _btnAddPatient As SimpleButton

		' Token: 0x04000104 RID: 260
		<AccessedThroughProperty("LabelControl9")>
		Private _LabelControl9 As LabelControl

		' Token: 0x04000105 RID: 261
		<AccessedThroughProperty("LabelControl8")>
		Private _LabelControl8 As LabelControl

		' Token: 0x04000106 RID: 262
		<AccessedThroughProperty("LabelControl7")>
		Private _LabelControl7 As LabelControl

		' Token: 0x04000107 RID: 263
		<AccessedThroughProperty("LabelControl6")>
		Private _LabelControl6 As LabelControl

		' Token: 0x04000108 RID: 264
		<AccessedThroughProperty("LabelControl5")>
		Private _LabelControl5 As LabelControl

		' Token: 0x04000109 RID: 265
		<AccessedThroughProperty("LabelControl4")>
		Private _LabelControl4 As LabelControl

		' Token: 0x0400010A RID: 266
		<AccessedThroughProperty("LabelControl3")>
		Private _LabelControl3 As LabelControl

		' Token: 0x0400010B RID: 267
		<AccessedThroughProperty("LabelControl2")>
		Private _LabelControl2 As LabelControl

		' Token: 0x0400010C RID: 268
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x0400010D RID: 269
		<AccessedThroughProperty("txtAddress")>
		Private _txtAddress As TextEdit

		' Token: 0x0400010E RID: 270
		<AccessedThroughProperty("txtEmail")>
		Private _txtEmail As TextEdit

		' Token: 0x0400010F RID: 271
		<AccessedThroughProperty("txtNotes")>
		Private _txtNotes As TextEdit

		' Token: 0x04000110 RID: 272
		<AccessedThroughProperty("txtPhone")>
		Private _txtPhone As TextEdit

		' Token: 0x04000111 RID: 273
		<AccessedThroughProperty("txtAge")>
		Private _txtAge As TextEdit

		' Token: 0x04000112 RID: 274
		<AccessedThroughProperty("txtFullName")>
		Private _txtFullName As TextEdit

		' Token: 0x04000113 RID: 275
		<AccessedThroughProperty("txtBirthDate")>
		Private _txtBirthDate As DateEdit

		' Token: 0x04000114 RID: 276
		<AccessedThroughProperty("txtGender")>
		Private _txtGender As ComboBoxEdit

		' Token: 0x04000115 RID: 277
		<AccessedThroughProperty("LabelControl10")>
		Private _LabelControl10 As LabelControl

		' Token: 0x04000116 RID: 278
		<AccessedThroughProperty("txtMedicalHistory")>
		Private _txtMedicalHistory As MemoEdit

		' Token: 0x04000117 RID: 279
		<AccessedThroughProperty("txtInsuranceDetails")>
		Private _txtInsuranceDetails As MemoEdit

		' Token: 0x04000118 RID: 280
		Private sqlconn As SqlConnection

		' Token: 0x04000119 RID: 281
		Private isUpdating As Boolean
	End Class
End Namespace
