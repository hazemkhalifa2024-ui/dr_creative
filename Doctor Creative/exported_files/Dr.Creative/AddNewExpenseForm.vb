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
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Mask
Imports Dr.Creative.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000015 RID: 21
	<DesignerGenerated()>
	Public Partial Class AddNewExpenseForm
		Inherits XtraForm

		' Token: 0x06000172 RID: 370 RVA: 0x0002AD3C File Offset: 0x0002913C
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.AddNewExpenseForm_Load
			AddNewExpenseForm.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000173 RID: 371 RVA: 0x0002AD74 File Offset: 0x00029174
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = AddNewExpenseForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = AddNewExpenseForm.__ENCList.Count = AddNewExpenseForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = AddNewExpenseForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = AddNewExpenseForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								AddNewExpenseForm.__ENCList(num) = AddNewExpenseForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					AddNewExpenseForm.__ENCList.RemoveRange(num, AddNewExpenseForm.__ENCList.Count - num)
					AddNewExpenseForm.__ENCList.Capacity = AddNewExpenseForm.__ENCList.Count
				End If
				AddNewExpenseForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x1700007C RID: 124
		' (get) Token: 0x06000176 RID: 374 RVA: 0x0002BC18 File Offset: 0x0002A018
		' (set) Token: 0x06000177 RID: 375 RVA: 0x0002BC30 File Offset: 0x0002A030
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

		' Token: 0x1700007D RID: 125
		' (get) Token: 0x06000178 RID: 376 RVA: 0x0002BC3C File Offset: 0x0002A03C
		' (set) Token: 0x06000179 RID: 377 RVA: 0x0002BC54 File Offset: 0x0002A054
		Friend Overridable Property cmbCategory As ComboBoxEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._cmbCategory
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As ComboBoxEdit)
				Me._cmbCategory = value
			End Set
		End Property

		' Token: 0x1700007E RID: 126
		' (get) Token: 0x0600017A RID: 378 RVA: 0x0002BC60 File Offset: 0x0002A060
		' (set) Token: 0x0600017B RID: 379 RVA: 0x0002BC78 File Offset: 0x0002A078
		Friend Overridable Property txtExpense As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtExpense
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtExpense = value
			End Set
		End Property

		' Token: 0x1700007F RID: 127
		' (get) Token: 0x0600017C RID: 380 RVA: 0x0002BC84 File Offset: 0x0002A084
		' (set) Token: 0x0600017D RID: 381 RVA: 0x0002BC9C File Offset: 0x0002A09C
		Friend Overridable Property txtPaid As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtPaid
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtPaid = value
			End Set
		End Property

		' Token: 0x17000080 RID: 128
		' (get) Token: 0x0600017E RID: 382 RVA: 0x0002BCA8 File Offset: 0x0002A0A8
		' (set) Token: 0x0600017F RID: 383 RVA: 0x0002BCC0 File Offset: 0x0002A0C0
		Friend Overridable Property TxtDateTime As DateEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._TxtDateTime
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As DateEdit)
				Me._TxtDateTime = value
			End Set
		End Property

		' Token: 0x17000081 RID: 129
		' (get) Token: 0x06000180 RID: 384 RVA: 0x0002BCCC File Offset: 0x0002A0CC
		' (set) Token: 0x06000181 RID: 385 RVA: 0x0002BCE4 File Offset: 0x0002A0E4
		Friend Overridable Property TxtUserName As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._TxtUserName
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._TxtUserName = value
			End Set
		End Property

		' Token: 0x17000082 RID: 130
		' (get) Token: 0x06000182 RID: 386 RVA: 0x0002BCF0 File Offset: 0x0002A0F0
		' (set) Token: 0x06000183 RID: 387 RVA: 0x0002BD08 File Offset: 0x0002A108
		Friend Overridable Property btnAddExpensesCategory As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnAddExpensesCategory
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnAddExpensesCategory_Click
				Dim flag As Boolean = Me._btnAddExpensesCategory IsNot Nothing
				If flag Then
					RemoveHandler Me._btnAddExpensesCategory.Click, eventHandler
				End If
				Me._btnAddExpensesCategory = value
				flag = Me._btnAddExpensesCategory IsNot Nothing
				If flag Then
					AddHandler Me._btnAddExpensesCategory.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000083 RID: 131
		' (get) Token: 0x06000184 RID: 388 RVA: 0x0002BD68 File Offset: 0x0002A168
		' (set) Token: 0x06000185 RID: 389 RVA: 0x0002BD80 File Offset: 0x0002A180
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

		' Token: 0x17000084 RID: 132
		' (get) Token: 0x06000186 RID: 390 RVA: 0x0002BD8C File Offset: 0x0002A18C
		' (set) Token: 0x06000187 RID: 391 RVA: 0x0002BDA4 File Offset: 0x0002A1A4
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

		' Token: 0x17000085 RID: 133
		' (get) Token: 0x06000188 RID: 392 RVA: 0x0002BDB0 File Offset: 0x0002A1B0
		' (set) Token: 0x06000189 RID: 393 RVA: 0x0002BDC8 File Offset: 0x0002A1C8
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

		' Token: 0x17000086 RID: 134
		' (get) Token: 0x0600018A RID: 394 RVA: 0x0002BDD4 File Offset: 0x0002A1D4
		' (set) Token: 0x0600018B RID: 395 RVA: 0x0002BDEC File Offset: 0x0002A1EC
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

		' Token: 0x17000087 RID: 135
		' (get) Token: 0x0600018C RID: 396 RVA: 0x0002BDF8 File Offset: 0x0002A1F8
		' (set) Token: 0x0600018D RID: 397 RVA: 0x0002BE10 File Offset: 0x0002A210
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

		' Token: 0x17000088 RID: 136
		' (get) Token: 0x0600018E RID: 398 RVA: 0x0002BE1C File Offset: 0x0002A21C
		' (set) Token: 0x0600018F RID: 399 RVA: 0x0002BE34 File Offset: 0x0002A234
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

		' Token: 0x17000089 RID: 137
		' (get) Token: 0x06000190 RID: 400 RVA: 0x0002BE40 File Offset: 0x0002A240
		' (set) Token: 0x06000191 RID: 401 RVA: 0x0002BE58 File Offset: 0x0002A258
		Friend Overridable Property BtnAddExpense As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._BtnAddExpense
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.BtnAddExpense_Click
				Dim flag As Boolean = Me._BtnAddExpense IsNot Nothing
				If flag Then
					RemoveHandler Me._BtnAddExpense.Click, eventHandler
				End If
				Me._BtnAddExpense = value
				flag = Me._BtnAddExpense IsNot Nothing
				If flag Then
					AddHandler Me._BtnAddExpense.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x06000192 RID: 402 RVA: 0x0002BEB8 File Offset: 0x0002A2B8
		Private Sub AddNewExpenseForm_Load(sender As Object, e As EventArgs)
			Me.TxtDateTime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
			Me.TxtUserName.Text = MyProject.Forms.Form1.lblusername.Text
			Me.LoadExpenseCategories()
			Me.GenerateNewID()
		End Sub

		' Token: 0x06000193 RID: 403 RVA: 0x0002BF14 File Offset: 0x0002A314
		Private Sub LoadExpenseCategories()
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim query As String = "SELECT Category FROM ExpensesCategory"
				Dim comm As SqlCommand = New SqlCommand(query, Me.sqlconn)
				Try
					Dim reader As SqlDataReader = comm.ExecuteReader()
					Try
						Me.cmbCategory.Properties.Items.Clear()
						While reader.Read()
							Me.cmbCategory.Properties.Items.Add(reader("Category").ToString())
						End While
					Finally
						flag = reader IsNot Nothing
						If flag Then
							CType(reader, IDisposable).Dispose()
						End If
					End Try
				Finally
					flag = comm IsNot Nothing
					If flag Then
						CType(comm, IDisposable).Dispose()
					End If
				End Try
			Catch ex As Exception
				Interaction.MsgBox("حدث خطأ أثناء تحميل الفئات: " + ex.Message, MsgBoxStyle.OkOnly, "خطأ")
			Finally
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag Then
					Me.sqlconn.Close()
				End If
			End Try
		End Sub

		' Token: 0x06000194 RID: 404 RVA: 0x0002C068 File Offset: 0x0002A468
		Private Sub GenerateNewID()
			Try
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Closed
				If flag Then
					Me.sqlconn.Open()
				End If
				Dim query As String = "SELECT ISNULL(MAX(ID), 0) + 1 FROM Expenses"
				Dim comm As SqlCommand = New SqlCommand(query, Me.sqlconn)
				Try
					Dim newID As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(comm.ExecuteScalar()))
					Me.txtID.Text = newID.ToString()
				Finally
					flag = comm IsNot Nothing
					If flag Then
						CType(comm, IDisposable).Dispose()
					End If
				End Try
			Catch ex As Exception
				Interaction.MsgBox("حدث خطأ أثناء توليد ID: " + ex.Message, MsgBoxStyle.OkOnly, "خطأ")
			Finally
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag Then
					Me.sqlconn.Close()
				End If
			End Try
		End Sub

		' Token: 0x06000195 RID: 405 RVA: 0x0002C168 File Offset: 0x0002A568
		Private Sub BtnAddExpense_Click(sender As Object, e As EventArgs)
			Try
				Dim flag As Boolean
				If Not String.IsNullOrWhiteSpace(Me.txtExpense.Text) AndAlso Not String.IsNullOrWhiteSpace(Me.txtPaid.Text) Then
					If Me.cmbCategory.SelectedIndex <> -1 Then
						flag = False
						GoTo IL_003A
					End If
				End If
				flag = True
				IL_003A:
				Dim flag2 As Boolean = flag
				If flag2 Then
					Interaction.MsgBox("يرجى ملء جميع الحقول!", MsgBoxStyle.Information, "تحذير")
				Else
					flag2 = Me.sqlconn.State = ConnectionState.Closed
					If flag2 Then
						Me.sqlconn.Open()
					End If
					Dim InsertQuery As String = "INSERT INTO Expenses (ID, Expense, ExpenseCategory, Paid, DateTime, UserName) VALUES (@ID, @Expense, @ExpenseCategory, @Paid, @DateTime, @UserName)"
					Dim comm As SqlCommand = New SqlCommand(InsertQuery, Me.sqlconn)
					Try
						comm.Parameters.AddWithValue("@ID", Convert.ToInt32(Me.txtID.Text))
						comm.Parameters.AddWithValue("@Expense", Me.txtExpense.Text)
						comm.Parameters.AddWithValue("@ExpenseCategory", Me.cmbCategory.SelectedItem.ToString())
						comm.Parameters.AddWithValue("@Paid", Convert.ToDecimal(-Conversions.ToDouble(Me.txtPaid.Text)))
						comm.Parameters.AddWithValue("@UserName", Me.TxtUserName.Text)
						comm.Parameters.AddWithValue("@DateTime", Convert.ToDateTime(Me.TxtDateTime.Text))
						comm.ExecuteNonQuery()
						Interaction.MsgBox("تمت إضافة المصروف بنجاح! : ", MsgBoxStyle.Information, "نجاح")
					Finally
						flag2 = comm IsNot Nothing
						If flag2 Then
							CType(comm, IDisposable).Dispose()
						End If
					End Try
					Me.txtExpense.Text = ""
					Me.txtPaid.Text = ""
					Me.cmbCategory.SelectedIndex = -1
					Me.GenerateNewID()
				End If
			Catch ex As Exception
				Interaction.MsgBox("حدث خطأ أثناء الإضافة: " + ex.Message, MsgBoxStyle.OkOnly, "خطأ")
			Finally
				Dim flag2 As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag2 Then
					Me.sqlconn.Close()
				End If
			End Try
		End Sub

		' Token: 0x06000196 RID: 406 RVA: 0x0002C3D8 File Offset: 0x0002A7D8
		Private Sub btnAddExpensesCategory_Click(sender As Object, e As EventArgs)
			MyProject.Forms.AddExpenseCategory.Show()
		End Sub

		' Token: 0x04000094 RID: 148
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000096 RID: 150
		<AccessedThroughProperty("txtID")>
		Private _txtID As TextEdit

		' Token: 0x04000097 RID: 151
		<AccessedThroughProperty("cmbCategory")>
		Private _cmbCategory As ComboBoxEdit

		' Token: 0x04000098 RID: 152
		<AccessedThroughProperty("txtExpense")>
		Private _txtExpense As TextEdit

		' Token: 0x04000099 RID: 153
		<AccessedThroughProperty("txtPaid")>
		Private _txtPaid As TextEdit

		' Token: 0x0400009A RID: 154
		<AccessedThroughProperty("TxtDateTime")>
		Private _TxtDateTime As DateEdit

		' Token: 0x0400009B RID: 155
		<AccessedThroughProperty("TxtUserName")>
		Private _TxtUserName As TextEdit

		' Token: 0x0400009C RID: 156
		<AccessedThroughProperty("btnAddExpensesCategory")>
		Private _btnAddExpensesCategory As SimpleButton

		' Token: 0x0400009D RID: 157
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x0400009E RID: 158
		<AccessedThroughProperty("LabelControl2")>
		Private _LabelControl2 As LabelControl

		' Token: 0x0400009F RID: 159
		<AccessedThroughProperty("LabelControl3")>
		Private _LabelControl3 As LabelControl

		' Token: 0x040000A0 RID: 160
		<AccessedThroughProperty("LabelControl4")>
		Private _LabelControl4 As LabelControl

		' Token: 0x040000A1 RID: 161
		<AccessedThroughProperty("LabelControl5")>
		Private _LabelControl5 As LabelControl

		' Token: 0x040000A2 RID: 162
		<AccessedThroughProperty("LabelControl6")>
		Private _LabelControl6 As LabelControl

		' Token: 0x040000A3 RID: 163
		<AccessedThroughProperty("BtnAddExpense")>
		Private _BtnAddExpense As SimpleButton

		' Token: 0x040000A4 RID: 164
		Private sqlconn As SqlConnection
	End Class
End Namespace
