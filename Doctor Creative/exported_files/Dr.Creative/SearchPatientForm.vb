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
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Mask
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200001F RID: 31
	<DesignerGenerated()>
	Public Partial Class SearchPatientForm
		Inherits RibbonForm

		' Token: 0x060002E0 RID: 736 RVA: 0x0003735C File Offset: 0x0003575C
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.SearchPatientForm_Load
			SearchPatientForm.__ENCAddToList(Me)
			Me.components = Nothing
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.isUpdating = False
			Me.InitializeComponent()
		End Sub

		' Token: 0x060002E1 RID: 737 RVA: 0x000373AC File Offset: 0x000357AC
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = SearchPatientForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = SearchPatientForm.__ENCList.Count = SearchPatientForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = SearchPatientForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = SearchPatientForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								SearchPatientForm.__ENCList(num) = SearchPatientForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					SearchPatientForm.__ENCList.RemoveRange(num, SearchPatientForm.__ENCList.Count - num)
					SearchPatientForm.__ENCList.Capacity = SearchPatientForm.__ENCList.Count
				End If
				SearchPatientForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x170000FB RID: 251
		' (get) Token: 0x060002E4 RID: 740 RVA: 0x00037CB4 File Offset: 0x000360B4
		' (set) Token: 0x060002E5 RID: 741 RVA: 0x00037CCC File Offset: 0x000360CC
		Private Overridable Property dgvPatients As GridControl
			<DebuggerNonUserCode()>
			Get
				Return Me._dgvPatients
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridControl)
				Me._dgvPatients = value
			End Set
		End Property

		' Token: 0x170000FC RID: 252
		' (get) Token: 0x060002E6 RID: 742 RVA: 0x00037CD8 File Offset: 0x000360D8
		' (set) Token: 0x060002E7 RID: 743 RVA: 0x00037CF0 File Offset: 0x000360F0
		Private Overridable Property gvPatients As GridView
			<DebuggerNonUserCode()>
			Get
				Return Me._gvPatients
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As GridView)
				Me._gvPatients = value
			End Set
		End Property

		' Token: 0x170000FD RID: 253
		' (get) Token: 0x060002E8 RID: 744 RVA: 0x00037CFC File Offset: 0x000360FC
		' (set) Token: 0x060002E9 RID: 745 RVA: 0x00037D14 File Offset: 0x00036114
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

		' Token: 0x170000FE RID: 254
		' (get) Token: 0x060002EA RID: 746 RVA: 0x00037D20 File Offset: 0x00036120
		' (set) Token: 0x060002EB RID: 747 RVA: 0x00037D38 File Offset: 0x00036138
		Friend Overridable Property btnexcel As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnexcel
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Me._btnexcel = value
			End Set
		End Property

		' Token: 0x170000FF RID: 255
		' (get) Token: 0x060002EC RID: 748 RVA: 0x00037D44 File Offset: 0x00036144
		' (set) Token: 0x060002ED RID: 749 RVA: 0x00037D5C File Offset: 0x0003615C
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

		' Token: 0x17000100 RID: 256
		' (get) Token: 0x060002EE RID: 750 RVA: 0x00037D68 File Offset: 0x00036168
		' (set) Token: 0x060002EF RID: 751 RVA: 0x00037D80 File Offset: 0x00036180
		Friend Overridable Property btnprint As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnprint
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.dgvAppointmentsbbiPrintPreview_ItemClick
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

		' Token: 0x17000101 RID: 257
		' (get) Token: 0x060002F0 RID: 752 RVA: 0x00037DE0 File Offset: 0x000361E0
		' (set) Token: 0x060002F1 RID: 753 RVA: 0x00037DF8 File Offset: 0x000361F8
		Friend Overridable Property btnDelete As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnDelete
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.bbiDelete_ItemClick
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

		' Token: 0x17000102 RID: 258
		' (get) Token: 0x060002F2 RID: 754 RVA: 0x00037E58 File Offset: 0x00036258
		' (set) Token: 0x060002F3 RID: 755 RVA: 0x00037E70 File Offset: 0x00036270
		Friend Overridable Property btnEdit As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnEdit
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.bbiEdit_ItemClick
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

		' Token: 0x060002F4 RID: 756 RVA: 0x00037ED0 File Offset: 0x000362D0
		Private Sub SearchPatientForm_Load(sender As Object, e As EventArgs)
			Me.LoadAllPatients()
			Me.SetupGenderColumn()
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) = 0
			If flag Then
				Me.btnDelete.Enabled = True
			Else
				Me.btnDelete.Enabled = False
			End If
		End Sub

		' Token: 0x060002F5 RID: 757 RVA: 0x00037F34 File Offset: 0x00036334
		Private Sub SetupGenderColumn()
			Dim genderColumn As GridColumn = Me.gvPatients.Columns("Gender")
			Dim genderCombo As RepositoryItemComboBox = New RepositoryItemComboBox()
			genderCombo.Items.AddRange(New String() { "Male", "Female" })
			genderCombo.TextEditStyle = TextEditStyles.DisableTextEditor
			genderColumn.ColumnEdit = genderCombo
			Me.gvPatients.GridControl.RepositoryItems.Add(genderCombo)
		End Sub

		' Token: 0x060002F6 RID: 758 RVA: 0x00037FAC File Offset: 0x000363AC
		Private Function CalculateAge(birthDate As DateTime) As Integer
			Dim today As DateTime = DateTime.Today
			Dim age As Integer = today.Year - birthDate.Year
			Dim flag As Boolean = DateTime.Compare(today, birthDate.AddYears(age)) < 0
			If flag Then
				age -= 1
			End If
			Return age
		End Function

		' Token: 0x060002F7 RID: 759 RVA: 0x00037FF0 File Offset: 0x000363F0
		Private Function GetBirthDateFromAge(age As Integer) As DateTime
			' The following expression was wrapped in a checked-expression
			Return DateTime.Today.AddYears(0 - age)
		End Function

		' Token: 0x060002F8 RID: 760 RVA: 0x00038014 File Offset: 0x00036414
		Private Sub LoadAllPatients()
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim query As String = "SELECT * FROM Patients"
				Dim adapter As SqlDataAdapter = New SqlDataAdapter(query, Me.sqlconn)
				Dim table As DataTable = New DataTable()
				adapter.Fill(table)
				Me.dgvPatients.DataSource = table
				Dim view As GridView = TryCast(Me.dgvPatients.MainView, GridView)
				flag = view IsNot Nothing
				If flag Then
					view.Columns("ID").Caption = "كود المريض"
					view.Columns("FullName").Caption = "اسم المريض"
					view.Columns("BirthDate").Caption = "تاريخ الميلاد"
					view.Columns("Age").Caption = "العمر"
					view.Columns("Gender").Caption = "الجنس"
					view.Columns("PhoneNumber").Caption = "رقم الهاتف"
					view.Columns("Address").Caption = "العنوان"
					view.Columns("InsuranceDetails").Caption = "بيانات التأمين"
					view.Columns("Notes").Caption = "ملاحظات"
					view.Columns("MedicalHistory").Caption = "التاريخ المرضي"
					Me.gvPatients.Columns("ID").OptionsColumn.[ReadOnly] = True
					Dim phoneMask As RepositoryItemTextEdit = New RepositoryItemTextEdit()
					phoneMask.Mask.MaskType = MaskType.RegEx
					phoneMask.Mask.EditMask = "\d{0,11}"
					phoneMask.Mask.UseMaskAsDisplayFormat = True
					view.Columns("PhoneNumber").ColumnEdit = phoneMask
					Dim ageMask As RepositoryItemTextEdit = New RepositoryItemTextEdit()
					ageMask.Mask.MaskType = MaskType.Numeric
					ageMask.Mask.EditMask = "d"
					ageMask.Mask.UseMaskAsDisplayFormat = True
					view.Columns("Age").ColumnEdit = ageMask
					view.Columns("BirthDate").ColumnEdit = New RepositoryItemDateEdit()
					Dim genderCombo As RepositoryItemComboBox = New RepositoryItemComboBox()
					genderCombo.Items.Add("ذكر")
					genderCombo.Items.Add("أنثى")
					view.Columns("Gender").ColumnEdit = genderCombo
					AddHandler Me.gvPatients.CellValueChanged, AddressOf Me.GridView_CellValueChanged
				End If
			Catch ex As Exception
				MessageBox.Show("حدث خطأ أثناء تحميل بيانات المرضى: " + ex.Message)
			Finally
				Me.sqlconn.Close()
			End Try
		End Sub

		' Token: 0x060002F9 RID: 761 RVA: 0x00038340 File Offset: 0x00036740
		Private Sub GridView_CellValueChanged(sender As Object, e As CellValueChangedEventArgs)
			Dim flag As Boolean = Me.isUpdating
			If Not flag Then
				Me.isUpdating = True
				Try
					flag = Operators.CompareString(e.Column.FieldName, "BirthDate", False) = 0
					If flag Then
						Dim birthDate As DateTime
						Dim flag2 As Boolean = DateTime.TryParse(Me.gvPatients.GetRowCellValue(e.RowHandle, "BirthDate").ToString(), birthDate)
						If flag2 Then
							Me.gvPatients.SetRowCellValue(e.RowHandle, "Age", Me.CalculateAge(birthDate))
						End If
					Else
						Dim flag2 As Boolean = Operators.CompareString(e.Column.FieldName, "Age", False) = 0
						If flag2 Then
							Dim age As Integer
							flag = Integer.TryParse(Me.gvPatients.GetRowCellValue(e.RowHandle, "Age").ToString(), age)
							If flag Then
								Me.gvPatients.SetRowCellValue(e.RowHandle, "BirthDate", Me.GetBirthDateFromAge(age))
							End If
						End If
					End If
				Catch ex As Exception
					MessageBox.Show("خطأ أثناء تحديث البيانات: " + ex.Message)
				Finally
					Me.isUpdating = False
				End Try
			End If
		End Sub

		' Token: 0x060002FA RID: 762 RVA: 0x0003848C File Offset: 0x0003688C
		Private Sub bbiEdit_ItemClick(sender As Object, e As EventArgs)
			Dim view As GridView = Me.gvPatients
			view.CloseEditor()
			view.UpdateCurrentRow()
			Dim flag As Boolean = view.FocusedRowHandle >= 0
			If flag Then
				Try
					Dim id As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(view.GetFocusedRowCellValue("ID")))
					Dim name As String = view.GetFocusedRowCellValue("FullName").ToString()
					Dim phone As String = view.GetFocusedRowCellValue("PhoneNumber").ToString()
					Dim birthDate As String = view.GetFocusedRowCellValue("BirthDate").ToString()
					Dim gender As String = view.GetFocusedRowCellValue("Gender").ToString()
					Dim address As String = view.GetFocusedRowCellValue("Address").ToString()
					Dim insuranceDetails As String = view.GetFocusedRowCellValue("InsuranceDetails").ToString()
					Dim notes As String = view.GetFocusedRowCellValue("Notes").ToString()
					Dim medicalHistory As String = view.GetFocusedRowCellValue("MedicalHistory").ToString()
					Dim age As Integer
					flag = Not Integer.TryParse(view.GetFocusedRowCellValue("Age").ToString(), age)
					If flag Then
						MessageBox.Show("من فضلك أدخل عمرًا صحيحًا", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
					Else
						flag = Me.sqlconn.State = ConnectionState.Closed
						If flag Then
							Me.sqlconn.Open()
						End If
						Dim cmd As SqlCommand = New SqlCommand("UPDATE Patients SET FullName=@FullName,Age=@Age,PhoneNumber=@PhoneNumber,BirthDate=@BirthDate,Gender=@Gender,Address=@Address,InsuranceDetails=@InsuranceDetails,Notes=@Notes,MedicalHistory=@MedicalHistory WHERE ID=@ID", Me.sqlconn)
						cmd.Parameters.AddWithValue("@FullName", name)
						cmd.Parameters.AddWithValue("@Age", age)
						cmd.Parameters.AddWithValue("@PhoneNumber", phone)
						cmd.Parameters.AddWithValue("@BirthDate", birthDate)
						cmd.Parameters.AddWithValue("@Gender", gender)
						cmd.Parameters.AddWithValue("@Address", address)
						cmd.Parameters.AddWithValue("@InsuranceDetails", insuranceDetails)
						cmd.Parameters.AddWithValue("@Notes", notes)
						cmd.Parameters.AddWithValue("@MedicalHistory", medicalHistory)
						cmd.Parameters.AddWithValue("@ID", id)
						flag = cmd.ExecuteNonQuery() > 0
						If flag Then
							MessageBox.Show("تم التعديل بنجاح", "نجاح")
							Me.LoadAllPatients()
						Else
							MessageBox.Show("لم يتم العثور على السجل لتعديله.", "تحذير")
						End If
					End If
				Catch ex As Exception
					MessageBox.Show("خطأ: " + ex.Message)
				Finally
					flag = Me.sqlconn.State = ConnectionState.Open
					If flag Then
						Me.sqlconn.Close()
					End If
				End Try
			End If
		End Sub

		' Token: 0x060002FB RID: 763 RVA: 0x00038764 File Offset: 0x00036B64
		Private Sub bbiDelete_ItemClick(sender As Object, e As EventArgs)
			Dim view As GridView = Me.gvPatients
			Dim flag As Boolean = view.FocusedRowHandle >= 0
			If flag Then
				Dim id As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(view.GetFocusedRowCellValue("ID")))
				flag = MessageBox.Show("هل أنت متأكد من الحذف؟", "تأكيد", MessageBoxButtons.YesNo) = DialogResult.Yes
				If flag Then
					Try
						Dim flag2 As Boolean = Me.sqlconn.State = ConnectionState.Closed
						If flag2 Then
							Me.sqlconn.Open()
						End If
						Dim cmd As SqlCommand = New SqlCommand("DELETE FROM Patients WHERE ID = @ID", Me.sqlconn)
						cmd.Parameters.AddWithValue("@ID", id)
						flag2 = cmd.ExecuteNonQuery() > 0
						If flag2 Then
							MessageBox.Show("تم الحذف بنجاح", "نجاح")
							Me.LoadAllPatients()
						End If
					Catch ex As Exception
						MessageBox.Show("خطأ: " + ex.Message)
					Finally
						Me.sqlconn.Close()
					End Try
				End If
			End If
		End Sub

		' Token: 0x060002FC RID: 764 RVA: 0x00038888 File Offset: 0x00036C88
		Private Sub bbiexcel_ItemClick(sender As Object, e As EventArgs)
			Dim saveFileDialog As SaveFileDialog = New SaveFileDialog()
			saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
			saveFileDialog.Title = "تصدير إلى Excel"
			saveFileDialog.FileName = "المرضى_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx"
			Dim flag As Boolean = saveFileDialog.ShowDialog() = DialogResult.OK
			If flag Then
				Me.dgvPatients.ExportToXlsx(saveFileDialog.FileName)
				MessageBox.Show("تم التصدير بنجاح إلى Excel", "تم", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
			End If
		End Sub

		' Token: 0x060002FD RID: 765 RVA: 0x00038910 File Offset: 0x00036D10
		Private Sub dgvAppointmentsbbiPrintPreview_ItemClick(sender As Object, e As EventArgs)
			Me.dgvPatients.ShowPrintPreview()
		End Sub

		' Token: 0x0400012F RID: 303
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000131 RID: 305
		<AccessedThroughProperty("dgvPatients")>
		Private _dgvPatients As GridControl

		' Token: 0x04000132 RID: 306
		<AccessedThroughProperty("gvPatients")>
		Private _gvPatients As GridView

		' Token: 0x04000133 RID: 307
		<AccessedThroughProperty("GroupControl3")>
		Private _GroupControl3 As GroupControl

		' Token: 0x04000134 RID: 308
		<AccessedThroughProperty("btnexcel")>
		Private _btnexcel As SimpleButton

		' Token: 0x04000135 RID: 309
		<AccessedThroughProperty("btnRefresh")>
		Private _btnRefresh As SimpleButton

		' Token: 0x04000136 RID: 310
		<AccessedThroughProperty("btnprint")>
		Private _btnprint As SimpleButton

		' Token: 0x04000137 RID: 311
		<AccessedThroughProperty("btnDelete")>
		Private _btnDelete As SimpleButton

		' Token: 0x04000138 RID: 312
		<AccessedThroughProperty("btnEdit")>
		Private _btnEdit As SimpleButton

		' Token: 0x04000139 RID: 313
		Private sqlconn As SqlConnection

		' Token: 0x0400013A RID: 314
		Private isUpdating As Boolean
	End Class
End Namespace
