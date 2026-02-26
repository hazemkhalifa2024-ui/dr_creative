Imports System
Imports System.Data.SqlClient
Imports Dr.Creative.My
Imports Microsoft.VisualBasic.CompilerServices

Namespace Dr.Creative
	' Token: 0x0200000A RID: 10
	Friend NotInheritable Module DatabaseHelper
		' Token: 0x0600005A RID: 90 RVA: 0x00020E50 File Offset: 0x0001F250
		Public Function GetConnection() As SqlConnection
			Dim connString As String = MySettingsProperty.Settings.ConnectionString
			Return New SqlConnection(connString)
		End Function
	End Module
End Namespace
