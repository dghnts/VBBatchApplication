Imports System.IO

<TestClass>
<TestCategory("Errors")>
Public Class ErrorsTests
    Inherits ReceiptCsvTestBase

    <TestMethod>
    Sub E02()
        'テストデータの準備
        Dim row As String = CsvDataRow & vbCrLf & CsvDataRow.Replace(DefaultPurchaseDateText, "")
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("3 行目", ex.Message)
        Assert.Contains("購入日", ex.Message)
        Assert.Contains("空欄", ex.Message)

    End Sub

    <TestMethod>
    Sub E03()
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(DefaultPurchaseDateText, "") & vbCrLf & CsvDataRow.Replace(DefaultAmount, "")
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("購入日", ex.Message)
        Assert.Contains("空欄", ex.Message)
        Assert.IsFalse(ex.Message.Contains("合計金額"))

    End Sub

    <TestMethod>
    Sub E04()
        'テストデータの準備
        Dim row As String = "abc" & CsvDataRow.Replace(DefaultPurchaseDateText, "").Replace(DefaultStoreName, "")
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("レシートID", ex.Message)
        Assert.Contains("GUID形式", ex.Message)

    End Sub

    <TestMethod>
    Sub E05()
        'テストデータの準備
        Dim row As String = CsvDataRow & vbCrLf & CsvDataRow & vbCrLf & CsvDataRow.Replace(DefaultAmount, "abc")
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("4 行目", ex.Message)
        Assert.Contains("合計金額", ex.Message)
        Assert.Contains("円単位の整数", ex.Message)

    End Sub

    <TestMethod>
    Sub E06()
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(DefaultCategory, "アクセサリー")
        Me.CreateCsvFile(dataRow:=row)

        '実行・検証
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
                Sub()
                    ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
                End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("費目", ex.Message)
        Assert.Contains("選択肢", ex.Message)

    End Sub

    <TestMethod>
    Sub E07()
        'テストデータの準備
        Dim row As String = TestGuid1 & CsvDataRow
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result1 As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        Dim result2 As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result1, receiptId:=TestGuid1)
        AssertDefaultRecord(result2, receiptId:=TestGuid1)

    End Sub

    <TestMethod>
    Sub E08()
        'テストデータの準備
        Dim row As String = CsvDataRow
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim result As ReceiptFile =
        ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)

        '検証
        AssertDefaultRecord(result)

        'ファイルの存在確認
        Assert.IsTrue(File.Exists(_csvFilePath))

        'ファイルの削除
        File.Delete(_csvFilePath)

        '削除されたことを確認
        Assert.IsFalse(File.Exists(_csvFilePath))

    End Sub

    <TestMethod>
    Sub E09()
        'テストデータの準備
        Dim row As String = CsvDataRow.Replace(DefaultStoreName, "")
        Me.CreateCsvFile(dataRow:=row)

        '実行
        Dim ex As ReceiptValidationException =
            Assert.ThrowsExactly(Of ReceiptValidationException)(
            Sub()
                ReceiptCsv.Read(_csvFilePath, _paymentMethods, _categories)
            End Sub)

        Assert.Contains("2 行目", ex.Message)
        Assert.Contains("店舗名", ex.Message)
        Assert.Contains("空欄", ex.Message)

        'ファイルの存在確認
        Assert.IsTrue(File.Exists(_csvFilePath))

        'ファイルの削除
        File.Delete(_csvFilePath)

        '削除されたことを確認
        Assert.IsFalse(File.Exists(_csvFilePath))

    End Sub

End Class