Imports System
Imports System.Diagnostics
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000013 RID: 19
	Public NotInheritable Module writesession
		' Token: 0x17000074 RID: 116
		' (get) Token: 0x0600015B RID: 347 RVA: 0x0002A5E0 File Offset: 0x000289E0
		' (set) Token: 0x0600015C RID: 348 RVA: 0x0002A5F8 File Offset: 0x000289F8
		Public Property logoPath As String
			<DebuggerNonUserCode()>
			Get
				Return writesession._logoPath
			End Get
			<DebuggerNonUserCode()>
			Set(value As String)
				writesession._logoPath = value
			End Set
		End Property

		' Token: 0x17000075 RID: 117
		' (get) Token: 0x0600015D RID: 349 RVA: 0x0002A604 File Offset: 0x00028A04
		' (set) Token: 0x0600015E RID: 350 RVA: 0x0002A61C File Offset: 0x00028A1C
		Public Property clinicName As String
			<DebuggerNonUserCode()>
			Get
				Return writesession._clinicName
			End Get
			<DebuggerNonUserCode()>
			Set(value As String)
				writesession._clinicName = value
			End Set
		End Property

		' Token: 0x17000076 RID: 118
		' (get) Token: 0x0600015F RID: 351 RVA: 0x0002A628 File Offset: 0x00028A28
		' (set) Token: 0x06000160 RID: 352 RVA: 0x0002A640 File Offset: 0x00028A40
		Public Property doctorName As String
			<DebuggerNonUserCode()>
			Get
				Return writesession._doctorName
			End Get
			<DebuggerNonUserCode()>
			Set(value As String)
				writesession._doctorName = value
			End Set
		End Property

		' Token: 0x17000077 RID: 119
		' (get) Token: 0x06000161 RID: 353 RVA: 0x0002A64C File Offset: 0x00028A4C
		' (set) Token: 0x06000162 RID: 354 RVA: 0x0002A664 File Offset: 0x00028A64
		Public Property clinicDetails As String
			<DebuggerNonUserCode()>
			Get
				Return writesession._clinicDetails
			End Get
			<DebuggerNonUserCode()>
			Set(value As String)
				writesession._clinicDetails = value
			End Set
		End Property

		' Token: 0x17000078 RID: 120
		' (get) Token: 0x06000163 RID: 355 RVA: 0x0002A670 File Offset: 0x00028A70
		' (set) Token: 0x06000164 RID: 356 RVA: 0x0002A688 File Offset: 0x00028A88
		Public Property footer As String
			<DebuggerNonUserCode()>
			Get
				Return writesession._footer
			End Get
			<DebuggerNonUserCode()>
			Set(value As String)
				writesession._footer = value
			End Set
		End Property
	End Module
End Namespace
