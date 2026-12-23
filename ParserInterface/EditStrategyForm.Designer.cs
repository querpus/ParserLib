namespace ParserInterface;

partial class EditStrategyForm
{
  /// <summary>
  /// Required designer variable.
  /// </summary>
  private System.ComponentModel.IContainer components = null;

  /// <summary>
  /// Clean up any resources being used.
  /// </summary>
  /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
  protected override void Dispose (bool disposing)
  {
    if (disposing && (components != null))
    {
      components.Dispose();
    }
    base.Dispose(disposing);
  }

  #region Windows Form Designer generated code

  /// <summary>
  /// Required method for Designer support - do not modify
  /// the contents of this method with the code editor.
  /// </summary>
  private void InitializeComponent ()
  {
    components = new Container();
    dataGridView1 = new DataGridView();
    whileOperationBindingSource = new BindingSource(components);
    conditionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
    cursorKeyDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
    operationsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
    continueOnFailDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
    skipOperationDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
    noExecutionDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
    ((ISupportInitialize) dataGridView1).BeginInit();
    ((ISupportInitialize) whileOperationBindingSource).BeginInit();
    SuspendLayout();
    // 
    // dataGridView1
    // 
    dataGridView1.AutoGenerateColumns = false;
    dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    dataGridView1.Columns.AddRange(new DataGridViewColumn[] { conditionDataGridViewTextBoxColumn, cursorKeyDataGridViewTextBoxColumn, operationsDataGridViewTextBoxColumn, continueOnFailDataGridViewCheckBoxColumn, skipOperationDataGridViewCheckBoxColumn, noExecutionDataGridViewCheckBoxColumn });
    dataGridView1.DataSource = whileOperationBindingSource;
    dataGridView1.Location = new Point(12, 253);
    dataGridView1.Name = "dataGridView1";
    dataGridView1.Size = new Size(776, 150);
    dataGridView1.TabIndex = 0;
    // 
    // whileOperationBindingSource
    // 
    whileOperationBindingSource.DataSource = typeof(Parser.Ops.WhileOperation);
    // 
    // conditionDataGridViewTextBoxColumn
    // 
    conditionDataGridViewTextBoxColumn.DataPropertyName = "Condition";
    conditionDataGridViewTextBoxColumn.HeaderText = "Condition";
    conditionDataGridViewTextBoxColumn.Name = "conditionDataGridViewTextBoxColumn";
    // 
    // cursorKeyDataGridViewTextBoxColumn
    // 
    cursorKeyDataGridViewTextBoxColumn.DataPropertyName = "CursorKey";
    cursorKeyDataGridViewTextBoxColumn.HeaderText = "CursorKey";
    cursorKeyDataGridViewTextBoxColumn.Name = "cursorKeyDataGridViewTextBoxColumn";
    // 
    // operationsDataGridViewTextBoxColumn
    // 
    operationsDataGridViewTextBoxColumn.DataPropertyName = "Operations";
    operationsDataGridViewTextBoxColumn.HeaderText = "Operations";
    operationsDataGridViewTextBoxColumn.Name = "operationsDataGridViewTextBoxColumn";
    // 
    // continueOnFailDataGridViewCheckBoxColumn
    // 
    continueOnFailDataGridViewCheckBoxColumn.DataPropertyName = "ContinueOnFail";
    continueOnFailDataGridViewCheckBoxColumn.HeaderText = "ContinueOnFail";
    continueOnFailDataGridViewCheckBoxColumn.Name = "continueOnFailDataGridViewCheckBoxColumn";
    // 
    // skipOperationDataGridViewCheckBoxColumn
    // 
    skipOperationDataGridViewCheckBoxColumn.DataPropertyName = "SkipOperation";
    skipOperationDataGridViewCheckBoxColumn.HeaderText = "SkipOperation";
    skipOperationDataGridViewCheckBoxColumn.Name = "skipOperationDataGridViewCheckBoxColumn";
    // 
    // noExecutionDataGridViewCheckBoxColumn
    // 
    noExecutionDataGridViewCheckBoxColumn.DataPropertyName = "NoExecution";
    noExecutionDataGridViewCheckBoxColumn.HeaderText = "NoExecution";
    noExecutionDataGridViewCheckBoxColumn.Name = "noExecutionDataGridViewCheckBoxColumn";
    // 
    // EditStrategyForm
    // 
    AutoScaleDimensions = new SizeF(7F, 15F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(800, 450);
    Controls.Add(dataGridView1);
    Name = "EditStrategyForm";
    Text = "EditStrategyForm";
    ((ISupportInitialize) dataGridView1).EndInit();
    ((ISupportInitialize) whileOperationBindingSource).EndInit();
    ResumeLayout(false);
  }

  #endregion

  private DataGridView dataGridView1;
  private DataGridViewTextBoxColumn conditionDataGridViewTextBoxColumn;
  private DataGridViewTextBoxColumn cursorKeyDataGridViewTextBoxColumn;
  private DataGridViewTextBoxColumn operationsDataGridViewTextBoxColumn;
  private DataGridViewCheckBoxColumn continueOnFailDataGridViewCheckBoxColumn;
  private DataGridViewCheckBoxColumn skipOperationDataGridViewCheckBoxColumn;
  private DataGridViewCheckBoxColumn noExecutionDataGridViewCheckBoxColumn;
  private BindingSource whileOperationBindingSource;
}