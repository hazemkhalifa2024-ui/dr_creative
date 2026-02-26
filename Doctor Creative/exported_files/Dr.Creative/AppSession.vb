Imports System
Imports System.Diagnostics
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200001A RID: 26
	Public NotInheritable Module AppSession
		' Token: 0x170000C1 RID: 193
		' (get) Token: 0x06000237 RID: 567 RVA: 0x00031940 File Offset: 0x0002FD40
		' (set) Token: 0x06000238 RID: 568 RVA: 0x00031958 File Offset: 0x0002FD58
		Public Property CurrentUsername As String
			<DebuggerNonUserCode()>
			Get
				Return AppSession._CurrentUsername
			End Get
			<DebuggerNonUserCode()>
			Set(value As String)
				AppSession._CurrentUsername = value
			End Set
		End Property

		' Token: 0x170000C2 RID: 194
		' (get) Token: 0x06000239 RID: 569 RVA: 0x00031964 File Offset: 0x0002FD64
		' (set) Token: 0x0600023A RID: 570 RVA: 0x0003197C File Offset: 0x0002FD7C
		Public Property CurrentUserRole As String
			<DebuggerNonUserCode()>
			Get
				Return AppSession._CurrentUserRole
			End Get
			<DebuggerNonUserCode()>
			Set(value As String)
				AppSession._CurrentUserRole = value
			End Set
		End Property

		' Token: 0x170000C3 RID: 195
		' (get) Token: 0x0600023B RID: 571 RVA: 0x00031988 File Offset: 0x0002FD88
		' (set) Token: 0x0600023C RID: 572 RVA: 0x000319A0 File Offset: 0x0002FDA0
		Public Property IsAuthenticated As Boolean
			<DebuggerNonUserCode()>
			Get
				Return AppSession._IsAuthenticated
			End Get
			<DebuggerNonUserCode()>
			Set(value As Boolean)
				AppSession._IsAuthenticated = value
			End Set
		End Property
	End Module
End Namespace
