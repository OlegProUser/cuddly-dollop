namespace App
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewReader = new System.Windows.Forms.DataGridView();
            this.dataGridViewBook = new System.Windows.Forms.DataGridView();
            this.saveReaderButton = new System.Windows.Forms.Button();
            this.txtSearchReader = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSearchBook = new System.Windows.Forms.TextBox();
            this.saveBookButton = new System.Windows.Forms.Button();
            this.BookComboBox = new System.Windows.Forms.ComboBox();
            this.dataGridViewRequest = new System.Windows.Forms.DataGridView();
            this.dataGridViewLoan = new System.Windows.Forms.DataGridView();
            this.saveRequestLoanButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBook)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRequest)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLoan)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewReader
            // 
            this.dataGridViewReader.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReader.Location = new System.Drawing.Point(27, 36);
            this.dataGridViewReader.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewReader.Name = "dataGridViewReader";
            this.dataGridViewReader.RowHeadersWidth = 51;
            this.dataGridViewReader.Size = new System.Drawing.Size(827, 150);
            this.dataGridViewReader.TabIndex = 0;
            this.dataGridViewReader.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // dataGridViewBook
            // 
            this.dataGridViewBook.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBook.Location = new System.Drawing.Point(27, 263);
            this.dataGridViewBook.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewBook.Name = "dataGridViewBook";
            this.dataGridViewBook.RowHeadersWidth = 51;
            this.dataGridViewBook.RowTemplate.Height = 24;
            this.dataGridViewBook.Size = new System.Drawing.Size(827, 150);
            this.dataGridViewBook.TabIndex = 1;
            this.dataGridViewBook.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // saveReaderButton
            // 
            this.saveReaderButton.Location = new System.Drawing.Point(500, 195);
            this.saveReaderButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.saveReaderButton.Name = "saveReaderButton";
            this.saveReaderButton.Size = new System.Drawing.Size(195, 23);
            this.saveReaderButton.TabIndex = 2;
            this.saveReaderButton.Text = "Сохранить изменения";
            this.saveReaderButton.UseVisualStyleBackColor = true;
            this.saveReaderButton.Click += new System.EventHandler(this.saveReaderButton_Click);
            // 
            // txtSearchReader
            // 
            this.txtSearchReader.Location = new System.Drawing.Point(280, 196);
            this.txtSearchReader.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSearchReader.Name = "txtSearchReader";
            this.txtSearchReader.Size = new System.Drawing.Size(199, 22);
            this.txtSearchReader.TabIndex = 3;
            this.txtSearchReader.TextChanged += new System.EventHandler(this.txtSearchReader_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 198);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Введите:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 426);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Поиск по";
            // 
            // txtSearchBook
            // 
            this.txtSearchBook.Location = new System.Drawing.Point(280, 426);
            this.txtSearchBook.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearchBook.Name = "txtSearchBook";
            this.txtSearchBook.Size = new System.Drawing.Size(199, 22);
            this.txtSearchBook.TabIndex = 6;
            this.txtSearchBook.TextChanged += new System.EventHandler(this.txtSearchBook_TextChanged);
            // 
            // saveBookButton
            // 
            this.saveBookButton.Location = new System.Drawing.Point(500, 424);
            this.saveBookButton.Margin = new System.Windows.Forms.Padding(4);
            this.saveBookButton.Name = "saveBookButton";
            this.saveBookButton.Size = new System.Drawing.Size(195, 28);
            this.saveBookButton.TabIndex = 7;
            this.saveBookButton.Text = "Сохранить изменения";
            this.saveBookButton.UseVisualStyleBackColor = true;
            this.saveBookButton.Click += new System.EventHandler(this.saveBookButton_Click);
            // 
            // BookComboBox
            // 
            this.BookComboBox.FormattingEnabled = true;
            this.BookComboBox.Location = new System.Drawing.Point(112, 423);
            this.BookComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.BookComboBox.Name = "BookComboBox";
            this.BookComboBox.Size = new System.Drawing.Size(160, 24);
            this.BookComboBox.TabIndex = 8;
            // 
            // dataGridViewRequest
            // 
            this.dataGridViewRequest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRequest.Location = new System.Drawing.Point(904, 29);
            this.dataGridViewRequest.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewRequest.Name = "dataGridViewRequest";
            this.dataGridViewRequest.RowHeadersWidth = 51;
            this.dataGridViewRequest.Size = new System.Drawing.Size(479, 161);
            this.dataGridViewRequest.TabIndex = 9;
            this.dataGridViewRequest.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewRequest_CellContentClick);
            // 
            // dataGridViewLoan
            // 
            this.dataGridViewLoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewLoan.Location = new System.Drawing.Point(904, 245);
            this.dataGridViewLoan.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewLoan.Name = "dataGridViewLoan";
            this.dataGridViewLoan.RowHeadersWidth = 51;
            this.dataGridViewLoan.Size = new System.Drawing.Size(479, 162);
            this.dataGridViewLoan.TabIndex = 10;
            this.dataGridViewLoan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewLoan_CellContentClick);
            // 
            // saveRequestLoanButton
            // 
            this.saveRequestLoanButton.Location = new System.Drawing.Point(1214, 419);
            this.saveRequestLoanButton.Margin = new System.Windows.Forms.Padding(4);
            this.saveRequestLoanButton.Name = "saveRequestLoanButton";
            this.saveRequestLoanButton.Size = new System.Drawing.Size(160, 28);
            this.saveRequestLoanButton.TabIndex = 11;
            this.saveRequestLoanButton.Text = "Сохранить";
            this.saveRequestLoanButton.UseVisualStyleBackColor = true;
            this.saveRequestLoanButton.Click += new System.EventHandler(this.saveRequestLoanButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Location = new System.Drawing.Point(904, 419);
            this.clearButton.Margin = new System.Windows.Forms.Padding(4);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(152, 28);
            this.clearButton.TabIndex = 12;
            this.clearButton.Text = "Очистить выбор";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(901, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 16);
            this.label3.TabIndex = 13;
            this.label3.Text = "Заявка";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 245);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "Книга";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 16);
            this.label5.TabIndex = 15;
            this.label5.Text = "Читатель";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(901, 225);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 16);
            this.label6.TabIndex = 16;
            this.label6.Text = "Выдача";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(699, 195);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 23);
            this.button1.TabIndex = 17;
            this.button1.Text = "Удалить читателя";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.deleteReaderButton_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(699, 424);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(155, 26);
            this.button2.TabIndex = 18;
            this.button2.Text = "Удалить книгу";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.deleteBookButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1414, 461);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.saveRequestLoanButton);
            this.Controls.Add(this.dataGridViewLoan);
            this.Controls.Add(this.dataGridViewRequest);
            this.Controls.Add(this.BookComboBox);
            this.Controls.Add(this.saveBookButton);
            this.Controls.Add(this.txtSearchBook);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearchReader);
            this.Controls.Add(this.saveReaderButton);
            this.Controls.Add(this.dataGridViewBook);
            this.Controls.Add(this.dataGridViewReader);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBook)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRequest)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLoan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewReader;
        private System.Windows.Forms.DataGridView dataGridViewBook;
        private System.Windows.Forms.Button saveReaderButton;
        private System.Windows.Forms.TextBox txtSearchReader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSearchBook;
        private System.Windows.Forms.Button saveBookButton;
        private System.Windows.Forms.ComboBox BookComboBox;
        private System.Windows.Forms.DataGridView dataGridViewRequest;
        private System.Windows.Forms.DataGridView dataGridViewLoan;
        private System.Windows.Forms.Button saveRequestLoanButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}

