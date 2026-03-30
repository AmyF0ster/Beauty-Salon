using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUACKINGKURSACH
{
    internal class Staff:Employee
    {
        public List<Employee> staff = new List<Employee>();
        public List<Employee> GetStaff()
        {
            staff.Clear();
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();
                string tmp = "SELECT * FROM Сотрудник";
                OleDbCommand command = new OleDbCommand(tmp, connection);

                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        staff.Add(new Staff
                        {
                            Id = (int)reader["Код сотрудника"],
                            FIO = reader["ФИО сотрудника"].ToString(),
                            Phone = reader["Номер телефона"].ToString(),
                            Experience = reader["Стаж работы"].ToString()
                        });
                    }
                }
            }
            return staff;

        }

        public void StaffTable(DataGridView table1, List<Employee> c)
        {
            foreach (Staff person in c)
            { table1.Rows.Add(person.Id, person.FIO, person.Phone, person.Experience); }

        }

        public List<Employee> SerachByName(TextBox text)
        {
            GetStaff();
            List<Employee> list = new List<Employee>();
            foreach (Staff person in staff)
            {
                string[] fio = person.FIO.Split(' ');
                string name = fio[0];
                string lastname = fio[1];
                string pathronymic = fio[2];
                if (fio[0] == text.Text)
                {
                    list.Add(person);
                }
                else
                {
                    if (fio[1] == text.Text)
                    {
                        list.Add(person);
                    }
                    else
                    {
                        if (fio[2] == text.Text)
                        { list.Add(person); }
                    }
                }
            }
            return list;
        }

        public List<Employee> NumberSearch(TextBox text)
        {
            GetStaff();
            List<Employee> c = new List<Employee>();
            for (int i = 0; i < staff.Count; i++)
            {
                
                    if (staff[i].Id.ToString() == text.Text)
                    {
                    c.Add(staff[i]);
                    }
            }
            return c;
        }

        public List<Employee> ExperienceSearch(TextBox text)
        {
            GetStaff();
            List<Employee> c = new List<Employee>();
            for (int i = 0; i < staff.Count; i++)
            {

                if (staff[i].Experience.ToString() == text.Text)
                {
                    c.Add(staff[i]);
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
                StaffTable(table, SerachByName(t2)); }
            if (string.IsNullOrEmpty(t1.Text))
            { }
            else
            {
                table.Rows.Clear();
                StaffTable(table, NumberSearch(t1)); }
            if (string.IsNullOrEmpty(t3.Text))
            { }
            else
            {
                table.Rows.Clear();
                StaffTable(table, ExperienceSearch(t3)); }

        }

        public void Select(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3, TextBox tb4, TextBox tb5, TextBox tb6)
        {
            int k = table.CurrentRow.Index;
            if (k >= 0)
            {
                string fio = table.Rows[k].Cells[1].Value.ToString();
                string[] ffio = fio.Split(' ');
                if (ffio.Length == 2)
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
                tb6.Text = table.Rows[k].Cells[3].Value.ToString();
            }
        }
        public void AddEmployee(DataGridView table, TextBox tb1, TextBox tb2, TextBox tb3, TextBox tb4, TextBox tb5, TextBox tb6)
        {
            GetStaff();
            if (!int.TryParse(tb4.Text, out int employeeId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(tb1.Text) || string.IsNullOrEmpty(tb2.Text) || string.IsNullOrEmpty(tb5.Text) || string.IsNullOrEmpty(tb6.Text))
            { MessageBox.Show("Все поля кроме отчество нужно обязательно заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
           
            Employee app = new Employee
            {
                Id = employeeId,
                FIO = tb1.Text + " " + tb2.Text + " " + tb3.Text,
                Phone = tb5.Text,
                Experience = tb6.Text
            };

            int tmp = 0;
            int clientcount = 0;
            for (int i = 0; i < staff.Count; i++)
            {
                if (employeeId == staff[i].Id)
                { tmp++; }
                string[] fio = staff[i].FIO.Split(' ');
                string name = fio[0];
                string lastname = fio[1];
                string pathronymic = fio[2];
                if (name == tb2.Text && lastname == tb1.Text && pathronymic == tb3.Text)
                { clientcount++; }
            }
            if (tmp > 0)
            { MessageBox.Show("Сотрудник с таким айди уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (clientcount > 0)
            { MessageBox.Show("Сотрудник с таким ФИО уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();


                string query = @"INSERT INTO [Сотрудник] 
                            ([Код сотрудника], [ФИО сотрудника], 
                             [Номер телефона], [Стаж работы])
                            VALUES (?, ?, ?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@p1", app.Id);
                    cmd.Parameters.AddWithValue("@p2", app.FIO);
                    cmd.Parameters.AddWithValue("@p3", app.Phone);
                    cmd.Parameters.AddWithValue("@p4", app.Experience);

                    cmd.ExecuteNonQuery();
                }

            }
            table.Rows.Clear();
            GetStaff();
            StaffTable(table, staff);
        }

        public void Delete(int id)
        {

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {


                connection.Open();


                string query = "DELETE FROM Сотрудник WHERE [Код сотрудника] = ?";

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

        public void DeleteEmployee(DataGridView tabl1)
        {
            GetStaff();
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
                    int IdToDelete = staff[k].Id;
                    Delete(IdToDelete);
                    staff.RemoveAt(k);
                    tabl1.Rows.RemoveAt(k);

                    MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                tabl1.Rows.Clear();
                GetStaff();
                StaffTable(tabl1, staff);
            }
        }

        public void EditEmployeeInDB(int oldId, string newFIO, string newPhone, int newExp)
        {

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string checkQuery = "SELECT COUNT(*) FROM [Сотрудник] WHERE [Код сотрудника] = ?";
                using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.Add("", OleDbType.VarWChar).Value = oldId;
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("Сотрудник не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string updateQuery = @"UPDATE [Сотрудник] 
                                    SET  
                                     [ФИО сотрудника] = ?, 
                                     [Номер телефона] = ?,
                                     [Стаж работы] = ?
                                     WHERE [Код сотрудника] = ?";

                        using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, connection))
                        {

                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newFIO;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newPhone;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newExp;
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
        public void EditEmployee(DataGridView table, string newName, string newLastName, string newPathronymic, string newPhone, string newExp)
        {
            string newFIO = newLastName + " " + newName  + " " + newPathronymic;
            GetStaff();
            int k = table.CurrentRow.Index;
            if (!int.TryParse(newExp, out int newExp1))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int oldId = staff[k].Id;
            if (k >= 0 && k < table.RowCount)
            {
                if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newPhone) || string.IsNullOrWhiteSpace(newLastName))
                {
                    MessageBox.Show("Поля не могут быть пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                else
                {

                    int clientcount = 0;
                    for (int i = 0; i < staff.Count; i++)
                    {

                        string[] fio =staff[i].FIO.Split(' ');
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
                    { MessageBox.Show("Сотрудник с таким ФИО уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    else { EditEmployeeInDB(oldId, newFIO, newPhone, newExp1); }

                }
            }
            else { MessageBox.Show("Выберите строку для изменения", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            table.Rows.Clear();
            GetStaff();
            StaffTable(table, staff);
        }
        public void Document()
        {
            GetStaff();
            string filePath = System.IO.Path.Combine(Application.StartupPath, "Список сотрудников.txt");

            try
            {
                using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
                {
                    file.WriteLine("Список сотрудников");
                    file.WriteLine(new string('=', 60));
                    file.WriteLine();

                    foreach (Employee product in staff)
                    {
                        file.WriteLine($"{product.Id.ToString("C")}{product.FIO.PadRight(50)}{product.Phone.PadRight(20)}{product.Experience.ToString()}");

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
            GetStaff();
            staff.Sort(Employee.SortById);
            StaffTable(table, staff);
        }
        public void SortByName(DataGridView table)
        {
            GetStaff();
            staff.Sort(Employee.SortByFIO);
            StaffTable(table, staff);
        }
        public void ExpSort(DataGridView table)
        {
            GetStaff();
            staff.Sort(Employee.SortByExp);
            StaffTable(table, staff);
        }
        public void Sort(DataGridView table, RadioButton rb1, RadioButton rb2, RadioButton rb3)
        {
            table.Rows.Clear();
            if (rb2.Checked)
            { SortById(table); }
            if (rb1.Checked)
            { SortByName(table); }
            if (rb3.Checked)
            { ExpSort(table); }
        }











    }
}
