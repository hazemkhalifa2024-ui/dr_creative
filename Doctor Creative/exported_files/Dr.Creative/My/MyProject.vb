Imports System
Imports System.CodeDom.Compiler
Imports System.Collections
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.Diagnostics
Imports System.Reflection
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.ApplicationServices
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative.My
	' Token: 0x02000004 RID: 4
	<HideModuleName()>
	<GeneratedCode("MyTemplate", "12.0.0.0")>
	Friend NotInheritable Module MyProject
		' Token: 0x17000001 RID: 1
		' (get) Token: 0x06000008 RID: 8 RVA: 0x0002140C File Offset: 0x0001F80C
		<HelpKeyword("My.Computer")>
		Friend ReadOnly Property Computer As MyComputer
			<DebuggerHidden()>
			Get
				Return MyProject.m_ComputerObjectProvider.GetInstance
			End Get
		End Property

		' Token: 0x17000002 RID: 2
		' (get) Token: 0x06000009 RID: 9 RVA: 0x00021428 File Offset: 0x0001F828
		<HelpKeyword("My.Application")>
		Friend ReadOnly Property Application As MyApplication
			<DebuggerHidden()>
			Get
				Return MyProject.m_AppObjectProvider.GetInstance
			End Get
		End Property

		' Token: 0x17000003 RID: 3
		' (get) Token: 0x0600000A RID: 10 RVA: 0x00021444 File Offset: 0x0001F844
		<HelpKeyword("My.User")>
		Friend ReadOnly Property User As User
			<DebuggerHidden()>
			Get
				Return MyProject.m_UserObjectProvider.GetInstance
			End Get
		End Property

		' Token: 0x17000004 RID: 4
		' (get) Token: 0x0600000B RID: 11 RVA: 0x00021460 File Offset: 0x0001F860
		<HelpKeyword("My.Forms")>
		Friend ReadOnly Property Forms As MyProject.MyForms
			<DebuggerHidden()>
			Get
				Return MyProject.m_MyFormsObjectProvider.GetInstance
			End Get
		End Property

		' Token: 0x17000005 RID: 5
		' (get) Token: 0x0600000C RID: 12 RVA: 0x0002147C File Offset: 0x0001F87C
		<HelpKeyword("My.WebServices")>
		Friend ReadOnly Property WebServices As MyProject.MyWebServices
			<DebuggerHidden()>
			Get
				Return MyProject.m_MyWebServicesObjectProvider.GetInstance
			End Get
		End Property

		' Token: 0x04000002 RID: 2
		Private m_ComputerObjectProvider As MyProject.ThreadSafeObjectProvider(Of MyComputer) = New MyProject.ThreadSafeObjectProvider(Of MyComputer)()

		' Token: 0x04000003 RID: 3
		Private m_AppObjectProvider As MyProject.ThreadSafeObjectProvider(Of MyApplication) = New MyProject.ThreadSafeObjectProvider(Of MyApplication)()

		' Token: 0x04000004 RID: 4
		Private m_UserObjectProvider As MyProject.ThreadSafeObjectProvider(Of User) = New MyProject.ThreadSafeObjectProvider(Of User)()

		' Token: 0x04000005 RID: 5
		Private m_MyFormsObjectProvider As MyProject.ThreadSafeObjectProvider(Of MyProject.MyForms) = New MyProject.ThreadSafeObjectProvider(Of MyProject.MyForms)()

		' Token: 0x04000006 RID: 6
		Private m_MyWebServicesObjectProvider As MyProject.ThreadSafeObjectProvider(Of MyProject.MyWebServices) = New MyProject.ThreadSafeObjectProvider(Of MyProject.MyWebServices)()

		' Token: 0x02000005 RID: 5
		<EditorBrowsable(EditorBrowsableState.Never)>
		<MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")>
		Friend NotInheritable Class MyForms
			' Token: 0x17000006 RID: 6
			' (get) Token: 0x0600000D RID: 13 RVA: 0x00021498 File Offset: 0x0001F898
			' (set) Token: 0x06000024 RID: 36 RVA: 0x00021830 File Offset: 0x0001FC30
			Public Property ActivationForm As ActivationForm
				<DebuggerNonUserCode()>
				Get
					Me.m_ActivationForm = MyProject.MyForms.Create__Instance__(Of ActivationForm)(Me.m_ActivationForm)
					Return Me.m_ActivationForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As ActivationForm)
					Dim flag As Boolean = value Is Me.m_ActivationForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of ActivationForm)(Me.m_ActivationForm)
					End If
				End Set
			End Property

			' Token: 0x17000007 RID: 7
			' (get) Token: 0x0600000E RID: 14 RVA: 0x000214C0 File Offset: 0x0001F8C0
			' (set) Token: 0x06000025 RID: 37 RVA: 0x00021874 File Offset: 0x0001FC74
			Public Property AddExpenseCategory As AddExpenseCategory
				<DebuggerNonUserCode()>
				Get
					Me.m_AddExpenseCategory = MyProject.MyForms.Create__Instance__(Of AddExpenseCategory)(Me.m_AddExpenseCategory)
					Return Me.m_AddExpenseCategory
				End Get
				<DebuggerNonUserCode()>
				Set(value As AddExpenseCategory)
					Dim flag As Boolean = value Is Me.m_AddExpenseCategory
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of AddExpenseCategory)(Me.m_AddExpenseCategory)
					End If
				End Set
			End Property

			' Token: 0x17000008 RID: 8
			' (get) Token: 0x0600000F RID: 15 RVA: 0x000214E8 File Offset: 0x0001F8E8
			' (set) Token: 0x06000026 RID: 38 RVA: 0x000218B8 File Offset: 0x0001FCB8
			Public Property AddNewExpenseForm As AddNewExpenseForm
				<DebuggerNonUserCode()>
				Get
					Me.m_AddNewExpenseForm = MyProject.MyForms.Create__Instance__(Of AddNewExpenseForm)(Me.m_AddNewExpenseForm)
					Return Me.m_AddNewExpenseForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As AddNewExpenseForm)
					Dim flag As Boolean = value Is Me.m_AddNewExpenseForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of AddNewExpenseForm)(Me.m_AddNewExpenseForm)
					End If
				End Set
			End Property

			' Token: 0x17000009 RID: 9
			' (get) Token: 0x06000010 RID: 16 RVA: 0x00021510 File Offset: 0x0001F910
			' (set) Token: 0x06000027 RID: 39 RVA: 0x000218FC File Offset: 0x0001FCFC
			Public Property AddNewUserForm As AddNewUserForm
				<DebuggerNonUserCode()>
				Get
					Me.m_AddNewUserForm = MyProject.MyForms.Create__Instance__(Of AddNewUserForm)(Me.m_AddNewUserForm)
					Return Me.m_AddNewUserForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As AddNewUserForm)
					Dim flag As Boolean = value Is Me.m_AddNewUserForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of AddNewUserForm)(Me.m_AddNewUserForm)
					End If
				End Set
			End Property

			' Token: 0x1700000A RID: 10
			' (get) Token: 0x06000011 RID: 17 RVA: 0x00021538 File Offset: 0x0001F938
			' (set) Token: 0x06000028 RID: 40 RVA: 0x00021940 File Offset: 0x0001FD40
			Public Property AddPatientForm As AddPatientForm
				<DebuggerNonUserCode()>
				Get
					Me.m_AddPatientForm = MyProject.MyForms.Create__Instance__(Of AddPatientForm)(Me.m_AddPatientForm)
					Return Me.m_AddPatientForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As AddPatientForm)
					Dim flag As Boolean = value Is Me.m_AddPatientForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of AddPatientForm)(Me.m_AddPatientForm)
					End If
				End Set
			End Property

			' Token: 0x1700000B RID: 11
			' (get) Token: 0x06000012 RID: 18 RVA: 0x00021560 File Offset: 0x0001F960
			' (set) Token: 0x06000029 RID: 41 RVA: 0x00021984 File Offset: 0x0001FD84
			Public Property DatabaseConfiguration As DatabaseConfiguration
				<DebuggerNonUserCode()>
				Get
					Me.m_DatabaseConfiguration = MyProject.MyForms.Create__Instance__(Of DatabaseConfiguration)(Me.m_DatabaseConfiguration)
					Return Me.m_DatabaseConfiguration
				End Get
				<DebuggerNonUserCode()>
				Set(value As DatabaseConfiguration)
					Dim flag As Boolean = value Is Me.m_DatabaseConfiguration
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of DatabaseConfiguration)(Me.m_DatabaseConfiguration)
					End If
				End Set
			End Property

			' Token: 0x1700000C RID: 12
			' (get) Token: 0x06000013 RID: 19 RVA: 0x00021588 File Offset: 0x0001F988
			' (set) Token: 0x0600002A RID: 42 RVA: 0x000219C8 File Offset: 0x0001FDC8
			Public Property ExpensesForm As ExpensesForm
				<DebuggerNonUserCode()>
				Get
					Me.m_ExpensesForm = MyProject.MyForms.Create__Instance__(Of ExpensesForm)(Me.m_ExpensesForm)
					Return Me.m_ExpensesForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As ExpensesForm)
					Dim flag As Boolean = value Is Me.m_ExpensesForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of ExpensesForm)(Me.m_ExpensesForm)
					End If
				End Set
			End Property

			' Token: 0x1700000D RID: 13
			' (get) Token: 0x06000014 RID: 20 RVA: 0x000215B0 File Offset: 0x0001F9B0
			' (set) Token: 0x0600002B RID: 43 RVA: 0x00021A0C File Offset: 0x0001FE0C
			Public Property Form1 As Form1
				<DebuggerNonUserCode()>
				Get
					Me.m_Form1 = MyProject.MyForms.Create__Instance__(Of Form1)(Me.m_Form1)
					Return Me.m_Form1
				End Get
				<DebuggerNonUserCode()>
				Set(value As Form1)
					Dim flag As Boolean = value Is Me.m_Form1
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of Form1)(Me.m_Form1)
					End If
				End Set
			End Property

			' Token: 0x1700000E RID: 14
			' (get) Token: 0x06000015 RID: 21 RVA: 0x000215D8 File Offset: 0x0001F9D8
			' (set) Token: 0x0600002C RID: 44 RVA: 0x00021A50 File Offset: 0x0001FE50
			Public Property frmPrescription As frmPrescription
				<DebuggerNonUserCode()>
				Get
					Me.m_frmPrescription = MyProject.MyForms.Create__Instance__(Of frmPrescription)(Me.m_frmPrescription)
					Return Me.m_frmPrescription
				End Get
				<DebuggerNonUserCode()>
				Set(value As frmPrescription)
					Dim flag As Boolean = value Is Me.m_frmPrescription
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of frmPrescription)(Me.m_frmPrescription)
					End If
				End Set
			End Property

			' Token: 0x1700000F RID: 15
			' (get) Token: 0x06000016 RID: 22 RVA: 0x00021600 File Offset: 0x0001FA00
			' (set) Token: 0x0600002D RID: 45 RVA: 0x00021A94 File Offset: 0x0001FE94
			Public Property frmPrescriptionsList As frmPrescriptionsList
				<DebuggerNonUserCode()>
				Get
					Me.m_frmPrescriptionsList = MyProject.MyForms.Create__Instance__(Of frmPrescriptionsList)(Me.m_frmPrescriptionsList)
					Return Me.m_frmPrescriptionsList
				End Get
				<DebuggerNonUserCode()>
				Set(value As frmPrescriptionsList)
					Dim flag As Boolean = value Is Me.m_frmPrescriptionsList
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of frmPrescriptionsList)(Me.m_frmPrescriptionsList)
					End If
				End Set
			End Property

			' Token: 0x17000010 RID: 16
			' (get) Token: 0x06000017 RID: 23 RVA: 0x00021628 File Offset: 0x0001FA28
			' (set) Token: 0x0600002E RID: 46 RVA: 0x00021AD8 File Offset: 0x0001FED8
			Public Property FRMSettings As FRMSettings
				<DebuggerNonUserCode()>
				Get
					Me.m_FRMSettings = MyProject.MyForms.Create__Instance__(Of FRMSettings)(Me.m_FRMSettings)
					Return Me.m_FRMSettings
				End Get
				<DebuggerNonUserCode()>
				Set(value As FRMSettings)
					Dim flag As Boolean = value Is Me.m_FRMSettings
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of FRMSettings)(Me.m_FRMSettings)
					End If
				End Set
			End Property

			' Token: 0x17000011 RID: 17
			' (get) Token: 0x06000018 RID: 24 RVA: 0x00021650 File Offset: 0x0001FA50
			' (set) Token: 0x0600002F RID: 47 RVA: 0x00021B1C File Offset: 0x0001FF1C
			Public Property IncomeFRM As IncomeFRM
				<DebuggerNonUserCode()>
				Get
					Me.m_IncomeFRM = MyProject.MyForms.Create__Instance__(Of IncomeFRM)(Me.m_IncomeFRM)
					Return Me.m_IncomeFRM
				End Get
				<DebuggerNonUserCode()>
				Set(value As IncomeFRM)
					Dim flag As Boolean = value Is Me.m_IncomeFRM
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of IncomeFRM)(Me.m_IncomeFRM)
					End If
				End Set
			End Property

			' Token: 0x17000012 RID: 18
			' (get) Token: 0x06000019 RID: 25 RVA: 0x00021678 File Offset: 0x0001FA78
			' (set) Token: 0x06000030 RID: 48 RVA: 0x00021B60 File Offset: 0x0001FF60
			Public Property LoginForm As LoginForm
				<DebuggerNonUserCode()>
				Get
					Me.m_LoginForm = MyProject.MyForms.Create__Instance__(Of LoginForm)(Me.m_LoginForm)
					Return Me.m_LoginForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As LoginForm)
					Dim flag As Boolean = value Is Me.m_LoginForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of LoginForm)(Me.m_LoginForm)
					End If
				End Set
			End Property

			' Token: 0x17000013 RID: 19
			' (get) Token: 0x0600001A RID: 26 RVA: 0x000216A0 File Offset: 0x0001FAA0
			' (set) Token: 0x06000031 RID: 49 RVA: 0x00021BA4 File Offset: 0x0001FFA4
			Public Property Main_Form As Main_Form
				<DebuggerNonUserCode()>
				Get
					Me.m_Main_Form = MyProject.MyForms.Create__Instance__(Of Main_Form)(Me.m_Main_Form)
					Return Me.m_Main_Form
				End Get
				<DebuggerNonUserCode()>
				Set(value As Main_Form)
					Dim flag As Boolean = value Is Me.m_Main_Form
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of Main_Form)(Me.m_Main_Form)
					End If
				End Set
			End Property

			' Token: 0x17000014 RID: 20
			' (get) Token: 0x0600001B RID: 27 RVA: 0x000216C8 File Offset: 0x0001FAC8
			' (set) Token: 0x06000032 RID: 50 RVA: 0x00021BE8 File Offset: 0x0001FFE8
			Public Property MediciensFRM As MediciensFRM
				<DebuggerNonUserCode()>
				Get
					Me.m_MediciensFRM = MyProject.MyForms.Create__Instance__(Of MediciensFRM)(Me.m_MediciensFRM)
					Return Me.m_MediciensFRM
				End Get
				<DebuggerNonUserCode()>
				Set(value As MediciensFRM)
					Dim flag As Boolean = value Is Me.m_MediciensFRM
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of MediciensFRM)(Me.m_MediciensFRM)
					End If
				End Set
			End Property

			' Token: 0x17000015 RID: 21
			' (get) Token: 0x0600001C RID: 28 RVA: 0x000216F0 File Offset: 0x0001FAF0
			' (set) Token: 0x06000033 RID: 51 RVA: 0x00021C2C File Offset: 0x0002002C
			Public Property Payment As Payment
				<DebuggerNonUserCode()>
				Get
					Me.m_Payment = MyProject.MyForms.Create__Instance__(Of Payment)(Me.m_Payment)
					Return Me.m_Payment
				End Get
				<DebuggerNonUserCode()>
				Set(value As Payment)
					Dim flag As Boolean = value Is Me.m_Payment
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of Payment)(Me.m_Payment)
					End If
				End Set
			End Property

			' Token: 0x17000016 RID: 22
			' (get) Token: 0x0600001D RID: 29 RVA: 0x00021718 File Offset: 0x0001FB18
			' (set) Token: 0x06000034 RID: 52 RVA: 0x00021C70 File Offset: 0x00020070
			Public Property QuickBookingForm As QuickBookingForm
				<DebuggerNonUserCode()>
				Get
					Me.m_QuickBookingForm = MyProject.MyForms.Create__Instance__(Of QuickBookingForm)(Me.m_QuickBookingForm)
					Return Me.m_QuickBookingForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As QuickBookingForm)
					Dim flag As Boolean = value Is Me.m_QuickBookingForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of QuickBookingForm)(Me.m_QuickBookingForm)
					End If
				End Set
			End Property

			' Token: 0x17000017 RID: 23
			' (get) Token: 0x0600001E RID: 30 RVA: 0x00021740 File Offset: 0x0001FB40
			' (set) Token: 0x06000035 RID: 53 RVA: 0x00021CB4 File Offset: 0x000200B4
			Public Property RevenueForm As RevenueForm
				<DebuggerNonUserCode()>
				Get
					Me.m_RevenueForm = MyProject.MyForms.Create__Instance__(Of RevenueForm)(Me.m_RevenueForm)
					Return Me.m_RevenueForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As RevenueForm)
					Dim flag As Boolean = value Is Me.m_RevenueForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of RevenueForm)(Me.m_RevenueForm)
					End If
				End Set
			End Property

			' Token: 0x17000018 RID: 24
			' (get) Token: 0x0600001F RID: 31 RVA: 0x00021768 File Offset: 0x0001FB68
			' (set) Token: 0x06000036 RID: 54 RVA: 0x00021CF8 File Offset: 0x000200F8
			Public Property SearchPatientForm As SearchPatientForm
				<DebuggerNonUserCode()>
				Get
					Me.m_SearchPatientForm = MyProject.MyForms.Create__Instance__(Of SearchPatientForm)(Me.m_SearchPatientForm)
					Return Me.m_SearchPatientForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As SearchPatientForm)
					Dim flag As Boolean = value Is Me.m_SearchPatientForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of SearchPatientForm)(Me.m_SearchPatientForm)
					End If
				End Set
			End Property

			' Token: 0x17000019 RID: 25
			' (get) Token: 0x06000020 RID: 32 RVA: 0x00021790 File Offset: 0x0001FB90
			' (set) Token: 0x06000037 RID: 55 RVA: 0x00021D3C File Offset: 0x0002013C
			Public Property ServiceManagementForm As ServiceManagementForm
				<DebuggerNonUserCode()>
				Get
					Me.m_ServiceManagementForm = MyProject.MyForms.Create__Instance__(Of ServiceManagementForm)(Me.m_ServiceManagementForm)
					Return Me.m_ServiceManagementForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As ServiceManagementForm)
					Dim flag As Boolean = value Is Me.m_ServiceManagementForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of ServiceManagementForm)(Me.m_ServiceManagementForm)
					End If
				End Set
			End Property

			' Token: 0x1700001A RID: 26
			' (get) Token: 0x06000021 RID: 33 RVA: 0x000217B8 File Offset: 0x0001FBB8
			' (set) Token: 0x06000038 RID: 56 RVA: 0x00021D80 File Offset: 0x00020180
			Public Property UsersManagement As UsersManagement
				<DebuggerNonUserCode()>
				Get
					Me.m_UsersManagement = MyProject.MyForms.Create__Instance__(Of UsersManagement)(Me.m_UsersManagement)
					Return Me.m_UsersManagement
				End Get
				<DebuggerNonUserCode()>
				Set(value As UsersManagement)
					Dim flag As Boolean = value Is Me.m_UsersManagement
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of UsersManagement)(Me.m_UsersManagement)
					End If
				End Set
			End Property

			' Token: 0x1700001B RID: 27
			' (get) Token: 0x06000022 RID: 34 RVA: 0x000217E0 File Offset: 0x0001FBE0
			' (set) Token: 0x06000039 RID: 57 RVA: 0x00021DC4 File Offset: 0x000201C4
			Public Property Waitingform As Waitingform
				<DebuggerNonUserCode()>
				Get
					Me.m_Waitingform = MyProject.MyForms.Create__Instance__(Of Waitingform)(Me.m_Waitingform)
					Return Me.m_Waitingform
				End Get
				<DebuggerNonUserCode()>
				Set(value As Waitingform)
					Dim flag As Boolean = value Is Me.m_Waitingform
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of Waitingform)(Me.m_Waitingform)
					End If
				End Set
			End Property

			' Token: 0x1700001C RID: 28
			' (get) Token: 0x06000023 RID: 35 RVA: 0x00021808 File Offset: 0x0001FC08
			' (set) Token: 0x0600003A RID: 58 RVA: 0x00021E08 File Offset: 0x00020208
			Public Property WaitingListForm As WaitingListForm
				<DebuggerNonUserCode()>
				Get
					Me.m_WaitingListForm = MyProject.MyForms.Create__Instance__(Of WaitingListForm)(Me.m_WaitingListForm)
					Return Me.m_WaitingListForm
				End Get
				<DebuggerNonUserCode()>
				Set(value As WaitingListForm)
					Dim flag As Boolean = value Is Me.m_WaitingListForm
					If Not flag Then
						flag = value IsNot Nothing
						If flag Then
							Throw New ArgumentException("Property can only be set to Nothing")
						End If
						Me.Dispose__Instance__(Of WaitingListForm)(Me.m_WaitingListForm)
					End If
				End Set
			End Property

			' Token: 0x0600003B RID: 59 RVA: 0x00021E4C File Offset: 0x0002024C
			<DebuggerHidden()>
			Private Shared Function Create__Instance__(Of T As{Form, New})(Instance As T) As T
				Dim flag As Boolean = Instance Is Nothing OrElse Instance.IsDisposed
				If flag Then
					Dim flag2 As Boolean = MyProject.MyForms.m_FormBeingCreated IsNot Nothing
					If flag2 Then
						Dim flag3 As Boolean = MyProject.MyForms.m_FormBeingCreated.ContainsKey(GetType(T))
						If flag3 Then
							Throw New InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate", New String(-1) {}))
						End If
					Else
						MyProject.MyForms.m_FormBeingCreated = New Hashtable()
					End If
					MyProject.MyForms.m_FormBeingCreated.Add(GetType(T), Nothing)
					Try
						Return New T()
					Catch ex As TargetInvocationException When ex.InnerException IsNot Nothing
						Dim BetterMessage As String = Utils.GetResourceString("WinForms_SeeInnerException", New String() { ex.InnerException.Message })
						Throw New InvalidOperationException(BetterMessage, ex.InnerException)
					Finally
						MyProject.MyForms.m_FormBeingCreated.Remove(GetType(T))
					End Try
				End If
				Return Instance
			End Function

			' Token: 0x0600003C RID: 60 RVA: 0x00021F88 File Offset: 0x00020388
			<DebuggerHidden()>
			Private Sub Dispose__Instance__(Of T As Form)(ByRef instance As T)
				instance.Dispose()
				instance = Nothing
			End Sub

			' Token: 0x0600003D RID: 61 RVA: 0x00021FB4 File Offset: 0x000203B4
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Sub New()
			End Sub

			' Token: 0x0600003E RID: 62 RVA: 0x00021FC0 File Offset: 0x000203C0
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function Equals(o As Object) As Boolean
				Return MyBase.Equals(RuntimeHelpers.GetObjectValue(o))
			End Function

			' Token: 0x0600003F RID: 63 RVA: 0x00021FE0 File Offset: 0x000203E0
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function GetHashCode() As Integer
				Return MyBase.GetHashCode()
			End Function

			' Token: 0x06000040 RID: 64 RVA: 0x00021FF8 File Offset: 0x000203F8
			<EditorBrowsable(EditorBrowsableState.Never)>
			Friend Function [GetType]() As Type
				Return GetType(MyProject.MyForms)
			End Function

			' Token: 0x06000041 RID: 65 RVA: 0x00022014 File Offset: 0x00020414
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function ToString() As String
				Return MyBase.ToString()
			End Function

			' Token: 0x04000007 RID: 7
			Public m_ActivationForm As ActivationForm

			' Token: 0x04000008 RID: 8
			Public m_AddExpenseCategory As AddExpenseCategory

			' Token: 0x04000009 RID: 9
			Public m_AddNewExpenseForm As AddNewExpenseForm

			' Token: 0x0400000A RID: 10
			Public m_AddNewUserForm As AddNewUserForm

			' Token: 0x0400000B RID: 11
			Public m_AddPatientForm As AddPatientForm

			' Token: 0x0400000C RID: 12
			Public m_DatabaseConfiguration As DatabaseConfiguration

			' Token: 0x0400000D RID: 13
			Public m_ExpensesForm As ExpensesForm

			' Token: 0x0400000E RID: 14
			Public m_Form1 As Form1

			' Token: 0x0400000F RID: 15
			Public m_frmPrescription As frmPrescription

			' Token: 0x04000010 RID: 16
			Public m_frmPrescriptionsList As frmPrescriptionsList

			' Token: 0x04000011 RID: 17
			Public m_FRMSettings As FRMSettings

			' Token: 0x04000012 RID: 18
			Public m_IncomeFRM As IncomeFRM

			' Token: 0x04000013 RID: 19
			Public m_LoginForm As LoginForm

			' Token: 0x04000014 RID: 20
			Public m_Main_Form As Main_Form

			' Token: 0x04000015 RID: 21
			Public m_MediciensFRM As MediciensFRM

			' Token: 0x04000016 RID: 22
			Public m_Payment As Payment

			' Token: 0x04000017 RID: 23
			Public m_QuickBookingForm As QuickBookingForm

			' Token: 0x04000018 RID: 24
			Public m_RevenueForm As RevenueForm

			' Token: 0x04000019 RID: 25
			Public m_SearchPatientForm As SearchPatientForm

			' Token: 0x0400001A RID: 26
			Public m_ServiceManagementForm As ServiceManagementForm

			' Token: 0x0400001B RID: 27
			Public m_UsersManagement As UsersManagement

			' Token: 0x0400001C RID: 28
			Public m_Waitingform As Waitingform

			' Token: 0x0400001D RID: 29
			Public m_WaitingListForm As WaitingListForm

			' Token: 0x0400001E RID: 30
			<ThreadStatic()>
			Private Shared m_FormBeingCreated As Hashtable
		End Class

		' Token: 0x02000006 RID: 6
		<MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Friend NotInheritable Class MyWebServices
			' Token: 0x06000042 RID: 66 RVA: 0x0002202C File Offset: 0x0002042C
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function Equals(o As Object) As Boolean
				Return MyBase.Equals(RuntimeHelpers.GetObjectValue(o))
			End Function

			' Token: 0x06000043 RID: 67 RVA: 0x0002204C File Offset: 0x0002044C
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function GetHashCode() As Integer
				Return MyBase.GetHashCode()
			End Function

			' Token: 0x06000044 RID: 68 RVA: 0x00022064 File Offset: 0x00020464
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Friend Function [GetType]() As Type
				Return GetType(MyProject.MyWebServices)
			End Function

			' Token: 0x06000045 RID: 69 RVA: 0x00022080 File Offset: 0x00020480
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function ToString() As String
				Return MyBase.ToString()
			End Function

			' Token: 0x06000046 RID: 70 RVA: 0x00022098 File Offset: 0x00020498
			<DebuggerHidden()>
			Private Shared Function Create__Instance__(Of T As New)(instance As T) As T
				Dim flag As Boolean = instance Is Nothing
				Dim Create__Instance__ As T
				If flag Then
					Create__Instance__ = New T()
				Else
					Create__Instance__ = instance
				End If
				Return Create__Instance__
			End Function

			' Token: 0x06000047 RID: 71 RVA: 0x000220C4 File Offset: 0x000204C4
			<DebuggerHidden()>
			Private Sub Dispose__Instance__(Of T)(ByRef instance As T)
				instance = Nothing
			End Sub

			' Token: 0x06000048 RID: 72 RVA: 0x000220E4 File Offset: 0x000204E4
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Public Sub New()
			End Sub
		End Class

		' Token: 0x02000007 RID: 7
		<ComVisible(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Friend NotInheritable Class ThreadSafeObjectProvider(Of T As New)
			' Token: 0x1700001D RID: 29
			' (get) Token: 0x06000049 RID: 73 RVA: 0x000220F0 File Offset: 0x000204F0
			Friend ReadOnly Property GetInstance As T
				<DebuggerHidden()>
				Get
					Dim flag As Boolean = MyProject.ThreadSafeObjectProvider(Of T).m_ThreadStaticValue Is Nothing
					If flag Then
						MyProject.ThreadSafeObjectProvider(Of T).m_ThreadStaticValue = New T()
					End If
					Return MyProject.ThreadSafeObjectProvider(Of T).m_ThreadStaticValue
				End Get
			End Property

			' Token: 0x0600004A RID: 74 RVA: 0x00022124 File Offset: 0x00020524
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Public Sub New()
			End Sub

			' Token: 0x0400001F RID: 31
			<CompilerGenerated()>
			<ThreadStatic()>
			Private Shared m_ThreadStaticValue As T
		End Class
	End Module
End Namespace
