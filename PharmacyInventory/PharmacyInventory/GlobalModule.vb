Imports MySql.Data.MySqlClient

Module GlobalModule

    Public Sub labelclicked(lbl As Label)
        Dim labels As Label() = {Dashboard.lblhome, Dashboard.lblcategory,
                             Dashboard.lblproduct, Dashboard.lblcustomer, Dashboard.lblsupplier,
                             Dashboard.lblstock, Dashboard.lblorder, Dashboard.lbldelivery,
                                 Dashboard.lbldriver, Dashboard.lbllog}

        For Each label In labels
            label.BackColor = Color.White
            label.ForeColor = Color.DimGray
        Next

        lbl.BackColor = Color.FromArgb(244, 245, 250)
        lbl.ForeColor = Color.FromArgb(5, 102, 187)
    End Sub

    Public Sub HandleFocus(shape As PowerPacks.RectangleShape, isFocused As Boolean)
        If isFocused Then
            shape.BorderColor = Color.FromArgb(5, 102, 187)
        Else
            shape.BorderColor = Color.Black
        End If
    End Sub

    ' stockout_details.stock_after (added in v0.1.3) keeps each product's stock right
    ' after a stock-out, so the history shows the levels at that time. Databases
    ' created before it get the column the first time it is needed.
    Private stockAfterReady As Boolean = False
    Public Sub EnsureStockAfterColumn()
        If stockAfterReady Then Return
        If CInt(GetValue("SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = DATABASE() AND table_name = 'stockout_details' AND column_name = 'stock_after'")) = 0 Then
            If Not SetQuery("ALTER TABLE stockout_details ADD COLUMN stock_after INT NULL") Then Return
        End If
        stockAfterReady = True
    End Sub

    ' Writes one line to the activity trail: which screen did what, and to which
    ' record. The app has no login, so there is no user to record against it.
    ' The trail answers what changed and when, not who changed it.
    '
    ' Inside a transaction it goes through Execute, so it is rolled back together
    ' with the work it describes; outside one it goes through SetQuery. Either
    ' way, a trail that cannot be written must not take the operation down with
    ' it, so a failure here is swallowed.
    Public Sub LogActivity(moduleName As String, action As String, recordId As Integer)
        If Not EnsureActivityLogTable() Then Return

        Const sql As String = "INSERT INTO activitylog (module, action, recordid) VALUES (@m, @a, @r)"
        Dim args As MySqlParameter() = {P("@m", Truncate(moduleName, 100)), P("@a", Truncate(action, 50)), P("@r", recordId)}

        Try
            If InTransaction() Then
                Execute(sql, args)
            Else
                SetQuery(sql, args)
            End If
        Catch
            ' A trail nobody can write is not worth failing an order over.
        End Try
    End Sub

    Public Function Truncate(text As String, maxLength As Integer) As String
        If text Is Nothing Then Return ""
        If text.Length <= maxLength Then Return text
        Return text.Substring(0, maxLength)
    End Function

    ' The activity trail arrived in v0.4.0. A database created from an earlier
    ' script gets the table the first time something is logged, the same way
    ' EnsureStockAfterColumn adds the column it needs.
    Private activityLogReady As Boolean = False
    Public Function EnsureActivityLogTable() As Boolean
        If activityLogReady Then Return True

        Dim exists As Integer = CInt(GetValue("SELECT COUNT(*) FROM information_schema.tables " &
                                              "WHERE table_schema = DATABASE() AND table_name = 'activitylog'"))
        If exists = 0 Then
            If Not SetQuery("CREATE TABLE `activitylog` (" &
                            "`id` int(11) NOT NULL AUTO_INCREMENT, " &
                            "`module` varchar(100) NOT NULL, " &
                            "`action` varchar(50) NOT NULL, " &
                            "`recordid` int(11) DEFAULT NULL, " &
                            "`loggedat` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP, " &
                            "PRIMARY KEY (`id`)" &
                            ") ENGINE=InnoDB DEFAULT CHARSET=latin1") Then Return False
        End If

        activityLogReady = True
        Return True
    End Function

End Module