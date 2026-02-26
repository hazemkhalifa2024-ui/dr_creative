Imports System
Imports System.Diagnostics
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000010 RID: 16
	Public NotInheritable Module waitingsession
		' Token: 0x1700005C RID: 92
		' (get) Token: 0x06000111 RID: 273 RVA: 0x00028048 File Offset: 0x00026448
		' (set) Token: 0x06000112 RID: 274 RVA: 0x00028060 File Offset: 0x00026460
		Public Property current As String
			<DebuggerNonUserCode()>
			Get
				Return waitingsession._current
			End Get
			<DebuggerNonUserCode()>
			Set(value As String)
				waitingsession._current = value
			End Set
		End Property

		' Token: 0x1700005D RID: 93
		' (get) Token: 0x06000113 RID: 275 RVA: 0x0002806C File Offset: 0x0002646C
		' (set) Token: 0x06000114 RID: 276 RVA: 0x00028084 File Offset: 0x00026484
		Public Property neext As String
			<DebuggerNonUserCode()>
			Get
				Return waitingsession._neext
			End Get
			<DebuggerNonUserCode()>
			Set(value As String)
				waitingsession._neext = value
			End Set
		End Property
	End Module
End Namespace
