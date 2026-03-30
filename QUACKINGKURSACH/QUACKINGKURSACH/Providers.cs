using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUACKINGKURSACH
{
    internal class Providers:ProviderClass
    {
        public List<ProviderClass> providers = new List<ProviderClass>();
        public List<ProviderClass> GetProviders()
        {
            providers.Clear();
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();
                string tmp = "SELECT * FROM [Поставщик]";
                OleDbCommand command = new OleDbCommand(tmp, connection);

                using (OleDbDataReader reader = command.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        providers.Add(new ProviderClass
                        {
                            ProviderId = (int)reader["Код поставщика"],
                            ProviderName = reader["Название поставляющей компании"].ToString(),
                            Contacts = reader["Контактные данные"].ToString(),
                           
                        });
                    }
                }
            }
            return providers;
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
        public void AddProvider(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3)
        {
            GetProviders();
            if (string.IsNullOrEmpty(tb1.Text) || string.IsNullOrEmpty(tb3.Text) || string.IsNullOrEmpty(tb2.Text))
            { MessageBox.Show("Поля нужно заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!int.TryParse(tb1.Text, out int provId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ProviderClass app = new ProviderClass
            {
                ProviderId = provId,
                ProviderName = tb2.Text,
                Contacts = tb3.Text
            };

            int tmp = 0;
            int p = 0;
            int provcount = 0;
            for (int i = 0; i < providers.Count; i++)
            {
                if (provId == providers[i].ProviderId)
                { tmp++; }
                string[] name = providers[i].ProviderName.Split(' ');
                string[] name1 = tb2.Text.Split(' ');
                if (name.Length == name1.Length)
                {
                    for (int j = 0; j < name.Length; j++)
                    {
                        if (name[j] == name1[j])
                        { p++; }
                    }
                    if (p == name.Length)
                    { provcount++; }
                }

            }
            if (tmp > 0)
            { MessageBox.Show("Поставщик с таким айди уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (provcount > 0)
            { MessageBox.Show("Поставщик уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();


                string query = @"INSERT INTO [Поставщик] 
                            ([Код поставщика], [Название поставляющей компании], 
                             [Контактные данные])
                            VALUES (?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@p1", app.ProviderId);
                    cmd.Parameters.AddWithValue("@p2", app.ProviderName);
                    cmd.Parameters.AddWithValue("@p3", app.Contacts);

                    cmd.ExecuteNonQuery();
                }

            }
            table.Rows.Clear();
            GetProviders();
            ProviderTable(table, providers);
        }

        public void ProviderTable(DataGridView table, List<ProviderClass> list)
        {

            for (int i = 0; i < list.Count; i++)
            {
                table.Rows.Add(list[i].ProviderId, list[i].ProviderName, list[i].Contacts);
            }
        }
        public void EditProviderInDB(int oldId, string newName, string newContacts)
        {

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string checkQuery = "SELECT COUNT(*) FROM [Поставщик] WHERE [Код поставщика] = ?";
                using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.Add("", OleDbType.VarWChar).Value = oldId;
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string updateQuery = @"UPDATE [Поставщик] 
                                    SET  
                                     [Название поставляющей компании] = ?, 
                                     [Контактные данные] = ? 
                                     WHERE [Код поставщика] = ?";

                        using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, connection))
                        {
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newName;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newContacts;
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
        public void EditProvider(DataGridView table, string newName, string newContacts, string newId)
        {
            GetProviders();
            int k = table.CurrentRow.Index;
            int oldId = providers[k].ProviderId;
            if (!int.TryParse(newId, out int newprId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (k >= 0 && k < table.RowCount)
            {
                if (string.IsNullOrWhiteSpace(newId) ||
                string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newContacts))
                {
                    MessageBox.Show("Поля не могут быть пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
                else
                {
                    int p = 0;
                    int provcount = 0;
                    for (int i = 0; i < providers.Count; i++)
                    {
                        string[] name = providers[i].ProviderName.Split(' ');
                        string[] name1 = newName.Split(' ');
                        if (name.Length == name1.Length)
                        {
                            for (int j = 0; j < name.Length; j++)
                            {
                                if (name[j] == name1[j])
                                { p++; }
                            }
                            if (p == name.Length)
                            { provcount++; }
                        }

                    }
                    if (provcount > 1)
                    { MessageBox.Show("Такой поставщик уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    else { EditProviderInDB(oldId, newName, newContacts); }
                }
            }
            else { MessageBox.Show("Выберите строку для изменения", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            table.Rows.Clear();
            GetProviders();
            ProviderTable(table, providers);
        }
        public void Delete(int id)
        {
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string query = "DELETE FROM Поставщик WHERE [Код поставщика] = ?";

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
        public void DeleteProvider(DataGridView tabl1)
        {
            GetProviders();
            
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
                        int loginToDelete = providers[k].ProviderId;
                        Delete(loginToDelete);
                        providers.RemoveAt(k);
                        tabl1.Rows.RemoveAt(k);

                        MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                
                tabl1.Rows.Clear();
                GetProviders();
                ProviderTable(tabl1, providers);
            }
        }
        public List<ProviderClass> ContactsSearch(TextBox tb1)
        {
            List<ProviderClass> c = new List<ProviderClass>();
            GetProviders();
            for (int i = 0; i < providers.Count; i++)
            {
                if (providers[i].Contacts == tb1.Text)
                { c.Add(providers[i]); }
            }
            return c;
        }
        public List<ProviderClass> NameSearch(TextBox text)
        {
            GetProviders();
            List<ProviderClass> c = new List<ProviderClass>();
            for (int i = 0; i < providers.Count; i++)
            {
                string[] words = providers[i].ProviderName.ToString().Split(' ');
                for (int j = 0; j < words.Length; j++)
                {
                    if (words[j] == text.Text)
                    {
                        if (c.Contains(providers[i]))
                        { }
                        else { c.Add(providers[i]); }

                    }
                }

            }
            return c;
        }

        public List<ProviderClass> NumberSearch(TextBox text)
        {
            GetProviders();
            List<ProviderClass> c = new List<ProviderClass>();
            for (int i = 0; i < providers.Count; i++)
            {

                if (providers[i].ProviderId.ToString() == text.Text)
                {
                    c.Add(providers[i]);
                }
            }
            return c;
        }

        public void Search(DataGridView table, TextBox t1, TextBox t2, TextBox t3)
        {

            if (string.IsNullOrEmpty(t2.Text))
            { }
            else
            {
                table.Rows.Clear();
                ProviderTable(table, NameSearch(t2));
            }
            if (string.IsNullOrEmpty(t1.Text))
            { }
            else
            {
                table.Rows.Clear();
                ProviderTable(table, NumberSearch(t1));
            }
            if (string.IsNullOrEmpty(t3.Text))
            { }
            else
            {
                table.Rows.Clear();
                ProviderTable(table, ContactsSearch(t3));
            }

        }
        public void Document()
        {
            GetProviders();
            string filePath = System.IO.Path.Combine(Application.StartupPath, "Список поставщиков.txt");

            try
            {
                using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
                {
                    file.WriteLine("Список поставщиков");
                    file.WriteLine(new string('=', 60));
                    file.WriteLine();

                    foreach (ProviderClass product in providers)
                    {
                        file.WriteLine($"{product.ProviderId.ToString("C")}{product.ProviderName.PadRight(50)}{product.Contacts.PadRight(30)}");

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
        public void SortById(DataGridView table)
        {
            GetProviders();
            providers.Sort(ProviderClass.SortById);
            ProviderTable(table, providers);
        }
        public void SortByName(DataGridView table)
        {
            GetProviders();
            providers.Sort(ProviderClass.SortByName);
            ProviderTable(table, providers);
        }
        
        public void Sort(DataGridView table, RadioButton rb1, RadioButton rb2)
        {
            table.Rows.Clear();
            if (rb1.Checked)
            { SortById(table); }
            if (rb2.Checked)
            { SortByName(table); }
        }





    }
}
