using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Data.SqlClient;

namespace FinanceTracker
{
    public partial class LoginWindow : Window
    {
        private readonly string _connStr =
            Environment.GetEnvironmentVariable("FINANCE_DB_CONNECTION")
            ?? "Server=localhost;Database=FinanceTrackerDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public Action<int, string, string, string, string> OnSuccess;

        private bool _isRegisterMode = false;
        private bool _passVisible = false;
        private bool _pass2Visible = false;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private static string Hash(string s)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(s));
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }

        // ---------- Глазик 1 ----------
        private void BtnTogglePass_Click(object sender, RoutedEventArgs e)
        {
            _passVisible = !_passVisible;
            if (_passVisible)
            {
                txtPasswordVisible.Text = txtPassword.Password;
                txtPasswordVisible.Visibility = Visibility.Visible;
                txtPassword.Visibility = Visibility.Collapsed;
                BtnTogglePass.Content = "🙈";
            }
            else
            {
                txtPassword.Password = txtPasswordVisible.Text;
                txtPasswordVisible.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
                BtnTogglePass.Content = "👁";
            }
        }

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!_passVisible) txtPasswordVisible.Text = txtPassword.Password;
        }

        private void TxtPasswordVisible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_passVisible) txtPassword.Password = txtPasswordVisible.Text;
        }

        // ---------- Глазик 2 ----------
        private void BtnTogglePass2_Click(object sender, RoutedEventArgs e)
        {
            _pass2Visible = !_pass2Visible;
            if (_pass2Visible)
            {
                txtPassword2Visible.Text = txtPassword2.Password;
                txtPassword2Visible.Visibility = Visibility.Visible;
                txtPassword2.Visibility = Visibility.Collapsed;
                BtnTogglePass2.Content = "🙈";
            }
            else
            {
                txtPassword2.Password = txtPassword2Visible.Text;
                txtPassword2Visible.Visibility = Visibility.Collapsed;
                txtPassword2.Visibility = Visibility.Visible;
                BtnTogglePass2.Content = "👁";
            }
        }

        private void TxtPassword2_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!_pass2Visible) txtPassword2Visible.Text = txtPassword2.Password;
        }

        private void TxtPassword2Visible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_pass2Visible) txtPassword2.Password = txtPassword2Visible.Text;
        }

        // ---------- Переключение режимов ----------
        private void BtnSwitch_Click(object sender, RoutedEventArgs e)
        {
            _isRegisterMode = !_isRegisterMode;
            lblStatus.Text = "";

            if (_isRegisterMode)
            {
                lblHeader.Text = "Регистрация";
                BtnSubmit.Content = "Зарегистрироваться";
                BtnSwitch.Content = "У меня уже есть аккаунт";
                ConfirmPanel.Visibility = Visibility.Visible;
            }
            else
            {
                lblHeader.Text = "Вход в систему";
                BtnSubmit.Content = "Войти";
                BtnSwitch.Content = "Зарегистрироваться";
                ConfirmPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (_isRegisterMode) DoRegister();
            else DoLogin();
        }

        private string GetPassword()
        {
            return _passVisible ? txtPasswordVisible.Text : txtPassword.Password;
        }

        private string GetPassword2()
        {
            return _pass2Visible ? txtPassword2Visible.Text : txtPassword2.Password;
        }

        private void DoLogin()
        {
            var login = txtLogin.Text.Trim();
            var pass = GetPassword();
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
            {
                lblStatus.Foreground = Brushes.IndianRed;
                lblStatus.Text = "Введите логин и пароль.";
                return;
            }

            try
            {
                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT UserId, Role, IsBlocked, Theme, Language FROM Users WHERE Username=@u AND PasswordHash=@h", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", login);
                        cmd.Parameters.AddWithValue("@h", Hash(pass));
                        using (var r = cmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                lblStatus.Foreground = Brushes.IndianRed;
                                lblStatus.Text = "Неверный логин или пароль.";
                                return;
                            }
                            if (r.GetBoolean(2))
                            {
                                lblStatus.Foreground = Brushes.IndianRed;
                                lblStatus.Text = "Аккаунт заблокирован.";
                                return;
                            }

                            int uid = r.GetInt32(0);
                            string role = r.GetString(1);
                            string theme = r.GetString(3);
                            string lang = r.GetString(4);

                            if (OnSuccess != null) OnSuccess(uid, login, role, theme, lang);
                            Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Foreground = Brushes.IndianRed;
                lblStatus.Text = "Ошибка БД: " + ex.Message;
            }
        }

        private void DoRegister()
        {
            var login = txtLogin.Text.Trim();
            var p1 = GetPassword();
            var p2 = GetPassword2();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(p1))
            {
                lblStatus.Foreground = Brushes.IndianRed;
                lblStatus.Text = "Заполните логин и пароль.";
                return;
            }
            if (p1 != p2)
            {
                lblStatus.Foreground = Brushes.IndianRed;
                lblStatus.Text = "Пароли не совпадают.";
                return;
            }
            if (cbQuestion.SelectedItem == null)
            {
                lblStatus.Foreground = Brushes.IndianRed;
                lblStatus.Text = "Выберите секретный вопрос.";
                return;
            }
            var answer = txtAnswer.Text.Trim();
            if (string.IsNullOrWhiteSpace(answer))
            {
                lblStatus.Foreground = Brushes.IndianRed;
                lblStatus.Text = "Введите ответ на вопрос.";
                return;
            }

            try
            {
                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();

                    using (var check = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@u", conn))
                    {
                        check.Parameters.AddWithValue("@u", login);
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            lblStatus.Foreground = Brushes.IndianRed;
                            lblStatus.Text = "Такой логин уже есть.";
                            return;
                        }
                    }

                    string role = "User";
                    using (var cnt = new SqlCommand("SELECT COUNT(*) FROM Users", conn))
                    {
                        if ((int)cnt.ExecuteScalar() == 0) role = "SuperAdmin";
                    }

                    string question = ((ComboBoxItem)cbQuestion.SelectedItem).Content.ToString();
                    string answerHash = Hash(answer.ToLowerInvariant());

                    using (var insert = new SqlCommand(
                        "INSERT INTO Users (Username, PasswordHash, Role, SecurityQuestion, SecurityAnswerHash) " +
                        "VALUES (@u, @h, @r, @q, @a)", conn))
                    {
                        insert.Parameters.AddWithValue("@u", login);
                        insert.Parameters.AddWithValue("@h", Hash(p1));
                        insert.Parameters.AddWithValue("@r", role);
                        insert.Parameters.AddWithValue("@q", question);
                        insert.Parameters.AddWithValue("@a", answerHash);
                        insert.ExecuteNonQuery();
                    }

                    using (var get = new SqlCommand(
                        "SELECT UserId, Role, Theme, Language FROM Users WHERE Username=@u", conn))
                    {
                        get.Parameters.AddWithValue("@u", login);
                        using (var gr = get.ExecuteReader())
                        {
                            gr.Read();
                            int uid = gr.GetInt32(0);
                            string dbRole = gr.GetString(1);
                            string theme = gr.GetString(2);
                            string lang = gr.GetString(3);

                            if (OnSuccess != null) OnSuccess(uid, login, dbRole, theme, lang);
                            Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Foreground = Brushes.IndianRed;
                lblStatus.Text = "Ошибка БД: " + ex.Message;
            }
        }

        // ---------- Восстановление пароля ----------
        private void BtnForgot_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Window
            {
                Title = "Восстановление пароля",
                Width = 420,
                Height = 460,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = (Brush)new BrushConverter().ConvertFrom("#0F172A"),
                Foreground = (Brush)new BrushConverter().ConvertFrom("#E2E8F0")
            };

            var sp = new StackPanel { Margin = new Thickness(20) };

            sp.Children.Add(new TextBlock { Text = "Логин:" });
            var txtUser = new TextBox { Margin = new Thickness(0, 4, 0, 10) };
            sp.Children.Add(txtUser);

            sp.Children.Add(new TextBlock { Text = "Секретный вопрос:" });
            var lblQuestion = new TextBlock { Margin = new Thickness(0, 4, 0, 10), TextWrapping = TextWrapping.Wrap };
            sp.Children.Add(lblQuestion);

            sp.Children.Add(new TextBlock { Text = "Ответ:" });
            var txtAns = new TextBox { Margin = new Thickness(0, 4, 0, 10) };
            sp.Children.Add(txtAns);

            sp.Children.Add(new TextBlock { Text = "Новый пароль:" });
            var pwdNew = new PasswordBox { Margin = new Thickness(0, 4, 0, 10) };
            sp.Children.Add(pwdNew);

            sp.Children.Add(new TextBlock { Text = "Повторите новый пароль:" });
            var pwdNew2 = new PasswordBox { Margin = new Thickness(0, 4, 0, 14) };
            sp.Children.Add(pwdNew2);

            var btnFind = new Button { Content = "Найти вопрос", Height = 34, Margin = new Thickness(0, 0, 0, 8) };
            btnFind.Click += (s, ev) =>
            {
                var login = txtUser.Text.Trim();
                if (string.IsNullOrWhiteSpace(login))
                {
                    MessageBox.Show("Введите логин.");
                    return;
                }

                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT SecurityQuestion FROM Users WHERE Username=@u", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", login);
                        var q = cmd.ExecuteScalar();
                        if (q == null || q == DBNull.Value)
                        {
                            MessageBox.Show("У пользователя не задан секретный вопрос.");
                            return;
                        }
                        lblQuestion.Text = q.ToString();
                    }
                }
            };
            sp.Children.Add(btnFind);

            var btnReset = new Button { Content = "Сбросить пароль", Height = 36 };
            btnReset.Click += (s, ev) =>
            {
                var login = txtUser.Text.Trim();
                var answer = txtAns.Text.Trim().ToLowerInvariant();
                var p1 = pwdNew.Password;
                var p2 = pwdNew2.Password;

                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(answer) || string.IsNullOrWhiteSpace(p1))
                {
                    MessageBox.Show("Заполните все поля.");
                    return;
                }
                if (p1 != p2)
                {
                    MessageBox.Show("Пароли не совпадают.");
                    return;
                }

                try
                {
                    using (var conn = new SqlConnection(_connStr))
                    {
                        conn.Open();
                        using (var check = new SqlCommand(
                            "SELECT SecurityAnswerHash FROM Users WHERE Username=@u", conn))
                        {
                            check.Parameters.AddWithValue("@u", login);
                            var hash = check.ExecuteScalar();
                            if (hash == null || hash == DBNull.Value)
                            {
                                MessageBox.Show("Нет сохранённого ответа.");
                                return;
                            }
                            if (!string.Equals(hash.ToString(), Hash(answer), StringComparison.OrdinalIgnoreCase))
                            {
                                MessageBox.Show("Неверный ответ на вопрос.");
                                return;
                            }
                        }

                        using (var upd = new SqlCommand(
                            "UPDATE Users SET PasswordHash=@h WHERE Username=@u", conn))
                        {
                            upd.Parameters.AddWithValue("@h", Hash(p1));
                            upd.Parameters.AddWithValue("@u", login);
                            upd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Пароль успешно сброшен! Теперь войдите.");
                    dlg.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };
            sp.Children.Add(btnReset);

            dlg.Content = sp;
            dlg.ShowDialog();
        }
    }
}