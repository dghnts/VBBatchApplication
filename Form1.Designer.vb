<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.LayoutPanel = New TableLayoutPanel()
        Me.OpenCsvButton = New Button()
        Me.FileLabel = New Label()
        Me.MonthGrid = New DataGridView()
        Me.DetailTabs = New TabControl()
        Me.UsageTab = New TabPage()
        Me.DebitTab = New TabPage()
        Me.UsageGrid = New DataGridView()
        Me.DebitGrid = New DataGridView()
        Me.SuspendLayout()

        Me.LayoutPanel.ColumnCount = 2
        Me.LayoutPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150.0!))
        Me.LayoutPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.LayoutPanel.RowCount = 3
        Me.LayoutPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 46.0!))
        Me.LayoutPanel.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0!))
        Me.LayoutPanel.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0!))
        Me.LayoutPanel.Dock = DockStyle.Fill
        Me.LayoutPanel.Padding = New Padding(12)
        Me.LayoutPanel.Controls.Add(Me.OpenCsvButton, 0, 0)
        Me.LayoutPanel.Controls.Add(Me.FileLabel, 1, 0)
        Me.LayoutPanel.Controls.Add(Me.MonthGrid, 0, 1)
        Me.LayoutPanel.SetColumnSpan(Me.MonthGrid, 2)
        Me.LayoutPanel.Controls.Add(Me.DetailTabs, 0, 2)
        Me.LayoutPanel.SetColumnSpan(Me.DetailTabs, 2)

        Me.OpenCsvButton.Dock = DockStyle.Fill
        Me.OpenCsvButton.Text = "CSVを開く"
        Me.OpenCsvButton.UseVisualStyleBackColor = True
        Me.FileLabel.Dock = DockStyle.Fill
        Me.FileLabel.AutoEllipsis = True
        Me.FileLabel.Text = "CSVを選択してください"
        Me.FileLabel.TextAlign = ContentAlignment.MiddleLeft

        Me.MonthGrid.Dock = DockStyle.Fill
        Me.MonthGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.MonthGrid.AllowUserToAddRows = False
        Me.MonthGrid.AllowUserToDeleteRows = False
        Me.MonthGrid.ReadOnly = True
        Me.MonthGrid.RowHeadersVisible = False
        Me.MonthGrid.MultiSelect = False
        Me.MonthGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        Me.UsageGrid.Dock = DockStyle.Fill
        Me.UsageGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.UsageGrid.AllowUserToAddRows = False
        Me.UsageGrid.AllowUserToDeleteRows = False
        Me.UsageGrid.ReadOnly = True
        Me.UsageGrid.RowHeadersVisible = False
        Me.UsageGrid.MultiSelect = False
        Me.UsageGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        Me.DebitGrid.Dock = DockStyle.Fill
        Me.DebitGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.DebitGrid.AllowUserToAddRows = False
        Me.DebitGrid.AllowUserToDeleteRows = False
        Me.DebitGrid.ReadOnly = True
        Me.DebitGrid.RowHeadersVisible = False
        Me.DebitGrid.MultiSelect = False
        Me.DebitGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        Me.UsageTab.Text = "利用明細"
        Me.UsageTab.Controls.Add(Me.UsageGrid)
        Me.DebitTab.Text = "引き落とし予定明細"
        Me.DebitTab.Controls.Add(Me.DebitGrid)
        Me.DetailTabs.Dock = DockStyle.Fill
        Me.DetailTabs.TabPages.Add(Me.UsageTab)
        Me.DetailTabs.TabPages.Add(Me.DebitTab)

        Me.AutoScaleDimensions = New SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(850, 580)
        Me.MinimumSize = New Size(620, 400)
        Me.Controls.Add(Me.LayoutPanel)
        Me.Name = "Form1"
        Me.Text = "カード明細の月別集計"
        Me.ResumeLayout(False)
    End Sub

    Private LayoutPanel As TableLayoutPanel
    Private WithEvents OpenCsvButton As Button
    Private FileLabel As Label
    Private WithEvents MonthGrid As DataGridView
    Private DetailTabs As TabControl
    Private UsageTab As TabPage
    Private DebitTab As TabPage
    Private UsageGrid As DataGridView
    Private DebitGrid As DataGridView
End Class