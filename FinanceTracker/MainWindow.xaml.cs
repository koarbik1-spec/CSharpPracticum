using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Data.SqlClient;

namespace FinanceTracker
{
    public partial class MainWindow : Window
    {
        private readonly string _connStr =
            Environment.GetEnvironmentVariable("FINANCE_DB_CONNECTION")
            ?? "Server=localhost;Database=FinanceTrackerDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private int _currentUserId = 0;
        private string _currentLogin = "";
        private string _currentRole = "";
        private string _theme = "Dark";
        private string _lang = "ru";

        public MainWindow()
        {
            InitializeComponent();
            ApplyTheme(_theme);
            SetLanguage(_lang);
            UpdateAuthUI();
        }

        private bool EnsureAuthorized()
        {
            if (_currentUserId != 0) return true;
            MessageBox.Show(_lang == "en" ? "You are not logged in! Please log in or register." : "Вы не авторизованы! Авторизуйтесь или зарегистрируйтесь.",
                _lang == "en" ? "Login required" : "Требуется вход",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            BtnAuth_Click(null, null);
            return false;
        }

        private bool IsAdminLike()
        {
            return _currentRole == "Admin" || _currentRole == "SuperAdmin";
        }

        private bool IsSuperAdmin()
        {
            return _currentRole == "SuperAdmin";
        }

        private void UpdateAuthUI()
        {
            if (_currentUserId == 0)
            {
                lblCurrentUser.Text = _lang == "en" ? "Guest (not logged in)" : "Гость (не авторизован)";
                BtnAuth.Content = _lang == "en" ? "Login" : "Войти";
                UsersTab.Visibility = Visibility.Collapsed;
                BtnToggleAdmin.Visibility = Visibility.Collapsed;
            }
            else
            {
                lblCurrentUser.Text = _currentLogin + " (" + _currentRole + ")";
                BtnAuth.Content = _lang == "en" ? "Logout" : "Выйти";

                if (IsAdminLike())
                    UsersTab.Visibility = Visibility.Visible;
                else
                    UsersTab.Visibility = Visibility.Collapsed;

                BtnToggleAdmin.Visibility = IsSuperAdmin() ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void SetLanguage(string lang)
        {
            bool en = lang == "en";

            // Заголовок окна и кнопки
            Title = en ? "Finance Tracker" : "Трекер личных финансов";
            lblCurrentUser.Text = _currentUserId == 0
                ? (en ? "Guest (not logged in)" : "Гость (не авторизован)")
                : _currentLogin + " (" + _currentRole + ")";
            BtnAuth.Content = _currentUserId == 0
                ? (en ? "Login" : "Войти")
                : (en ? "Logout" : "Выйти");

            // Находим вкладки по индексу и переводим
            if (MainTabs.Items.Count >= 5)
            {
                ((TabItem)MainTabs.Items[0]).Header = en ? "➕ New operation" : "➕ Новая операция";
                ((TabItem)MainTabs.Items[1]).Header = en ? "📋 All operations" : "📋 Все операции";
                ((TabItem)MainTabs.Items[2]).Header = en ? "📊 Reports" : "📊 Отчёты";
                ((TabItem)MainTabs.Items[3]).Header = en ? "🎯 Budgets" : "🎯 Бюджеты";
                UsersTab.Header = en ? "👥 Users" : "👥 Пользователи";
            }
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUserId != 0)
            {
                _currentUserId = 0;
                _currentLogin = "";
                _currentRole = "";
                ClearData();
                UpdateAuthUI();
                return;
            }

            var login = new LoginWindow { Owner = this };
            login.OnSuccess = (uid, loginName, role, theme, lang) =>
            {
                _currentUserId = uid;
                _currentLogin = loginName;
                _currentRole = role;
                _theme = theme;
                _lang = lang;
                ApplyTheme(_theme);
                SetLanguage(_lang);
                UpdateAuthUI();
                LoadAll();
            };
            login.ShowDialog();
        }

        private void ClearData()
        {
            dgTransactions.ItemsSource = null;
            dgBudgets.ItemsSource = null;
            dgExpensesByCategory.ItemsSource = null;
            dgBalances.ItemsSource = null;
            dgUsers.ItemsSource = null;
            cbAccount.ItemsSource = null;
            cbCategory.ItemsSource = null;
            cbBudgetCategory.ItemsSource = null;
            cbDeleteCategory.ItemsSource = null;
            tbTotalBalance.Text = "0 ₽";
            tbMonthIncome.Text = "0 ₽";
            tbMonthExpense.Text = "0 ₽";
            tbOpsCount.Text = "0";
        }

        private void LoadAll()
        {
            LoadAccounts();
            LoadBudgetCategories();
            LoadDeleteCategories();
            LoadTransactions();
            LoadReports();
            LoadKpi();
            if (IsAdminLike()) LoadUsers();
        }

        private void ApplyTheme(string theme)
        {
            bool dark = theme != "Light";
            Resources["BgColor"] = new SolidColorBrush(Color.FromRgb((byte)(dark ? 0x0F : 0xF1), (byte)(dark ? 0x17 : 0xF5), (byte)(dark ? 0x2A : 0xF9)));
            Resources["PanelColor"] = new SolidColorBrush(Color.FromRgb((byte)(dark ? 0x1E : 0xFF), (byte)(dark ? 0x29 : 0xFF), (byte)(dark ? 0x3B : 0xFF)));
            Resources["TextColor"] = new SolidColorBrush(Color.FromRgb((byte)(dark ? 0xE2 : 0x0F), (byte)(dark ? 0xE8 : 0x17), (byte)(dark ? 0xF0 : 0x2A)));
            Resources["MutedColor"] = new SolidColorBrush(Color.FromRgb((byte)(dark ? 0x94 : 0x47), (byte)(dark ? 0xA3 : 0x55), (byte)(dark ? 0xB8 : 0x69)));
        }

        private void BtnOpenSettings_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            var s = new SettingsWindow(_currentUserId, _theme, _lang) { Owner = this };
            s.ShowDialog();

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT Theme, Language FROM Users WHERE UserId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            _theme = r.GetString(0);
                            _lang = r.GetString(1);
                            ApplyTheme(_theme);
                            SetLanguage(_lang);
                            UpdateAuthUI();
                        }
                    }
                }
            }
        }

        private void CbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded && _currentUserId != 0) LoadCategories();
        }

        private void LoadAccounts()
        {
            var accounts = new List<AccountItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand("SELECT AccountId, Name FROM Accounts WHERE UserId=@u", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            accounts.Add(new AccountItem { Id = r.GetInt32(0), Name = r.GetString(1) });
                    }
                }

                if (accounts.Count == 0)
                {
                    using (var ins1 = new SqlCommand("INSERT INTO Accounts (UserId, Name, Balance) VALUES (@u, N'Наличные', 0)", conn))
                    {
                        ins1.Parameters.AddWithValue("@u", _currentUserId);
                        ins1.ExecuteNonQuery();
                    }
                    using (var ins2 = new SqlCommand("INSERT INTO Accounts (UserId, Name, Balance) VALUES (@u, N'Карта', 0)", conn))
                    {
                        ins2.Parameters.AddWithValue("@u", _currentUserId);
                        ins2.ExecuteNonQuery();
                    }

                    using (var get = new SqlCommand("SELECT AccountId, Name FROM Accounts WHERE UserId=@u ORDER BY AccountId", conn))
                    {
                        get.Parameters.AddWithValue("@u", _currentUserId);
                        using (var gr = get.ExecuteReader())
                        {
                            while (gr.Read())
                                accounts.Add(new AccountItem { Id = gr.GetInt32(0), Name = gr.GetString(1) });
                        }
                    }
                }
            }

            cbAccount.ItemsSource = accounts;
            cbAccount.DisplayMemberPath = "Name";
            cbAccount.SelectedValuePath = "Id";
            cbAccount.SelectedIndex = 0;
            LoadCategories();
        }

        private void LoadCategories()
        {
            if (cbType.SelectedItem == null) return;
            var type = ((ComboBoxItem)cbType.SelectedItem).Content.ToString();
            var list = new List<CategoryItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT CategoryId, Name FROM Categories WHERE UserId=@u AND Type=@t", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    cmd.Parameters.AddWithValue("@t", type);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read()) list.Add(new CategoryItem { Id = r.GetInt32(0), Name = r.GetString(1) });
                    }
                }
            }
            cbCategory.ItemsSource = list;
            cbCategory.DisplayMemberPath = "Name";
            cbCategory.SelectedValuePath = "Id";
            cbCategory.SelectedIndex = 0;
        }

        private void LoadBudgetCategories()
        {
            var list = new List<CategoryItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT CategoryId, Name FROM Categories WHERE UserId=@u AND Type='Expense'", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read()) list.Add(new CategoryItem { Id = r.GetInt32(0), Name = r.GetString(1) });
                    }
                }
            }
            cbBudgetCategory.ItemsSource = list;
            cbBudgetCategory.DisplayMemberPath = "Name";
            cbBudgetCategory.SelectedValuePath = "Id";
            cbBudgetCategory.SelectedIndex = 0;
        }

        private void LoadDeleteCategories()
        {
            var list = new List<CategoryItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT CategoryId, Name FROM Categories WHERE UserId=@u", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read()) list.Add(new CategoryItem { Id = r.GetInt32(0), Name = r.GetString(1) });
                    }
                }
            }
            cbDeleteCategory.ItemsSource = list;
            cbDeleteCategory.DisplayMemberPath = "Name";
            cbDeleteCategory.SelectedValuePath = "Id";
            cbDeleteCategory.SelectedIndex = 0;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            try
            {
                if (cbAccount.SelectedValue == null || cbCategory.SelectedValue == null) return;
                if (!decimal.TryParse(txtAmount.Text, out var amount) || amount <= 0) return;

                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (var insert = new SqlCommand(
                        "INSERT INTO Transactions (UserId, AccountId, CategoryId, Amount, Date, Description) " +
                        "VALUES (@u, @a, @c, @amt, GETDATE(), @d)", conn))
                    {
                        insert.Parameters.AddWithValue("@u", _currentUserId);
                        insert.Parameters.AddWithValue("@a", (int)cbAccount.SelectedValue);
                        insert.Parameters.AddWithValue("@c", (int)cbCategory.SelectedValue);
                        insert.Parameters.AddWithValue("@amt", amount);
                        insert.Parameters.AddWithValue("@d",
                            string.IsNullOrWhiteSpace(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text);
                        insert.ExecuteNonQuery();
                    }

                    var type = ((ComboBoxItem)cbType.SelectedItem).Content.ToString();
                    using (var upd = new SqlCommand("UPDATE Accounts SET Balance = Balance + @delta WHERE AccountId=@a AND UserId=@u", conn))
                    {
                        upd.Parameters.AddWithValue("@delta", type == "Income" ? amount : -amount);
                        upd.Parameters.AddWithValue("@a", (int)cbAccount.SelectedValue);
                        upd.Parameters.AddWithValue("@u", _currentUserId);
                        upd.ExecuteNonQuery();
                    }
                }

                lblAddStatus.Text = _lang == "en" ? "Operation added!" : "Операция добавлена!";
                txtAmount.Clear();
                txtDescription.Clear();
                LoadTransactions();
                LoadReports();
                LoadKpi();
            }
            catch (Exception ex) { lblAddStatus.Text = "Ошибка: " + ex.Message; }
        }
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            LoadTransactions();
            LoadReports();
            LoadKpi();
        }

        private void BtnDeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            if (!(dgTransactions.SelectedItem is TransactionItem)) return;
            var item = (TransactionItem)dgTransactions.SelectedItem;

            if (MessageBox.Show(_lang == "en" ? "Delete selected transaction?" : "Удалить выбранную операцию?",
                    _lang == "en" ? "Confirmation" : "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            try
            {
                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();

                    int accId = 0;
                    decimal amount = 0;
                    string type = "";

                    using (var get = new SqlCommand(
                        "SELECT AccountId, Amount, c.Type FROM Transactions t JOIN Categories c ON t.CategoryId=c.CategoryId WHERE TransactionId=@id AND t.UserId=@u", conn))
                    {
                        get.Parameters.AddWithValue("@id", item.TransactionId);
                        get.Parameters.AddWithValue("@u", _currentUserId);
                        using (var r = get.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                accId = r.GetInt32(0);
                                amount = r.GetDecimal(1);
                                type = r.GetString(2);
                            }
                            else
                            {
                                MessageBox.Show(_lang == "en" ? "Transaction not found." : "Операция не найдена.");
                                return;
                            }
                        }
                    }

                    using (var del = new SqlCommand("DELETE FROM Transactions WHERE TransactionId=@id AND UserId=@u", conn))
                    {
                        del.Parameters.AddWithValue("@id", item.TransactionId);
                        del.Parameters.AddWithValue("@u", _currentUserId);
                        del.ExecuteNonQuery();
                    }

                    using (var upd = new SqlCommand("UPDATE Accounts SET Balance = Balance - @delta WHERE AccountId=@a AND UserId=@u", conn))
                    {
                        upd.Parameters.AddWithValue("@delta", type == "Income" ? amount : -amount);
                        upd.Parameters.AddWithValue("@a", accId);
                        upd.Parameters.AddWithValue("@u", _currentUserId);
                        upd.ExecuteNonQuery();
                    }
                }

                LoadTransactions();
                LoadReports();
                LoadKpi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnEditSelected_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            if (!(dgTransactions.SelectedItem is TransactionItem)) return;
            var item = (TransactionItem)dgTransactions.SelectedItem;

            var dialog = new Window
            {
                Title = _lang == "en" ? "Edit transaction" : "Редактировать операцию",
                Width = 420,
                Height = 480,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = (Brush)new BrushConverter().ConvertFrom("#0F172A"),
                Foreground = (Brush)new BrushConverter().ConvertFrom("#E2E8F0")
            };

            var sp = new StackPanel { Margin = new Thickness(15) };

            sp.Children.Add(new TextBlock { Text = _lang == "en" ? "Amount:" : "Сумма:" });
            var txtAmt = new TextBox { Text = item.Amount.ToString("F2"), Margin = new Thickness(0, 4, 0, 10) };
            sp.Children.Add(txtAmt);

            sp.Children.Add(new TextBlock { Text = _lang == "en" ? "Description:" : "Описание:" });
            var txtDesc = new TextBox { Text = item.Description, Margin = new Thickness(0, 4, 0, 10) };
            sp.Children.Add(txtDesc);

            sp.Children.Add(new TextBlock { Text = _lang == "en" ? "Date (dd.MM.yyyy):" : "Дата (dd.MM.yyyy):" });
            var txtDate = new TextBox { Text = item.Date.ToString("dd.MM.yyyy"), Margin = new Thickness(0, 4, 0, 10) };
            sp.Children.Add(txtDate);

            sp.Children.Add(new TextBlock { Text = _lang == "en" ? "Account:" : "Счёт:" });
            var cbAcc = new ComboBox { Margin = new Thickness(0, 4, 0, 10) };
            var accounts = new List<AccountItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT AccountId, Name FROM Accounts WHERE UserId=@u", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) accounts.Add(new AccountItem { Id = r.GetInt32(0), Name = r.GetString(1) });
                }
            }
            cbAcc.ItemsSource = accounts;
            cbAcc.DisplayMemberPath = "Name";
            cbAcc.SelectedValuePath = "Id";
            AccountItem currentAcc = null;
            foreach (var a in accounts) if (a.Name == item.Account) currentAcc = a;
            cbAcc.SelectedValue = currentAcc != null ? currentAcc.Id : (accounts.Count > 0 ? accounts[0].Id : 0);
            sp.Children.Add(cbAcc);

            sp.Children.Add(new TextBlock { Text = _lang == "en" ? "Category:" : "Категория:" });
            var cbCat = new ComboBox { Margin = new Thickness(0, 4, 0, 15) };
            var categories = new List<CategoryItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT CategoryId, Name FROM Categories WHERE UserId=@u", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) categories.Add(new CategoryItem { Id = r.GetInt32(0), Name = r.GetString(1) });
                }
            }
            cbCat.ItemsSource = categories;
            cbCat.DisplayMemberPath = "Name";
            cbCat.SelectedValuePath = "Id";
            CategoryItem currentCat = null;
            foreach (var c in categories) if (c.Name == item.Category) currentCat = c;
            cbCat.SelectedValue = currentCat != null ? currentCat.Id : (categories.Count > 0 ? categories[0].Id : 0);
            sp.Children.Add(cbCat);

            var btnOk = new Button { Content = _lang == "en" ? "Save" : "Сохранить", Height = 36, Margin = new Thickness(0, 5, 0, 0) };
            btnOk.Click += (s, ev) =>
            {
                try
                {
                    if (!decimal.TryParse(txtAmt.Text, out var newAmount) || newAmount <= 0)
                    {
                        MessageBox.Show(_lang == "en" ? "Invalid amount." : "Некорректная сумма.");
                        return;
                    }
                    if (!DateTime.TryParseExact(txtDate.Text, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out var newDate))
                    {
                        MessageBox.Show(_lang == "en" ? "Invalid date." : "Некорректная дата.");
                        return;
                    }
                    if (cbAcc.SelectedValue == null || cbCat.SelectedValue == null)
                    {
                        MessageBox.Show(_lang == "en" ? "Select account and category." : "Выберите счёт и категорию.");
                        return;
                    }

                    int newAccId = (int)cbAcc.SelectedValue;
                    int newCatId = (int)cbCat.SelectedValue;

                    using (var conn = new SqlConnection(_connStr))
                    {
                        conn.Open();

                        int oldAccId = 0;
                        decimal oldAmt = 0;
                        string oldType = "";

                        using (var cmd = new SqlCommand(
                            "SELECT AccountId, Amount, (SELECT Type FROM Categories WHERE CategoryId = t.CategoryId) " +
                            "FROM Transactions t WHERE TransactionId=@id AND UserId=@u", conn))
                        {
                            cmd.Parameters.AddWithValue("@id", item.TransactionId);
                            cmd.Parameters.AddWithValue("@u", _currentUserId);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    oldAccId = r.GetInt32(0);
                                    oldAmt = r.GetDecimal(1);
                                    oldType = r.GetString(2);
                                }
                            }
                        }

                        string newType = "";
                        using (var cmd = new SqlCommand("SELECT Type FROM Categories WHERE CategoryId=@c", conn))
                        {
                            cmd.Parameters.AddWithValue("@c", newCatId);
                            newType = (string)cmd.ExecuteScalar();
                        }

                        using (var cmd = new SqlCommand(
                            "UPDATE Transactions SET AccountId=@a, CategoryId=@c, Amount=@amt, Date=@d, Description=@desc " +
                            "WHERE TransactionId=@id AND UserId=@u", conn))
                        {
                            cmd.Parameters.AddWithValue("@a", newAccId);
                            cmd.Parameters.AddWithValue("@c", newCatId);
                            cmd.Parameters.AddWithValue("@amt", newAmount);
                            cmd.Parameters.AddWithValue("@d", newDate);
                            cmd.Parameters.AddWithValue("@desc",
                                string.IsNullOrWhiteSpace(txtDesc.Text) ? (object)DBNull.Value : txtDesc.Text);
                            cmd.Parameters.AddWithValue("@id", item.TransactionId);
                            cmd.Parameters.AddWithValue("@u", _currentUserId);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new SqlCommand("UPDATE Accounts SET Balance = Balance - @delta WHERE AccountId=@a AND UserId=@u", conn))
                        {
                            cmd.Parameters.AddWithValue("@delta", oldType == "Income" ? oldAmt : -oldAmt);
                            cmd.Parameters.AddWithValue("@a", oldAccId);
                            cmd.Parameters.AddWithValue("@u", _currentUserId);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new SqlCommand("UPDATE Accounts SET Balance = Balance + @delta WHERE AccountId=@a AND UserId=@u", conn))
                        {
                            cmd.Parameters.AddWithValue("@delta", newType == "Income" ? newAmount : -newAmount);
                            cmd.Parameters.AddWithValue("@a", newAccId);
                            cmd.Parameters.AddWithValue("@u", _currentUserId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    dialog.Close();
                    LoadTransactions();
                    LoadReports();
                    LoadKpi();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };
            sp.Children.Add(btnOk);

            dialog.Content = sp;
            dialog.ShowDialog();
        }

        private void BtnAddCategory_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            var name = txtNewCategory.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) return;
            try
            {
                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (var check = new SqlCommand("SELECT COUNT(*) FROM Categories WHERE UserId=@u AND Name=@n", conn))
                    {
                        check.Parameters.AddWithValue("@u", _currentUserId);
                        check.Parameters.AddWithValue("@n", name);
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            lblCategoryStatus.Text = _lang == "en" ? "Category already exists." : "Такая категория уже есть.";
                            return;
                        }
                    }

                    var type = ((ComboBoxItem)cbType.SelectedItem).Content.ToString();
                    using (var insert = new SqlCommand("INSERT INTO Categories (UserId, Name, Type) VALUES (@u, @n, @t)", conn))
                    {
                        insert.Parameters.AddWithValue("@u", _currentUserId);
                        insert.Parameters.AddWithValue("@n", name);
                        insert.Parameters.AddWithValue("@t", type);
                        insert.ExecuteNonQuery();
                    }
                }
                lblCategoryStatus.Text = _lang == "en" ? "Category added!" : "Категория добавлена!";
                txtNewCategory.Clear();
                LoadCategories();
                LoadBudgetCategories();
                LoadDeleteCategories();
            }
            catch (Exception ex) { lblCategoryStatus.Text = "Ошибка: " + ex.Message; }
        }

        private void BtnDeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            if (cbDeleteCategory.SelectedValue == null) return;
            int catId = (int)cbDeleteCategory.SelectedValue;
            try
            {
                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (var check = new SqlCommand("SELECT COUNT(*) FROM Transactions WHERE CategoryId=@c AND UserId=@u", conn))
                    {
                        check.Parameters.AddWithValue("@c", catId);
                        check.Parameters.AddWithValue("@u", _currentUserId);
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            lblDeleteCategoryStatus.Text = _lang == "en" ? "Cannot delete: there are transactions." : "Нельзя удалить: есть операции.";
                            return;
                        }
                    }

                    using (var delB = new SqlCommand("DELETE FROM Budgets WHERE CategoryId=@c AND UserId=@u", conn))
                    {
                        delB.Parameters.AddWithValue("@c", catId);
                        delB.Parameters.AddWithValue("@u", _currentUserId);
                        delB.ExecuteNonQuery();
                    }

                    using (var del = new SqlCommand("DELETE FROM Categories WHERE CategoryId=@c AND UserId=@u", conn))
                    {
                        del.Parameters.AddWithValue("@c", catId);
                        del.Parameters.AddWithValue("@u", _currentUserId);
                        del.ExecuteNonQuery();
                    }
                }

                lblDeleteCategoryStatus.Text = _lang == "en" ? "Category deleted." : "Категория удалена.";
                LoadCategories();
                LoadBudgetCategories();
                LoadDeleteCategories();
                BtnCheckBudgets_Click(null, null);
            }
            catch (Exception ex) { lblDeleteCategoryStatus.Text = "Ошибка: " + ex.Message; }
        }

        private void LoadTransactions()
        {
            var list = new List<TransactionItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var sql = @"SELECT t.TransactionId, a.Name, c.Name, c.Type, t.Amount, t.Date, t.Description
                            FROM Transactions t
                            JOIN Accounts a ON t.AccountId = a.AccountId
                            JOIN Categories c ON t.CategoryId = c.CategoryId
                            WHERE t.UserId=@u
                            ORDER BY t.Date DESC, t.TransactionId DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new TransactionItem
                            {
                                TransactionId = r.GetInt32(0),
                                Account = r.GetString(1),
                                Category = r.GetString(2),
                                Type = r.GetString(3),
                                Amount = r.GetDecimal(4),
                                Date = r.GetDateTime(5),
                                Description = r.IsDBNull(6) ? "" : r.GetString(6)
                            });
                        }
                    }
                }
            }
            dgTransactions.ItemsSource = list;
        }

        private void LoadReports()
        {
            var expenses = new List<ExpenseItem>();
            var balances = new List<BalanceItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    @"SELECT c.Name, SUM(t.Amount)
                      FROM Transactions t JOIN Categories c ON t.CategoryId = c.CategoryId
                      WHERE c.Type = 'Expense' AND t.UserId=@u GROUP BY c.Name ORDER BY SUM(t.Amount) DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read()) expenses.Add(new ExpenseItem { Category = r.GetString(0), Total = r.GetDecimal(1) });
                    }
                }

                using (var cmd = new SqlCommand("SELECT Name, Balance FROM Accounts WHERE UserId=@u ORDER BY Balance DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read()) balances.Add(new BalanceItem { Name = r.GetString(0), Balance = r.GetDecimal(1) });
                    }
                }
            }
            dgExpensesByCategory.ItemsSource = expenses;
            dgBalances.ItemsSource = balances;
        }

        private void BtnCheckBudgets_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            var budgets = new List<BudgetItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var sql = @"SELECT c.Name, b.MonthlyLimit, ISNULL(SUM(t.Amount), 0)
                            FROM Budgets b
                            JOIN Categories c ON b.CategoryId = c.CategoryId
                            LEFT JOIN Transactions t ON t.CategoryId = b.CategoryId
                                AND MONTH(t.Date) = MONTH(GETDATE()) AND YEAR(t.Date) = YEAR(GETDATE())
                            WHERE b.UserId=@u
                            GROUP BY c.Name, b.MonthlyLimit";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var limit = r.GetDecimal(1);
                            var spent = r.GetDecimal(2);
                            var remaining = limit - spent;
                            budgets.Add(new BudgetItem
                            {
                                Category = r.GetString(0),
                                Limit = limit,
                                Spent = spent,
                                Remaining = remaining < 0 ? 0 : remaining,
                                Status = spent > limit
                                    ? (_lang == "en" ? "⚠ EXCEEDED" : "⚠ ПРЕВЫШЕН")
                                    : (_lang == "en" ? "OK" : "В норме")
                            });
                        }
                    }
                }
            }
            dgBudgets.ItemsSource = budgets;
        }

        private void BtnSaveBudget_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            if (cbBudgetCategory.SelectedValue == null) return;
            if (!decimal.TryParse(txtBudgetLimit.Text, out var limit) || limit <= 0) return;

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var sql = @"
                    IF EXISTS (SELECT 1 FROM Budgets 
                               WHERE UserId=@u AND CategoryId=@c AND Month=MONTH(GETDATE()) AND Year=YEAR(GETDATE()))
                        UPDATE Budgets SET MonthlyLimit=@limit
                        WHERE UserId=@u AND CategoryId=@c AND Month=MONTH(GETDATE()) AND Year=YEAR(GETDATE())
                    ELSE
                        INSERT INTO Budgets (UserId, CategoryId, MonthlyLimit, Month, Year)
                        VALUES (@u, @c, @limit, MONTH(GETDATE()), YEAR(GETDATE()))";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    cmd.Parameters.AddWithValue("@c", (int)cbBudgetCategory.SelectedValue);
                    cmd.Parameters.AddWithValue("@limit", limit);
                    cmd.ExecuteNonQuery();
                }
            }

            txtBudgetLimit.Clear();
            BtnCheckBudgets_Click(null, null);
        }

        private void BtnDeleteBudget_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            if (!(dgBudgets.SelectedItem is BudgetItem)) return;
            var item = (BudgetItem)dgBudgets.SelectedItem;

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var sql = @"DELETE FROM Budgets 
                            WHERE UserId=@u AND CategoryId = (SELECT CategoryId FROM Categories WHERE Name=@name AND UserId=@u)
                              AND Month = MONTH(GETDATE()) AND Year = YEAR(GETDATE())";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", _currentUserId);
                    cmd.Parameters.AddWithValue("@name", item.Category);
                    cmd.ExecuteNonQuery();
                }
            }
            BtnCheckBudgets_Click(null, null);
        }

        private void LoadKpi()
        {
            try
            {
                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();

                    using (var cmd = new SqlCommand("SELECT ISNULL(SUM(Balance),0) FROM Accounts WHERE UserId=@u", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", _currentUserId);
                        tbTotalBalance.Text = ((decimal)cmd.ExecuteScalar()).ToString("F2") + " ₽";
                    }

                    var sql = @"SELECT
                        ISNULL(SUM(CASE WHEN c.Type='Income' THEN t.Amount END),0),
                        ISNULL(SUM(CASE WHEN c.Type='Expense' THEN t.Amount END),0)
                        FROM Transactions t
                        JOIN Categories c ON t.CategoryId = c.CategoryId
                        WHERE t.UserId=@u AND MONTH(t.Date)=MONTH(GETDATE()) AND YEAR(t.Date)=YEAR(GETDATE())";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", _currentUserId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                tbMonthIncome.Text = r.GetDecimal(0).ToString("F2") + " ₽";
                                tbMonthExpense.Text = r.GetDecimal(1).ToString("F2") + " ₽";
                            }
                        }
                    }

                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Transactions WHERE UserId=@u", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", _currentUserId);
                        tbOpsCount.Text = cmd.ExecuteScalar().ToString();
                    }
                }
            }
            catch { }
        }

        private void LoadUsers()
        {
            var list = new List<UserItem>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT UserId, Username, Role, IsBlocked FROM Users ORDER BY UserId", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new UserItem
                        {
                            UserId = r.GetInt32(0),
                            Username = r.GetString(1),
                            Role = r.GetString(2),
                            IsBlocked = r.GetBoolean(3)
                        });
                    }
                }
            }
            dgUsers.ItemsSource = list;
        }

        private void BtnToggleBlock_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            if (!IsAdminLike()) return;
            if (!(dgUsers.SelectedItem is UserItem)) return;
            var u = (UserItem)dgUsers.SelectedItem;

            if (u.UserId == _currentUserId) return;
            if (_currentRole == "Admin" && u.Role == "SuperAdmin") return;

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE Users SET IsBlocked = CASE WHEN IsBlocked=1 THEN 0 ELSE 1 END WHERE UserId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", u.UserId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadUsers();
        }

        private void BtnToggleAdmin_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            if (!IsSuperAdmin())
            {
                MessageBox.Show(_lang == "en" ? "Only SuperAdmin can change roles." : "Только главный администратор может менять роли.");
                return;
            }

            if (!(dgUsers.SelectedItem is UserItem)) return;
            var u = (UserItem)dgUsers.SelectedItem;

            if (u.UserId == _currentUserId) return;
            if (u.Role == "SuperAdmin") return;

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "UPDATE Users SET Role = CASE WHEN Role='Admin' THEN 'User' ELSE 'Admin' END WHERE UserId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", u.UserId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadUsers();
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAuthorized()) return;
            if (!IsAdminLike()) return;
            if (!(dgUsers.SelectedItem is UserItem)) return;
            var u = (UserItem)dgUsers.SelectedItem;

            if (u.UserId == _currentUserId) return;
            if (u.Role == "SuperAdmin") return;
            if (_currentRole == "Admin" && u.Role == "Admin") return;

            if (MessageBox.Show(
                (_lang == "en" ? "Delete user " : "Удалить пользователя ") + u.Username + "?",
                _lang == "en" ? "Confirmation" : "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Users WHERE UserId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", u.UserId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadUsers();
        }
    }

    public class AccountItem { public int Id { get; set; } public string Name { get; set; } public override string ToString() { return Name; } }
    public class CategoryItem { public int Id { get; set; } public string Name { get; set; } public override string ToString() { return Name; } }
    public class TransactionItem
    {
        public int TransactionId { get; set; }
        public string Account { get; set; }
        public string Category { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
    public class ExpenseItem { public string Category { get; set; } public decimal Total { get; set; } }
    public class BalanceItem { public string Name { get; set; } public decimal Balance { get; set; } }
    public class BudgetItem { public string Category { get; set; } public decimal Limit { get; set; } public decimal Spent { get; set; } public decimal Remaining { get; set; } public string Status { get; set; } }
    public class UserItem { public int UserId { get; set; } public string Username { get; set; } public string Role { get; set; } public bool IsBlocked { get; set; } }
}