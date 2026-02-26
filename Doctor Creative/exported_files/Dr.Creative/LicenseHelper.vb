Imports System
Imports System.Management
Imports System.Security.Cryptography
Imports System.Text
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x02000026 RID: 38
	Friend NotInheritable Module LicenseHelper
		' Token: 0x06000432 RID: 1074 RVA: 0x00020E74 File Offset: 0x0001F274
		Public Function GetHardwareID() As String
			Dim GetHardwareID As String
			Try
				Dim mc As ManagementClass = New ManagementClass("Win32_Processor")
				Dim moc As ManagementObjectCollection = mc.GetInstances()
				Dim hardwareID As String = ""
				Try
					Dim enumerator As ManagementObjectCollection.ManagementObjectEnumerator = moc.GetEnumerator()
					If enumerator.MoveNext() Then
						Dim mo As ManagementObject = CType(enumerator.Current, ManagementObject)
						hardwareID = mo.Properties("ProcessorId").Value.ToString()
					End If
				Finally
					Dim enumerator As ManagementObjectCollection.ManagementObjectEnumerator
					Dim flag As Boolean = enumerator IsNot Nothing
					If flag Then
						CType(enumerator, IDisposable).Dispose()
					End If
				End Try
				GetHardwareID = hardwareID
			Catch ex As Exception
				GetHardwareID = "UNKNOWN"
			End Try
			Return GetHardwareID
		End Function

		' Token: 0x06000433 RID: 1075 RVA: 0x00020F40 File Offset: 0x0001F340
		Public Function GenerateLicenseKey() As String
			Dim hardwareID As String = LicenseHelper.GetHardwareID()
			Dim secretSalt As String = "HashId#Dr.Cr*Creative*Solutions"
			Return LicenseHelper.ComputeSHA256(hardwareID + secretSalt)
		End Function

		' Token: 0x06000434 RID: 1076 RVA: 0x00020F6C File Offset: 0x0001F36C
		Public Function ValidateLicenseKey(inputKey As String) As Boolean
			Dim generatedKey As String = LicenseHelper.GenerateLicenseKey()
			Return Operators.CompareString(inputKey, generatedKey, False) = 0
		End Function

		' Token: 0x06000435 RID: 1077 RVA: 0x00020F90 File Offset: 0x0001F390
		Private Function ComputeSHA256(input As String) As String
			Dim sha256 As SHA256 = SHA256.Create()
			Dim bytes As Byte() = Encoding.UTF8.GetBytes(input)
			Dim hash As Byte() = sha256.ComputeHash(bytes)
			Dim sb As StringBuilder = New StringBuilder()
			For Each b As Byte In hash
				sb.Append(b.ToString("X2"))
			Next
			Return sb.ToString()
		End Function
	End Module
End Namespace
