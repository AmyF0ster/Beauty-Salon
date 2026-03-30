using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUACKINGKURSACH
{
    internal class Service:ServiceClass
    {
        public List<ServiceClass> services = new List<ServiceClass>();
        public List<ServiceClass> GetServices()
        {
            services.Clear();
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();
                string tmp = "SELECT * FROM [Услуга]";
                OleDbCommand command = new OleDbCommand(tmp, connection);

                using (OleDbDataReader reader = command.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        services.Add(new ServiceClass
                        {
                            Id = (int)reader["Код услуги"],
                            Name = reader["Наименование услуги"].ToString(),
                            Price = Convert.ToDecimal(reader["Стоимость услуги"].ToString().Replace("₽", "").Trim()),
                        });
                    }
                }
            }
            return services;
        }

        public void ServiceTable(DataGridView table, List<ServiceClass> list)
        {

            for (int i = 0; i < list.Count; i++)
            {
                table.Rows.Add(list[i].Id, list[i].Name, list[i].Price);
            }
        }
        public void EditService(DataGridView table, string newName, string newPrice)
        {
            GetServices();
            int k = table.CurrentRow.Index;
           
            int oldId = services[k].Id;
            if (k >= 0 && k < table.RowCount)
            {
                if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newPrice))
                {
                    MessageBox.Show("Поля не могут быть пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                else
                {

                    int p = 0;
                    int servcount = 0;
                    for (int i = 0; i < services.Count; i++)
                    {
                        string[] name = services[i].Name.Split(' ');
                        string[] name1 = newName.Split(' ');
                        if (name.Length == name1.Length)
                        {
                            for (int j = 0; j < name.Length; j++)
                            {
                                if (name[j] == name1[j])
                                { p++; }
                            }
                            if (p == name.Length)
                            { servcount++; }
                        }
                    }
                    if (servcount > 0)
                    { MessageBox.Show("Такая услуга уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    else { EditServiceInDB(oldId, newName, newPrice); }
                }
            }
            else { MessageBox.Show("Выберите строку для изменения", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            table.Rows.Clear();
            GetServices();
            ServiceTable(table, services);
        }
        public void EditServiceInDB(int oldId, string newName, string newPrice)
        {

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string checkQuery = "SELECT COUNT(*) FROM [Услуга] WHERE [Код услуги] = ?";
                using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.Add("", OleDbType.VarWChar).Value = oldId;
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("Продукта не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string updateQuery = @"UPDATE [Услуга] 
                                    SET  
                                     [Наименование услуги] = ?, 
                                     [Стоимость услуги] = ?
                                     WHERE [Код услуги] = ?";

                        using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, connection))
                        {
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newName;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newPrice;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = oldId;

                            int rowsAffected = updateCmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                MessageBox.Show("Возникла ошибка, данные не обновлены", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                            }
                            else { MessageBox.Show("Запись успешно изменена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                        }
                    }
                }

            }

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
        public void AddService(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3)
        {
            GetServices();
            if (!int.TryParse(tb1.Text, out int servId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(tb3.Text, out int price))
            {
                MessageBox.Show("Стоимость должена быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(tb1.Text) || string.IsNullOrEmpty(tb2.Text) || string.IsNullOrEmpty(tb3.Text))
            { MessageBox.Show("Поля нужно заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
          
            ServiceClass app = new ServiceClass
            {
                Id = servId,
                Name = tb2.Text,
                Price = price
            };

            int tmp = 0;
            int p = 0;
            int prodcount = 0;
            for (int i = 0; i < services.Count; i++)
            {
                if (servId == services[i].Id)
                { tmp++; }
                string[] name = services[i].Name.Split(' ');
                string[] name1 = tb2.Text.Split(' ');
                if (name.Length == name1.Length)
                {
                    for (int j = 0; j < name.Length; j++)
                    {
                        if (name[j] == name1[j])
                        { p++; }
                    }
                    if (p == name.Length)
                    { prodcount++; }
                }

            }
            if (tmp > 0)
            { MessageBox.Show("Услуга с таким айди уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (prodcount > 0)
            { MessageBox.Show("Такая услуга уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();


                string query = @"INSERT INTO [Услуга] 
                            ([Код услуги], [Наименование услуги], 
                             [Стоимость услуги])
                            VALUES (?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@p1", app.Id);
                    cmd.Parameters.AddWithValue("@p2", app.Name);
                    cmd.Parameters.AddWithValue("@p3", app.Price);

                    cmd.ExecuteNonQuery();
                }

            }
            table.Rows.Clear();
            GetServices();
            ServiceTable(table, services);
        }
        public void DeleteService(DataGridView tabl1)
        {
            GetServices();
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
                    int IdToDelete = services[k].Id;
                    Delete(IdToDelete);
                    services.RemoveAt(k);
                    tabl1.Rows.RemoveAt(k);

                    MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                tabl1.Rows.Clear();
                GetServices();
                ServiceTable(tabl1, services);
            }
        }
        public void Delete(int id)
        {
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string query = "DELETE FROM Услуга WHERE [Код услуги] = ?";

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
        public List<ServiceClass> NameSearch(TextBox text)
        {
            GetServices();
            List<ServiceClass> c = new List<ServiceClass>();
            for (int i = 0; i < services.Count; i++)
            {
                string[] words = services[i].Name.ToString().Split(' ');
                for (int j = 0; j < words.Length; j++)
                {
                    if (words[j] == text.Text)
                    {
                        if (c.Contains(services[i]))
                        { }
                        else { c.Add(services[i]); }

                    }
                }

            }
            return c;
        }

        public List<ServiceClass> NumberSearch(TextBox text)
        {
            GetServices();
            List<ServiceClass> c = new List<ServiceClass>();
            for (int i = 0; i < services.Count; i++)
            {

                if (services[i].Id.ToString() == text.Text)
                {
                    c.Add(services[i]);
                }
            }
            return c;
        }

        public List<ServiceClass> PriceSearch(TextBox text)
        {
            GetServices();
            List<ServiceClass> c = new List<ServiceClass>();
            for (int i = 0; i < services.Count; i++)
            {

                if (services[i].Price.ToString() == text.Text)
                {
                    c.Add(services[i]);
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
                ServiceTable(table, NameSearch(t2));
            }
            if (string.IsNullOrEmpty(t1.Text))
            { }
            else
            {
                table.Rows.Clear();
                ServiceTable(table, NumberSearch(t1));
            }
            if (string.IsNullOrEmpty(t3.Text))
            { }
            else
            {
                table.Rows.Clear();
                ServiceTable(table, PriceSearch(t3));
            }

        }

        public void Document()
        {
            GetServices();
            string filePath = System.IO.Path.Combine(Application.StartupPath, "Список услуг.txt");

            try
            {
                using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
                {
                    file.WriteLine("Список услуг");
                    file.WriteLine(new string('=', 60));
                    file.WriteLine();

                    foreach (ServiceClass product in services)
                    {
                        file.WriteLine($"{product.Id.ToString("C")}{product.Name.PadRight(50)}{product.Price.ToString("C")}");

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
            GetServices();
            List<ServiceClass> c = new List<ServiceClass>();
            services.Sort(ServiceClass.SortById);
            ServiceTable(table, services);
        }
        public void SortByName(DataGridView table)
        {
            GetServices();
            services.Sort(ServiceClass.SortByName);
            ServiceTable(table, services);
        }
        public void PriceSort(DataGridView table)
        {
            GetServices();
            services.Sort(ServiceClass.SortByPrice);
            ServiceTable(table, services);
        }
        public void Sort(DataGridView table, RadioButton rb1, RadioButton rb2, RadioButton rb3)
        {
            table.Rows.Clear();
            if (rb1.Checked)
            { SortById(table); }
            if (rb2.Checked)
            { SortByName(table); }
            if (rb3.Checked)
            { PriceSort(table); }
        }




    }
}
