Imports System.IO
Imports VBSampleApp.Batch.Infrastructure

<TestClass>
<TestCategory("InputFiles")>
Public Class InputFilesTests
    Private _root As String

    <TestInitialize>
    Public Sub TestInitialize()
        _root = Path.Combine(Path.GetTempPath(), "InputFiles_" & Guid.NewGuid().ToString("N"))
        Directory.CreateDirectory(_root)
    End Sub

    <TestCleanup>
    Public Sub TestCleanup()
        If Directory.Exists(_root) Then Directory.Delete(_root, True)
    End Sub

    <TestMethod>
    Public Sub IF_GI_F01()
        ' テストデータの準備
        Dim first As String = Path.Combine(_root, "a.csv")
        Dim second As String = Path.Combine(_root, "B.csv")
        File.WriteAllText(second, "")
        File.WriteAllText(first, "")
        File.WriteAllText(Path.Combine(_root, "ignored.txt"), "")
        Directory.CreateDirectory(Path.Combine(_root, "child"))
        File.WriteAllText(Path.Combine(_root, "child", "nested.csv"), "")

        ' 実行
        Dim files As String() = InputFileOperations.GetInputFiles(_root)

        ' 検証
        CollectionAssert.AreEqual({first, second}, files)
    End Sub

    <TestMethod>
    Public Sub IF_CS_F01()
        ' テストデータの準備
        Dim first As String = Path.Combine(_root, "a.csv")
        Dim second As String = Path.Combine(_root, "b.csv")
        File.WriteAllText(first, "same")
        File.Copy(first, second)

        ' 実行
        Dim firstHash As String = InputFileOperations.ComputeSha256(first)
        Dim secondHash As String = InputFileOperations.ComputeSha256(second)

        ' 検証
        Assert.AreEqual(firstHash, secondHash)
    End Sub

    <TestMethod>
    Public Sub IF_MT_F01()
        ' テストデータの準備
        Dim source As String = Path.Combine(_root, "a.csv")
        Dim target As String = Path.Combine(_root, "Processed")
        Directory.CreateDirectory(target)
        File.WriteAllText(source, "new")
        File.WriteAllText(Path.Combine(target, "a.csv"), "old")

        ' 実行
        InputFileOperations.MoveToProcessed(source, target)

        ' 検証
        Assert.IsFalse(File.Exists(source))
        Assert.AreEqual("old", File.ReadAllText(Path.Combine(target, "a.csv")))
        Assert.AreEqual("new", File.ReadAllText(Directory.GetFiles(target, "a-*.csv").Single()))
    End Sub
End Class
