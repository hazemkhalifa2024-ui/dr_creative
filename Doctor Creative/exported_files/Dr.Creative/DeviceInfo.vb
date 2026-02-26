Imports System
Imports System.Diagnostics
Imports System.Management
Imports System.Windows.Forms

Namespace Dr.Creative
	' Token: 0x0200001B RID: 27
	Public Class DeviceInfo
		' Token: 0x0600023D RID: 573 RVA: 0x000319AC File Offset: 0x0002FDAC
		<DebuggerNonUserCode()>
		Public Sub New()
		End Sub

		' Token: 0x0600023E RID: 574 RVA: 0x000319B8 File Offset: 0x0002FDB8
		Public Shared Function GetProcessorId() As String
			Try
				Dim searcher As ManagementObjectSearcher = New ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor")
				Try
					For Each managementBaseObject As ManagementBaseObject In searcher.[Get]()
						Dim queryObj As ManagementObject = CType(managementBaseObject, ManagementObject)
						Dim flag As Boolean = queryObj("ProcessorId") IsNot Nothing
						If flag Then
							Return queryObj("ProcessorId").ToString().Trim()
						End If
					Next
				Finally
					Dim enumerator As ManagementObjectCollection.ManagementObjectEnumerator
					Dim flag As Boolean = enumerator IsNot Nothing
					If flag Then
						CType(enumerator, IDisposable).Dispose()
					End If
				End Try
			Catch ex As Exception
				MessageBox.Show("خطأ في استرداد رقم المعالج: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
			End Try
			Return "UNKNOWN"
		End Function
	End Class
End Namespace
