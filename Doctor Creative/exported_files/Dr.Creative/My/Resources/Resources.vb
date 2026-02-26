Imports System
Imports System.CodeDom.Compiler
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Globalization
Imports System.Resources
Imports System.Runtime.CompilerServices
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative.My.Resources
	' Token: 0x02000027 RID: 39
	<DebuggerNonUserCode()>
	<CompilerGenerated()>
	<GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")>
	<HideModuleName()>
	Friend NotInheritable Module Resources
		' Token: 0x17000167 RID: 359
		' (get) Token: 0x06000436 RID: 1078 RVA: 0x00021004 File Offset: 0x0001F404
		<EditorBrowsable(EditorBrowsableState.Advanced)>
		Friend ReadOnly Property ResourceManager As ResourceManager
			Get
				Dim flag As Boolean = Object.ReferenceEquals(Resources.resourceMan, Nothing)
				If flag Then
					Dim temp As ResourceManager = New ResourceManager("Dr.Creative.Resources", GetType(Resources).Assembly)
					Resources.resourceMan = temp
				End If
				Return Resources.resourceMan
			End Get
		End Property

		' Token: 0x17000168 RID: 360
		' (get) Token: 0x06000437 RID: 1079 RVA: 0x0002104C File Offset: 0x0001F44C
		' (set) Token: 0x06000438 RID: 1080 RVA: 0x00021064 File Offset: 0x0001F464
		<EditorBrowsable(EditorBrowsableState.Advanced)>
		Friend Property Culture As CultureInfo
			Get
				Return Resources.resourceCulture
			End Get
			Set(value As CultureInfo)
				Resources.resourceCulture = value
			End Set
		End Property

		' Token: 0x040001B8 RID: 440
		Private resourceMan As ResourceManager

		' Token: 0x040001B9 RID: 441
		Private resourceCulture As CultureInfo
	End Module
End Namespace
