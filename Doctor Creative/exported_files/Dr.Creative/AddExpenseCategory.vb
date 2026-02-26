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
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000014 RID: 20
	<DesignerGenerated()>
	Public Partial Class AddExpenseCategory
		Inherits XtraForm

		' Token: 0x06000166 RID: 358 RVA: 0x0002A6A4 File Offset: 0x00028AA4
		Public Sub New()
			AddExpenseCategory.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000167 RID: 359 RVA: 0x0002A6C8 File Offset: 0x00028AC8
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = AddExpenseCategory.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = AddExpenseCategory.__ENCList.Count = AddExpenseCategory.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = AddExpenseCategory.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = AddExpenseCategory.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								AddExpenseCategory.__ENCList(num) = AddExpenseCategory.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					AddExpenseCategory.__ENCList.RemoveRange(num, AddExpenseCategory.__ENCList.Count - num)
					AddExpenseCategory.__ENCList.Capacity = AddExpenseCategory.__ENCList.Count
				End If
				AddExpenseCategory.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000079 RID: 121
		' (get) Token: 0x0600016A RID: 362 RVA: 0x0002AB24 File Offset: 0x00028F24
		' (set) Token: 0x0600016B RID: 363 RVA: 0x0002AB3C File Offset: 0x00028F3C
		Friend Overridable Property txtCategory As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtCategory
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtCategory = value
			End Set
		End Property

		' Token: 0x1700007A RID: 122
		' (get) Token: 0x0600016C RID: 364 RVA: 0x0002AB48 File Offset: 0x00028F48
		' (set) Token: 0x0600016D RID: 365 RVA: 0x0002AB60 File Offset: 0x00028F60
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

		' Token: 0x1700007B RID: 123
		' (get) Token: 0x0600016E RID: 366 RVA: 0x0002AB6C File Offset: 0x00028F6C
		' (set) Token: 0x0600016F RID: 367 RVA: 0x0002AB84 File Offset: 0x00028F84
		Friend Overridable Property btnsave As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnsave
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnsave_Click_1
				Dim flag As Boolean = Me._btnsave IsNot Nothing
				If flag Then
					RemoveHandler Me._btnsave.Click, eventHandler
				End If
				Me._btnsave = value
				flag = Me._btnsave IsNot Nothing
				If flag Then
					AddHandler Me._btnsave.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x06000170 RID: 368 RVA: 0x0002ABE4 File Offset: 0x00028FE4
		Private Sub btnsave_Click_1(sender As Object, e As EventArgs)
			Try
				Dim flag As Boolean = String.IsNullOrWhiteSpace(Me.txtCategory.Text)
				If flag Then
					Interaction.MsgBox("يرجى ملء جميع الحقول!", MsgBoxStyle.OkOnly, "تحذير")
				Else
					flag = Me.sqlconn.State = ConnectionState.Closed
					If flag Then
						Me.sqlconn.Open()
					End If
					Dim InsertQuery As String = "INSERT INTO ExpensesCategory (Category) VALUES (@Category)"
					Dim comm As SqlCommand = New SqlCommand(InsertQuery, Me.sqlconn)
					Try
						comm.Parameters.AddWithValue("@Category", Me.txtCategory.Text)
						comm.ExecuteNonQuery()
						Interaction.MsgBox("تمت الإضافة بنجاح!", MsgBoxStyle.Information, "نجاح")
					Finally
						flag = comm IsNot Nothing
						If flag Then
							CType(comm, IDisposable).Dispose()
						End If
					End Try
					Me.txtCategory.Text = ""
				End If
			Catch ex As Exception
				Interaction.MsgBox("حدث خطأ أثناء الإضافة: " + ex.Message, MsgBoxStyle.OkOnly, "خطأ")
			Finally
				Dim flag As Boolean = Me.sqlconn.State = ConnectionState.Open
				If flag Then
					Me.sqlconn.Close()
				End If
			End Try
		End Sub

		' Token: 0x0400008E RID: 142
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000090 RID: 144
		<AccessedThroughProperty("txtCategory")>
		Private _txtCategory As TextEdit

		' Token: 0x04000091 RID: 145
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x04000092 RID: 146
		<AccessedThroughProperty("btnsave")>
		Private _btnsave As SimpleButton

		' Token: 0x04000093 RID: 147
		Private sqlconn As SqlConnection
	End Class
End Namespace
