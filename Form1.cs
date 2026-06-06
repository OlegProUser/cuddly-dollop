using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Globalization;

namespace App
{
    public partial class Form1 : Form
    {
        string dbName = "library.sqlite";
        SQLiteConnection sConn;

        // Reader
        DataTable readerTable;
        SQLiteDataAdapter readerAdapter;

        // Book
        DataTable bookTable;
        SQLiteDataAdapter bookAdapter;

        // Loan
        DataTable loanTable;
        SQLiteDataAdapter loanAdapter;

        // Request
        DataTable requestTable;
        SQLiteDataAdapter requestAdapter;

        // Текущие выбранные ID (null, если ничего не выбрано)
        private int? currentReaderId = null;
        private int? currentBookId = null;
        private Dictionary<string, string> requiredReaderCols = new Dictionary<string, string>
            {
                { "last_name", "Фамилия" },
                { "first_name", "Имя" },
                { "middle_name", "Отчество" },
                { "phone", "Телефон" }
            };

        private Dictionary<string, string> requiredBookCols = new Dictionary<string, string>
            {
                { "title", "Название" },
                { "author", "Автор" },
                { "number_of_book", "Инв. номер" },
                { "status", "Статус" },
                { "status_date", "Дата статуса" }
            };

        private Dictionary<string, string> requiredLoanCols = new Dictionary<string, string>
            {
                { "loan_date", "Дата выдачи" },
                { "back_date", "План. возврат" },
                { "Reader_id_reader", "ID читателя" },
                { "Book_id_book", "ID книги" }
            };

        private Dictionary<string, string> requiredRequestCols = new Dictionary<string, string>
            {
                { "request_date", "Дата заявки" },
                { "status_request", "Статус заявки" },
                { "Reader_id_reader", "ID читателя" },
                { "Book_id_book", "ID книги" }
            };
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            sConn = new SQLiteConnection("Data Source=" + dbName + ";Read Only=False;");
            sConn.Open();

            using (SQLiteCommand pragma = new SQLiteCommand("PRAGMA foreign_keys = 1;", sConn))
                pragma.ExecuteNonQuery();

            // ============ READER ============
            readerAdapter = new SQLiteDataAdapter("SELECT * FROM Reader", sConn);
            readerTable = new DataTable();
            readerAdapter.Fill(readerTable);
            new SQLiteCommandBuilder(readerAdapter);
            dataGridViewReader.DataSource = readerTable;
            dataGridViewReader.AllowUserToAddRows = true;
            dataGridViewReader.Columns["id_reader"].Visible = false;
            dataGridViewReader.Columns["last_name"].HeaderText = "Фамилия";
            dataGridViewReader.Columns["first_name"].HeaderText = "Имя";
            dataGridViewReader.Columns["middle_name"].HeaderText = "Отчество";
            dataGridViewReader.Columns["phone"].HeaderText = "Телефон";
            dataGridViewReader.Columns["address"].HeaderText = "Адрес";

            // ============ BOOK ============
            bookAdapter = new SQLiteDataAdapter("SELECT * FROM Book", sConn);
            bookTable = new DataTable();
            bookAdapter.Fill(bookTable);
            new SQLiteCommandBuilder(bookAdapter);
            dataGridViewBook.DataSource = bookTable;
            dataGridViewBook.AllowUserToAddRows = true;
            dataGridViewBook.Columns["id_book"].Visible = false;
            dataGridViewBook.Columns["title"].HeaderText = "Название";
            dataGridViewBook.Columns["author"].HeaderText = "Автор";
            dataGridViewBook.Columns["number_of_book"].HeaderText = "Инв. номер";
            // Удаляем автоматически созданный столбец "status"
            dataGridViewBook.Columns.Remove("status");

            // Создаём выпадающий список
            DataGridViewComboBoxColumn statusCol = new DataGridViewComboBoxColumn();
            statusCol.Name = "status";
            statusCol.HeaderText = "Статус";
            statusCol.DataPropertyName = "status";           // связь с DataTable
            statusCol.ValueType = typeof(string);
            statusCol.Items.AddRange("Поступление", "Ремонт", "Приём-выдача");
            statusCol.FlatStyle = FlatStyle.Flat;
            // Вставляем на нужную позицию (например, после столбца "author")
            dataGridViewBook.Columns.Insert(dataGridViewBook.Columns["author"].Index + 1, statusCol);
            dataGridViewBook.Columns["status_date"].HeaderText = "Дата статуса";

            // ============ LOAN ============
            loanAdapter = new SQLiteDataAdapter("SELECT * FROM Loan", sConn);
            loanTable = new DataTable();
            loanAdapter.Fill(loanTable);
            new SQLiteCommandBuilder(loanAdapter);
            dataGridViewLoan.DataSource = loanTable;
            dataGridViewLoan.AllowUserToAddRows = true;
            dataGridViewLoan.Columns["id_loan"].Visible = false;
            dataGridViewLoan.Columns["loan_date"].HeaderText = "Дата выдачи";
            dataGridViewLoan.Columns["back_date"].HeaderText = "План. возврат";
            dataGridViewLoan.Columns["real_back_date"].HeaderText = "Факт. возврат";
            // Скрываем столбцы внешних ключей — они будут проставляться автоматически
            dataGridViewLoan.Columns["Reader_id_reader"].Visible = false;
            dataGridViewLoan.Columns["Book_id_book"].Visible = false;

            // ============ REQUEST ============
            requestAdapter = new SQLiteDataAdapter("SELECT * FROM Request", sConn);
            requestTable = new DataTable();
            requestAdapter.Fill(requestTable);
            new SQLiteCommandBuilder(requestAdapter);
            dataGridViewRequest.DataSource = requestTable;
            dataGridViewRequest.AllowUserToAddRows = true;
            dataGridViewRequest.Columns["id_request"].Visible = false;
            dataGridViewRequest.Columns["request_date"].HeaderText = "Дата заявки";
            dataGridViewRequest.Columns["status_request"].HeaderText = "Статус заявки";
            dataGridViewRequest.Columns.Remove("status_request");
            DataGridViewComboBoxColumn reqStatusCol = new DataGridViewComboBoxColumn();
            reqStatusCol.Name = "status_request";
            reqStatusCol.HeaderText = "Статус заявки";
            reqStatusCol.DataPropertyName = "status_request";
            reqStatusCol.ValueType = typeof(string);
            reqStatusCol.Items.AddRange("Ожидает", "Выполнена", "Отменена");
            reqStatusCol.FlatStyle = FlatStyle.Flat;
            int idx = dataGridViewRequest.Columns["request_date"].Index;
            dataGridViewRequest.Columns.Insert(idx + 1, reqStatusCol);
            // Скрываем столбцы внешних ключей
            dataGridViewRequest.Columns["Reader_id_reader"].Visible = false;
            dataGridViewRequest.Columns["Book_id_book"].Visible = false;

            // ============ BookComboBox ============
            BookComboBox.Items.Clear();
            BookComboBox.Items.Add("Не выбрано");
            BookComboBox.Items.Add("Название");
            BookComboBox.Items.Add("Автор");
            BookComboBox.Items.Add("Статус");
            BookComboBox.SelectedIndex = 0;

            // ============ Подписываемся на события выбора ============
            dataGridViewReader.SelectionChanged += DataGridViewReader_SelectionChanged;
            dataGridViewBook.SelectionChanged += DataGridViewBook_SelectionChanged;

            // При добавлении новой строки в Loan/Request автоматически подставляем выбранные ID
            dataGridViewLoan.DefaultValuesNeeded += DataGridViewLoan_DefaultValuesNeeded;
            dataGridViewRequest.DefaultValuesNeeded += DataGridViewRequest_DefaultValuesNeeded;
            // ============ Выделяем первые строки при запуске ============
            if (dataGridViewReader.Rows.Count > 0)
            {
                foreach (DataGridViewColumn col in dataGridViewReader.Columns)
                {
                    if (col.Visible)
                    {
                        dataGridViewReader.CurrentCell = dataGridViewReader.Rows[0].Cells[col.Index];
                        break;
                    }
                }
            }
            if (dataGridViewBook.Rows.Count > 0)
            {
                foreach (DataGridViewColumn col in dataGridViewBook.Columns)
                {
                    if (col.Visible)
                    {
                        dataGridViewBook.CurrentCell = dataGridViewBook.Rows[0].Cells[col.Index];
                        break;
                    }
                }
            }

            dataGridViewBook.DataError += DataGridViewBook_DataError;
            // ============ Русский язык ввода ============
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new CultureInfo("ru-RU"));
        }

        // ==================== ОБРАБОТЧИКИ ВЫБОРА ====================
        private void UpdateLoanRequestAddPermission()
        {
            bool canAdd = currentReaderId.HasValue && currentBookId.HasValue;
            dataGridViewLoan.AllowUserToAddRows = canAdd;
            dataGridViewRequest.AllowUserToAddRows = canAdd;
        }

        private void DataGridViewReader_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewReader.CurrentRow == null || dataGridViewReader.CurrentRow.IsNewRow)
            {
                currentReaderId = null;
            }
            else
            {
                object val = dataGridViewReader.CurrentRow.Cells["id_reader"].Value;
                if (val != DBNull.Value && val != null)
                    currentReaderId = Convert.ToInt32(val);
                else
                    currentReaderId = null;
            }
            ApplyLoanRequestFilters();
            UpdateLoanRequestAddPermission();
        
        }

        private void DataGridViewBook_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewBook.CurrentRow == null || dataGridViewBook.CurrentRow.IsNewRow)
            {
                currentBookId = null;
            }
            else
            {
                object val = dataGridViewBook.CurrentRow.Cells["id_book"].Value;
                if (val != DBNull.Value && val != null)
                    currentBookId = Convert.ToInt32(val);
                else
                    currentBookId = null;
            }
            ApplyLoanRequestFilters();
            UpdateLoanRequestAddPermission();
        }

        private void ApplyLoanRequestFilters()
        {
            string loanFilter = "";
            if (currentReaderId.HasValue)
                loanFilter += $"Reader_id_reader = {currentReaderId.Value}";
            if (currentBookId.HasValue)
            {
                if (!string.IsNullOrEmpty(loanFilter)) loanFilter += " AND ";
                loanFilter += $"Book_id_book = {currentBookId.Value}";
            }
            loanTable.DefaultView.RowFilter = loanFilter;

            string requestFilter = "";
            if (currentReaderId.HasValue)
                requestFilter += $"Reader_id_reader = {currentReaderId.Value}";
            if (currentBookId.HasValue)
            {
                if (!string.IsNullOrEmpty(requestFilter)) requestFilter += " AND ";
                requestFilter += $"Book_id_book = {currentBookId.Value}";
            }
            requestTable.DefaultView.RowFilter = requestFilter;
        }

        // Автоматическая подстановка выбранных ID в новые строки Loan и Request
        private void DataGridViewLoan_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            if (currentReaderId.HasValue)
                e.Row.Cells["Reader_id_reader"].Value = currentReaderId.Value;
            if (currentBookId.HasValue)
                e.Row.Cells["Book_id_book"].Value = currentBookId.Value;
        }

        private void DataGridViewRequest_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            if (currentReaderId.HasValue)
                e.Row.Cells["Reader_id_reader"].Value = currentReaderId.Value;
            if (currentBookId.HasValue)
                e.Row.Cells["Book_id_book"].Value = currentBookId.Value;
        }

        // ==================== СОХРАНЕНИЕ ====================
        /// <summary>
        /// Проверяет, что в DataTable заполнены все обязательные поля.
        /// Возвращает true, если всё в порядке, иначе – false с сообщением об ошибке.
        /// </summary>
        private bool ValidateRequired(DataTable table, Dictionary<string, string> requiredCols,
                                      DataGridView grid, string tableName, out string errorMessage)
        {
            // Завершаем редактирование, чтобы все изменения попали в DataTable
            grid.EndEdit();

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                foreach (var col in requiredCols)
                {
                    object val = row[col.Key];
                    if (val == DBNull.Value || (val is string s && string.IsNullOrWhiteSpace(s)))
                    {
                        int rowIndex = table.Rows.IndexOf(row);
                        errorMessage = $"В таблице «{tableName}» (строка {rowIndex + 1}) поле «{col.Value}» обязательно для заполнения.";

                        // Делаем проблемную ячейку активной (если столбец видим)
                        if (grid.Columns.Contains(col.Key) && grid.Columns[col.Key].Visible)
                        {
                            grid.CurrentCell = grid.Rows[rowIndex].Cells[col.Key];
                        }
                        return false;
                    }
                }
            }
            errorMessage = null;
            return true;
        }
        private void saveReaderButton_Click(object sender, EventArgs e)
        {
            if (!ValidateRequired(readerTable, requiredReaderCols, dataGridViewReader, "Читатели", out string error))
            {
                MessageBox.Show(error, "Ошибка заполнения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveTable(readerAdapter, readerTable, "Читатель");
            RestoreSelectionAndFilters();
        }

        private void saveBookButton_Click(object sender, EventArgs e)
        {
            if (!ValidateRequired(bookTable, requiredBookCols, dataGridViewBook, "Книги", out string error))
            {
                MessageBox.Show(error, "Ошибка заполнения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveTable(bookAdapter, bookTable, "Книга");
            RestoreSelectionAndFilters();
        }

        private void saveRequestLoanButton_Click(object sender, EventArgs e)
        {
            string savedLoanFilter = loanTable.DefaultView.RowFilter;
            string savedRequestFilter = requestTable.DefaultView.RowFilter;
            loanTable.DefaultView.RowFilter = "";
            requestTable.DefaultView.RowFilter = "";

            bool valid = true;
            string errorMessage = null;

            if (!ValidateRequired(loanTable, requiredLoanCols, dataGridViewLoan, "Выдачи", out errorMessage))
            {
                // Удаляем проблемную строку, чтобы не мешала будущим сохранениям
                if (dataGridViewLoan.CurrentRow != null)
                {
                    DataRowView rowView = (DataRowView)dataGridViewLoan.CurrentRow.DataBoundItem;
                    rowView.Row.Delete();
                }
                MessageBox.Show(errorMessage + "\nСтрока была удалена. Проверьте выбор читателя и книги.",
                                "Ошибка заполнения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                valid = false;
            }
            else if (!ValidateRequired(requestTable, requiredRequestCols, dataGridViewRequest, "Заявки", out errorMessage))
            {
                if (dataGridViewRequest.CurrentRow != null)
                {
                    DataRowView rowView = (DataRowView)dataGridViewRequest.CurrentRow.DataBoundItem;
                    rowView.Row.Delete();
                }
                MessageBox.Show(errorMessage + "\nСтрока была удалена. Проверьте выбор читателя и книги.",
                                "Ошибка заполнения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                valid = false;
            }

            // Восстанавливаем фильтры в любом случае
            loanTable.DefaultView.RowFilter = savedLoanFilter;
            requestTable.DefaultView.RowFilter = savedRequestFilter;

            if (!valid)
                return;

            try
            {
                loanAdapter.Update(loanTable);
                requestAdapter.Update(requestTable);

                loanTable.Clear();
                loanAdapter.Fill(loanTable);
                requestTable.Clear();
                requestAdapter.Fill(requestTable);

                MessageBox.Show("Изменения в таблицах Заявка и Выдача сохранены.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения Request/Loan:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SaveTable(SQLiteDataAdapter adapter, DataTable table, string tableName)
        {
            try
            {
                dataGridViewReader.EndEdit();
                dataGridViewBook.EndEdit();
                dataGridViewLoan.EndEdit();
                dataGridViewRequest.EndEdit();

                adapter.Update(table);
                table.Clear();
                adapter.Fill(table);
                MessageBox.Show($"Изменения в таблице {tableName} сохранены.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения {tableName}:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Восстановление текущего выбора (после перезагрузки таблиц)
        private void RestoreSelectionAndFilters()
        {
            int? savedReaderId = currentReaderId;
            int? savedBookId = currentBookId;

            // --- Читатель ---
            if (savedReaderId.HasValue)
            {
                DataRow[] rows = readerTable.Select($"id_reader = {savedReaderId.Value}");
                if (rows.Length > 0)
                {
                    int rowIndex = readerTable.Rows.IndexOf(rows[0]);
                    DataGridViewColumn firstVisibleCol = null;
                    foreach (DataGridViewColumn col in dataGridViewReader.Columns)
                    {
                        if (col.Visible)
                        {
                            firstVisibleCol = col;
                            break;
                        }
                    }
                    if (firstVisibleCol != null)
                        dataGridViewReader.CurrentCell = dataGridViewReader.Rows[rowIndex].Cells[firstVisibleCol.Index];
                }
            }
            else
            {
                dataGridViewReader.CurrentCell = null;
            }

            // --- Книга ---
            if (savedBookId.HasValue)
            {
                DataRow[] rows = bookTable.Select($"id_book = {savedBookId.Value}");
                if (rows.Length > 0)
                {
                    int rowIndex = bookTable.Rows.IndexOf(rows[0]);
                    DataGridViewColumn firstVisibleCol = null;
                    foreach (DataGridViewColumn col in dataGridViewBook.Columns)
                    {
                        if (col.Visible)
                        {
                            firstVisibleCol = col;
                            break;
                        }
                    }
                    if (firstVisibleCol != null)
                        dataGridViewBook.CurrentCell = dataGridViewBook.Rows[rowIndex].Cells[firstVisibleCol.Index];
                }
            }
            else
            {
                dataGridViewBook.CurrentCell = null;
            }

            ApplyLoanRequestFilters();
        }

        // ==================== ПОИСК ПО READER ====================

        private void txtSearchReader_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearchReader.Text.Trim();
            if (string.IsNullOrEmpty(filter))
                readerTable.DefaultView.RowFilter = "";
            else
            {
                filter = filter.Replace("'", "''");
                readerTable.DefaultView.RowFilter = $"last_name LIKE '%{filter}%'";
            }
            // После изменения фильтра текущая строка может измениться – событие SelectionChanged обновит Loan/Request
        }

        // ==================== ПОИСК ПО BOOK ====================
        private void txtSearchBook_TextChanged(object sender, EventArgs e)
        {
            ApplyBookFilter();
        }

        private void BookComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyBookFilter();
        }

        private void ApplyBookFilter()
        {
            string column = BookComboBox.SelectedItem?.ToString();
            string text = txtSearchBook.Text.Trim();

            if (string.IsNullOrEmpty(text) || column == "Не выбрано")
            {
                bookTable.DefaultView.RowFilter = "";
                return;
            }

            string dbColumn;
            switch (column)
            {
                case "Название": dbColumn = "title"; break;
                case "Автор": dbColumn = "author"; break;
                case "Статус": dbColumn = "status"; break;
                default: bookTable.DefaultView.RowFilter = ""; return;
            }

            text = text.Replace("'", "''");
            bookTable.DefaultView.RowFilter = $"{dbColumn} LIKE '%{text}%'";
            // После изменения фильтра сработает SelectionChanged
        }

       
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridViewLoan_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridViewRequest_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void clearButton_Click(object sender, EventArgs e)
        {
            // Временно отключаем обработчики, чтобы избежать лишних вызовов
            dataGridViewReader.SelectionChanged -= DataGridViewReader_SelectionChanged;
            dataGridViewBook.SelectionChanged -= DataGridViewBook_SelectionChanged;

            // Снимаем выделение
            dataGridViewReader.CurrentCell = null;
            currentReaderId = null;
            dataGridViewBook.CurrentCell = null;
            currentBookId = null;

            // Включаем обработчики обратно
            dataGridViewReader.SelectionChanged += DataGridViewReader_SelectionChanged;
            dataGridViewBook.SelectionChanged += DataGridViewBook_SelectionChanged;

            // Показываем все Loan и Request
            ApplyLoanRequestFilters();
        }
        private void deleteReaderButton_Click(object sender, EventArgs e)
        {
            if (dataGridViewReader.CurrentRow == null || dataGridViewReader.CurrentRow.IsNewRow)
                return;

            int readerId = Convert.ToInt32(dataGridViewReader.CurrentRow.Cells["id_reader"].Value);

            // Проверяем наличие связанных записей
            using (var cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM Loan WHERE Reader_id_reader = @id; " +
                "SELECT COUNT(*) FROM Request WHERE Reader_id_reader = @id;", sConn))
            {
                cmd.Parameters.AddWithValue("@id", readerId);
                using (var reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    int loanCount = reader.GetInt32(0);
                    reader.NextResult();
                    reader.Read();
                    int requestCount = reader.GetInt32(0);

                    if (loanCount > 0 || requestCount > 0)
                    {
                        MessageBox.Show("Невозможно удалить читателя: у него есть активные выдачи или заявки.\n" +
                                        "Сначала завершите все операции.", "Удаление невозможно",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            var result = MessageBox.Show("Вы действительно хотите удалить этого читателя?\nВсе его данные будут безвозвратно удалены.",
                                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Удаляем строку из DataTable
                DataRowView rowView = (DataRowView)dataGridViewReader.CurrentRow.DataBoundItem;
                rowView.Row.Delete();

                // Сохраняем изменения в БД и обновляем таблицу
                readerAdapter.Update(readerTable);
                readerTable.Clear();
                readerAdapter.Fill(readerTable);

                // Снимаем выделение, чтобы не было попытки восстановить скрытую ячейку
                dataGridViewReader.CurrentCell = null;
                currentReaderId = null;
                ApplyLoanRequestFilters();

                MessageBox.Show("Читатель успешно удалён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void deleteBookButton_Click(object sender, EventArgs e)
        {
            if (dataGridViewBook.CurrentRow == null || dataGridViewBook.CurrentRow.IsNewRow)
                return;

            int bookId = Convert.ToInt32(dataGridViewBook.CurrentRow.Cells["id_book"].Value);

            // Проверяем наличие связанных записей
            using (var cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM Loan WHERE Book_id_book = @id; " +
                "SELECT COUNT(*) FROM Request WHERE Book_id_book = @id;", sConn))
            {
                cmd.Parameters.AddWithValue("@id", bookId);
                using (var book = cmd.ExecuteReader())
                {
                    book.Read();
                    int loanCount = book.GetInt32(0);
                    book.NextResult();
                    book.Read();
                    int requestCount = book.GetInt32(0);

                    if (loanCount > 0 || requestCount > 0)
                    {
                        MessageBox.Show("Невозможно удалить книгу: с ней есть активные выдачи или заявки.\n" +
                                        "Сначала завершите все операции.", "Удаление невозможно",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            var result = MessageBox.Show("Вы действительно хотите удалить эту книгу?\nВсе её данные будут безвозвратно удалены.",
                                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                DataRowView rowView = (DataRowView)dataGridViewBook.CurrentRow.DataBoundItem;
                rowView.Row.Delete();

                bookAdapter.Update(bookTable);
                bookTable.Clear();
                bookAdapter.Fill(bookTable);

                dataGridViewBook.CurrentCell = null;
                currentBookId = null;
                ApplyLoanRequestFilters();

                MessageBox.Show("Книга успешно удалена.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void DataGridViewBook_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show(
                "Недопустимое значение. В поле «Инв. номер» необходимо ввести целое число.",
                "Ошибка ввода",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }
}