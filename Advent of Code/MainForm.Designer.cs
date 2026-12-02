namespace Advent_of_Code
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DaySelection = new NumericUpDown();
            DayLabel = new Label();
            InputTextBox = new TextBox();
            InputLabel = new Label();
            OutputTextBox = new TextBox();
            OutputLabel = new Label();
            GoButton = new Button();
            YearLabel = new Label();
            YearSelection = new NumericUpDown();
            UseTestInput = new CheckBox();
            UseInputPart1 = new RadioButton();
            UseInputPart2 = new RadioButton();
            ExpectedAnswerTextBox = new TextBox();
            ExpectedAnswerLabel = new Label();
            VersionLabel = new Label();
            VersionSelection = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)DaySelection).BeginInit();
            ((System.ComponentModel.ISupportInitialize)YearSelection).BeginInit();
            ((System.ComponentModel.ISupportInitialize)VersionSelection).BeginInit();
            SuspendLayout();
            // 
            // DaySelection
            // 
            DaySelection.Location = new Point(169, 12);
            DaySelection.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            DaySelection.Name = "DaySelection";
            DaySelection.Size = new Size(57, 27);
            DaySelection.TabIndex = 8;
            DaySelection.ValueChanged += DaySelection_ValueChanged;
            // 
            // DayLabel
            // 
            DayLabel.AutoSize = true;
            DayLabel.Location = new Point(128, 13);
            DayLabel.Name = "DayLabel";
            DayLabel.Size = new Size(35, 20);
            DayLabel.TabIndex = 7;
            DayLabel.Text = "&Day";
            // 
            // InputTextBox
            // 
            InputTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            InputTextBox.Font = new Font("Cascadia Mono", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InputTextBox.Location = new Point(11, 73);
            InputTextBox.Multiline = true;
            InputTextBox.Name = "InputTextBox";
            InputTextBox.ScrollBars = ScrollBars.Both;
            InputTextBox.Size = new Size(1429, 203);
            InputTextBox.TabIndex = 15;
            InputTextBox.WordWrap = false;
            // 
            // InputLabel
            // 
            InputLabel.AutoSize = true;
            InputLabel.Location = new Point(9, 51);
            InputLabel.Name = "InputLabel";
            InputLabel.Size = new Size(43, 20);
            InputLabel.TabIndex = 14;
            InputLabel.Text = "&Input";
            // 
            // OutputTextBox
            // 
            OutputTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OutputTextBox.Font = new Font("Courier New", 9F);
            OutputTextBox.Location = new Point(15, 321);
            OutputTextBox.Multiline = true;
            OutputTextBox.Name = "OutputTextBox";
            OutputTextBox.ScrollBars = ScrollBars.Both;
            OutputTextBox.Size = new Size(1429, 199);
            OutputTextBox.TabIndex = 2;
            // 
            // OutputLabel
            // 
            OutputLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            OutputLabel.AutoSize = true;
            OutputLabel.Location = new Point(11, 295);
            OutputLabel.Name = "OutputLabel";
            OutputLabel.Size = new Size(55, 20);
            OutputLabel.TabIndex = 1;
            OutputLabel.Text = "&Output";
            // 
            // GoButton
            // 
            GoButton.Anchor = AnchorStyles.Bottom;
            GoButton.Location = new Point(643, 283);
            GoButton.Name = "GoButton";
            GoButton.Size = new Size(137, 33);
            GoButton.TabIndex = 0;
            GoButton.Text = "&Go";
            GoButton.UseVisualStyleBackColor = true;
            GoButton.Click += GoButton_Click;
            // 
            // YearLabel
            // 
            YearLabel.AutoSize = true;
            YearLabel.Location = new Point(15, 13);
            YearLabel.Name = "YearLabel";
            YearLabel.Size = new Size(37, 20);
            YearLabel.TabIndex = 5;
            YearLabel.Text = "&Year";
            // 
            // YearSelection
            // 
            YearSelection.Location = new Point(56, 12);
            YearSelection.Maximum = new decimal(new int[] { 2021, 0, 0, 0 });
            YearSelection.Minimum = new decimal(new int[] { 2021, 0, 0, 0 });
            YearSelection.Name = "YearSelection";
            YearSelection.Size = new Size(57, 27);
            YearSelection.TabIndex = 6;
            YearSelection.Value = new decimal(new int[] { 2021, 0, 0, 0 });
            YearSelection.ValueChanged += YearSelection_ValueChanged;
            // 
            // UseTestInput
            // 
            UseTestInput.AutoSize = true;
            UseTestInput.Checked = true;
            UseTestInput.CheckState = CheckState.Checked;
            UseTestInput.Location = new Point(255, 13);
            UseTestInput.Name = "UseTestInput";
            UseTestInput.Size = new Size(123, 24);
            UseTestInput.TabIndex = 9;
            UseTestInput.Text = "Use &Test Input";
            UseTestInput.UseVisualStyleBackColor = true;
            UseTestInput.CheckedChanged += UseTestInput_CheckedChanged;
            // 
            // UseInputPart1
            // 
            UseInputPart1.AutoSize = true;
            UseInputPart1.Checked = true;
            UseInputPart1.Location = new Point(401, 11);
            UseInputPart1.Name = "UseInputPart1";
            UseInputPart1.Size = new Size(67, 24);
            UseInputPart1.TabIndex = 10;
            UseInputPart1.TabStop = true;
            UseInputPart1.Text = "Part &1";
            UseInputPart1.UseVisualStyleBackColor = true;
            UseInputPart1.CheckedChanged += UseInputPart2_CheckedChanged;
            // 
            // UseInputPart2
            // 
            UseInputPart2.AutoSize = true;
            UseInputPart2.Location = new Point(474, 13);
            UseInputPart2.Name = "UseInputPart2";
            UseInputPart2.Size = new Size(67, 24);
            UseInputPart2.TabIndex = 11;
            UseInputPart2.Text = "Part &2";
            UseInputPart2.UseVisualStyleBackColor = true;
            UseInputPart2.CheckedChanged += UseInputPart2_CheckedChanged;
            // 
            // ExpectedAnswerTextBox
            // 
            ExpectedAnswerTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ExpectedAnswerTextBox.Font = new Font("Courier New", 9F);
            ExpectedAnswerTextBox.Location = new Point(9, 571);
            ExpectedAnswerTextBox.Multiline = true;
            ExpectedAnswerTextBox.Name = "ExpectedAnswerTextBox";
            ExpectedAnswerTextBox.ReadOnly = true;
            ExpectedAnswerTextBox.Size = new Size(1429, 59);
            ExpectedAnswerTextBox.TabIndex = 4;
            // 
            // ExpectedAnswerLabel
            // 
            ExpectedAnswerLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ExpectedAnswerLabel.AutoSize = true;
            ExpectedAnswerLabel.Location = new Point(9, 548);
            ExpectedAnswerLabel.Name = "ExpectedAnswerLabel";
            ExpectedAnswerLabel.Size = new Size(122, 20);
            ExpectedAnswerLabel.TabIndex = 3;
            ExpectedAnswerLabel.Text = "Expected &Answer";
            // 
            // VersionLabel
            // 
            VersionLabel.AutoSize = true;
            VersionLabel.Location = new Point(562, 13);
            VersionLabel.Name = "VersionLabel";
            VersionLabel.Size = new Size(57, 20);
            VersionLabel.TabIndex = 12;
            VersionLabel.Text = "&Version";
            // 
            // VersionSelection
            // 
            VersionSelection.Location = new Point(625, 12);
            VersionSelection.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            VersionSelection.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            VersionSelection.Name = "VersionSelection";
            VersionSelection.Size = new Size(57, 27);
            VersionSelection.TabIndex = 13;
            VersionSelection.Value = new decimal(new int[] { 1, 0, 0, 0 });
            VersionSelection.ValueChanged += VersionSelection_ValueChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1453, 643);
            Controls.Add(VersionSelection);
            Controls.Add(VersionLabel);
            Controls.Add(ExpectedAnswerLabel);
            Controls.Add(ExpectedAnswerTextBox);
            Controls.Add(UseInputPart2);
            Controls.Add(UseInputPart1);
            Controls.Add(UseTestInput);
            Controls.Add(YearLabel);
            Controls.Add(YearSelection);
            Controls.Add(GoButton);
            Controls.Add(OutputLabel);
            Controls.Add(OutputTextBox);
            Controls.Add(InputLabel);
            Controls.Add(InputTextBox);
            Controls.Add(DayLabel);
            Controls.Add(DaySelection);
            Name = "MainForm";
            Text = "Advent of Code - Ross";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)DaySelection).EndInit();
            ((System.ComponentModel.ISupportInitialize)YearSelection).EndInit();
            ((System.ComponentModel.ISupportInitialize)VersionSelection).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown DaySelection;
        private Label DayLabel;
        private TextBox InputTextBox;
        private Label InputLabel;
        private TextBox OutputTextBox;
        private Label OutputLabel;
        private Button GoButton;
        private Label YearLabel;
        private NumericUpDown YearSelection;
        private CheckBox UseTestInput;
        private RadioButton UseInputPart1;
        private RadioButton UseInputPart2;
        private TextBox ExpectedAnswerTextBox;
        private Label ExpectedAnswerLabel;
        private Label VersionLabel;
        private NumericUpDown VersionSelection;
    }
}