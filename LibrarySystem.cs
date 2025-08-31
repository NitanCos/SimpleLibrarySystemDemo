using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Threading.Tasks;
using LibrarySystem.Models;
using LibrarySystem.Data;

namespace LibrarySystem
{
    public partial class LibrarySystem : Form
    {
        private const string ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;";

        public LibrarySystem()
        {
            InitializeComponent();
            BookDataGridView.Columns.Add("ISBN", "ISBN");
            BookDataGridView.Columns.Add("BookName", "書名");
            BookDataGridView.Columns.Add("BookValue", "剩餘數量");
            RecordDataGridView.Columns.Add("BorrowID", "借閱單號");
            RecordDataGridView.Columns.Add("BookISBN", "書籍 ISBN");
            RecordDataGridView.Columns.Add("BorrowBookName", "借閱書名");
            RecordDataGridView.Columns.Add("UserID", "使用者 ID");
            RecordDataGridView.Columns.Add("BorrowDate", "借閱日期");
            RecordDataGridView.Columns.Add("DueDate", "應還日期");
            RecordDataGridView.Columns.Add("ReturnDate", "實際歸還日期");
            UserRecordDataGridView.Columns.Add("BorrowID", "借閱單號");
            UserRecordDataGridView.Columns.Add("BookISBN", "書籍 ISBN");
            UserRecordDataGridView.Columns.Add("BorrowBookName", "借閱書名");
            UserRecordDataGridView.Columns.Add("BorrowDate", "借閱日期");
            UserRecordDataGridView.Columns.Add("DueDate", "應還日期");
            UserRecordDataGridView.Columns.Add("ReturnDate", "實際歸還日期");
        }
        private async void ISBNSearchButton_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new DbContextOptionsBuilder<LibraryDBContext>()
                    .UseSqlServer(ConnectionString)
                    .Options;

                using (var context = new LibraryDBContext(options))
                {
                    var query = context.Book.AsQueryable();
                    var isbn = ISBNSearchTextBox.Text.Trim();
                    var bookName = BookNameTextBox.Text.Trim();

                    if (!string.IsNullOrEmpty(isbn))
                    {
                        query = query.Where(b => b.ISBN == isbn);
                    }
                    else if (!string.IsNullOrEmpty(bookName))
                    {
                        query = query.Where(b => b.BookName.Contains(bookName));
                    }
                    else
                    {
                        MessageBox.Show("請輸入 ISBN 或 書名 以進行搜尋。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var results = await query.ToListAsync();

                    if (results.Count == 0)
                    {
                        MessageBox.Show("invalid Search", "無結果", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        BookDataGridView.Rows.Clear();
                    }
                    else
                    {
                        BookDataGridView.Rows.Clear();
                        foreach (var bookItem in results)
                        {
                            BookDataGridView.Rows.Add(bookItem.ISBN, bookItem.BookName, bookItem.BookValue);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"搜尋錯誤：{ex.Message}", "系統錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void InsertBookButton_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new DbContextOptionsBuilder<LibraryDBContext>()
                    .UseSqlServer(ConnectionString)
                    .Options;

                using (var context = new LibraryDBContext(options))
                {
                    var isbn = ISBNSearchTextBox.Text.Trim();
                    var bookName = BookNameTextBox.Text.Trim();
                    var bookValue = (int)BookValueNumericUpDown.Value;

                    if (string.IsNullOrEmpty(isbn) || string.IsNullOrEmpty(bookName) || bookValue < 0)
                    {
                        MessageBox.Show("請輸入有效的 ISBN、書名 和 剩餘數量（>=0）。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var insertBook = await context.Book.FirstOrDefaultAsync(b => b.ISBN == isbn);
                    if (insertBook != null)
                    {
                        MessageBox.Show("ISBN 已存在，請輸入唯一的 ISBN。", "重複錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var newBook = new Book
                    {
                        ISBN = isbn,
                        BookName = bookName,
                        BookValue = bookValue
                    };
                    context.Book.Add(newBook);
                    await context.SaveChangesAsync();

                    MessageBox.Show("書籍新增成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var allBooks = await context.Book.ToListAsync();
                    BookDataGridView.Rows.Clear();
                    foreach (var bookItem in allBooks)
                    {
                        BookDataGridView.Rows.Add(bookItem.ISBN, bookItem.BookName, bookItem.BookValue);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"插入錯誤：{ex.Message}", "系統錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void EditBookButton_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new DbContextOptionsBuilder<LibraryDBContext>()
                    .UseSqlServer(ConnectionString)
                    .Options;

                using (var context = new LibraryDBContext(options))
                {
                    int updatedCount = 0;
                    foreach (DataGridViewRow row in BookDataGridView.Rows)
                    {
                        if (row.IsNewRow) continue; // 跳過新行（若有）

                        var isbn = row.Cells["ISBN"].Value?.ToString().Trim();
                        if (string.IsNullOrEmpty(isbn)) continue;

                        var book = await context.Book.FirstOrDefaultAsync(b => b.ISBN == isbn);
                        if (book == null) continue;

                        var newBookName = row.Cells["BookName"].Value?.ToString().Trim();
                        var newBookValueStr = row.Cells["BookValue"].Value?.ToString().Trim();

                        if (int.TryParse(newBookValueStr, out int newBookValue) && newBookValue >= 0)
                        {
                            bool changed = false;
                            if (book.BookName != newBookName)
                            {
                                book.BookName = newBookName;
                                changed = true;
                            }
                            if (book.BookValue != newBookValue)
                            {
                                book.BookValue = newBookValue;
                                changed = true;
                            }
                            if (changed)
                            {
                                context.Book.Update(book);
                                updatedCount++;
                            }
                        }
                        else
                        {
                            MessageBox.Show($"無效的 BookValue 於 ISBN {isbn}：必須為 >=0 的整數。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    if (updatedCount > 0)
                    {
                        await context.SaveChangesAsync();
                        MessageBox.Show($"成功更新 {updatedCount} 筆書籍資料！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("無變更可更新。", "資訊", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // 刷新 BookDataGridView
                    var allBooks = await context.Book.ToListAsync();
                    BookDataGridView.Rows.Clear();
                    foreach (var bookItem in allBooks)
                    {
                        BookDataGridView.Rows.Add(bookItem.ISBN, bookItem.BookName, bookItem.BookValue);
                    }
                }
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show($"資料庫更新錯誤：{dbEx.InnerException?.Message ?? dbEx.Message}", "系統錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"編輯錯誤：{ex.Message}", "系統錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ISBNSearchTextBox.Clear();
            BookNameTextBox.Clear();
            BookValueNumericUpDown.Value = 0;
            BookDataGridView.Rows.Clear();
        }

        private async void UseridTextBox_Leave(object sender, EventArgs e)
        {
            try
            {
                var userId = UseridTextBox.Text.Trim();
                if (string.IsNullOrEmpty(userId))
                {
                    UserRecordDataGridView.Rows.Clear();
                    return;  // 無輸入，直接返回
                }

                var options = new DbContextOptionsBuilder<LibraryDBContext>()
                    .UseSqlServer(ConnectionString)
                    .Options;

                using (var context = new LibraryDBContext(options))
                {
                    var userExists = await context.LibraryUser.AnyAsync(u => u.UserId == userId);
                    if (!userExists)
                    {
                        MessageBox.Show("無效的使用者 ID。", "查詢錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        UserRecordDataGridView.Rows.Clear();
                        return;
                    }

                    var records = await context.BorrowRecord
                        .Where(r => r.UserId == userId)
                        .ToListAsync();

                    UserRecordDataGridView.Rows.Clear();
                    if (records.Count == 0)
                    {
                        MessageBox.Show("該使用者無借閱記錄。", "無記錄", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    foreach (var record in records)
                    {
                        UserRecordDataGridView.Rows.Add(
                            record.BorrowId,
                            record.BookISBN,
                            record.BorrowBookName,
                            record.BorrowDate.ToString("yyyy-MM-dd"),
                            record.DueDate.ToString("yyyy-MM-dd"),
                            record.ReturnDate?.ToString("yyyy-MM-dd") ?? "未歸還"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查詢錯誤：{ex.Message}", "系統錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void BorrowButton_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new DbContextOptionsBuilder<LibraryDBContext>()
                    .UseSqlServer(ConnectionString)
                    .Options;

                using (var context = new LibraryDBContext(options))
                {
                    var userId = UseridTextBox.Text.Trim();
                    var email = UserEmailTextBox.Text.Trim();
                    LibraryUser? user = null;

                    if (!string.IsNullOrEmpty(userId))
                    {
                        user = await context.LibraryUser.FirstOrDefaultAsync(u => u.UserId == userId);
                    }
                    else if (!string.IsNullOrEmpty(email))
                    {
                        user = await context.LibraryUser.FirstOrDefaultAsync(u => u.Email == email);
                    }

                    if (user == null)
                    {
                        MessageBox.Show("Invalid User or Email", "無效使用者", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var isbn = ISBNBorrowTextBox.Text.Trim();
                    if (string.IsNullOrEmpty(isbn))
                    {
                        MessageBox.Show("請輸入有效的 ISBN。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var borrowBook = await context.Book.FirstOrDefaultAsync(b => b.ISBN == isbn);
                    if (borrowBook == null)
                    {
                        MessageBox.Show("書籍不存在。", "無效 ISBN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (borrowBook.BookValue <= 0)
                    {
                        MessageBox.Show("書籍無庫存可借閱。", "庫存不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var borrowDate = DateTime.Now.Date;
                    var borrowIdBase = $"{borrowDate:yyyyMMdd}_{isbn}";
                    var uniqueBorrowId = borrowIdBase;
                    var suffix = 0;

                    while (await context.BorrowRecord.AnyAsync(br => br.BorrowId == uniqueBorrowId))
                    {
                        suffix++;
                        uniqueBorrowId = $"{borrowIdBase}_{suffix}";
                    }

                    var newBorrow = new BorrowRecord
                    {
                        BorrowId = uniqueBorrowId,
                        BookISBN = isbn,
                        BorrowBookName = borrowBook.BookName,
                        UserId = user.UserId,
                        BorrowDate = borrowDate,
                        DueDate = borrowDate.AddDays(14),
                        ReturnDate = null
                    };

                    borrowBook.BookValue--;
                    context.BorrowRecord.Add(newBorrow);
                    await context.SaveChangesAsync();

                    MessageBox.Show($"借閱成功！BorrowID: {uniqueBorrowId}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var allBooks = await context.Book.ToListAsync();
                    BookDataGridView.Rows.Clear();
                    foreach (var bookItem in allBooks)
                    {
                        BookDataGridView.Rows.Add(bookItem.ISBN, bookItem.BookName, bookItem.BookValue);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"借閱錯誤：{ex.Message}", "系統錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ReturnButton_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new DbContextOptionsBuilder<LibraryDBContext>()
                    .UseSqlServer(ConnectionString)
                    .Options;

                using (var context = new LibraryDBContext(options))
                {
                    var isbn = ISBNBorrowTextBox.Text.Trim();
                    if (string.IsNullOrEmpty(isbn))
                    {
                        MessageBox.Show("請輸入有效的 ISBN。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var borrowRecord = await context.BorrowRecord
                        .FirstOrDefaultAsync(br => br.BookISBN == isbn && br.ReturnDate == null);

                    if (borrowRecord == null)
                    {
                        MessageBox.Show("無未歸還的借閱記錄。", "無記錄", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if ((borrowRecord.DueDate - borrowRecord.BorrowDate).TotalDays < 0)
                    {
                        MessageBox.Show("歸還日期無效，DueDate 早於 BorrowDate。", "邏輯錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var returnBook = await context.Book.FirstOrDefaultAsync(b => b.ISBN == isbn);
                    if (returnBook != null)
                    {
                        returnBook.BookValue++;
                    }

                    borrowRecord.ReturnDate = DateTime.Now.Date;
                    await context.SaveChangesAsync();

                    MessageBox.Show("歸還成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var allBooks = await context.Book.ToListAsync();
                    BookDataGridView.Rows.Clear();
                    foreach (var bookItem in allBooks)
                    {
                        BookDataGridView.Rows.Add(bookItem.ISBN, bookItem.BookName, bookItem.BookValue);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"歸還錯誤：{ex.Message}", "系統錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void SignUpButton_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new DbContextOptionsBuilder<LibraryDBContext>()
                    .UseSqlServer(ConnectionString)
                    .Options;

                using (var context = new LibraryDBContext(options))
                {
                    var userId = UseridTextBox.Text.Trim();
                    var userName = UserNameTextBox.Text.Trim();
                    var email = UserEmailTextBox.Text.Trim();

                    if (string.IsNullOrEmpty(userId))
                    {
                        MessageBox.Show("請輸入有效的 UserID。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (await context.LibraryUser.AnyAsync(u => u.UserId == userId))
                    {
                        MessageBox.Show("UserID 已存在，請輸入唯一的 UserID。", "重複錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (string.IsNullOrEmpty(userName))
                    {
                        MessageBox.Show("請輸入有效的使用者名稱。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!string.IsNullOrEmpty(email) && await context.LibraryUser.AnyAsync(u => u.Email == email))
                    {
                        MessageBox.Show("Email 已存在，請使用其他 Email。", "重複錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var newUser = new LibraryUser
                    {
                        UserId = userId,
                        UserName = userName,
                        Email = string.IsNullOrEmpty(email) ? null : email
                    };

                    context.LibraryUser.Add(newUser);
                    await context.SaveChangesAsync();

                    MessageBox.Show($"使用者註冊成功！UserID: {newUser.UserId}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"註冊錯誤：{ex.Message}", "系統錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void SearchRecordButton_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new DbContextOptionsBuilder<LibraryDBContext>()
                    .UseSqlServer(ConnectionString)
                    .Options;

                using (var context = new LibraryDBContext(options))
                {
                    var startDate = StartDataMonthCalendar.SelectionStart.Date;
                    var endDate = EndDataMonthCalendar.SelectionStart.Date;

                    if (endDate < startDate)
                    {
                        MessageBox.Show("結束日期不能早於開始日期。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var records = await context.BorrowRecord
                        .Where(r => r.BorrowDate >= startDate && r.BorrowDate <= endDate)
                        .ToListAsync();

                    if (records.Count == 0)
                    {
                        MessageBox.Show("No records found", "無記錄", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RecordDataGridView.Rows.Clear();
                        return;
                    }

                    RecordDataGridView.Rows.Clear();
                    foreach (var record in records)
                    {
                        RecordDataGridView.Rows.Add(
                            record.BorrowId,
                            record.BookISBN,
                            record.BorrowBookName,
                            record.UserId,
                            record.BorrowDate.ToString("yyyy-MM-dd"),
                            record.DueDate.ToString("yyyy-MM-dd"),
                            record.ReturnDate?.ToString("yyyy-MM-dd") ?? "未歸還"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查詢錯誤：{ex.Message}", "系統錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearBorrowButton_Click(object sender, EventArgs e)
        {
            ISBNSearchTextBox.Clear();
            BookNameTextBox.Clear();
            BookValueNumericUpDown.Value = 0;
            UseridTextBox.Clear();
            UserEmailTextBox.Clear();
            UserNameTextBox.Clear();
            ISBNBorrowTextBox.Clear();
            StartDataMonthCalendar.SetDate(DateTime.Today);
            EndDataMonthCalendar.SetDate(DateTime.Today);
            BookDataGridView.Rows.Clear();
            RecordDataGridView.Rows.Clear();
            UserRecordDataGridView.Rows.Clear();
        }
    }
}
