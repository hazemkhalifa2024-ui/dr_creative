Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports System.Windows.Forms
Imports DevExpress.Skins
Imports DevExpress.Utils
Imports DevExpress.Utils.Drawing
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraBars.Docking2010.Views
Imports DevExpress.XtraBars.Docking2010.Views.Tabbed
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraBars.Ribbon.Gallery
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000025 RID: 37
	<DesignerGenerated()>
	Public Partial Class Main_Form
		Inherits RibbonForm

		' Token: 0x060003A9 RID: 937 RVA: 0x0003EEEC File Offset: 0x0003D2EC
		Public Sub New()
			AddHandler MyBase.Load, AddressOf Me.Main_Form_Load
			Main_Form.__ENCAddToList(Me)
			Me.components = Nothing
			Me.InitializeComponent()
		End Sub

		' Token: 0x060003AA RID: 938 RVA: 0x0003EF20 File Offset: 0x0003D320
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = Main_Form.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = Main_Form.__ENCList.Count = Main_Form.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = Main_Form.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = Main_Form.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								Main_Form.__ENCList(num) = Main_Form.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					Main_Form.__ENCList.RemoveRange(num, Main_Form.__ENCList.Count - num)
					Main_Form.__ENCList.Capacity = Main_Form.__ENCList.Count
				End If
				Main_Form.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x17000134 RID: 308
		' (get) Token: 0x060003AD RID: 941 RVA: 0x00040B70 File Offset: 0x0003EF70
		' (set) Token: 0x060003AE RID: 942 RVA: 0x00040B88 File Offset: 0x0003EF88
		Private Overridable Property tabbedView As TabbedView
			<DebuggerNonUserCode()>
			Get
				Return Me._tabbedView
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TabbedView)
				Me._tabbedView = value
			End Set
		End Property

		' Token: 0x17000135 RID: 309
		' (get) Token: 0x060003AF RID: 943 RVA: 0x00040B94 File Offset: 0x0003EF94
		' (set) Token: 0x060003B0 RID: 944 RVA: 0x00040BAC File Offset: 0x0003EFAC
		Private Overridable Property ribbonControl As RibbonControl
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonControl
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonControl)
				Me._ribbonControl = value
			End Set
		End Property

		' Token: 0x17000136 RID: 310
		' (get) Token: 0x060003B1 RID: 945 RVA: 0x00040BB8 File Offset: 0x0003EFB8
		' (set) Token: 0x060003B2 RID: 946 RVA: 0x00040BD0 File Offset: 0x0003EFD0
		Private Overridable Property ribbonPage As RibbonPage
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonPage
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPage)
				Me._ribbonPage = value
			End Set
		End Property

		' Token: 0x17000137 RID: 311
		' (get) Token: 0x060003B3 RID: 947 RVA: 0x00040BDC File Offset: 0x0003EFDC
		' (set) Token: 0x060003B4 RID: 948 RVA: 0x00040BF4 File Offset: 0x0003EFF4
		Private Overridable Property ribbonPageGroup As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonPageGroup
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._ribbonPageGroup = value
			End Set
		End Property

		' Token: 0x17000138 RID: 312
		' (get) Token: 0x060003B5 RID: 949 RVA: 0x00040C00 File Offset: 0x0003F000
		' (set) Token: 0x060003B6 RID: 950 RVA: 0x00040C18 File Offset: 0x0003F018
		Private Overridable Property ribbonStatusBar As RibbonStatusBar
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonStatusBar
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonStatusBar)
				Me._ribbonStatusBar = value
			End Set
		End Property

		' Token: 0x17000139 RID: 313
		' (get) Token: 0x060003B7 RID: 951 RVA: 0x00040C24 File Offset: 0x0003F024
		' (set) Token: 0x060003B8 RID: 952 RVA: 0x00040C3C File Offset: 0x0003F03C
		Private Overridable Property barSubItemNavigation As BarSubItem
			<DebuggerNonUserCode()>
			Get
				Return Me._barSubItemNavigation
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarSubItem)
				Me._barSubItemNavigation = value
			End Set
		End Property

		' Token: 0x1700013A RID: 314
		' (get) Token: 0x060003B9 RID: 953 RVA: 0x00040C48 File Offset: 0x0003F048
		' (set) Token: 0x060003BA RID: 954 RVA: 0x00040C60 File Offset: 0x0003F060
		Private Overridable Property skinRibbonGalleryBarItem As SkinRibbonGalleryBarItem
			<DebuggerNonUserCode()>
			Get
				Return Me._skinRibbonGalleryBarItem
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SkinRibbonGalleryBarItem)
				Me._skinRibbonGalleryBarItem = value
			End Set
		End Property

		' Token: 0x1700013B RID: 315
		' (get) Token: 0x060003BB RID: 955 RVA: 0x00040C6C File Offset: 0x0003F06C
		' (set) Token: 0x060003BC RID: 956 RVA: 0x00040C84 File Offset: 0x0003F084
		Private Overridable Property employeesBarButtonItem As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._employeesBarButtonItem
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._employeesBarButtonItem = value
			End Set
		End Property

		' Token: 0x1700013C RID: 316
		' (get) Token: 0x060003BD RID: 957 RVA: 0x00040C90 File Offset: 0x0003F090
		' (set) Token: 0x060003BE RID: 958 RVA: 0x00040CA8 File Offset: 0x0003F0A8
		Private Overridable Property customersBarButtonItem As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._customersBarButtonItem
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._customersBarButtonItem = value
			End Set
		End Property

		' Token: 0x1700013D RID: 317
		' (get) Token: 0x060003BF RID: 959 RVA: 0x00040CB4 File Offset: 0x0003F0B4
		' (set) Token: 0x060003C0 RID: 960 RVA: 0x00040CCC File Offset: 0x0003F0CC
		Friend Overridable Property SkinDropDownButtonItem As SkinDropDownButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._SkinDropDownButtonItem
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SkinDropDownButtonItem)
				Me._SkinDropDownButtonItem = value
			End Set
		End Property

		' Token: 0x1700013E RID: 318
		' (get) Token: 0x060003C1 RID: 961 RVA: 0x00040CD8 File Offset: 0x0003F0D8
		' (set) Token: 0x060003C2 RID: 962 RVA: 0x00040CF0 File Offset: 0x0003F0F0
		Friend Overridable Property SkinPaletteRibbonGalleryBarItem1 As SkinPaletteRibbonGalleryBarItem
			<DebuggerNonUserCode()>
			Get
				Return Me._SkinPaletteRibbonGalleryBarItem1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As SkinPaletteRibbonGalleryBarItem)
				Me._SkinPaletteRibbonGalleryBarItem1 = value
			End Set
		End Property

		' Token: 0x1700013F RID: 319
		' (get) Token: 0x060003C3 RID: 963 RVA: 0x00040CFC File Offset: 0x0003F0FC
		' (set) Token: 0x060003C4 RID: 964 RVA: 0x00040D14 File Offset: 0x0003F114
		Friend Overridable Property BarButtonItem1 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem1 = value
			End Set
		End Property

		' Token: 0x17000140 RID: 320
		' (get) Token: 0x060003C5 RID: 965 RVA: 0x00040D20 File Offset: 0x0003F120
		' (set) Token: 0x060003C6 RID: 966 RVA: 0x00040D38 File Offset: 0x0003F138
		Friend Overridable Property BarButtonItem2 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem2
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem2 = value
			End Set
		End Property

		' Token: 0x17000141 RID: 321
		' (get) Token: 0x060003C7 RID: 967 RVA: 0x00040D44 File Offset: 0x0003F144
		' (set) Token: 0x060003C8 RID: 968 RVA: 0x00040D5C File Offset: 0x0003F15C
		Friend Overridable Property RibbonPage4 As RibbonPage
			<DebuggerNonUserCode()>
			Get
				Return Me._RibbonPage4
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPage)
				Me._RibbonPage4 = value
			End Set
		End Property

		' Token: 0x17000142 RID: 322
		' (get) Token: 0x060003C9 RID: 969 RVA: 0x00040D68 File Offset: 0x0003F168
		' (set) Token: 0x060003CA RID: 970 RVA: 0x00040D80 File Offset: 0x0003F180
		Friend Overridable Property RibbonPageGroup4 As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._RibbonPageGroup4
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._RibbonPageGroup4 = value
			End Set
		End Property

		' Token: 0x17000143 RID: 323
		' (get) Token: 0x060003CB RID: 971 RVA: 0x00040D8C File Offset: 0x0003F18C
		' (set) Token: 0x060003CC RID: 972 RVA: 0x00040DA4 File Offset: 0x0003F1A4
		Private Overridable Property ribbonPageGroupNavigation As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._ribbonPageGroupNavigation
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._ribbonPageGroupNavigation = value
			End Set
		End Property

		' Token: 0x17000144 RID: 324
		' (get) Token: 0x060003CD RID: 973 RVA: 0x00040DB0 File Offset: 0x0003F1B0
		' (set) Token: 0x060003CE RID: 974 RVA: 0x00040DC8 File Offset: 0x0003F1C8
		Friend Overridable Property BarButtonItem3 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem3
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem3 = value
			End Set
		End Property

		' Token: 0x17000145 RID: 325
		' (get) Token: 0x060003CF RID: 975 RVA: 0x00040DD4 File Offset: 0x0003F1D4
		' (set) Token: 0x060003D0 RID: 976 RVA: 0x00040DEC File Offset: 0x0003F1EC
		Friend Overridable Property BarButtonItem4 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem4
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem4 = value
			End Set
		End Property

		' Token: 0x17000146 RID: 326
		' (get) Token: 0x060003D1 RID: 977 RVA: 0x00040DF8 File Offset: 0x0003F1F8
		' (set) Token: 0x060003D2 RID: 978 RVA: 0x00040E10 File Offset: 0x0003F210
		Friend Overridable Property BarButtonItem5 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem5
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem5 = value
			End Set
		End Property

		' Token: 0x17000147 RID: 327
		' (get) Token: 0x060003D3 RID: 979 RVA: 0x00040E1C File Offset: 0x0003F21C
		' (set) Token: 0x060003D4 RID: 980 RVA: 0x00040E34 File Offset: 0x0003F234
		Friend Overridable Property BarButtonItem6 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem6
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem6 = value
			End Set
		End Property

		' Token: 0x17000148 RID: 328
		' (get) Token: 0x060003D5 RID: 981 RVA: 0x00040E40 File Offset: 0x0003F240
		' (set) Token: 0x060003D6 RID: 982 RVA: 0x00040E58 File Offset: 0x0003F258
		Friend Overridable Property BarButtonItem7 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem7
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem7 = value
			End Set
		End Property

		' Token: 0x17000149 RID: 329
		' (get) Token: 0x060003D7 RID: 983 RVA: 0x00040E64 File Offset: 0x0003F264
		' (set) Token: 0x060003D8 RID: 984 RVA: 0x00040E7C File Offset: 0x0003F27C
		Friend Overridable Property BarButtonItem8 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem8
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem8_ItemClick
				Dim flag As Boolean = Me._BarButtonItem8 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem8.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem8 = value
				flag = Me._BarButtonItem8 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem8.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x1700014A RID: 330
		' (get) Token: 0x060003D9 RID: 985 RVA: 0x00040EDC File Offset: 0x0003F2DC
		' (set) Token: 0x060003DA RID: 986 RVA: 0x00040EF4 File Offset: 0x0003F2F4
		Friend Overridable Property BarButtonItem9 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem9
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem9_ItemClick
				Dim flag As Boolean = Me._BarButtonItem9 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem9.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem9 = value
				flag = Me._BarButtonItem9 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem9.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x1700014B RID: 331
		' (get) Token: 0x060003DB RID: 987 RVA: 0x00040F54 File Offset: 0x0003F354
		' (set) Token: 0x060003DC RID: 988 RVA: 0x00040F6C File Offset: 0x0003F36C
		Friend Overridable Property BarButtonItem10 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem10
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem10_ItemClick
				Dim flag As Boolean = Me._BarButtonItem10 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem10.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem10 = value
				flag = Me._BarButtonItem10 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem10.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x1700014C RID: 332
		' (get) Token: 0x060003DD RID: 989 RVA: 0x00040FCC File Offset: 0x0003F3CC
		' (set) Token: 0x060003DE RID: 990 RVA: 0x00040FE4 File Offset: 0x0003F3E4
		Friend Overridable Property BarButtonItem11 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem11
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem11_ItemClick
				Dim flag As Boolean = Me._BarButtonItem11 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem11.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem11 = value
				flag = Me._BarButtonItem11 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem11.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x1700014D RID: 333
		' (get) Token: 0x060003DF RID: 991 RVA: 0x00041044 File Offset: 0x0003F444
		' (set) Token: 0x060003E0 RID: 992 RVA: 0x0004105C File Offset: 0x0003F45C
		Friend Overridable Property BarButtonItem12 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem12
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem12_ItemClick
				Dim flag As Boolean = Me._BarButtonItem12 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem12.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem12 = value
				flag = Me._BarButtonItem12 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem12.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x1700014E RID: 334
		' (get) Token: 0x060003E1 RID: 993 RVA: 0x000410BC File Offset: 0x0003F4BC
		' (set) Token: 0x060003E2 RID: 994 RVA: 0x000410D4 File Offset: 0x0003F4D4
		Friend Overridable Property RibbonPageGroup1 As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._RibbonPageGroup1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._RibbonPageGroup1 = value
			End Set
		End Property

		' Token: 0x1700014F RID: 335
		' (get) Token: 0x060003E3 RID: 995 RVA: 0x000410E0 File Offset: 0x0003F4E0
		' (set) Token: 0x060003E4 RID: 996 RVA: 0x000410F8 File Offset: 0x0003F4F8
		Friend Overridable Property RibbonPageGroup2 As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._RibbonPageGroup2
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._RibbonPageGroup2 = value
			End Set
		End Property

		' Token: 0x17000150 RID: 336
		' (get) Token: 0x060003E5 RID: 997 RVA: 0x00041104 File Offset: 0x0003F504
		' (set) Token: 0x060003E6 RID: 998 RVA: 0x0004111C File Offset: 0x0003F51C
		Friend Overridable Property BarButtonItem13 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem13
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem13_ItemClick
				Dim flag As Boolean = Me._BarButtonItem13 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem13.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem13 = value
				flag = Me._BarButtonItem13 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem13.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000151 RID: 337
		' (get) Token: 0x060003E7 RID: 999 RVA: 0x0004117C File Offset: 0x0003F57C
		' (set) Token: 0x060003E8 RID: 1000 RVA: 0x00041194 File Offset: 0x0003F594
		Friend Overridable Property BarButtonItem14 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem14
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem14_ItemClick
				Dim flag As Boolean = Me._BarButtonItem14 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem14.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem14 = value
				flag = Me._BarButtonItem14 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem14.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000152 RID: 338
		' (get) Token: 0x060003E9 RID: 1001 RVA: 0x000411F4 File Offset: 0x0003F5F4
		' (set) Token: 0x060003EA RID: 1002 RVA: 0x0004120C File Offset: 0x0003F60C
		Friend Overridable Property BarButtonItem16 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem16
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem16_ItemClick
				Dim flag As Boolean = Me._BarButtonItem16 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem16.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem16 = value
				flag = Me._BarButtonItem16 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem16.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000153 RID: 339
		' (get) Token: 0x060003EB RID: 1003 RVA: 0x0004126C File Offset: 0x0003F66C
		' (set) Token: 0x060003EC RID: 1004 RVA: 0x00041284 File Offset: 0x0003F684
		Friend Overridable Property BarButtonItem17 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem17
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem17_ItemClick
				Dim flag As Boolean = Me._BarButtonItem17 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem17.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem17 = value
				flag = Me._BarButtonItem17 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem17.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000154 RID: 340
		' (get) Token: 0x060003ED RID: 1005 RVA: 0x000412E4 File Offset: 0x0003F6E4
		' (set) Token: 0x060003EE RID: 1006 RVA: 0x000412FC File Offset: 0x0003F6FC
		Friend Overridable Property BarButtonItem18 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem18
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem18_ItemClick
				Dim flag As Boolean = Me._BarButtonItem18 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem18.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem18 = value
				flag = Me._BarButtonItem18 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem18.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000155 RID: 341
		' (get) Token: 0x060003EF RID: 1007 RVA: 0x0004135C File Offset: 0x0003F75C
		' (set) Token: 0x060003F0 RID: 1008 RVA: 0x00041374 File Offset: 0x0003F774
		Friend Overridable Property BarButtonItem19 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem19
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem19_ItemClick
				Dim flag As Boolean = Me._BarButtonItem19 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem19.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem19 = value
				flag = Me._BarButtonItem19 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem19.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000156 RID: 342
		' (get) Token: 0x060003F1 RID: 1009 RVA: 0x000413D4 File Offset: 0x0003F7D4
		' (set) Token: 0x060003F2 RID: 1010 RVA: 0x000413EC File Offset: 0x0003F7EC
		Friend Overridable Property BarButtonItem20 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem20
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem20_ItemClick
				Dim flag As Boolean = Me._BarButtonItem20 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem20.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem20 = value
				flag = Me._BarButtonItem20 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem20.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000157 RID: 343
		' (get) Token: 0x060003F3 RID: 1011 RVA: 0x0004144C File Offset: 0x0003F84C
		' (set) Token: 0x060003F4 RID: 1012 RVA: 0x00041464 File Offset: 0x0003F864
		Friend Overridable Property BarButtonItem21 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem21
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem21_ItemClick
				Dim flag As Boolean = Me._BarButtonItem21 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem21.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem21 = value
				flag = Me._BarButtonItem21 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem21.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000158 RID: 344
		' (get) Token: 0x060003F5 RID: 1013 RVA: 0x000414C4 File Offset: 0x0003F8C4
		' (set) Token: 0x060003F6 RID: 1014 RVA: 0x000414DC File Offset: 0x0003F8DC
		Friend Overridable Property BarButtonItem22 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem22
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem22_ItemClick
				Dim flag As Boolean = Me._BarButtonItem22 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem22.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem22 = value
				flag = Me._BarButtonItem22 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem22.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000159 RID: 345
		' (get) Token: 0x060003F7 RID: 1015 RVA: 0x0004153C File Offset: 0x0003F93C
		' (set) Token: 0x060003F8 RID: 1016 RVA: 0x00041554 File Offset: 0x0003F954
		Friend Overridable Property BarButtonItem23 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem23
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem23 = value
			End Set
		End Property

		' Token: 0x1700015A RID: 346
		' (get) Token: 0x060003F9 RID: 1017 RVA: 0x00041560 File Offset: 0x0003F960
		' (set) Token: 0x060003FA RID: 1018 RVA: 0x00041578 File Offset: 0x0003F978
		Friend Overridable Property BarButtonItem24 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem24
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem24 = value
			End Set
		End Property

		' Token: 0x1700015B RID: 347
		' (get) Token: 0x060003FB RID: 1019 RVA: 0x00041584 File Offset: 0x0003F984
		' (set) Token: 0x060003FC RID: 1020 RVA: 0x0004159C File Offset: 0x0003F99C
		Friend Overridable Property BarButtonItem25 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem25
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Me._BarButtonItem25 = value
			End Set
		End Property

		' Token: 0x1700015C RID: 348
		' (get) Token: 0x060003FD RID: 1021 RVA: 0x000415A8 File Offset: 0x0003F9A8
		' (set) Token: 0x060003FE RID: 1022 RVA: 0x000415C0 File Offset: 0x0003F9C0
		Friend Overridable Property RibbonPageGroup5 As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._RibbonPageGroup5
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._RibbonPageGroup5 = value
			End Set
		End Property

		' Token: 0x1700015D RID: 349
		' (get) Token: 0x060003FF RID: 1023 RVA: 0x000415CC File Offset: 0x0003F9CC
		' (set) Token: 0x06000400 RID: 1024 RVA: 0x000415E4 File Offset: 0x0003F9E4
		Friend Overridable Property RibbonPageGroup3 As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._RibbonPageGroup3
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._RibbonPageGroup3 = value
			End Set
		End Property

		' Token: 0x1700015E RID: 350
		' (get) Token: 0x06000401 RID: 1025 RVA: 0x000415F0 File Offset: 0x0003F9F0
		' (set) Token: 0x06000402 RID: 1026 RVA: 0x00041608 File Offset: 0x0003FA08
		Friend Overridable Property RibbonPageGroup6 As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._RibbonPageGroup6
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._RibbonPageGroup6 = value
			End Set
		End Property

		' Token: 0x1700015F RID: 351
		' (get) Token: 0x06000403 RID: 1027 RVA: 0x00041614 File Offset: 0x0003FA14
		' (set) Token: 0x06000404 RID: 1028 RVA: 0x0004162C File Offset: 0x0003FA2C
		Friend Overridable Property BarButtonItem26 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem26
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem26_ItemClick
				Dim flag As Boolean = Me._BarButtonItem26 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem26.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem26 = value
				flag = Me._BarButtonItem26 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem26.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000160 RID: 352
		' (get) Token: 0x06000405 RID: 1029 RVA: 0x0004168C File Offset: 0x0003FA8C
		' (set) Token: 0x06000406 RID: 1030 RVA: 0x000416A4 File Offset: 0x0003FAA4
		Friend Overridable Property DocumentManager1 As DocumentManager
			<DebuggerNonUserCode()>
			Get
				Return Me._DocumentManager1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As DocumentManager)
				Me._DocumentManager1 = value
			End Set
		End Property

		' Token: 0x17000161 RID: 353
		' (get) Token: 0x06000407 RID: 1031 RVA: 0x000416B0 File Offset: 0x0003FAB0
		' (set) Token: 0x06000408 RID: 1032 RVA: 0x000416C8 File Offset: 0x0003FAC8
		Friend Overridable Property TabbedView1 As TabbedView
			<DebuggerNonUserCode()>
			Get
				Return Me._TabbedView1
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TabbedView)
				Me._TabbedView1 = value
			End Set
		End Property

		' Token: 0x17000162 RID: 354
		' (get) Token: 0x06000409 RID: 1033 RVA: 0x000416D4 File Offset: 0x0003FAD4
		' (set) Token: 0x0600040A RID: 1034 RVA: 0x000416EC File Offset: 0x0003FAEC
		Friend Overridable Property BarButtonItem15 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem15
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem15_ItemClick_1
				Dim flag As Boolean = Me._BarButtonItem15 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem15.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem15 = value
				flag = Me._BarButtonItem15 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem15.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000163 RID: 355
		' (get) Token: 0x0600040B RID: 1035 RVA: 0x0004174C File Offset: 0x0003FB4C
		' (set) Token: 0x0600040C RID: 1036 RVA: 0x00041764 File Offset: 0x0003FB64
		Friend Overridable Property BarButtonItem27 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem27
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem27_ItemClick
				Dim flag As Boolean = Me._BarButtonItem27 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem27.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem27 = value
				flag = Me._BarButtonItem27 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem27.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000164 RID: 356
		' (get) Token: 0x0600040D RID: 1037 RVA: 0x000417C4 File Offset: 0x0003FBC4
		' (set) Token: 0x0600040E RID: 1038 RVA: 0x000417DC File Offset: 0x0003FBDC
		Friend Overridable Property RibbonPageGroup7 As RibbonPageGroup
			<DebuggerNonUserCode()>
			Get
				Return Me._RibbonPageGroup7
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As RibbonPageGroup)
				Me._RibbonPageGroup7 = value
			End Set
		End Property

		' Token: 0x17000165 RID: 357
		' (get) Token: 0x0600040F RID: 1039 RVA: 0x000417E8 File Offset: 0x0003FBE8
		' (set) Token: 0x06000410 RID: 1040 RVA: 0x00041800 File Offset: 0x0003FC00
		Friend Overridable Property BarButtonItem28 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem28
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem28_ItemClick
				Dim flag As Boolean = Me._BarButtonItem28 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem28.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem28 = value
				flag = Me._BarButtonItem28 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem28.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x17000166 RID: 358
		' (get) Token: 0x06000411 RID: 1041 RVA: 0x00041860 File Offset: 0x0003FC60
		' (set) Token: 0x06000412 RID: 1042 RVA: 0x00041878 File Offset: 0x0003FC78
		Friend Overridable Property BarButtonItem29 As BarButtonItem
			<DebuggerNonUserCode()>
			Get
				Return Me._BarButtonItem29
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BarButtonItem)
				Dim itemClickEventHandler As ItemClickEventHandler = AddressOf Me.BarButtonItem29_ItemClick
				Dim flag As Boolean = Me._BarButtonItem29 IsNot Nothing
				If flag Then
					RemoveHandler Me._BarButtonItem29.ItemClick, itemClickEventHandler
				End If
				Me._BarButtonItem29 = value
				flag = Me._BarButtonItem29 IsNot Nothing
				If flag Then
					AddHandler Me._BarButtonItem29.ItemClick, itemClickEventHandler
				End If
			End Set
		End Property

		' Token: 0x06000413 RID: 1043 RVA: 0x000418D8 File Offset: 0x0003FCD8
		Private Sub SimpleButton1_Click(sender As Object, e As EventArgs)
			New QuickBookingForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000414 RID: 1044 RVA: 0x000418FC File Offset: 0x0003FCFC
		Private Sub SimpleButton2_Click(sender As Object, e As EventArgs)
			New Waitingform() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000415 RID: 1045 RVA: 0x00041920 File Offset: 0x0003FD20
		Private Sub SimpleButton3_Click(sender As Object, e As EventArgs)
			New WaitingListForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000416 RID: 1046 RVA: 0x00041944 File Offset: 0x0003FD44
		Private Sub SimpleButton5_Click(sender As Object, e As EventArgs)
			New AddExpenseCategory() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000417 RID: 1047 RVA: 0x00041968 File Offset: 0x0003FD68
		Private Sub SimpleButton4_Click(sender As Object, e As EventArgs)
			New ExpensesForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000418 RID: 1048 RVA: 0x0004198C File Offset: 0x0003FD8C
		Private Sub SimpleButton6_Click(sender As Object, e As EventArgs)
			New AddPatientForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000419 RID: 1049 RVA: 0x000419B0 File Offset: 0x0003FDB0
		Private Sub SimpleButton8_Click(sender As Object, e As EventArgs)
			New MediciensFRM() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x0600041A RID: 1050 RVA: 0x000419D4 File Offset: 0x0003FDD4
		Private Sub SimpleButton9_Click(sender As Object, e As EventArgs)
			New ServiceManagementForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x0600041B RID: 1051 RVA: 0x000419F8 File Offset: 0x0003FDF8
		Private Sub BarButtonItem11_ItemClick(sender As Object, e As ItemClickEventArgs)
			New AddNewExpenseForm() With { .Text = "تسجيل مصروف" }.Show()
		End Sub

		' Token: 0x0600041C RID: 1052 RVA: 0x00041A20 File Offset: 0x0003FE20
		Private Sub SimpleButton7_Click(sender As Object, e As EventArgs)
			New SearchPatientForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x0600041D RID: 1053 RVA: 0x00041A44 File Offset: 0x0003FE44
		Private Sub BarButtonItem17_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim frm As AddPatientForm = New AddPatientForm()
			frm.Show()
		End Sub

		' Token: 0x0600041E RID: 1054 RVA: 0x00041A60 File Offset: 0x0003FE60
		Private Sub BarButtonItem18_ItemClick(sender As Object, e As ItemClickEventArgs)
			New SearchPatientForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x0600041F RID: 1055 RVA: 0x00041A84 File Offset: 0x0003FE84
		Private Sub BarButtonItem19_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Reception", False) = 0
			If flag Then
				MessageBox.Show("خطأ في الصلاحيات", "هذه النافذة متاحة للطبيب فقط", MessageBoxButtons.OK)
			Else
				flag = (Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Doctor", False) = 0) Or (Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) = 0)
				If flag Then
					New frmPrescription() With { .MdiParent = Me }.Show()
				End If
			End If
		End Sub

		' Token: 0x06000420 RID: 1056 RVA: 0x00041B2C File Offset: 0x0003FF2C
		Private Sub BarButtonItem8_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim frm As QuickBookingForm = New QuickBookingForm()
			frm.Show()
		End Sub

		' Token: 0x06000421 RID: 1057 RVA: 0x00041B48 File Offset: 0x0003FF48
		Private Sub BarButtonItem9_ItemClick(sender As Object, e As ItemClickEventArgs)
			New WaitingListForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000422 RID: 1058 RVA: 0x00041B6C File Offset: 0x0003FF6C
		Private Sub BarButtonItem10_ItemClick(sender As Object, e As ItemClickEventArgs)
			New Waitingform() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000423 RID: 1059 RVA: 0x00041B90 File Offset: 0x0003FF90
		Private Sub BarButtonItem12_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim frm As AddExpenseCategory = New AddExpenseCategory()
			frm.Show()
		End Sub

		' Token: 0x06000424 RID: 1060 RVA: 0x00041BAC File Offset: 0x0003FFAC
		Private Sub BarButtonItem13_ItemClick(sender As Object, e As ItemClickEventArgs)
			New ExpensesForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000425 RID: 1061 RVA: 0x00041BD0 File Offset: 0x0003FFD0
		Private Sub BarButtonItem14_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) = 0
			If flag Then
				New UsersManagement() With { .MdiParent = Me }.Show()
			Else
				MessageBox.Show("خطأ في الصلاحيات", "ليس لديك صلاحيات كافية", MessageBoxButtons.OK)
			End If
		End Sub

		' Token: 0x06000426 RID: 1062 RVA: 0x00041C30 File Offset: 0x00040030
		Private Sub BarButtonItem15_ItemClick(sender As Object, e As ItemClickEventArgs)
		End Sub

		' Token: 0x06000427 RID: 1063 RVA: 0x00041C34 File Offset: 0x00040034
		Private Sub BarButtonItem16_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim flag As Boolean = Operators.CompareString(MyProject.Forms.Form1.lbluserrole.Text, "Admin", False) = 0
			If flag Then
				New UsersManagement() With { .MdiParent = Me }.Show()
			Else
				MessageBox.Show("خطأ في الصلاحيات", "ليس لديك صلاحيات كافية", MessageBoxButtons.OK)
			End If
		End Sub

		' Token: 0x06000428 RID: 1064 RVA: 0x00041C94 File Offset: 0x00040094
		Private Sub BarButtonItem20_ItemClick(sender As Object, e As ItemClickEventArgs)
			New ServiceManagementForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000429 RID: 1065 RVA: 0x00041CB8 File Offset: 0x000400B8
		Private Sub BarButtonItem21_ItemClick(sender As Object, e As ItemClickEventArgs)
			New MediciensFRM() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x0600042A RID: 1066 RVA: 0x00041CDC File Offset: 0x000400DC
		Private Sub BarButtonItem22_ItemClick(sender As Object, e As ItemClickEventArgs)
			Dim frm As ActivationForm = New ActivationForm()
			frm.Show()
		End Sub

		' Token: 0x0600042B RID: 1067 RVA: 0x00041CF8 File Offset: 0x000400F8
		Private Sub Main_Form_Load(sender As Object, e As EventArgs)
			New Form1() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x0600042C RID: 1068 RVA: 0x00041D1C File Offset: 0x0004011C
		Private Sub BarButtonItem26_ItemClick(sender As Object, e As ItemClickEventArgs)
			New frmPrescriptionsList() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x0600042D RID: 1069 RVA: 0x00041D40 File Offset: 0x00040140
		Private Sub SimpleButton1_Click_1(sender As Object, e As EventArgs)
			New Payment() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x0600042E RID: 1070 RVA: 0x00041D64 File Offset: 0x00040164
		Private Sub BarButtonItem27_ItemClick(sender As Object, e As ItemClickEventArgs)
			New IncomeFRM() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x0600042F RID: 1071 RVA: 0x00041D88 File Offset: 0x00040188
		Private Sub BarButtonItem28_ItemClick(sender As Object, e As ItemClickEventArgs)
			New RevenueForm() With { .MdiParent = Me }.Show()
		End Sub

		' Token: 0x06000430 RID: 1072 RVA: 0x00041DAC File Offset: 0x000401AC
		Private Sub BarButtonItem15_ItemClick_1(sender As Object, e As ItemClickEventArgs)
			Dim frm As Payment = New Payment()
			frm.Show()
		End Sub

		' Token: 0x06000431 RID: 1073 RVA: 0x00041DC8 File Offset: 0x000401C8
		Private Sub BarButtonItem29_ItemClick(sender As Object, e As ItemClickEventArgs)
			MyProject.Forms.FRMSettings.Show()
		End Sub

		' Token: 0x04000183 RID: 387
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x04000185 RID: 389
		<AccessedThroughProperty("tabbedView")>
		Private _tabbedView As TabbedView

		' Token: 0x04000186 RID: 390
		<AccessedThroughProperty("ribbonControl")>
		Private _ribbonControl As RibbonControl

		' Token: 0x04000187 RID: 391
		<AccessedThroughProperty("ribbonPage")>
		Private _ribbonPage As RibbonPage

		' Token: 0x04000188 RID: 392
		<AccessedThroughProperty("ribbonPageGroup")>
		Private _ribbonPageGroup As RibbonPageGroup

		' Token: 0x04000189 RID: 393
		<AccessedThroughProperty("ribbonStatusBar")>
		Private _ribbonStatusBar As RibbonStatusBar

		' Token: 0x0400018A RID: 394
		<AccessedThroughProperty("barSubItemNavigation")>
		Private _barSubItemNavigation As BarSubItem

		' Token: 0x0400018B RID: 395
		<AccessedThroughProperty("skinRibbonGalleryBarItem")>
		Private _skinRibbonGalleryBarItem As SkinRibbonGalleryBarItem

		' Token: 0x0400018C RID: 396
		<AccessedThroughProperty("employeesBarButtonItem")>
		Private _employeesBarButtonItem As BarButtonItem

		' Token: 0x0400018D RID: 397
		<AccessedThroughProperty("customersBarButtonItem")>
		Private _customersBarButtonItem As BarButtonItem

		' Token: 0x0400018E RID: 398
		<AccessedThroughProperty("SkinDropDownButtonItem")>
		Private _SkinDropDownButtonItem As SkinDropDownButtonItem

		' Token: 0x0400018F RID: 399
		<AccessedThroughProperty("SkinPaletteRibbonGalleryBarItem1")>
		Private _SkinPaletteRibbonGalleryBarItem1 As SkinPaletteRibbonGalleryBarItem

		' Token: 0x04000190 RID: 400
		<AccessedThroughProperty("BarButtonItem1")>
		Private _BarButtonItem1 As BarButtonItem

		' Token: 0x04000191 RID: 401
		<AccessedThroughProperty("BarButtonItem2")>
		Private _BarButtonItem2 As BarButtonItem

		' Token: 0x04000192 RID: 402
		<AccessedThroughProperty("RibbonPage4")>
		Private _RibbonPage4 As RibbonPage

		' Token: 0x04000193 RID: 403
		<AccessedThroughProperty("RibbonPageGroup4")>
		Private _RibbonPageGroup4 As RibbonPageGroup

		' Token: 0x04000194 RID: 404
		<AccessedThroughProperty("ribbonPageGroupNavigation")>
		Private _ribbonPageGroupNavigation As RibbonPageGroup

		' Token: 0x04000195 RID: 405
		<AccessedThroughProperty("BarButtonItem3")>
		Private _BarButtonItem3 As BarButtonItem

		' Token: 0x04000196 RID: 406
		<AccessedThroughProperty("BarButtonItem4")>
		Private _BarButtonItem4 As BarButtonItem

		' Token: 0x04000197 RID: 407
		<AccessedThroughProperty("BarButtonItem5")>
		Private _BarButtonItem5 As BarButtonItem

		' Token: 0x04000198 RID: 408
		<AccessedThroughProperty("BarButtonItem6")>
		Private _BarButtonItem6 As BarButtonItem

		' Token: 0x04000199 RID: 409
		<AccessedThroughProperty("BarButtonItem7")>
		Private _BarButtonItem7 As BarButtonItem

		' Token: 0x0400019A RID: 410
		<AccessedThroughProperty("BarButtonItem8")>
		Private _BarButtonItem8 As BarButtonItem

		' Token: 0x0400019B RID: 411
		<AccessedThroughProperty("BarButtonItem9")>
		Private _BarButtonItem9 As BarButtonItem

		' Token: 0x0400019C RID: 412
		<AccessedThroughProperty("BarButtonItem10")>
		Private _BarButtonItem10 As BarButtonItem

		' Token: 0x0400019D RID: 413
		<AccessedThroughProperty("BarButtonItem11")>
		Private _BarButtonItem11 As BarButtonItem

		' Token: 0x0400019E RID: 414
		<AccessedThroughProperty("BarButtonItem12")>
		Private _BarButtonItem12 As BarButtonItem

		' Token: 0x0400019F RID: 415
		<AccessedThroughProperty("RibbonPageGroup1")>
		Private _RibbonPageGroup1 As RibbonPageGroup

		' Token: 0x040001A0 RID: 416
		<AccessedThroughProperty("RibbonPageGroup2")>
		Private _RibbonPageGroup2 As RibbonPageGroup

		' Token: 0x040001A1 RID: 417
		<AccessedThroughProperty("BarButtonItem13")>
		Private _BarButtonItem13 As BarButtonItem

		' Token: 0x040001A2 RID: 418
		<AccessedThroughProperty("BarButtonItem14")>
		Private _BarButtonItem14 As BarButtonItem

		' Token: 0x040001A3 RID: 419
		<AccessedThroughProperty("BarButtonItem16")>
		Private _BarButtonItem16 As BarButtonItem

		' Token: 0x040001A4 RID: 420
		<AccessedThroughProperty("BarButtonItem17")>
		Private _BarButtonItem17 As BarButtonItem

		' Token: 0x040001A5 RID: 421
		<AccessedThroughProperty("BarButtonItem18")>
		Private _BarButtonItem18 As BarButtonItem

		' Token: 0x040001A6 RID: 422
		<AccessedThroughProperty("BarButtonItem19")>
		Private _BarButtonItem19 As BarButtonItem

		' Token: 0x040001A7 RID: 423
		<AccessedThroughProperty("BarButtonItem20")>
		Private _BarButtonItem20 As BarButtonItem

		' Token: 0x040001A8 RID: 424
		<AccessedThroughProperty("BarButtonItem21")>
		Private _BarButtonItem21 As BarButtonItem

		' Token: 0x040001A9 RID: 425
		<AccessedThroughProperty("BarButtonItem22")>
		Private _BarButtonItem22 As BarButtonItem

		' Token: 0x040001AA RID: 426
		<AccessedThroughProperty("BarButtonItem23")>
		Private _BarButtonItem23 As BarButtonItem

		' Token: 0x040001AB RID: 427
		<AccessedThroughProperty("BarButtonItem24")>
		Private _BarButtonItem24 As BarButtonItem

		' Token: 0x040001AC RID: 428
		<AccessedThroughProperty("BarButtonItem25")>
		Private _BarButtonItem25 As BarButtonItem

		' Token: 0x040001AD RID: 429
		<AccessedThroughProperty("RibbonPageGroup5")>
		Private _RibbonPageGroup5 As RibbonPageGroup

		' Token: 0x040001AE RID: 430
		<AccessedThroughProperty("RibbonPageGroup3")>
		Private _RibbonPageGroup3 As RibbonPageGroup

		' Token: 0x040001AF RID: 431
		<AccessedThroughProperty("RibbonPageGroup6")>
		Private _RibbonPageGroup6 As RibbonPageGroup

		' Token: 0x040001B0 RID: 432
		<AccessedThroughProperty("BarButtonItem26")>
		Private _BarButtonItem26 As BarButtonItem

		' Token: 0x040001B1 RID: 433
		<AccessedThroughProperty("DocumentManager1")>
		Private _DocumentManager1 As DocumentManager

		' Token: 0x040001B2 RID: 434
		<AccessedThroughProperty("TabbedView1")>
		Private _TabbedView1 As TabbedView

		' Token: 0x040001B3 RID: 435
		<AccessedThroughProperty("BarButtonItem15")>
		Private _BarButtonItem15 As BarButtonItem

		' Token: 0x040001B4 RID: 436
		<AccessedThroughProperty("BarButtonItem27")>
		Private _BarButtonItem27 As BarButtonItem

		' Token: 0x040001B5 RID: 437
		<AccessedThroughProperty("RibbonPageGroup7")>
		Private _RibbonPageGroup7 As RibbonPageGroup

		' Token: 0x040001B6 RID: 438
		<AccessedThroughProperty("BarButtonItem28")>
		Private _BarButtonItem28 As BarButtonItem

		' Token: 0x040001B7 RID: 439
		<AccessedThroughProperty("BarButtonItem29")>
		Private _BarButtonItem29 As BarButtonItem
	End Class
End Namespace
