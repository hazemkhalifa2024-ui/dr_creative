Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraEditors
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200000C RID: 12
	<DesignerGenerated()>
	Public Partial Class ActivationForm
		Inherits XtraForm

		' Token: 0x06000080 RID: 128 RVA: 0x00023050 File Offset: 0x00021450
		<DebuggerNonUserCode()>
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.ActivationForm_Load
			ActivationForm.__ENCAddToList(Me)
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000081 RID: 129 RVA: 0x0002307C File Offset: 0x0002147C
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = ActivationForm.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = ActivationForm.__ENCList.Count = ActivationForm.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = ActivationForm.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = ActivationForm.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								ActivationForm.__ENCList(num) = ActivationForm.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					ActivationForm.__ENCList.RemoveRange(num, ActivationForm.__ENCList.Count - num)
					ActivationForm.__ENCList.Capacity = ActivationForm.__ENCList.Count
				End If
				ActivationForm.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x1700002C RID: 44
		' (get) Token: 0x06000084 RID: 132 RVA: 0x000235A4 File Offset: 0x000219A4
		' (set) Token: 0x06000085 RID: 133 RVA: 0x000235BC File Offset: 0x000219BC
		Friend Overridable Property lblstatus As LabelControl
			<DebuggerNonUserCode()>
			Get
				Return Me._lblstatus
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As LabelControl)
				Me._lblstatus = value
			End Set
		End Property

		' Token: 0x1700002D RID: 45
		' (get) Token: 0x06000086 RID: 134 RVA: 0x000235C8 File Offset: 0x000219C8
		' (set) Token: 0x06000087 RID: 135 RVA: 0x000235E0 File Offset: 0x000219E0
		Friend Overridable Property txtDeviceID As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtDeviceID
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtDeviceID = value
			End Set
		End Property

		' Token: 0x1700002E RID: 46
		' (get) Token: 0x06000088 RID: 136 RVA: 0x000235EC File Offset: 0x000219EC
		' (set) Token: 0x06000089 RID: 137 RVA: 0x00023604 File Offset: 0x00021A04
		Friend Overridable Property txtSerial As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtSerial
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtSerial = value
			End Set
		End Property

		' Token: 0x1700002F RID: 47
		' (get) Token: 0x0600008A RID: 138 RVA: 0x00023610 File Offset: 0x00021A10
		' (set) Token: 0x0600008B RID: 139 RVA: 0x00023628 File Offset: 0x00021A28
		Friend Overridable Property btnCopyID As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnCopyID
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnCopyID_Click
				Dim flag As Boolean = Me._btnCopyID IsNot Nothing
				If flag Then
					RemoveHandler Me._btnCopyID.Click, eventHandler
				End If
				Me._btnCopyID = value
				flag = Me._btnCopyID IsNot Nothing
				If flag Then
					AddHandler Me._btnCopyID.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000030 RID: 48
		' (get) Token: 0x0600008C RID: 140 RVA: 0x00023688 File Offset: 0x00021A88
		' (set) Token: 0x0600008D RID: 141 RVA: 0x000236A0 File Offset: 0x00021AA0
		Friend Overridable Property btnActivate As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnActivate
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnactivate_Click
				Dim flag As Boolean = Me._btnActivate IsNot Nothing
				If flag Then
					RemoveHandler Me._btnActivate.Click, eventHandler
				End If
				Me._btnActivate = value
				flag = Me._btnActivate IsNot Nothing
				If flag Then
					AddHandler Me._btnActivate.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x0600008E RID: 142 RVA: 0x00023700 File Offset: 0x00021B00
		Private Sub btnactivate_Click(sender As Object, e As EventArgs)
			Dim inputKey As String = Me.txtSerial.Text.Trim()
			Dim flag As Boolean = String.IsNullOrEmpty(inputKey)
			If flag Then
				MessageBox.Show("يرجى إدخال مفتاح الترخيص.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
			Else
				flag = LicenseHelper.ValidateLicenseKey(inputKey)
				If flag Then
					MySettingsProperty.Settings.LicenseKey = inputKey
					MySettingsProperty.Settings.Save()
					MessageBox.Show("تم تسجيل الترخيص بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
					Me.lblstatus.Text = "✅ البرنامج مفعل"
				Else
					MessageBox.Show("مفتاح الترخيص غير صحيح.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				End If
			End If
		End Sub

		' Token: 0x0600008F RID: 143 RVA: 0x000237A0 File Offset: 0x00021BA0
		Private Sub ActivationForm_Load(sender As Object, e As EventArgs)
			Me.txtDeviceID.Text = Me.GenerateAdminMessage()
			Me.checklicese()
		End Sub

		' Token: 0x06000090 RID: 144 RVA: 0x000237C0 File Offset: 0x00021BC0
		Private Sub checklicese()
			Dim savedKey As String = MySettingsProperty.Settings.LicenseKey
			Dim hardwareID As String = LicenseHelper.GetHardwareID()
			Dim trialCount As Integer = CInt(Math.Round(MySettingsProperty.Settings.TrialRuns))
			Dim flag As Boolean = Not String.IsNullOrEmpty(savedKey) AndAlso LicenseHelper.ValidateLicenseKey(savedKey)
			If flag Then
				Me.lblstatus.Text = "✅ البرنامج مفعل"
				Me.lblstatus.ForeColor = Color.Green
			Else
				flag = trialCount > 0
				If flag Then
					Me.lblstatus.Text = "⏳ فترة تجريبية متبقية: " + Conversions.ToString(trialCount) + " تشغيل"
					Me.lblstatus.ForeColor = Color.Orange
				Else
					Me.lblstatus.Text = "❌ لم يتم تفعيل البرنامج"
					Me.lblstatus.ForeColor = Color.Red
					MessageBox.Show("انتهت الفترة التجريبية، يرجى إدخال مفتاح الترخيص.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
				End If
			End If
		End Sub

		' Token: 0x06000091 RID: 145 RVA: 0x000238A8 File Offset: 0x00021CA8
		Private Function GenerateAdminMessage() As String
			Return LicenseHelper.GetHardwareID()
		End Function

		' Token: 0x06000092 RID: 146 RVA: 0x000238C4 File Offset: 0x00021CC4
		Private Sub btnCopyID_Click(sender As Object, e As EventArgs)
			Clipboard.SetText(Me.txtDeviceID.Text)
			MessageBox.Show("تم نسخ النص بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
		End Sub

		' Token: 0x04000030 RID: 48
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000032 RID: 50
		<AccessedThroughProperty("lblstatus")>
		Private _lblstatus As LabelControl

		' Token: 0x04000033 RID: 51
		<AccessedThroughProperty("txtDeviceID")>
		Private _txtDeviceID As TextEdit

		' Token: 0x04000034 RID: 52
		<AccessedThroughProperty("txtSerial")>
		Private _txtSerial As TextEdit

		' Token: 0x04000035 RID: 53
		<AccessedThroughProperty("btnCopyID")>
		Private _btnCopyID As SimpleButton

		' Token: 0x04000036 RID: 54
		<AccessedThroughProperty("btnActivate")>
		Private _btnActivate As SimpleButton
	End Class
End Namespace
