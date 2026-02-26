Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.XtraEditors
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200000E RID: 14
	<DesignerGenerated()>
	Public Partial Class Waitingform
		Inherits XtraForm

		' Token: 0x060000CB RID: 203 RVA: 0x00025BB8 File Offset: 0x00023FB8
		<DebuggerNonUserCode()>
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.Waitingform_Load
			Waitingform.__ENCAddToList(Me)
			Me.InitializeComponent()
		End Sub

		' Token: 0x060000CC RID: 204 RVA: 0x00025BE4 File Offset: 0x00023FE4
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = Waitingform.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = Waitingform.__ENCList.Count = Waitingform.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = Waitingform.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = Waitingform.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								Waitingform.__ENCList(num) = Waitingform.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					Waitingform.__ENCList.RemoveRange(num, Waitingform.__ENCList.Count - num)
					Waitingform.__ENCList.Capacity = Waitingform.__ENCList.Count
				End If
				Waitingform.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000046 RID: 70
		' (get) Token: 0x060000CF RID: 207 RVA: 0x00026000 File Offset: 0x00024400
		' (set) Token: 0x060000D0 RID: 208 RVA: 0x00026018 File Offset: 0x00024418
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

		' Token: 0x17000047 RID: 71
		' (get) Token: 0x060000D1 RID: 209 RVA: 0x00026024 File Offset: 0x00024424
		' (set) Token: 0x060000D2 RID: 210 RVA: 0x0002603C File Offset: 0x0002443C
		Public Overridable Property lblNextAppointment As LabelControl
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

		' Token: 0x17000048 RID: 72
		' (get) Token: 0x060000D3 RID: 211 RVA: 0x00026048 File Offset: 0x00024448
		' (set) Token: 0x060000D4 RID: 212 RVA: 0x00026060 File Offset: 0x00024460
		Public Overridable Property lblCurrentAppointment As LabelControl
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

		' Token: 0x060000D5 RID: 213 RVA: 0x0002606C File Offset: 0x0002446C
		Private Sub Waitingform_Load(sender As Object, e As EventArgs)
		End Sub

		' Token: 0x04000050 RID: 80
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000052 RID: 82
		<AccessedThroughProperty("GroupControl1")>
		Private _GroupControl1 As GroupControl

		' Token: 0x04000053 RID: 83
		<AccessedThroughProperty("lblNextAppointment")>
		Private _lblNextAppointment As LabelControl

		' Token: 0x04000054 RID: 84
		<AccessedThroughProperty("lblCurrentAppointment")>
		Private _lblCurrentAppointment As LabelControl
	End Class
End Namespace
