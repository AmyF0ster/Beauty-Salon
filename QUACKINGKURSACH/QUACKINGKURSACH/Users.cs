using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUACKINGKURSACH
{
    internal class Users:Authorization
    {
        public List<Authorization> users = new List<Authorization>();
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;";
        public void Activate(string log, string pass, Form form1)
        {
            GetUser();
            int wrong = 0;
            foreach (Authorization user in users)
            {
                if (user.Login == log && user.Password == pass)
                {
                    if (user.Role == "admin")
                    {
                        AdminFormMain adminForm = new AdminFormMain();
                        adminForm.Show();
                        form1.Hide();

                    }
                    else
                    {
                        if (user.Role == "staff")
                        {
                            StaffForm sf = new StaffForm();
                            sf.Show();
                            form1.Hide();
                        }
                        else
                        {
                            if (user.Role == "user")
                            {
                                ClientForm uf = new ClientForm();
                                uf.Show();
                                form1.Hide();

                            }

                        }
                    }
                }
                else { wrong++; }
            }
            if (wrong == users.Count)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public List<Authorization> GetUser()
        {
            users.Clear();
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                connection.Open();
                string tmp = "SELECT * FROM Юзеры";
                OleDbCommand command = new OleDbCommand(tmp, connection);

                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new Authorization
                        {
                            Login = reader["Логин"].ToString(),
                            Password = reader["Пароль"].ToString(),
                            Role = reader["Роль"].ToString()
                        });
                    }
                }
            }
            return users;

        }

        public void Select(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3)
        {
            int k = table.CurrentRow.Index;
            if (k >= 0)
            {
                tb1.Text = table.Rows[k].Cells[0].Value.ToString();
                tb2.Text = table.Rows[k].Cells[1].Value.ToString();
                tb3.Text = table.Rows[k].Cells[2].Value.ToString();
            }
        }

        public void AddUser(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3)
        {
            GetUser();
            if (string.IsNullOrEmpty(tb1.Text) || string.IsNullOrEmpty(tb3.Text))
            { MessageBox.Show("Поля нужно заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (tb3.Text != "admin" && tb3.Text != "user" && tb3.Text != "staff")
            {
                MessageBox.Show("Такой роли нет", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
            }
            Authorization app = new Authorization {
                Login = tb1.Text,
                Password = tb2.Text,
                Role = tb3.Text
            };
            
            int tmp = 0;
            for (int i = 0; i < users.Count; i++)
            {
                if (tb1.Text == users[i].Login)
                { tmp++; }
            }
            if (tmp > 0)
            { MessageBox.Show("Такой пользователь уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();


                string query = @"INSERT INTO [Юзеры] 
                            ([Логин], [Пароль], 
                             [Роль])
                            VALUES (?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@p1", app.Login);
                    cmd.Parameters.AddWithValue("@p2", app.Password);
                    cmd.Parameters.AddWithValue("@p3", app.Role);

                    cmd.ExecuteNonQuery();
                }

            }
            table.Rows.Clear();
            GetUser();
            UserTable(table, users);
        }

        public void DeleteUser(DataGridView tabl1)
        {
            GetUser();
            int count = 0;
                for (int i = 0; i < users.Count; i++)
                {
                    if (users[i].Role == "admin")
                    {
                        count++;
                    }
                }
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                   if (tabl1.CurrentRow == null) 
                   {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                   }
                    int k = tabl1.CurrentRow.Index;
                    if (count == 1 && users[k].Role == "admin")
                    {
                        MessageBox.Show("Должен быть хотя бы 1 админ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        if (k >= 0 && k < tabl1.RowCount)
                        {
                            string loginToDelete = users[k].Login;
                            Delete(loginToDelete);
                            users.RemoveAt(k);
                            tabl1.Rows.RemoveAt(k);
                            
                            MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    tabl1.Rows.Clear();
                    GetUser();
                    UserTable(tabl1, users);
                }
        }

        public void Delete(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Строка не выбрана, выберите строку для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                
                
                    connection.Open();

                   
                    string query = "DELETE FROM Юзеры WHERE [Логин] = ?";

                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("?", login); 

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("Запись с таким логином не найдена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                
            }
        }

        public void UserTable(DataGridView table, List<Authorization> list)
        {
            
            for (int i =0; i<list.Count; i++)
            {
                table.Rows.Add(list[i].Login, list[i].Password, list[i].Role);
            }
        }
        public void EditUser(DataGridView table, string newLogin, string newPassword, string newRole)
        {
            GetUser();
            int k = table.CurrentRow.Index;
            string oldLogin = users[k].Login;
            if (k >= 0 && k < table.RowCount)
            {
                if (string.IsNullOrWhiteSpace(newLogin) ||
                string.IsNullOrWhiteSpace(newRole))
                {
                    MessageBox.Show("Логин и роль не могут быть пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (newRole != "admin" && newRole != "user" && newRole != "staff")
                {
                    MessageBox.Show("Такой роли нет", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    int tmp = 0;
                    int admincount = 0;
                    for (int i = 0; i < users.Count; i++)
                    {
                        if (newLogin == users[i].Login)
                        { tmp++; }
                        if (users[i].Role=="admin")
                        { admincount++; }
                    }
                    if (tmp > 0)
                    { MessageBox.Show("Такой пользователь уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    else if (admincount ==1 && users[k].Role=="admin")
                    { MessageBox.Show("Должен быть минимум 1 админ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    else { EditUsersInDB(oldLogin, newLogin, newPassword, newRole); }

                }
            }
            else { MessageBox.Show("Выберите строку для изменения", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            table.Rows.Clear();
            GetUser();
            UserTable(table, users);
        }
        public void EditUsersInDB (string oldLogin, string newLogin, string newPassword, string newRole)
        {
            
              using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
              {
                            connection.Open();

                            string checkQuery = "SELECT COUNT(*) FROM [Юзеры] WHERE [Логин] = ?";
                            using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, connection))
                            {
                                checkCmd.Parameters.Add("", OleDbType.VarWChar).Value = oldLogin;
                                int count = (int)checkCmd.ExecuteScalar();

                                if (count == 0)
                                {
                                    MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    string updateQuery = @"UPDATE [Юзеры] 
                                    SET [Логин] = ?, 
                                     [Пароль] = ?, 
                                     [Роль] = ? 
                                     WHERE [Логин] = ?";

                                    using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, connection))
                                    {
                                        updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newLogin;
                                        updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newPassword;
                                        updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newRole;
                                        updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = oldLogin;

                                        int rowsAffected = updateCmd.ExecuteNonQuery();

                                        if (rowsAffected == 0)
                                        {
                                            MessageBox.Show("Возникла ошибка, данные не обновлены", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                        else { MessageBox.Show("Запись успешно изменена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                                    }
                                }
                            }

              }
            
        }

        public List<Authorization> LoginSearch(TextBox tb1)
        {
            List<Authorization> c = new List<Authorization>();
            GetUser();
            for (int i =0; i<users.Count; i++)
            {
                if (users[i].Login == tb1.Text)
                { c.Add(users[i]); }
            }
            return c;
        }
        public List<Authorization> RoleSearch(TextBox tb1)
        {
            List<Authorization> c = new List<Authorization>();
            GetUser();
            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Role == tb1.Text)
                { c.Add(users[i]); }
            }
            return c;
        }
        public void Search(DataGridView table, TextBox tb1, TextBox tb2)
        {
            if (!string.IsNullOrEmpty(tb1.Text))
            {
                table.Rows.Clear();
                UserTable(table, LoginSearch(tb1)); }
            if (!string.IsNullOrEmpty(tb2.Text))
            {
                table.Rows.Clear();
                UserTable(table, RoleSearch(tb2));
            }
        }

        public void Document()
        {
            GetUser();
            string filePath = System.IO.Path.Combine(Application.StartupPath, "Список пользователей.txt");

            try
            {
                using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
                {
                    file.WriteLine("Список пользователей");
                    file.WriteLine(new string('=', 40));
                    file.WriteLine();

                    foreach (Authorization product in users)
                    {
                        file.WriteLine($"{product.Login.PadRight(15)}{product.Password.PadRight(15)}{product.Role.PadRight(8)}");

                    }
                }

                MessageBox.Show($"Текстовый файл создан: {filePath}", "Готово",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void SortByLogin(DataGridView table)
        {
            GetUser();
            users.Sort(Authorization.SortByLogin);
            UserTable(table, users);
        }
        public void SortByRole(DataGridView table)
        {
            GetUser();
            users.Sort(Authorization.SortByRole);
            UserTable(table, users);
        }
    
        public void Sort(DataGridView table, RadioButton rb1, RadioButton rb2)
        {
            table.Rows.Clear();
            if (rb1.Checked)
            { SortByLogin(table); }
            if (rb2.Checked)
            { SortByRole(table); }
        }









    }
}
