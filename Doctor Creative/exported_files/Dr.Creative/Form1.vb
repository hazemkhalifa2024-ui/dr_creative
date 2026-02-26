Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraEditors
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200000B RID: 11
	<DesignerGenerated()>
	Public Partial Class Form1
		Inherits RibbonForm

		' Token: 0x0600005C RID: 92 RVA: 0x00022140 File Offset: 0x00020540
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.Form1_Load
			Form1.__ENCAddToList(Me)
			Me.components = Nothing
			Me.InitializeComponent()
		End Sub

		' Token: 0x0600005D RID: 93 RVA: 0x00022174 File Offset: 0x00020574
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = Form1.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = Form1.__ENCList.Count = Form1.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = Form1.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = Form1.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								Form1.__ENCList(num) = Form1.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					Form1.__ENCList.RemoveRange(num, Form1.__ENCList.Count - num)
					Form1.__ENCList.Capacity = Form1.__ENCList.Count
				End If
				Form1.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000021 RID: 33
		' (get) Token: 0x06000060 RID: 96 RVA: 0x00022B4C File Offset: 0x00020F4C
		' (set) Token: 0x06000061 RID: 97 RVA: 0x00022B64 File Offset: 0x00020F64
		Friend Overridable Property SimpleButton9 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton9
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Me._SimpleButton9 = value
			End Set
		End Property

		' Token: 0x17000022 RID: 34
		' (get) Token: 0x06000062 RID: 98 RVA: 0x00022B70 File Offset: 0x00020F70
		' (set) Token: 0x06000063 RID: 99 RVA: 0x00022B88 File Offset: 0x00020F88
		Friend Overridable Property SimpleButton8 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton8
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton8_Click
				Dim flag As Boolean = Me._SimpleButton8 IsNot Nothing
				If flag Then
					RemoveHandler Me._SimpleButton8.Click, eventHandler
				End If
				Me._SimpleButton8 = value
				flag = Me._SimpleButton8 IsNot Nothing
				If flag Then
					AddHandler Me._SimpleButton8.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000023 RID: 35
		' (get) Token: 0x06000064 RID: 100 RVA: 0x00022BE8 File Offset: 0x00020FE8
		' (set) Token: 0x06000065 RID: 101 RVA: 0x00022C00 File Offset: 0x00021000
		Friend Overridable Property SimpleButton7 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton7
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton7_Click
				Dim flag As Boolean = Me._SimpleButton7 IsNot Nothing
				If flag Then
					RemoveHandler Me._SimpleButton7.Click, eventHandler
				End If
				Me._SimpleButton7 = value
				flag = Me._SimpleButton7 IsNot Nothing
				If flag Then
					AddHandler Me._SimpleButton7.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000024 RID: 36
		' (get) Token: 0x06000066 RID: 102 RVA: 0x00022C60 File Offset: 0x00021060
		' (set) Token: 0x06000067 RID: 103 RVA: 0x00022C78 File Offset: 0x00021078
		Friend Overridable Property SimpleButton6 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton6
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton6_Click
				Dim flag As Boolean = Me._SimpleButton6 IsNot Nothing
				If flag Then
					RemoveHandler Me._SimpleButton6.Click, eventHandler
				End If
				Me._SimpleButton6 = value
				flag = Me._SimpleButton6 IsNot Nothing
				If flag Then
					AddHandler Me._SimpleButton6.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000025 RID: 37
		' (get) Token: 0x06000068 RID: 104 RVA: 0x00022CD8 File Offset: 0x000210D8
		' (set) Token: 0x06000069 RID: 105 RVA: 0x00022CF0 File Offset: 0x000210F0
		Friend Overridable Property SimpleButton4 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton4
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton4_Click
				Dim flag As Boolean = Me._SimpleButton4 IsNot Nothing
				If flag Then
					RemoveHandler Me._SimpleButton4.Click, eventHandler
				End If
				Me._SimpleButton4 = value
				flag = Me._SimpleButton4 IsNot Nothing
				If flag Then
					AddHandler Me._SimpleButton4.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000026 RID: 38
		' (get) Token: 0x0600006A RID: 106 RVA: 0x00022D50 File Offset: 0x00021150
		' (set) Token: 0x0600006B RID: 107 RVA: 0x00022D68 File Offset: 0x00021168
		Friend Overridable Property SimpleButton5 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton5
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton5_Click
				Dim flag As Boolean = Me._SimpleButton5 IsNot Nothing
				If flag Then
					RemoveHandler Me._SimpleButton5.Click, eventHandler
				End If
				Me._SimpleButton5 = value
				flag = Me._SimpleButton5 IsNot Nothing
				If flag Then
					AddHandler Me._SimpleButton5.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000027 RID: 39
		' (get) Token: 0x0600006C RID: 108 RVA: 0x00022DC8 File Offset: 0x000211C8
		' (set) Token: 0x0600006D RID: 109 RVA: 0x00022DE0 File Offset: 0x000211E0
		Friend Overridable Property SimpleButton3 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton3
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton3_Click
				Dim flag As Boolean = Me._SimpleButton3 IsNot Nothing
				If flag Then
					RemoveHandler Me._SimpleButton3.Click, eventHandler
				End If
				Me._SimpleButton3 = value
				flag = Me._SimpleButton3 IsNot Nothing
				If flag Then
					AddHandler Me._SimpleButton3.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000028 RID: 40
		' (get) Token: 0x0600006E RID: 110 RVA: 0x00022E40 File Offset: 0x00021240
		' (set) Token: 0x0600006F RID: 111 RVA: 0x00022E58 File Offset: 0x00021258
		Friend Overridable Property SimpleButton2 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton2
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton2_Click
				Dim flag As Boolean = Me._SimpleButton2 IsNot Nothing
				If flag Then
					RemoveHandler Me._SimpleButton2.Click, eventHandler
				End If
				Me._SimpleButton2 = value
				flag = Me._SimpleButton2 IsNot Nothing
				If flag Then
					AddHandler Me._SimpleButton2.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000029 RID: 41
		' (get) Token: 0x06000070 RID: 112 RVA: 0x00022EB8 File Offset: 0x000212B8
		' (set) Token: 0x06000071 RID: 113 RVA: 0x00022ED0 File Offset: 0x000212D0
		Friend Overridable Property SimpleButton1 As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._SimpleButton1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.SimpleButton1_Click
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

		' Token: 0x1700002A RID: 42
		' (get) Token: 0x06000072 RID: 114 RVA: 0x00022F30 File Offset: 0x00021330
		' (set) Token: 0x06000073 RID: 115 RVA: 0x00022F48 File Offset: 0x00021348
		Friend Overridable Property lblusername As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._lblusername
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._lblusername = value
			End Set
		End Property

		' Token: 0x1700002B RID: 43
		' (get) Token: 0x06000074 RID: 116 RVA: 0x00022F54 File Offset: 0x00021354
		' (set) Token: 0x06000075 RID: 117 RVA: 0x00022F6C File Offset: 0x0002136C
		Friend Overridable Property lbluserrole As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._lbluserrole
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._lbluserrole = value
			End Set
		End Property

		' Token: 0x06000076 RID: 118 RVA: 0x00022F78 File Offset: 0x00021378
		Private Sub SimpleButton4_Click(sender As Object, e As EventArgs)
			MyProject.Forms.ExpensesForm.Show()
		End Sub

		' Token: 0x06000077 RID: 119 RVA: 0x00022F8C File Offset: 0x0002138C
		Private Sub Form1_Load(sender As Object, e As EventArgs)
			Me.lblusername.Text = AppSession.CurrentUsername
			Me.lbluserrole.Text = AppSession.CurrentUserRole
		End Sub

		' Token: 0x06000078 RID: 120 RVA: 0x00022FB4 File Offset: 0x000213B4
		Private Sub SimpleButton5_Click(sender As Object, e As EventArgs)
			MyProject.Forms.AddNewExpenseForm.Show()
		End Sub

		' Token: 0x06000079 RID: 121 RVA: 0x00022FC8 File Offset: 0x000213C8
		Private Sub SimpleButton6_Click(sender As Object, e As EventArgs)
			MyProject.Forms.AddPatientForm.Show()
		End Sub

		' Token: 0x0600007A RID: 122 RVA: 0x00022FDC File Offset: 0x000213DC
		Private Sub SimpleButton7_Click(sender As Object, e As EventArgs)
			MyProject.Forms.SearchPatientForm.Show()
		End Sub

		' Token: 0x0600007B RID: 123 RVA: 0x00022FF0 File Offset: 0x000213F0
		Private Sub SimpleButton1_Click(sender As Object, e As EventArgs)
			MyProject.Forms.QuickBookingForm.Show()
		End Sub

		' Token: 0x0600007C RID: 124 RVA: 0x00023004 File Offset: 0x00021404
		Private Sub SimpleButton3_Click(sender As Object, e As EventArgs)
			MyProject.Forms.WaitingListForm.Show()
		End Sub

		' Token: 0x0600007D RID: 125 RVA: 0x00023018 File Offset: 0x00021418
		Private Sub SimpleButton2_Click(sender As Object, e As EventArgs)
			MyProject.Forms.Waitingform.Show()
		End Sub

		' Token: 0x0600007E RID: 126 RVA: 0x0002302C File Offset: 0x0002142C
		Private Sub SimpleButton8_Click(sender As Object, e As EventArgs)
			MyProject.Forms.MediciensFRM.Show()
		End Sub

		' Token: 0x04000023 RID: 35
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000025 RID: 37
		<AccessedThroughProperty("SimpleButton9")>
		Private _SimpleButton9 As SimpleButton

		' Token: 0x04000026 RID: 38
		<AccessedThroughProperty("SimpleButton8")>
		Private _SimpleButton8 As SimpleButton

		' Token: 0x04000027 RID: 39
		<AccessedThroughProperty("SimpleButton7")>
		Private _SimpleButton7 As SimpleButton

		' Token: 0x04000028 RID: 40
		<AccessedThroughProperty("SimpleButton6")>
		Private _SimpleButton6 As SimpleButton

		' Token: 0x04000029 RID: 41
		<AccessedThroughProperty("SimpleButton4")>
		Private _SimpleButton4 As SimpleButton

		' Token: 0x0400002A RID: 42
		<AccessedThroughProperty("SimpleButton5")>
		Private _SimpleButton5 As SimpleButton

		' Token: 0x0400002B RID: 43
		<AccessedThroughProperty("SimpleButton3")>
		Private _SimpleButton3 As SimpleButton

		' Token: 0x0400002C RID: 44
		<AccessedThroughProperty("SimpleButton2")>
		Private _SimpleButton2 As SimpleButton

		' Token: 0x0400002D RID: 45
		<AccessedThroughProperty("SimpleButton1")>
		Private _SimpleButton1 As SimpleButton

		' Token: 0x0400002E RID: 46
		<AccessedThroughProperty("lblusername")>
		Private _lblusername As LabelControl

		' Token: 0x0400002F RID: 47
		<AccessedThroughProperty("lbluserrole")>
		Private _lbluserrole As LabelControl
	End Class
End Namespace
