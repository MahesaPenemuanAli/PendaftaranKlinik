Public NotInheritable Class SessionManager
    Private Sub New()
    End Sub

    Public Shared Property IdUser As Integer = 0
    Public Shared Property Username As String = String.Empty
    Public Shared Property NamaLengkap As String = String.Empty
    Public Shared Property Role As String = String.Empty

    Public Shared ReadOnly Property IsLoggedIn As Boolean
        Get
            Return IdUser > 0
        End Get
    End Property

    Public Shared ReadOnly Property IsAdmin As Boolean
        Get
            Return String.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Shared Sub SetSession(id As Integer, user As String, nama As String, userRole As String)
        IdUser = id
        Username = user
        NamaLengkap = nama
        Role = userRole
    End Sub

    Public Shared Sub Clear()
        IdUser = 0
        Username = String.Empty
        NamaLengkap = String.Empty
        Role = String.Empty
    End Sub
End Class
