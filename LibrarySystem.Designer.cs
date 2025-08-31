namespace LibrarySystem
{
    partial class LibrarySystem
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
            tabControl1 = new TabControl();
            BookSearch = new TabPage();
            EditBookButton = new Button();
            ClearButton = new Button();
            BookValueNumericUpDown = new NumericUpDown();
            BookValueLabel = new Label();
            InsertBookButton = new Button();
            BookNameTextBox = new TextBox();
            BookNameLabel = new Label();
            BookDataGridView = new DataGridView();
            ISBNSearchButton = new Button();
            ISBNSearchTextBox = new TextBox();
            ISBNSearchlabel = new Label();
            Borrow = new TabPage();
            UserRecordDataGridView = new DataGridView();
            ClearBorrowButton = new Button();
            UserNameTextBox = new TextBox();
            UserNameLabel = new Label();
            ReturnButton = new Button();
            SignUpButton = new Button();
            BorrowButton = new Button();
            ISBNBorrowTextBox = new TextBox();
            ISBNBorrowLabel = new Label();
            UserEmailTextBox = new TextBox();
            EmailLabel = new Label();
            UseridTextBox = new TextBox();
            UserIdLabel = new Label();
            Record = new TabPage();
            SearchRecordButton = new Button();
            RecordDataGridView = new DataGridView();
            EndDataLabel = new Label();
            EndDataMonthCalendar = new MonthCalendar();
            StartDataLabel = new Label();
            StartDataMonthCalendar = new MonthCalendar();
            tabControl1.SuspendLayout();
            BookSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BookValueNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BookDataGridView).BeginInit();
            Borrow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UserRecordDataGridView).BeginInit();
            Record.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RecordDataGridView).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(BookSearch);
            tabControl1.Controls.Add(Borrow);
            tabControl1.Controls.Add(Record);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(824, 951);
            tabControl1.TabIndex = 0;
            // 
            // BookSearch
            // 
            BookSearch.Controls.Add(EditBookButton);
            BookSearch.Controls.Add(ClearButton);
            BookSearch.Controls.Add(BookValueNumericUpDown);
            BookSearch.Controls.Add(BookValueLabel);
            BookSearch.Controls.Add(InsertBookButton);
            BookSearch.Controls.Add(BookNameTextBox);
            BookSearch.Controls.Add(BookNameLabel);
            BookSearch.Controls.Add(BookDataGridView);
            BookSearch.Controls.Add(ISBNSearchButton);
            BookSearch.Controls.Add(ISBNSearchTextBox);
            BookSearch.Controls.Add(ISBNSearchlabel);
            BookSearch.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BookSearch.Location = new Point(4, 24);
            BookSearch.Name = "BookSearch";
            BookSearch.Padding = new Padding(3);
            BookSearch.Size = new Size(816, 923);
            BookSearch.TabIndex = 0;
            BookSearch.Text = "BookSearch";
            BookSearch.UseVisualStyleBackColor = true;
            // 
            // EditBookButton
            // 
            EditBookButton.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EditBookButton.Location = new Point(705, 97);
            EditBookButton.Name = "EditBookButton";
            EditBookButton.Size = new Size(103, 80);
            EditBookButton.TabIndex = 10;
            EditBookButton.Text = "Edit";
            EditBookButton.UseVisualStyleBackColor = true;
            EditBookButton.Click += EditBookButton_Click;
            // 
            // ClearButton
            // 
            ClearButton.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ClearButton.Location = new Point(557, 97);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(103, 80);
            ClearButton.TabIndex = 9;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // BookValueNumericUpDown
            // 
            BookValueNumericUpDown.BorderStyle = BorderStyle.FixedSingle;
            BookValueNumericUpDown.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BookValueNumericUpDown.Location = new Point(95, 101);
            BookValueNumericUpDown.Name = "BookValueNumericUpDown";
            BookValueNumericUpDown.Size = new Size(120, 41);
            BookValueNumericUpDown.TabIndex = 8;
            // 
            // BookValueLabel
            // 
            BookValueLabel.AutoSize = true;
            BookValueLabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BookValueLabel.Location = new Point(8, 105);
            BookValueLabel.Name = "BookValueLabel";
            BookValueLabel.Size = new Size(75, 33);
            BookValueLabel.TabIndex = 7;
            BookValueLabel.Text = "Value";
            // 
            // InsertBookButton
            // 
            InsertBookButton.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InsertBookButton.Location = new Point(705, 9);
            InsertBookButton.Name = "InsertBookButton";
            InsertBookButton.Size = new Size(103, 80);
            InsertBookButton.TabIndex = 6;
            InsertBookButton.Text = "Insert";
            InsertBookButton.UseVisualStyleBackColor = true;
            InsertBookButton.Click += InsertBookButton_Click;
            // 
            // BookNameTextBox
            // 
            BookNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            BookNameTextBox.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BookNameTextBox.Location = new Point(95, 54);
            BookNameTextBox.Name = "BookNameTextBox";
            BookNameTextBox.Size = new Size(435, 41);
            BookNameTextBox.TabIndex = 5;
            // 
            // BookNameLabel
            // 
            BookNameLabel.AutoSize = true;
            BookNameLabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BookNameLabel.Location = new Point(8, 56);
            BookNameLabel.Name = "BookNameLabel";
            BookNameLabel.Size = new Size(77, 33);
            BookNameLabel.TabIndex = 4;
            BookNameLabel.Text = "Name";
            // 
            // BookDataGridView
            // 
            BookDataGridView.AllowUserToAddRows = false;
            BookDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BookDataGridView.Location = new Point(10, 183);
            BookDataGridView.Name = "BookDataGridView";
            BookDataGridView.Size = new Size(798, 734);
            BookDataGridView.TabIndex = 3;
            // 
            // ISBNSearchButton
            // 
            ISBNSearchButton.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ISBNSearchButton.Location = new Point(557, 6);
            ISBNSearchButton.Name = "ISBNSearchButton";
            ISBNSearchButton.Size = new Size(103, 83);
            ISBNSearchButton.TabIndex = 2;
            ISBNSearchButton.Text = "Search";
            ISBNSearchButton.UseVisualStyleBackColor = true;
            ISBNSearchButton.Click += ISBNSearchButton_Click;
            // 
            // ISBNSearchTextBox
            // 
            ISBNSearchTextBox.BorderStyle = BorderStyle.FixedSingle;
            ISBNSearchTextBox.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ISBNSearchTextBox.Location = new Point(95, 7);
            ISBNSearchTextBox.Name = "ISBNSearchTextBox";
            ISBNSearchTextBox.Size = new Size(435, 41);
            ISBNSearchTextBox.TabIndex = 1;
            // 
            // ISBNSearchlabel
            // 
            ISBNSearchlabel.AutoSize = true;
            ISBNSearchlabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ISBNSearchlabel.Location = new Point(8, 9);
            ISBNSearchlabel.Name = "ISBNSearchlabel";
            ISBNSearchlabel.Size = new Size(79, 33);
            ISBNSearchlabel.TabIndex = 0;
            ISBNSearchlabel.Text = "ISBN";
            // 
            // Borrow
            // 
            Borrow.Controls.Add(UserRecordDataGridView);
            Borrow.Controls.Add(ClearBorrowButton);
            Borrow.Controls.Add(UserNameTextBox);
            Borrow.Controls.Add(UserNameLabel);
            Borrow.Controls.Add(ReturnButton);
            Borrow.Controls.Add(SignUpButton);
            Borrow.Controls.Add(BorrowButton);
            Borrow.Controls.Add(ISBNBorrowTextBox);
            Borrow.Controls.Add(ISBNBorrowLabel);
            Borrow.Controls.Add(UserEmailTextBox);
            Borrow.Controls.Add(EmailLabel);
            Borrow.Controls.Add(UseridTextBox);
            Borrow.Controls.Add(UserIdLabel);
            Borrow.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Borrow.Location = new Point(4, 24);
            Borrow.Name = "Borrow";
            Borrow.Padding = new Padding(3);
            Borrow.Size = new Size(816, 923);
            Borrow.TabIndex = 1;
            Borrow.Text = "Borrow";
            Borrow.UseVisualStyleBackColor = true;
            // 
            // UserRecordDataGridView
            // 
            UserRecordDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            UserRecordDataGridView.Location = new Point(3, 214);
            UserRecordDataGridView.Name = "UserRecordDataGridView";
            UserRecordDataGridView.Size = new Size(810, 709);
            UserRecordDataGridView.TabIndex = 18;
            // 
            // ClearBorrowButton
            // 
            ClearBorrowButton.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ClearBorrowButton.Location = new Point(579, 106);
            ClearBorrowButton.Name = "ClearBorrowButton";
            ClearBorrowButton.Size = new Size(103, 90);
            ClearBorrowButton.TabIndex = 17;
            ClearBorrowButton.Text = "Clear";
            ClearBorrowButton.UseVisualStyleBackColor = true;
            ClearBorrowButton.Click += ClearBorrowButton_Click;
            // 
            // UserNameTextBox
            // 
            UserNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            UserNameTextBox.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UserNameTextBox.Location = new Point(119, 110);
            UserNameTextBox.Name = "UserNameTextBox";
            UserNameTextBox.Size = new Size(435, 41);
            UserNameTextBox.TabIndex = 16;
            // 
            // UserNameLabel
            // 
            UserNameLabel.AutoSize = true;
            UserNameLabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UserNameLabel.Location = new Point(9, 112);
            UserNameLabel.Name = "UserNameLabel";
            UserNameLabel.Size = new Size(77, 33);
            UserNameLabel.TabIndex = 15;
            UserNameLabel.Text = "Name";
            // 
            // ReturnButton
            // 
            ReturnButton.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReturnButton.Location = new Point(705, 106);
            ReturnButton.Name = "ReturnButton";
            ReturnButton.Size = new Size(103, 90);
            ReturnButton.TabIndex = 14;
            ReturnButton.Text = "Return";
            ReturnButton.UseVisualStyleBackColor = true;
            ReturnButton.Click += ReturnButton_Click;
            // 
            // SignUpButton
            // 
            SignUpButton.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SignUpButton.Location = new Point(579, 10);
            SignUpButton.Name = "SignUpButton";
            SignUpButton.Size = new Size(103, 82);
            SignUpButton.TabIndex = 13;
            SignUpButton.Text = "Sign";
            SignUpButton.UseVisualStyleBackColor = true;
            SignUpButton.Click += SignUpButton_Click;
            // 
            // BorrowButton
            // 
            BorrowButton.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BorrowButton.Location = new Point(705, 11);
            BorrowButton.Name = "BorrowButton";
            BorrowButton.Size = new Size(103, 80);
            BorrowButton.TabIndex = 12;
            BorrowButton.Text = "Borrow";
            BorrowButton.UseVisualStyleBackColor = true;
            BorrowButton.Click += BorrowButton_Click;
            // 
            // ISBNBorrowTextBox
            // 
            ISBNBorrowTextBox.BorderStyle = BorderStyle.FixedSingle;
            ISBNBorrowTextBox.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ISBNBorrowTextBox.Location = new Point(119, 161);
            ISBNBorrowTextBox.Name = "ISBNBorrowTextBox";
            ISBNBorrowTextBox.Size = new Size(435, 41);
            ISBNBorrowTextBox.TabIndex = 11;
            // 
            // ISBNBorrowLabel
            // 
            ISBNBorrowLabel.AutoSize = true;
            ISBNBorrowLabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ISBNBorrowLabel.Location = new Point(9, 163);
            ISBNBorrowLabel.Name = "ISBNBorrowLabel";
            ISBNBorrowLabel.Size = new Size(79, 33);
            ISBNBorrowLabel.TabIndex = 10;
            ISBNBorrowLabel.Text = "ISBN";
            // 
            // UserEmailTextBox
            // 
            UserEmailTextBox.BorderStyle = BorderStyle.FixedSingle;
            UserEmailTextBox.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UserEmailTextBox.Location = new Point(119, 59);
            UserEmailTextBox.Name = "UserEmailTextBox";
            UserEmailTextBox.Size = new Size(435, 41);
            UserEmailTextBox.TabIndex = 9;
            // 
            // EmailLabel
            // 
            EmailLabel.AutoSize = true;
            EmailLabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmailLabel.Location = new Point(9, 59);
            EmailLabel.Name = "EmailLabel";
            EmailLabel.Size = new Size(74, 33);
            EmailLabel.TabIndex = 8;
            EmailLabel.Text = "Email";
            // 
            // UseridTextBox
            // 
            UseridTextBox.BorderStyle = BorderStyle.FixedSingle;
            UseridTextBox.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UseridTextBox.Location = new Point(119, 10);
            UseridTextBox.Name = "UseridTextBox";
            UseridTextBox.Size = new Size(435, 41);
            UseridTextBox.TabIndex = 7;
            UseridTextBox.Leave += UseridTextBox_Leave;
            // 
            // UserIdLabel
            // 
            UserIdLabel.AutoSize = true;
            UserIdLabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UserIdLabel.Location = new Point(9, 12);
            UserIdLabel.Name = "UserIdLabel";
            UserIdLabel.Size = new Size(106, 33);
            UserIdLabel.TabIndex = 6;
            UserIdLabel.Text = "User ID";
            // 
            // Record
            // 
            Record.Controls.Add(SearchRecordButton);
            Record.Controls.Add(RecordDataGridView);
            Record.Controls.Add(EndDataLabel);
            Record.Controls.Add(EndDataMonthCalendar);
            Record.Controls.Add(StartDataLabel);
            Record.Controls.Add(StartDataMonthCalendar);
            Record.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Record.Location = new Point(4, 24);
            Record.Name = "Record";
            Record.Size = new Size(816, 923);
            Record.TabIndex = 2;
            Record.Text = "Record";
            Record.UseVisualStyleBackColor = true;
            // 
            // SearchRecordButton
            // 
            SearchRecordButton.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SearchRecordButton.Location = new Point(355, 80);
            SearchRecordButton.Name = "SearchRecordButton";
            SearchRecordButton.Size = new Size(108, 79);
            SearchRecordButton.TabIndex = 14;
            SearchRecordButton.Text = "Search";
            SearchRecordButton.UseVisualStyleBackColor = true;
            SearchRecordButton.Click += SearchRecordButton_Click;
            // 
            // RecordDataGridView
            // 
            RecordDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            RecordDataGridView.Location = new Point(14, 227);
            RecordDataGridView.Name = "RecordDataGridView";
            RecordDataGridView.ReadOnly = true;
            RecordDataGridView.Size = new Size(794, 687);
            RecordDataGridView.TabIndex = 4;
            // 
            // EndDataLabel
            // 
            EndDataLabel.AutoSize = true;
            EndDataLabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EndDataLabel.Location = new Point(643, 11);
            EndDataLabel.Name = "EndDataLabel";
            EndDataLabel.Size = new Size(115, 33);
            EndDataLabel.TabIndex = 3;
            EndDataLabel.Text = "End Data";
            // 
            // EndDataMonthCalendar
            // 
            EndDataMonthCalendar.Location = new Point(582, 53);
            EndDataMonthCalendar.Name = "EndDataMonthCalendar";
            EndDataMonthCalendar.TabIndex = 2;
            // 
            // StartDataLabel
            // 
            StartDataLabel.AutoSize = true;
            StartDataLabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StartDataLabel.Location = new Point(53, 11);
            StartDataLabel.Name = "StartDataLabel";
            StartDataLabel.Size = new Size(133, 33);
            StartDataLabel.TabIndex = 1;
            StartDataLabel.Text = "Start Data";
            // 
            // StartDataMonthCalendar
            // 
            StartDataMonthCalendar.Location = new Point(14, 53);
            StartDataMonthCalendar.Name = "StartDataMonthCalendar";
            StartDataMonthCalendar.TabIndex = 0;
            // 
            // LibrarySystem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 950);
            Controls.Add(tabControl1);
            Name = "LibrarySystem";
            Text = "LibrarySystem";
            tabControl1.ResumeLayout(false);
            BookSearch.ResumeLayout(false);
            BookSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BookValueNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)BookDataGridView).EndInit();
            Borrow.ResumeLayout(false);
            Borrow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)UserRecordDataGridView).EndInit();
            Record.ResumeLayout(false);
            Record.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RecordDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage BookSearch;
        private TabPage Borrow;
        private TabPage Record;
        private DataGridView BookDataGridView;
        private Button ISBNSearchButton;
        private TextBox ISBNSearchTextBox;
        private Label ISBNSearchlabel;
        private Label StartDataLabel;
        private MonthCalendar StartDataMonthCalendar;
        private Button InsertBookButton;
        private TextBox BookNameTextBox;
        private Label BookNameLabel;
        private Label EndDataLabel;
        private MonthCalendar EndDataMonthCalendar;
        private NumericUpDown BookValueNumericUpDown;
        private Label BookValueLabel;
        private Button ClearButton;
        private TextBox ISBNBorrowTextBox;
        private Label ISBNBorrowLabel;
        private TextBox UserEmailTextBox;
        private Label EmailLabel;
        private TextBox UseridTextBox;
        private Label UserIdLabel;
        private Button BorrowButton;
        private Button ReturnButton;
        private Button SignUpButton;
        private TextBox UserNameTextBox;
        private Label UserNameLabel;
        private DataGridView RecordDataGridView;
        private Button SearchRecordButton;
        private Button ClearBorrowButton;
        private Button EditBookButton;
        private DataGridView UserRecordDataGridView;
    }
}
