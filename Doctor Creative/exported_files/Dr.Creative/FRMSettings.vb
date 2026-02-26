Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000022 RID: 34
	<DesignerGenerated()>
	Public Partial Class FRMSettings
		Inherits XtraForm

		' Token: 0x06000341 RID: 833 RVA: 0x0003B470 File Offset: 0x00039870
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.Form1_Load
			FRMSettings.__ENCAddToList(Me)
			Me.sqlconn = DatabaseHelper.GetConnection()
			Me.InitializeComponent()
		End Sub

		' Token: 0x06000342 RID: 834 RVA: 0x0003B4A8 File Offset: 0x000398A8
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = FRMSettings.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = FRMSettings.__ENCList.Count = FRMSettings.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = FRMSettings.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = FRMSettings.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								FRMSettings.__ENCList(num) = FRMSettings.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					FRMSettings.__ENCList.RemoveRange(num, FRMSettings.__ENCList.Count - num)
					FRMSettings.__ENCList.Capacity = FRMSettings.__ENCList.Count
				End If
				FRMSettings.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000114 RID: 276
		' (get) Token: 0x06000345 RID: 837 RVA: 0x0003C090 File Offset: 0x0003A490
		' (set) Token: 0x06000346 RID: 838 RVA: 0x0003C0A8 File Offset: 0x0003A4A8
		Friend Overridable Property txtclinic As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtclinic
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Dim eventHandler As EventHandler = AddressOf Me.txtclinic_EditValueChanged
				Dim flag As Boolean = Me._txtclinic IsNot Nothing
				If flag Then
					RemoveHandler Me._txtclinic.EditValueChanged, eventHandler
				End If
				Me._txtclinic = value
				flag = Me._txtclinic IsNot Nothing
				If flag Then
					AddHandler Me._txtclinic.EditValueChanged, eventHandler
				End If
			End Set
		End Property

		' Token: 0x17000115 RID: 277
		' (get) Token: 0x06000347 RID: 839 RVA: 0x0003C108 File Offset: 0x0003A508
		' (set) Token: 0x06000348 RID: 840 RVA: 0x0003C120 File Offset: 0x0003A520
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

		' Token: 0x17000116 RID: 278
		' (get) Token: 0x06000349 RID: 841 RVA: 0x0003C12C File Offset: 0x0003A52C
		' (set) Token: 0x0600034A RID: 842 RVA: 0x0003C144 File Offset: 0x0003A544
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

		' Token: 0x17000117 RID: 279
		' (get) Token: 0x0600034B RID: 843 RVA: 0x0003C150 File Offset: 0x0003A550
		' (set) Token: 0x0600034C RID: 844 RVA: 0x0003C168 File Offset: 0x0003A568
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

		' Token: 0x17000118 RID: 280
		' (get) Token: 0x0600034D RID: 845 RVA: 0x0003C174 File Offset: 0x0003A574
		' (set) Token: 0x0600034E RID: 846 RVA: 0x0003C18C File Offset: 0x0003A58C
		Friend Overridable Property txtheader As MemoEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtheader
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As MemoEdit)
				Me._txtheader = value
			End Set
		End Property

		' Token: 0x17000119 RID: 281
		' (get) Token: 0x0600034F RID: 847 RVA: 0x0003C198 File Offset: 0x0003A598
		' (set) Token: 0x06000350 RID: 848 RVA: 0x0003C1B0 File Offset: 0x0003A5B0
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

		' Token: 0x1700011A RID: 282
		' (get) Token: 0x06000351 RID: 849 RVA: 0x0003C1BC File Offset: 0x0003A5BC
		' (set) Token: 0x06000352 RID: 850 RVA: 0x0003C1D4 File Offset: 0x0003A5D4
		Friend Overridable Property txtfooter As MemoEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtfooter
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As MemoEdit)
				Me._txtfooter = value
			End Set
		End Property

		' Token: 0x1700011B RID: 283
		' (get) Token: 0x06000353 RID: 851 RVA: 0x0003C1E0 File Offset: 0x0003A5E0
		' (set) Token: 0x06000354 RID: 852 RVA: 0x0003C1F8 File Offset: 0x0003A5F8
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

		' Token: 0x1700011C RID: 284
		' (get) Token: 0x06000355 RID: 853 RVA: 0x0003C204 File Offset: 0x0003A604
		' (set) Token: 0x06000356 RID: 854 RVA: 0x0003C21C File Offset: 0x0003A61C
		Friend Overridable Property txtdoctor As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtdoctor
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Me._txtdoctor = value
			End Set
		End Property

		' Token: 0x1700011D RID: 285
		' (get) Token: 0x06000357 RID: 855 RVA: 0x0003C228 File Offset: 0x0003A628
		' (set) Token: 0x06000358 RID: 856 RVA: 0x0003C240 File Offset: 0x0003A640
		Friend Overridable Property txtlogo As TextEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtlogo
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TextEdit)
				Dim eventHandler As EventHandler = AddressOf Me.txtlogo_EditValueChanged
				Dim flag As Boolean = Me._txtlogo IsNot Nothing
				If flag Then
					RemoveHandler Me._txtlogo.Click, eventHandler
				End If
				Me._txtlogo = value
				flag = Me._txtlogo IsNot Nothing
				If flag Then
					AddHandler Me._txtlogo.Click, eventHandler
				End If
			End Set
		End Property

		' Token: 0x1700011E RID: 286
		' (get) Token: 0x06000359 RID: 857 RVA: 0x0003C2A0 File Offset: 0x0003A6A0
		' (set) Token: 0x0600035A RID: 858 RVA: 0x0003C2B8 File Offset: 0x0003A6B8
		Friend Overridable Property btnAddPatient As SimpleButton
			<DebuggerNonUserCode()>
			Get
				Return Me._btnAddPatient
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SimpleButton)
				Dim eventHandler As EventHandler = AddressOf Me.btnAddPatient_Click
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

		' Token: 0x1700011F RID: 287
		' (get) Token: 0x0600035B RID: 859 RVA: 0x0003C318 File Offset: 0x0003A718
		' (set) Token: 0x0600035C RID: 860 RVA: 0x0003C330 File Offset: 0x0003A730
		Friend Overridable Property PictureBox1 As PictureBox
			<DebuggerNonUserCode()>
			Get
				Return Me._PictureBox1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As PictureBox)
				Me._PictureBox1 = value
			End Set
		End Property

		' Token: 0x17000120 RID: 288
		' (get) Token: 0x0600035D RID: 861 RVA: 0x0003C33C File Offset: 0x0003A73C
		' (set) Token: 0x0600035E RID: 862 RVA: 0x0003C354 File Offset: 0x0003A754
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

		' Token: 0x17000121 RID: 289
		' (get) Token: 0x0600035F RID: 863 RVA: 0x0003C360 File Offset: 0x0003A760
		' (set) Token: 0x06000360 RID: 864 RVA: 0x0003C378 File Offset: 0x0003A778
		Friend Overridable Property txtcategory As ComboBoxEdit
			<DebuggerNonUserCode()>
			Get
				Return Me._txtcategory
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As ComboBoxEdit)
				Me._txtcategory = value
			End Set
		End Property

		' Token: 0x06000361 RID: 865 RVA: 0x0003C384 File Offset: 0x0003A784
		Private Sub SaveOrUpdateSettings()
			Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
			Dim query As String = "IF EXISTS (SELECT 1 FROM ClinicSettings) BEGIN    UPDATE ClinicSettings SET        ClinicName = @ClinicName,        LogoPath = @LogoPath,        HeaderText = @HeaderText,        FooterText = @FooterText,        DoctorName = @DoctorName,        Category = @Category END ELSE BEGIN    INSERT INTO ClinicSettings        (ClinicName, LogoPath, HeaderText, FooterText, DoctorName, Category)    VALUES        (@ClinicName, @LogoPath, @HeaderText, @FooterText, @DoctorName, @Category) END"
			Dim cmd As SqlCommand = New SqlCommand(query, sqlconn)
			Try
				cmd.Parameters.AddWithValue("@ClinicName", Me.txtclinic.Text)
				cmd.Parameters.AddWithValue("@LogoPath", Me.txtlogo.Text)
				cmd.Parameters.AddWithValue("@HeaderText", Me.txtheader.Text)
				cmd.Parameters.AddWithValue("@FooterText", Me.txtfooter.Text)
				cmd.Parameters.AddWithValue("@DoctorName", Me.txtdoctor.Text)
				cmd.Parameters.AddWithValue("@Category", Me.txtcategory.Text)
				Try
					sqlconn.Open()
					cmd.ExecuteNonQuery()
					MessageBox.Show("تم حفظ الإعدادات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
				Catch ex As Exception
					MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				Finally
					Dim flag As Boolean = sqlconn.State = ConnectionState.Open
					If flag Then
						sqlconn.Close()
					End If
				End Try
			Finally
				Dim flag As Boolean = cmd IsNot Nothing
				If flag Then
					CType(cmd, IDisposable).Dispose()
				End If
			End Try
		End Sub

		' Token: 0x06000362 RID: 866 RVA: 0x0003C524 File Offset: 0x0003A924
		Private Sub LoadSettings()
			Dim sqlconn As SqlConnection = DatabaseHelper.GetConnection()
			Dim query As String = "SELECT TOP 1 * FROM ClinicSettings"
			Dim cmd As SqlCommand = New SqlCommand(query, sqlconn)
			Try
				Try
					sqlconn.Open()
					Dim reader As SqlDataReader = cmd.ExecuteReader()
					Dim flag As Boolean = reader.Read()
					If flag Then
						Me.txtclinic.Text = reader("ClinicName").ToString()
						Me.txtlogo.Text = reader("LogoPath").ToString()
						Me.txtheader.Text = reader("HeaderText").ToString()
						Me.txtfooter.Text = reader("FooterText").ToString()
						Me.txtdoctor.Text = reader("DoctorName").ToString()
						Me.txtcategory.Text = reader("Category").ToString()
						flag = Not String.IsNullOrEmpty(Me.txtlogo.Text) AndAlso File.Exists(Me.txtlogo.Text)
						If flag Then
							Me.PictureBox1.Image = Image.FromFile(Me.txtlogo.Text)
						End If
					End If
					reader.Close()
				Catch ex As Exception
					MessageBox.Show("حدث خطأ أثناء جلب الإعدادات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				Finally
					Dim flag As Boolean = sqlconn.State = ConnectionState.Open
					If flag Then
						sqlconn.Close()
					End If
				End Try
			Finally
				Dim flag As Boolean = cmd IsNot Nothing
				If flag Then
					CType(cmd, IDisposable).Dispose()
				End If
			End Try
		End Sub

		' Token: 0x06000363 RID: 867 RVA: 0x0003C714 File Offset: 0x0003AB14
		Private Sub Form1_Load(sender As Object, e As EventArgs)
			Me.LoadSettings()
		End Sub

		' Token: 0x06000364 RID: 868 RVA: 0x0003C720 File Offset: 0x0003AB20
		Private Sub txtlogo_EditValueChanged(sender As Object, e As EventArgs)
			Dim openFileDialog As OpenFileDialog = New OpenFileDialog()
			openFileDialog.Filter = "ملفات الصور|*.jpg;*.jpeg;*.png;*.bmp|كل الملفات|*.*"
			openFileDialog.Title = "اختر صورة اللوجو"
			Dim flag As Boolean = openFileDialog.ShowDialog() = DialogResult.OK
			If flag Then
				Me.txtlogo.Text = openFileDialog.FileName
				Try
					Me.PictureBox1.Image = Image.FromFile(Me.txtlogo.Text)
				Catch ex As Exception
					MessageBox.Show("لا يمكن تحميل الصورة المحددة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
				End Try
			End If
		End Sub

		' Token: 0x06000365 RID: 869 RVA: 0x0003C7CC File Offset: 0x0003ABCC
		Private Sub btnAddPatient_Click(sender As Object, e As EventArgs)
			Me.SaveOrUpdateSettings()
		End Sub

		' Token: 0x06000366 RID: 870 RVA: 0x0003C7D8 File Offset: 0x0003ABD8
		Private Sub txtclinic_EditValueChanged(sender As Object, e As EventArgs)
		End Sub

		' Token: 0x04000156 RID: 342
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000158 RID: 344
		<AccessedThroughProperty("txtclinic")>
		Private _txtclinic As TextEdit

		' Token: 0x04000159 RID: 345
		<AccessedThroughProperty("LabelControl1")>
		Private _LabelControl1 As LabelControl

		' Token: 0x0400015A RID: 346
		<AccessedThroughProperty("LabelControl2")>
		Private _LabelControl2 As LabelControl

		' Token: 0x0400015B RID: 347
		<AccessedThroughProperty("LabelControl3")>
		Private _LabelControl3 As LabelControl

		' Token: 0x0400015C RID: 348
		<AccessedThroughProperty("txtheader")>
		Private _txtheader As MemoEdit

		' Token: 0x0400015D RID: 349
		<AccessedThroughProperty("LabelControl4")>
		Private _LabelControl4 As LabelControl

		' Token: 0x0400015E RID: 350
		<AccessedThroughProperty("txtfooter")>
		Private _txtfooter As MemoEdit

		' Token: 0x0400015F RID: 351
		<AccessedThroughProperty("LabelControl5")>
		Private _LabelControl5 As LabelControl

		' Token: 0x04000160 RID: 352
		<AccessedThroughProperty("txtdoctor")>
		Private _txtdoctor As TextEdit

		' Token: 0x04000161 RID: 353
		<AccessedThroughProperty("txtlogo")>
		Private _txtlogo As TextEdit

		' Token: 0x04000162 RID: 354
		<AccessedThroughProperty("btnAddPatient")>
		Private _btnAddPatient As SimpleButton

		' Token: 0x04000163 RID: 355
		<AccessedThroughProperty("PictureBox1")>
		Private _PictureBox1 As PictureBox

		' Token: 0x04000164 RID: 356
		<AccessedThroughProperty("LabelControl6")>
		Private _LabelControl6 As LabelControl

		' Token: 0x04000165 RID: 357
		<AccessedThroughProperty("txtcategory")>
		Private _txtcategory As ComboBoxEdit

		' Token: 0x04000166 RID: 358
		Private sqlconn As SqlConnection
	End Class
End Namespace
