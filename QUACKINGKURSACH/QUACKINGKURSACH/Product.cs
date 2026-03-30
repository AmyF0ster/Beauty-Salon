using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUACKINGKURSACH
{
    internal class Product : Productclass
    {
        public List<Productclass> products = new List<Productclass>();
        public List<Productclass> GetProducts()
        {
            products.Clear();
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();
                string tmp = "SELECT * FROM [Продукт]";
                OleDbCommand command = new OleDbCommand(tmp, connection);

                using (OleDbDataReader reader = command.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        products.Add(new Productclass
                        {
                            ProductId = (int)reader["Код продукта"],
                            CompanyId = (int)reader["Код поставщика"],
                            Name = reader["Название продукта"].ToString(),
                            Category = reader["Категория"].ToString(),
                            ProductCompany = reader["Производящая компания"].ToString(),
                            Price = Convert.ToDecimal(reader["Стоимость"].ToString().Replace("₽", "").Trim()),
                            Amount = (int)reader["Количество на складе"],
                        });
                    }
                }
            }
            return products;
        }

        public void ProductTable(DataGridView table, List<Productclass> list)
        {

            for (int i = 0; i < list.Count; i++)
            {
                table.Rows.Add(list[i].ProductId, list[i].CompanyId, list[i].Name, list[i].Category, list[i].ProductCompany, list[i].Price, list[i].Amount);
            }
        }
        public void CompanyId(ComboBox cb1)
        {
            Providers a = new Providers();
            a.GetProviders();
            for (int i = 0; i < a.providers.Count; i++)
            {
                cb1.Items.Add(a.providers[i].ProviderId);
            }
        }
        public void Delete(int id)
        {

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();


                string query = "DELETE FROM Продукт WHERE [Код продукта] = ?";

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
        public void DeleteProduct(DataGridView tabl1)
        {
            GetProducts();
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
                    int IdToDelete = products[k].ProductId;
                    Delete(IdToDelete);
                    products.RemoveAt(k);
                    tabl1.Rows.RemoveAt(k);

                    MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                tabl1.Rows.Clear();
                GetProducts();
                ProductTable(tabl1, products);
            }
        }

        public void AddProduct(DataGridView table, TextBox tb1, ComboBox cb2, TextBox tb3, TextBox tb4, TextBox tb5, TextBox tb6, TextBox tb7)
        {
            GetProducts();
            if (!int.TryParse(tb1.Text, out int prodId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(cb2.Text, out int compId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!decimal.TryParse(tb6.Text, out decimal price))
            {
                MessageBox.Show("Цена должна быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(tb7.Text, out int amount))
            {
                MessageBox.Show("Количество должно быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(tb1.Text) || string.IsNullOrEmpty(cb2.Text) || string.IsNullOrEmpty(tb3.Text) || string.IsNullOrEmpty(tb4.Text)|| string.IsNullOrEmpty(tb5.Text) || string.IsNullOrEmpty(tb6.Text) || string.IsNullOrEmpty(tb7.Text))
            { MessageBox.Show("Все поля нужно заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            
            Productclass app = new Productclass
            {
                ProductId = prodId,
                CompanyId = compId,
                Name = tb3.Text,
                Category = tb4.Text,
                ProductCompany = tb5.Text,
                Price = price,
                Amount = amount

            };

            int tmp = 0;
            int p = 0;
            int prodcount = 0;
            for (int i = 0; i < products.Count; i++)
            {
                if (prodId == products[i].ProductId)
                { tmp++; }
                string[] name = products[i].Name.Split(' ');
                string[] name1 = tb3.Text.Split(' ');
                if (name.Length == name1.Length)
                {
                    for (int j = 0; j<name.Length; j++)
                    {
                        if (name[j] == name1[j])
                        { p++; }
                    }
                    if (p==name.Length)
                    { prodcount++; }
                }
               
            }
            if (tmp > 0)
            { MessageBox.Show("Товар с таким айди уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (prodcount > 0)
            { MessageBox.Show("Такой товар уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }


            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();


                string query = @"INSERT INTO [Продукт] 
                            ([Код продукта], [Код поставщика], 
                             [Название продукта], [Категория], [Производящая компания], [Стоимость], [Количество на складе])
                            VALUES (?, ?, ?, ?, ?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@p1", app.ProductId);
                    cmd.Parameters.AddWithValue("@p2", app.CompanyId);
                    cmd.Parameters.AddWithValue("@p3", app.Name);
                    cmd.Parameters.AddWithValue("@p4", app.Category);
                    cmd.Parameters.AddWithValue("@p5", app.ProductCompany);
                    cmd.Parameters.AddWithValue("@p6", app.Price);
                    cmd.Parameters.AddWithValue("@p7", app.Amount);

                    cmd.ExecuteNonQuery();
                }

            }
            table.Rows.Clear();
            GetProducts();
            ProductTable(table, products);
        }

        public void Select(DataGridView table, TextBox tb1, ComboBox cb2, TextBox tb3, TextBox tb4, TextBox tb5, TextBox tb6, TextBox tb7)
        {
            int k = table.CurrentRow.Index;
            if (k >= 0)
            {

                tb1.Text = table.Rows[k].Cells[0].Value.ToString();
                cb2.Text = table.Rows[k].Cells[1].Value.ToString();
                tb3.Text = table.Rows[k].Cells[2].Value.ToString();
                tb4.Text = table.Rows[k].Cells[3].Value.ToString();
                tb5.Text = table.Rows[k].Cells[4].Value.ToString();
                tb6.Text = table.Rows[k].Cells[5].Value.ToString();
                tb7.Text = table.Rows[k].Cells[6].Value.ToString();

            }
        }

        public void EditProductInDB(int oldId, int newCompId, string newName, string newCategory, string newProdComp, string newPrice, string newAmount)
        {

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string checkQuery = "SELECT COUNT(*) FROM [Продукт] WHERE [Код продукта] = ?";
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
                        string updateQuery = @"UPDATE [Продукт] 
                                    SET  
                                     [Код поставщика] = ?, 
                                     [Название продукта] = ?,
                                     [Категория] = ?,
                                     [Производящая компания] = ?,
                                     [Стоимость] = ?,
                                     [Количество на складе] = ?
                                     WHERE [Код продукта] = ?";

                        using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, connection))
                        {

                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newCompId;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newName;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newCategory;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newProdComp;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newPrice;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newAmount;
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

        public void EditProduct(DataGridView table, string newCompId, string newName, string newCategory, string newProdComp, string newPrice, string newAmount)
        {
            
            GetProducts();
            int k = table.CurrentRow.Index;
            if (!int.TryParse(newCompId, out int newCompanyId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int oldId = products[k].ProductId;
            if (k >= 0 && k < table.RowCount)
            {
                if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newCompId) || string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newCategory) || string.IsNullOrWhiteSpace(newProdComp) || string.IsNullOrWhiteSpace(newPrice) || string.IsNullOrWhiteSpace(newAmount))
                {
                    MessageBox.Show("Поля не могут быть пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                else
                {
                    int p = 0;
                    int prodcount = 0;
                    for (int i = 0; i < products.Count; i++)
                    {
                        string[] name = products[i].Name.Split(' ');
                        string[] name1 = newName.Split(' ');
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
                    if (prodcount > 1)
                    { MessageBox.Show("Такой продукт уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    else { EditProductInDB(oldId, newCompanyId, newName, newCategory, newProdComp, newPrice, newAmount); }

                }
            }
            else { MessageBox.Show("Выберите строку для изменения", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            table.Rows.Clear();
            GetProducts();
            ProductTable(table, products);
        }
        public List<Productclass> NameSearch(TextBox text)
        {
            GetProducts();
            List<Productclass> c = new List<Productclass>();
            for (int i = 0; i < products.Count; i++)
            {
                string[] words = products[i].Name.ToString().Split(' ');
                for (int j = 0; j < words.Length; j++)
                {
                    if (words[j] == text.Text)
                    {
                        if (c.Contains(products[i]))
                        { }
                        else { c.Add(products[i]); }

                    }
                }

            }
            return c;
        }

        public List<Productclass> NumberSearch(TextBox text)
        {
            GetProducts();
            List<Productclass> c = new List<Productclass>();
            for (int i = 0; i < products.Count; i++)
            {

                if (products[i].ProductId.ToString() == text.Text)
                {
                    c.Add(products[i]);
                }
            }
            return c;
        }

        public List<Productclass> PriceSearch(TextBox text)
        {
            GetProducts();
            List<Productclass> c = new List<Productclass>();
            for (int i = 0; i < products.Count; i++)
            {

                if (products[i].Price.ToString() == text.Text)
                {
                    c.Add(products[i]);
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
                ProductTable(table, NameSearch(t2));
            }
            if (string.IsNullOrEmpty(t1.Text))
            { }
            else
            {
                table.Rows.Clear();
                ProductTable(table, NumberSearch(t1));
            }
            if (string.IsNullOrEmpty(t3.Text))
            { }
            else
            {
                table.Rows.Clear();
                ProductTable(table, PriceSearch(t3));
            }

        }
        public void Document ()
        {
            GetProducts();
            string filePath = System.IO.Path.Combine(Application.StartupPath, "Список_покупок.txt");

            try
            {
                using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
                {
                    file.WriteLine("Список покупок");
                    file.WriteLine(new string('=', 60));
                    file.WriteLine();

                    foreach (Productclass product in products)
                    {
                        if (product.Amount <= 2)
                        {
                            file.WriteLine($"{product.Name.PadRight(50)}{product.Price.ToString("C")}");
                        }
                    }

                    file.WriteLine();
                    file.WriteLine(new string('-', 60));
                    file.WriteLine($"Итого: {CalculateTotal(products).ToString("C").PadLeft(50)}");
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
        private decimal CalculateTotal(List<Productclass> products)
        {
            decimal total = 0;
            foreach (Productclass product in products)
            {
                if (product.Amount <= 2)
                {
                    total += product.Price;
                }
            }
            return total;
        }

        public void SortById(DataGridView table)
        {
            GetProducts();
            List<Productclass> c = new List<Productclass>();
            products.Sort(Productclass.SortById);
            ProductTable(table, products);
        }
        public void SortByName(DataGridView table)
        {
            GetProducts();
            products.Sort(Productclass.SortByName);
            ProductTable(table, products);
        }
        public void PriceSort(DataGridView table)
        {
            GetProducts();
            products.Sort(Productclass.SortByPrice);
            ProductTable(table, products);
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

