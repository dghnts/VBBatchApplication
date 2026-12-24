Option Strict On

Imports VBSampleApp.Batch.DataAccess
Imports Microsoft.Data.SqlClient

Namespace Services
    Friend NotInheritable Class ReceiptImportService
        Private ReadOnly _sqlServerAccess As SqlServerAccess
        Private ReadOnly _importHistoryRepository As ImportHistoryRepository
        Private ReadOnly _receiptRepository As ReceiptRepository

        Public Sub New(sqlServerAccess As SqlServerAccess,
                       importHistoryRepository As ImportHistoryRepository,
                       receiptRepository As ReceiptRepository)
            _sqlServerAccess = sqlServerAccess
            _importHistoryRepository = importHistoryRepository
            _receiptRepository = receiptRepository
        End Sub

        ' True は0件を含む正常取込、False は他の実行による取込済みを表す。
        Public Function TryImport(contentHash As String, fileName As String,
                                  records As IReadOnlyList(Of ReceiptRecord)) As Boolean
            Using connection As SqlConnection = _sqlServerAccess.OpenConnection()
                Using transaction As SqlTransaction = connection.BeginTransaction()
                    If Not _importHistoryRepository.SaveStatus(transaction, contentHash, fileName, "Imported", String.Empty) Then
                        transaction.Rollback()
                        Return False
                    End If

                    ' 例外時は Using で未確定のトランザクションを破棄してから呼び出し元で障害を記録する。
                    _receiptRepository.SaveReceipts(transaction, records)
                    transaction.Commit()
                    Return True
                End Using
            End Using
        End Function
    End Class
End Namespace
