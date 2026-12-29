using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Data.SqlClient;

namespace FinanceTracker
{
    public partial class SettingsWindow : Window
    {
        private void BtnSaveQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (cbQuestion.SelectedItem == null)
            {
                lblQuestionStatus.Foreground = Brushes.IndianRed;
                lblQuestionStatus.Text = "Выберите вопрос.";
                return;
            }

            var answer = txtAnswer.Text.Trim();
            if (string.IsNullOrWhiteSpace(answer))
            {
                lblQuestionStatus.Foreground = Brushes.IndianRed;
                lblQuestionStatus.Text = "Введите ответ.";
                return;
            }

            try
            {
                var question = ((ComboBoxItem)cbQuestion.SelectedItem).Content.ToString();
                var answerHash = Hash(answer.ToLowerInvariant());

                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "UPDATE Users SET SecurityQuestion=@q, SecurityAnswerHash=@a WHERE UserId=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@q", question);
                        cmd.Parameters.AddWithValue("@a", answerHash);
                        cmd.Parameters.AddWithValue("@id", _userId);
                        cmd.ExecuteNonQuery();
                    }
                }

                txtAnswer.Clear();
                lblQuestionStatus.Foreground = Brushes.LightGreen;
                lblQuestionStatus.Text = "Секретный вопрос сохранён!";
            }
            catch (Exception ex)
            {
                lblQuestionStatus.Foreground = Brushes.IndianRed;
                lblQuestionStatus.Text = "Ошибка: " + ex.Message;
            }
        }
        private readonly string _connStr =
            Environment.GetEnvironmentVariable("FINANCE_DB_CONNECTION")
            ?? "Server=localhost;Database=FinanceTrackerDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly int _userId;
        private bool _loaded;

        private bool _curVisible, _newVisible, _new2Visible;

        public SettingsWindow(int userId, string theme, string language)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT SecurityQuestion FROM Users WHERE UserId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _userId);
                    var q = cmd.ExecuteScalar();
                    if (q != null && q != DBNull.Value)
                    {
                        foreach (var item in cbQuestion.Items.OfType<ComboBoxItem>())
                            if ((string)item.Content == q.ToString()) cbQuestion.SelectedItem = item;
                    }
                }
            }
            InitializeComponent();
            _userId = userId;

            foreach (var item in cbTheme.Items.OfType<ComboBoxItem>())
                if ((string)item.Content == theme) cbTheme.SelectedItem = item;

            foreach (var item in cbLanguage.Items.OfType<ComboBoxItem>())
                if ((string)item.Content == language) cbLanguage.SelectedItem = item;

            _loaded = true;
        }

        private static string Hash(string s)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(s));
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }

        // Глазики
        private void BtnToggleCur_Click(object sender, RoutedEventArgs e)
        {
            _curVisible = !_curVisible;
            if (_curVisible)
            {
                txtCurrentPasswordVisible.Text = txtCurrentPassword.Password;
                txtCurrentPasswordVisible.Visibility = Visibility.Visible;
                txtCurrentPassword.Visibility = Visibility.Collapsed;
                BtnToggleCur.Content = "🙈";
            }
            else
            {
                txtCurrentPassword.Password = txtCurrentPasswordVisible.Text;
                txtCurrentPasswordVisible.Visibility = Visibility.Collapsed;
                txtCurrentPassword.Visibility = Visibility.Visible;
                BtnToggleCur.Content = "👁";
            }
        }
        private void TxtCurrentPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!_curVisible) txtCurrentPasswordVisible.Text = txtCurrentPassword.Password;
        }
        private void TxtCurrentPasswordVisible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_curVisible) txtCurrentPassword.Password = txtCurrentPasswordVisible.Text;
        }

        private void BtnToggleNew_Click(object sender, RoutedEventArgs e)
        {
            _newVisible = !_newVisible;
            if (_newVisible)
            {
                txtNewPasswordVisible.Text = txtNewPassword.Password;
                txtNewPasswordVisible.Visibility = Visibility.Visible;
                txtNewPassword.Visibility = Visibility.Collapsed;
                BtnToggleNew.Content = "🙈";
            }
            else
            {
                txtNewPassword.Password = txtNewPasswordVisible.Text;
                txtNewPasswordVisible.Visibility = Visibility.Collapsed;
                txtNewPassword.Visibility = Visibility.Visible;
                BtnToggleNew.Content = "👁";
            }
        }
        private void TxtNewPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!_newVisible) txtNewPasswordVisible.Text = txtNewPassword.Password;
        }
        private void TxtNewPasswordVisible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_newVisible) txtNewPassword.Password = txtNewPasswordVisible.Text;
        }

        private void BtnToggleNew2_Click(object sender, RoutedEventArgs e)
        {
            _new2Visible = !_new2Visible;
            if (_new2Visible)
            {
                txtNewPassword2Visible.Text = txtNewPassword2.Password;
                txtNewPassword2Visible.Visibility = Visibility.Visible;
                txtNewPassword2.Visibility = Visibility.Collapsed;
                BtnToggleNew2.Content = "🙈";
            }
            else
            {
                txtNewPassword2.Password = txtNewPassword2Visible.Text;
                txtNewPassword2Visible.Visibility = Visibility.Collapsed;
                txtNewPassword2.Visibility = Visibility.Visible;
                BtnToggleNew2.Content = "👁";
            }
        }
        private void TxtNewPassword2_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!_new2Visible) txtNewPassword2Visible.Text = txtNewPassword2.Password;
        }
        private void TxtNewPassword2Visible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_new2Visible) txtNewPassword2.Password = txtNewPassword2Visible.Text;
        }

        private string GetCurrentPassword() { return _curVisible ? txtCurrentPasswordVisible.Text : txtCurrentPassword.Password; }
        private string GetNewPassword() { return _newVisible ? txtNewPasswordVisible.Text : txtNewPassword.Password; }
        private string GetNewPassword2() { return _new2Visible ? txtNewPassword2Visible.Text : txtNewPassword2.Password; }

        private void CbTheme_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_loaded || cbTheme.SelectedItem == null) return;
            SaveSetting("Theme", (string)((ComboBoxItem)cbTheme.SelectedItem).Content);
        }

        private void CbLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_loaded || cbLanguage.SelectedItem == null) return;
            var lang = (string)((ComboBoxItem)cbLanguage.SelectedItem).Content;
            SaveSetting("Language", lang);
            Title = lang == "en" ? "Settings" : "Настройки";
        }

        private void SaveSetting(string field, string value)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE Users SET " + field + "=@v WHERE UserId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@v", value);
                    cmd.Parameters.AddWithValue("@id", _userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            var current = GetCurrentPassword();
            var newP1 = GetNewPassword();
            var newP2 = GetNewPassword2();

            if (string.IsNullOrWhiteSpace(current) || string.IsNullOrWhiteSpace(newP1))
            {
                lblPasswordStatus.Foreground = Brushes.IndianRed;
                lblPasswordStatus.Text = "Заполните все поля.";
                return;
            }
            if (newP1 != newP2)
            {
                lblPasswordStatus.Foreground = Brushes.IndianRed;
                lblPasswordStatus.Text = "Новые пароли не совпадают.";
                return;
            }

            try
            {
                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();

                    using (var check = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE UserId=@id AND PasswordHash=@h", conn))
                    {
                        check.Parameters.AddWithValue("@id", _userId);
                        check.Parameters.AddWithValue("@h", Hash(current));
                        if ((int)check.ExecuteScalar() == 0)
                        {
                            lblPasswordStatus.Foreground = Brushes.IndianRed;
                            lblPasswordStatus.Text = "Текущий пароль неверный.";
                            return;
                        }
                    }

                    using (var upd = new SqlCommand(
                        "UPDATE Users SET PasswordHash=@h WHERE UserId=@id", conn))
                    {
                        upd.Parameters.AddWithValue("@h", Hash(newP1));
                        upd.Parameters.AddWithValue("@id", _userId);
                        upd.ExecuteNonQuery();
                    }
                }

                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtNewPassword2.Clear();
                txtCurrentPasswordVisible.Clear();
                txtNewPasswordVisible.Clear();
                txtNewPassword2Visible.Clear();

                lblPasswordStatus.Foreground = Brushes.LightGreen;
                lblPasswordStatus.Text = "Пароль успешно изменён!";
            }
            catch (Exception ex)
            {
                lblPasswordStatus.Foreground = Brushes.IndianRed;
                lblPasswordStatus.Text = "Ошибка: " + ex.Message;
            }
        }

        private void BtnDeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить аккаунт и все данные?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            try
            {
                using (var conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("DELETE FROM Users WHERE UserId=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _userId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Аккаунт удалён.");
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}