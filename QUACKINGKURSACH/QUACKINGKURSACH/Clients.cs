using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUACKINGKURSACH
{
    internal class Clients:Client
    {
        public List<Client> clients = new List<Client>();
        public List<Client> GetClient()
        {
            clients.Clear();
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();
                string tmp = "SELECT * FROM Клиент";
                OleDbCommand command = new OleDbCommand(tmp, connection);

                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clients.Add(new Client
                        {
                            Id = (int)reader["Код клиента"],
                            FIO = reader["ФИО клиента"].ToString(),
                            Phone = reader["Номер телефона"].ToString(),
                            DateOfBirth = (DateTime)reader["Дата рождения"]
                        });
                    }
                }
            }
            return clients;

        }
        public void SaveClient(Client app)
        {
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();


                string query = @"INSERT INTO [Клиент] 
                            ([Код клиента], [ФИО клиента], 
                             [Номер телефона],[Дата рождения])
                            VALUES (?, ?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@p1", app.Id);
                    cmd.Parameters.AddWithValue("@p2", app.FIO);
                    cmd.Parameters.AddWithValue("@p3", app.Phone);
                    cmd.Parameters.AddWithValue("@p4", app.DateOfBirth);

                    cmd.ExecuteNonQuery();
                }

            }
        }
        public void ClientTable(DataGridView table, List<Client> list)
        {

            for (int i = 0; i < list.Count; i++)
            {
                table.Rows.Add(list[i].Id, list[i].FIO, list[i].Phone, list[i].DateOfBirth.Date);
            }
        }

        public void Select(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3, TextBox tb4, TextBox tb5, DateTimePicker dtp)
        {
            int k = table.CurrentRow.Index;
            if (k >= 0)
            {
                string fio = table.Rows[k].Cells[1].Value.ToString();
                string[] ffio = fio.Split(' ');
                if (ffio.Length==2)
                {
                    tb1.Text = ffio[0];
                    tb2.Text = ffio[1];
                }
                if (ffio.Length == 3)
                {
                    tb1.Text = ffio[0];
                    tb2.Text = ffio[1];
                    tb3.Text = ffio[2];
                }
                
                tb4.Text = table.Rows[k].Cells[0].Value.ToString();
                tb5.Text = table.Rows[k].Cells[2].Value.ToString();
                dtp.Value = (DateTime)table.Rows[k].Cells[3].Value;
            }
        }


        public void AddClient(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3, TextBox tb4, TextBox tb5, DateTimePicker dtp)
        {
            GetClient();
            if (!int.TryParse(tb4.Text, out int clientId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(tb1.Text) || string.IsNullOrEmpty(tb2.Text))
            { MessageBox.Show("Поля имя и фамилия нужно заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (string.IsNullOrEmpty(tb5.Text))
            {
                MessageBox.Show("Телефон тож надо заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
            }
            Client app = new Client
            {
                Id = clientId,
                FIO = tb1.Text+" "+tb2.Text+" "+tb3.Text,
                Phone = tb5.Text,
                DateOfBirth = dtp.Value.Date
            };

            int tmp = 0;
            int clientcount = 0;
            for (int i = 0; i < clients.Count; i++)
            {
                if (clientId == clients[i].Id)
                { tmp++; }
                string[] fio = clients[i].FIO.Split(' ');
                string name = fio[0];
                string lastname = fio[1];
                string pathronymic = fio[2];
                if (name ==tb2.Text && lastname == tb1.Text && pathronymic == tb3.Text)
                { clientcount++; }
            }
            if (tmp > 0)
            { MessageBox.Show("Клиент с таким айди уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (clientcount > 0)
            { MessageBox.Show("Клиент с таким ФИО уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();


                string query = @"INSERT INTO [Клиент] 
                            ([Код клиента], [ФИО клиента], 
                             [Номер телефона], [Дата рождения])
                            VALUES (?, ?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@p1", app.Id);
                    cmd.Parameters.AddWithValue("@p2", app.FIO);
                    cmd.Parameters.AddWithValue("@p3", app.Phone);
                    cmd.Parameters.AddWithValue("@p4", app.DateOfBirth.Date);

                    cmd.ExecuteNonQuery();
                }

            }
            table.Rows.Clear();
            GetClient();
            ClientTable(table, clients);
        }
        public void DeleteClient(DataGridView tabl1)
        {
            GetClient();
            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (tabl1.CurrentRow == null)
                {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int k = tabl1.CurrentRow.Index;
                    if (k >= 0 && k < tabl1.RowCount)
                    {
                        int IdToDelete = clients[k].Id;
                        Delete(IdToDelete);
                        clients.RemoveAt(k);
                        tabl1.Rows.RemoveAt(k);

                        MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                
                tabl1.Rows.Clear();
                GetClient();
                ClientTable(tabl1, clients);
            }
        }
        public void Delete(int id)
        {
           
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {


                connection.Open();


                string query = "DELETE FROM Клиент WHERE [Код клиента] = ?";

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("?", id);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("Запись с таким логином не найдена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

            }
        }

        public void EditClientInDB(int oldId, string newFIO, string newPhone, DateTime newDOB)
        {

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string checkQuery = "SELECT COUNT(*) FROM [Клиент] WHERE [Код клиента] = ?";
                using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.Add("", OleDbType.VarWChar).Value = oldId;
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("Клиент не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string updateQuery = @"UPDATE [Клиент] 
                                    SET  
                                     [ФИО клиента] = ?, 
                                     [Номер телефона] = ?,
                                     [Дата рождения] = ?
                                     WHERE [Код клиента] = ?";

                        using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, connection))
                        {
                           
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newFIO;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newPhone;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newDOB;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = oldId;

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
        public void EditClient(DataGridView table, string newName, string newLastName, string newPathronymic, string newPhone, DateTime newDOB)
        {
            string newFIO = newName + " " + newLastName + " " + newPathronymic;
            GetClient();
            int k = table.CurrentRow.Index;
            
            int oldId = clients[k].Id;
            if (k >= 0 && k < table.RowCount)
            {
                if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newPhone) || string.IsNullOrWhiteSpace(newLastName))
                {
                    MessageBox.Show("Айди, ФИО и телефон не могут быть пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
                else
                {
                   
                    int clientcount = 0;
                    for (int i = 0; i < clients.Count; i++)
                    {
                        
                        string[] fio = clients[i].FIO.Split(' ');
                        string name = fio[0];
                        string lastname = fio[1];
                        string pathronymic = fio[2];

                        string newname = newName;
                        string newlastname = newLastName;
                        string newpathronymic = newPathronymic;
                        if (name == newname && lastname == newlastname && pathronymic == newpathronymic)
                        { clientcount++; }
                    }
                   if (clientcount > 0)
                    { MessageBox.Show("Клиент с таким ФИО уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    else { EditClientInDB(oldId, newFIO, newPhone, newDOB.Date); }

                }
            }
            else { MessageBox.Show("Выберите строку для изменения", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            table.Rows.Clear();
            GetClient();
            ClientTable(table, clients);
        }

        public void Document()
        {
            GetClient();
            string filePath = System.IO.Path.Combine(Application.StartupPath, "Список клиентов.txt");

            try
            {
                using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
                {
                    file.WriteLine("Список клиентов");
                    file.WriteLine(new string('=', 60));
                    file.WriteLine();

                    foreach (Client product in clients)
                    {
                         file.WriteLine($"{product.Id.ToString("C")}{product.FIO.PadRight(50)}{product.Phone.PadRight(20)}{product.DateOfBirth.ToString("C")}");
                        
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













    }
}
