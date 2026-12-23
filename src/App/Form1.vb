Option Strict On

Imports System.Globalization
Imports System.IO
Imports System.Text

Public Class Form1
    Private ReadOnly _statements As New List(Of CardStatement)

    Public Sub New()
        Me.InitializeComponent()
        Form1.AddColumn(MonthGrid, "年月")
        Form1.AddColumn(MonthGrid, "利用金額", True)
        Form1.AddColumn(MonthGrid, "引き落とし予定額", True)

        For Each grid In {UsageGrid, DebitGrid}
            Form1.AddColumn(grid, "利用日")
            Form1.AddColumn(grid, "利用先")
            Form1.AddColumn(grid, "利用金額", True)
            Form1.AddColumn(grid, "引き落とし予定日")
            Form1.AddColumn(grid, "引き落とし金額", True)
        Next
    End Sub

    Private Shared Sub AddColumn(grid As DataGridView, heading As String, Optional isAmount As Boolean = False)
        Dim column As New DataGridViewTextBoxColumn With {
            .HeaderText = heading,
            .SortMode = DataGridViewColumnSortMode.NotSortable
        }
        If isAmount Then column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        grid.Columns.Add(column)
    End Sub

    Private Sub OpenCsvButton_Click(sender As Object, e As EventArgs) Handles OpenCsvButton.Click
        Using dialog As New OpenFileDialog With {.Filter = "CSV ファイル (*.csv)|*.csv", .Title = "カード明細CSVを開く"}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return

            Dim imported As List(Of CardStatement)
            Try
                imported = CardStatement.ReadCsv(dialog.FileName)
            Catch ex As DecoderFallbackException
                Me.ShowImportError("UTF-8で保存されたCSVを指定してください。")
                Return
            Catch ex As InvalidDataException
                Me.ShowImportError(ex.Message)
                Return
            Catch ex As IOException
                Me.ShowImportError(ex.Message)
                Return
            Catch ex As UnauthorizedAccessException
                Me.ShowImportError(ex.Message)
                Return
            End Try

            _statements.Clear()
            _statements.AddRange(imported)
            FileLabel.Text = $"{Path.GetFileName(dialog.FileName)}　{_statements.Count:N0} 件"
            Me.ShowMonthlyTotals()
        End Using
    End Sub

    Private Sub ShowImportError(message As String)
        MessageBox.Show(Me, message, "CSVを取り込めませんでした", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Sub ShowMonthlyTotals()
        Dim usage As Dictionary(Of Date, Decimal) = _statements.GroupBy(Function(item) MonthOf(item.UsageDate)).
            ToDictionary(Function(group) group.Key, Function(group) group.Sum(Function(item) CDec(item.UsageAmount)))
        Dim debit As Dictionary(Of Date, Decimal) = _statements.GroupBy(Function(item) MonthOf(item.DebitDate)).
            ToDictionary(Function(group) group.Key, Function(group) group.Sum(Function(item) CDec(item.DebitAmount)))

        MonthGrid.Rows.Clear()
        For Each month As Date In usage.Keys.Union(debit.Keys).OrderBy(Function(value) value)
            Dim rowIndex As Integer = MonthGrid.Rows.Add(month.ToString("yyyy年M月", CultureInfo.InvariantCulture),
                                              FormatTotal(usage, month), FormatTotal(debit, month))
            MonthGrid.Rows(rowIndex).Tag = month
        Next

        If MonthGrid.Rows.Count > 0 Then MonthGrid.CurrentCell = MonthGrid.Rows(0).Cells(0)
        Me.ShowSelectedMonth()
    End Sub

    Private Sub ShowSelectedMonth() Handles MonthGrid.CurrentCellChanged
        UsageGrid.Rows.Clear()
        DebitGrid.Rows.Clear()

        Dim row As DataGridViewRow = MonthGrid.CurrentRow
        If row Is Nothing OrElse row.Tag Is Nothing Then Return

        Dim month As Date = DirectCast(row.Tag, Date)
        For Each item In _statements
            If MonthOf(item.UsageDate) = month Then AddDetail(UsageGrid, item)
            If MonthOf(item.DebitDate) = month Then AddDetail(DebitGrid, item)
        Next
    End Sub

    Private Shared Sub AddDetail(grid As DataGridView, item As CardStatement)
        grid.Rows.Add(item.UsageDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                      item.Merchant, FormatYen(item.UsageAmount),
                      item.DebitDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                      FormatYen(item.DebitAmount))
    End Sub

    Private Shared Function MonthOf(value As Date) As Date
        Return New Date(value.Year, value.Month, 1)
    End Function

    Private Shared Function FormatTotal(totals As Dictionary(Of Date, Decimal), month As Date) As String
        Dim amount As Decimal
        If totals.TryGetValue(month, amount) Then Return FormatYen(amount)
        Return "—"
    End Function

    Private Shared Function FormatYen(amount As Decimal) As String
        Return amount.ToString("N0", CultureInfo.InvariantCulture) & " 円"
    End Function
End Class