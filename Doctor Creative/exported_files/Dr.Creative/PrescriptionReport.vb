Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports DevExpress.Xpo
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraReports.UI
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200002A RID: 42
	<DesignerGenerated()>
	Public Class PrescriptionReport
		Inherits XtraReport

		' Token: 0x06000445 RID: 1093 RVA: 0x00041DEC File Offset: 0x000401EC
		<DebuggerNonUserCode()>
		Private Shared Sub __ENCAddToList(value As Object)
			Dim _ENCList As List(Of WeakReference) = PrescriptionReport.__ENCList
			Dim flag As Boolean = False
			Try
				Monitor.Enter(_ENCList, flag)
				Dim flag2 As Boolean = PrescriptionReport.__ENCList.Count = PrescriptionReport.__ENCList.Capacity
				If flag2 Then
					Dim num As Integer = 0
					Dim num2 As Integer = 0
					Dim num3 As Integer = PrescriptionReport.__ENCList.Count - 1
					Dim num4 As Integer = num2
					While True
						Dim num5 As Integer = num4
						Dim num6 As Integer = num3
						If num5 > num6 Then
							Exit For
						End If
						Dim weakReference As WeakReference = PrescriptionReport.__ENCList(num4)
						flag2 = weakReference.IsAlive
						If flag2 Then
							Dim flag3 As Boolean = num4 <> num
							If flag3 Then
								PrescriptionReport.__ENCList(num) = PrescriptionReport.__ENCList(num4)
							End If
							num += 1
						End If
						num4 += 1
					End While
					PrescriptionReport.__ENCList.RemoveRange(num, PrescriptionReport.__ENCList.Count - num)
					PrescriptionReport.__ENCList.Capacity = PrescriptionReport.__ENCList.Count
				End If
				PrescriptionReport.__ENCList.Add(New WeakReference(RuntimeHelpers.GetObjectValue(value)))
			Finally
				Dim flag3 As Boolean = flag
				If flag3 Then
					Monitor.[Exit](_ENCList)
				End If
			End Try
		End Sub

		' Token: 0x06000446 RID: 1094 RVA: 0x00041EFC File Offset: 0x000402FC
		<DebuggerNonUserCode()>
		Protected Overrides Sub Dispose(disposing As Boolean)
			Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
			If flag Then
				Me.components.Dispose()
			End If
			MyBase.Dispose(disposing)
		End Sub

		' Token: 0x06000447 RID: 1095 RVA: 0x00041F34 File Offset: 0x00040334
		<DebuggerStepThrough()>
		Private Sub InitializeComponent()
			Me.TopMargin = New TopMarginBand()
			Me.BottomMargin = New BottomMarginBand()
			Me.Detail = New DetailBand()
			CType(Me, ISupportInitialize).BeginInit()
			Me.TopMargin.Name = "TopMargin"
			Me.BottomMargin.Name = "BottomMargin"
			Me.Detail.Name = "Detail"
			Me.Bands.AddRange(New Band() { Me.TopMargin, Me.BottomMargin, Me.Detail })
			Me.Font = New Font("Arial", 9.75F)
			Me.Version = "20.1"
			CType(Me, ISupportInitialize).EndInit()
		End Sub

		' Token: 0x1700016E RID: 366
		' (get) Token: 0x06000448 RID: 1096 RVA: 0x00041FFC File Offset: 0x000403FC
		' (set) Token: 0x06000449 RID: 1097 RVA: 0x00042014 File Offset: 0x00040414
		Friend Overridable Property TopMargin As TopMarginBand
			<DebuggerNonUserCode()>
			Get
				Return Me._TopMargin
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As TopMarginBand)
				Me._TopMargin = value
			End Set
		End Property

		' Token: 0x1700016F RID: 367
		' (get) Token: 0x0600044A RID: 1098 RVA: 0x00042020 File Offset: 0x00040420
		' (set) Token: 0x0600044B RID: 1099 RVA: 0x00042038 File Offset: 0x00040438
		Friend Overridable Property BottomMargin As BottomMarginBand
			<DebuggerNonUserCode()>
			Get
				Return Me._BottomMargin
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As BottomMarginBand)
				Me._BottomMargin = value
			End Set
		End Property

		' Token: 0x17000170 RID: 368
		' (get) Token: 0x0600044C RID: 1100 RVA: 0x00042044 File Offset: 0x00040444
		' (set) Token: 0x0600044D RID: 1101 RVA: 0x0004205C File Offset: 0x0004045C
		Friend Overridable Property Detail As DetailBand
			<DebuggerNonUserCode()>
			Get
				Return Me._Detail
			End Get
			<DebuggerNonUserCode()>
			<MethodImpl(MethodImplOptions.Synchronized)>
			Set(value As DetailBand)
				Me._Detail = value
			End Set
		End Property

		' Token: 0x0600044E RID: 1102 RVA: 0x00042068 File Offset: 0x00040468
		Public Sub New(patientName As String, prescriptionDate As DateTime, prescriptionItems As DataTable, generalNotes As String)
			PrescriptionReport.__ENCAddToList(Me)
			Me.Landscape = False
			Me.Margins = New Margins(50, 50, 50, 50)
			Me.PaperKind = PaperKind.A4
			Dim reportHeader As ReportHeaderBand = New ReportHeaderBand()
			Dim pageHeader As PageHeaderBand = New PageHeaderBand()
			Dim detail As DetailBand = New DetailBand()
			Dim reportFooter As ReportFooterBand = New ReportFooterBand()
			Me.Bands.AddRange(New Band() { reportHeader, pageHeader, detail, reportFooter })
			Me.CreateHeader(reportHeader)
			Me.CreatePatientInfo(pageHeader, patientName, prescriptionDate)
			Me.CreatePrescriptionItems(detail, prescriptionItems)
			Me.CreateFooter(reportFooter, generalNotes)
		End Sub

		' Token: 0x0600044F RID: 1103 RVA: 0x00042118 File Offset: 0x00040518
		Private Sub CreateHeader(band As ReportHeaderBand)
			band.Height = 150
			Dim pbLogo As XRPictureBox = New XRPictureBox()
			pbLogo.ImageUrl = writesession.logoPath
			Dim xrcontrol As XRControl = pbLogo
			Dim sizeF As SizeF = New SizeF(100F, 100F)
			xrcontrol.SizeF = sizeF
			Dim xrcontrol2 As XRControl = pbLogo
			Dim pointF As PointF = New PointF(0F, 0F)
			xrcontrol2.LocationF = pointF
			pbLogo.Sizing = ImageSizeMode.StretchImage
			band.Controls.Add(pbLogo)
			Dim lblClinicName As XRLabel = New XRLabel()
			lblClinicName.Text = writesession.clinicName
			lblClinicName.Font = New Font("Arial", 14F, FontStyle.Bold)
			Dim xrcontrol3 As XRControl = lblClinicName
			sizeF = New SizeF(600F, 30F)
			xrcontrol3.SizeF = sizeF
			Dim xrcontrol4 As XRControl = lblClinicName
			pointF = New PointF(120F, 10F)
			xrcontrol4.LocationF = pointF
			lblClinicName.TextAlignment = TextAlignment.MiddleCenter
			band.Controls.Add(lblClinicName)
			Dim lblDoctorName As XRLabel = New XRLabel()
			lblDoctorName.Text = writesession.doctorName
			lblDoctorName.Font = New Font("Arial", 12F, FontStyle.Bold)
			Dim xrcontrol5 As XRControl = lblDoctorName
			sizeF = New SizeF(600F, 25F)
			xrcontrol5.SizeF = sizeF
			Dim xrcontrol6 As XRControl = lblDoctorName
			pointF = New PointF(120F, 50F)
			xrcontrol6.LocationF = pointF
			lblDoctorName.TextAlignment = TextAlignment.MiddleCenter
			band.Controls.Add(lblDoctorName)
			Dim lblClinicDetails As XRLabel = New XRLabel()
			lblClinicDetails.Text = writesession.clinicDetails
			lblClinicDetails.Font = New Font("Arial", 10F)
			Dim xrcontrol7 As XRControl = lblClinicDetails
			sizeF = New SizeF(600F, 20F)
			xrcontrol7.SizeF = sizeF
			Dim xrcontrol8 As XRControl = lblClinicDetails
			pointF = New PointF(120F, 85F)
			xrcontrol8.LocationF = pointF
			lblClinicDetails.TextAlignment = TextAlignment.MiddleCenter
			band.Controls.Add(lblClinicDetails)
			Dim line As XRLine = New XRLine()
			Dim xrcontrol9 As XRControl = line
			pointF = New PointF(0F, 120F)
			xrcontrol9.LocationF = pointF
			Dim xrcontrol10 As XRControl = line
			sizeF = New SizeF(750F, 5F)
			xrcontrol10.SizeF = sizeF
			band.Controls.Add(line)
		End Sub

		' Token: 0x06000450 RID: 1104 RVA: 0x00042340 File Offset: 0x00040740
		Private Sub CreatePatientInfo(band As PageHeaderBand, patientName As String, prescriptionDate As DateTime)
			band.Height = 60
			Dim lblPatient As XRLabel = New XRLabel()
			lblPatient.Text = "اسم المريض: " + patientName
			lblPatient.Font = New Font("Arial", 12F, FontStyle.Bold)
			Dim xrcontrol As XRControl = lblPatient
			Dim sizeF As SizeF = New SizeF(350F, 25F)
			xrcontrol.SizeF = sizeF
			Dim xrcontrol2 As XRControl = lblPatient
			Dim pointF As PointF = New PointF(0F, 10F)
			xrcontrol2.LocationF = pointF
			band.Controls.Add(lblPatient)
			Dim lblDate As XRLabel = New XRLabel()
			lblDate.Text = "التاريخ: " + prescriptionDate.ToString("dd/MM/yyyy")
			lblDate.Font = New Font("Arial", 12F)
			Dim xrcontrol3 As XRControl = lblDate
			sizeF = New SizeF(350F, 25F)
			xrcontrol3.SizeF = sizeF
			Dim xrcontrol4 As XRControl = lblDate
			pointF = New PointF(400F, 10F)
			xrcontrol4.LocationF = pointF
			lblDate.TextAlignment = TextAlignment.MiddleRight
			band.Controls.Add(lblDate)
			Dim lblMedicines As XRLabel = New XRLabel()
			lblMedicines.Text = "الأدوية الموصوفة:"
			lblMedicines.Font = New Font("Arial", 12F, FontStyle.Bold)
			Dim xrcontrol5 As XRControl = lblMedicines
			sizeF = New SizeF(150F, 25F)
			xrcontrol5.SizeF = sizeF
			Dim xrcontrol6 As XRControl = lblMedicines
			pointF = New PointF(0F, 35F)
			xrcontrol6.LocationF = pointF
			band.Controls.Add(lblMedicines)
		End Sub

		' Token: 0x06000451 RID: 1105 RVA: 0x000424BC File Offset: 0x000408BC
		Private Sub CreatePrescriptionItems(band As DetailBand, prescriptionItems As DataTable)
			band.Height = 20
			Dim table As XRTable = New XRTable()
			Dim xrcontrol As XRControl = table
			Dim pointF As PointF = New PointF(0F, 0F)
			xrcontrol.LocationF = pointF
			Dim xrcontrol2 As XRControl = table
			Dim sizeF As SizeF = New SizeF(750F, 20F)
			xrcontrol2.SizeF = sizeF
			Dim row As XRTableRow = New XRTableRow()
			row.Height = 20
			Try
				For Each obj As Object In prescriptionItems.Columns
					Dim column As DataColumn = CType(obj, DataColumn)
					Dim cell As XRTableCell = New XRTableCell()
					cell.Text = column.ColumnName
					cell.Font = New Font("Arial", 10F, FontStyle.Bold)
					cell.BackColor = Color.LightGray
					cell.Borders = BorderSide.All
					row.Cells.Add(cell)
				Next
			Finally
				Dim enumerator As IEnumerator
				Dim flag As Boolean = TypeOf enumerator Is IDisposable
				If flag Then
					TryCast(enumerator, IDisposable).Dispose()
				End If
			End Try
			table.Rows.Add(row)
			band.Controls.Add(table)
			Me.DataSource = New XPBindingSource() With { .DataSource = prescriptionItems }
			Dim num As Integer = 0
			Dim num2 As Integer = prescriptionItems.Rows.Count - 1
			Dim i As Integer = num
			While True
				Dim num3 As Integer = i
				Dim num4 As Integer = num2
				If num3 > num4 Then
					Exit For
				End If
				Dim dataRow As XRTableRow = New XRTableRow()
				dataRow.Height = 20
				Try
					For Each obj2 As Object In prescriptionItems.Columns
						Dim column2 As DataColumn = CType(obj2, DataColumn)
						Dim dataCell As XRTableCell = New XRTableCell()
						dataCell.DataBindings.Add("Text", Nothing, column2.ColumnName)
						dataCell.Font = New Font("Arial", 10F)
						dataCell.Borders = BorderSide.All
						dataRow.Cells.Add(dataCell)
					Next
				Finally
					Dim enumerator2 As IEnumerator
					Dim flag As Boolean = TypeOf enumerator2 Is IDisposable
					If flag Then
						TryCast(enumerator2, IDisposable).Dispose()
					End If
				End Try
				table.Rows.Add(dataRow)
				i += 1
			End While
		End Sub

		' Token: 0x06000452 RID: 1106 RVA: 0x000426F8 File Offset: 0x00040AF8
		Private Sub CreateFooter(band As ReportFooterBand, generalNotes As String)
			band.Height = 100
			Dim line As XRLine = New XRLine()
			Dim xrcontrol As XRControl = line
			Dim pointF As PointF = New PointF(0F, 0F)
			xrcontrol.LocationF = pointF
			Dim xrcontrol2 As XRControl = line
			Dim sizeF As SizeF = New SizeF(750F, 5F)
			xrcontrol2.SizeF = sizeF
			band.Controls.Add(line)
			Dim flag As Boolean = Not String.IsNullOrEmpty(generalNotes)
			If flag Then
				Dim lblNotesTitle As XRLabel = New XRLabel()
				lblNotesTitle.Text = "ملاحظات عامة:"
				lblNotesTitle.Font = New Font("Arial", 12F, FontStyle.Bold)
				Dim xrcontrol3 As XRControl = lblNotesTitle
				sizeF = New SizeF(150F, 25F)
				xrcontrol3.SizeF = sizeF
				Dim xrcontrol4 As XRControl = lblNotesTitle
				pointF = New PointF(0F, 15F)
				xrcontrol4.LocationF = pointF
				band.Controls.Add(lblNotesTitle)
				Dim lblNotes As XRLabel = New XRLabel()
				lblNotes.Text = generalNotes
				lblNotes.Font = New Font("Arial", 10F)
				Dim xrcontrol5 As XRControl = lblNotes
				sizeF = New SizeF(750F, 50F)
				xrcontrol5.SizeF = sizeF
				Dim xrcontrol6 As XRControl = lblNotes
				pointF = New PointF(0F, 40F)
				xrcontrol6.LocationF = pointF
				lblNotes.Multiline = True
				lblNotes.WordWrap = True
				band.Controls.Add(lblNotes)
			End If
			Dim lblFooter As XRLabel = New XRLabel()
			lblFooter.Text = writesession.footer
			lblFooter.Font = New Font("Arial", 8F)
			Dim xrcontrol7 As XRControl = lblFooter
			sizeF = New SizeF(750F, 20F)
			xrcontrol7.SizeF = sizeF
			Dim xrcontrol8 As XRControl = lblFooter
			pointF = New PointF(0F, 80F)
			xrcontrol8.LocationF = pointF
			lblFooter.TextAlignment = TextAlignment.MiddleCenter
			band.Controls.Add(lblFooter)
		End Sub

		' Token: 0x040001BD RID: 445
		Private Shared __ENCList As List(Of WeakReference) = New List(Of WeakReference)()

		' Token: 0x040001BE RID: 446
		Private components As IContainer

		' Token: 0x040001BF RID: 447
		<AccessedThroughProperty("TopMargin")>
		Private _TopMargin As TopMarginBand

		' Token: 0x040001C0 RID: 448
		<AccessedThroughProperty("BottomMargin")>
		Private _BottomMargin As BottomMarginBand

		' Token: 0x040001C1 RID: 449
		<AccessedThroughProperty("Detail")>
		Private _Detail As DetailBand
	End Class
End Namespace
