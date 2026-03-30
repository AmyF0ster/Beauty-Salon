using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace QUACKINGKURSACH
{
    internal class Appointment:Appointmentclass
    {
        public List<Appointmentclass> appointments = new List<Appointmentclass>();
        public List<Appointmentclass> GetAppointments()
        {
            appointments.Clear();
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();
                string tmp = "SELECT * FROM [Запись на услугу]";
                OleDbCommand command = new OleDbCommand(tmp, connection);

                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    
                    while (reader.Read())
                    {
                        appointments.Add(new Appointmentclass
                        {
                            AppointmentId = (int)reader["Код записи"],
                            ClientId = (int)reader["Код клиента"],
                            EmployeeId = (int)reader["Код сотрудника"],
                            Name = reader["Наименование услуги"].ToString(),
                            Price = Convert.ToDecimal(reader["Стоимость"].ToString().Replace("₽", "").Trim()),
                            Date = Convert.ToDateTime(reader["Дата записи"]).Date, 
                            Time = TimeSpan.Parse(reader["Время"].ToString())
                        });
                    }
                }
            }
            return appointments;
        }

        public void Appointmentable (DataGridView table1, List<Appointmentclass> list)
        {
            
            for(int i =0; i < list.Count; i++)
            { table1.Rows.Add(list[i].AppointmentId, EmployeeName(list[i].EmployeeId), ClientName(list[i].ClientId), list[i].Name, list[i].Price, list[i].Date.ToShortDateString(), list[i].Time); }
        }
        public void Appointmentstaff(ComboBox cb1)
        {
            Staff a = new Staff();
            a.GetStaff();
            for (int i =0; i<a.staff.Count; i++)
            {
                cb1.Items.Add(a.staff[i].FIO);
            }
        }
        public void AppointmentClient(ComboBox cb1)
        {
            Clients a = new Clients();
            a.GetClient();
            for (int i = 0; i < a.clients.Count; i++)
            {
                cb1.Items.Add(a.clients[i].FIO);
            }
        }

        public void AppointmentService (ComboBox cb2)
        {
            Service a =new Service();
            a.GetServices();
            for (int i = 0; i < a.services.Count; i++)
            {
                cb2.Items.Add(a.services[i].Name);
            }
        }
        public string ClientName(int clientId)
        {
            Clients a = new Clients();
            a.GetClient();
            Client foundClient = null;
            foreach (Client client in a.clients)
            {
                if (client.Id == clientId)
                {
                    foundClient = client;
                    break;
                }
            }

            if (foundClient != null)
            {
                return foundClient.FIO;
            }

            return "Клиент не найден";
        }
        public string EmployeeName(int employeeId)
        {
            Staff a = new Staff();
            a.GetStaff();
            Employee foundClient = null;
            foreach (Employee client in a.staff)
            {
                if (client.Id == employeeId)
                {
                    foundClient = client;
                    break;
                }
            }

            if (foundClient != null)
            {
                return foundClient.FIO;
            }

            return "Сотрудник не найден";
        }

        public List<Appointmentclass> SerachByName(TextBox text)
        {
            appointments.Clear();
            GetAppointments();
            Clients a = new Clients();
            a.GetClient();
            List<Appointmentclass> list = new List<Appointmentclass>();
            foreach (Appointmentclass person in appointments)
            {
                int id = person.ClientId;
                string[] fio = a.clients[id-1].FIO.Split(' ');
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
        public List<Appointmentclass> SerachByEmployeeName(TextBox text)
        {
            appointments.Clear();
            GetAppointments();
            Staff a = new Staff();
            a.GetStaff();
            List<Appointmentclass> list = new List<Appointmentclass>();
            foreach (Appointmentclass person in appointments)
            {
                int id = person.EmployeeId;
                string[] fio = a.staff[id - 1].FIO.Split(' ');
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

        public List<Appointmentclass> NumberSearch(TextBox text)
        {
            GetAppointments();
            List<Appointmentclass> c = new List<Appointmentclass>();
            for (int i = 0; i < appointments.Count; i++)
            {

                if (appointments[i].EmployeeId.ToString() == text.Text)
                {
                    c.Add(appointments[i]);
                }
            }
            return c;
        }

        public List<Appointmentclass> ServiceNameSearch(TextBox text)
        {
            GetAppointments();
            List<Appointmentclass> c = new List<Appointmentclass>();
            for (int i = 0; i < appointments.Count; i++)
            {
                string[] words = appointments[i].Name.ToString().Split(' ');
                for(int j = 0; j<words.Length; j++)
                {
                    if (words[j] == text.Text)
                    {
                        if (c.Contains(appointments[i]))
                        { }
                        else { c.Add(appointments[i]); }
                       
                    }
                }
                
            }
            return c;
        }
        public List<Appointmentclass> PriceSearch(TextBox text)
        {
            GetAppointments();
            List<Appointmentclass> c = new List<Appointmentclass>();
            for (int i = 0; i < appointments.Count; i++)
            {

                if (appointments[i].Price.ToString() == text.Text)
                {
                    c.Add(appointments[i]);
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
                Appointmentable(table, SerachByName(t2));
            }
            if (string.IsNullOrEmpty(t1.Text))
            { }
            else
            {
                table.Rows.Clear();
                Appointmentable(table, NumberSearch(t1));
            }
            if (string.IsNullOrEmpty(t3.Text))
            { }
            else
            {
                table.Rows.Clear();
                Appointmentable(table, ServiceNameSearch(t3));
            }

        }

        public void AdminSearch(DataGridView table, TextBox t1, TextBox t2, TextBox t3)
        {

            if (string.IsNullOrEmpty(t2.Text))
            { }
            else
            {
                table.Rows.Clear();
                Appointmentable(table, SerachByName(t2));
            }
            if (string.IsNullOrEmpty(t1.Text))
            { }
            else
            {
                table.Rows.Clear();
                Appointmentable(table, SerachByEmployeeName(t1));
            }
            if (string.IsNullOrEmpty(t3.Text))
            { }
            else
            {
                table.Rows.Clear();
                Appointmentable(table, PriceSearch(t3));
            }

        }
        public void MakeAnAppointment(TextBox tb1, TextBox tb2, TextBox tb3, TextBox tb4, TextBox tb5,TextBox tb6,DateTime bd, DateTime ad, ComboBox cb1, ComboBox cb2)
        {
            int k = 0;
           
           
           
            Staff b = new Staff();
            b.GetStaff();
            int id1=0;
            for (int i =0; i<b.staff.Count; i++)
            {
                if (cb1.Text == b.staff[i].FIO)
                { id1 = b.staff[i].Id; break; }
            }
            int id2=0;
            
            Service c = new Service();
            c.GetServices();
            decimal price=0;
            for (int i = 0; i < c.services.Count; i++)
            {
                if (cb2.Text == c.services[i].Name)
                { price = c.services[i].Price; }
            }
            appointments.Clear();
            GetAppointments();
            int hours = int.Parse(tb5.Text);
            int minutes = int.Parse(tb6.Text);
            if (string.IsNullOrEmpty(tb1.Text))
            {
                MessageBox.Show("Поле Фамилия не может быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           if (string.IsNullOrEmpty(tb2.Text))
            {
                MessageBox.Show("Поле Имя не может быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
             if (string.IsNullOrEmpty(tb4.Text))
            {
                MessageBox.Show("Поле Телефон не может быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Clients a = new Clients();
            a.GetClient();

            string newFio = tb1.Text + " " + tb2.Text + " " + tb3.Text;

            bool found = false;
            for (int i = 0; i < a.clients.Count; i++)
            {
                if (a.clients[i].FIO == newFio)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Client cl = new Client
                {
                    Id = a.clients.Count + 1,
                    FIO = tb1.Text + " " + tb2.Text + " " + tb3.Text,
                    Phone = tb4.Text,
                    DateOfBirth = bd.Date
                };
                a.SaveClient(cl);
            }
            a.GetClient();
            for (int i = 0; i < a.clients.Count; i++)
            {
                if (tb1.Text + " " + tb2.Text + " " + tb3.Text == a.clients[i].FIO)
                { id2 = a.clients[i].Id; }
            }
            TimeSpan time = new TimeSpan(int.Parse(tb5.Text), int.Parse(tb6.Text), 0);
                for (int i = 0; i < appointments.Count; i++)
                {
                    double diffMinutes = (appointments[i].Time - time).TotalMinutes;
                    if (appointments[i].Date == ad.Date && Math.Abs(diffMinutes)<60) 
                    {
                        MessageBox.Show("Должно быть не менее чем 1 час между записями", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return ;
                    }
                     if(time.Hours<10|| time.Hours>22)
                    {
                        MessageBox.Show("В это время салон закрыт", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                    }

                     if (appointments[i].ClientId==id2 && appointments[i].EmployeeId == id1 && appointments[i].Name == cb2.Text && appointments[i].Price== price && appointments[i].Date == ad.Date && appointments[i].Time==time)
                    { MessageBox.Show("Такая запись уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                        k++;
                }
                if (k==appointments.Count)
                {
                    Appointmentclass app = new Appointmentclass
                    {
                        AppointmentId= appointments.Count+1,
                        ClientId = id2,
                        EmployeeId = id1,
                        Name = cb2.Text,
                        Price = price,
                        Date = ad.Date,
                        Time = time
                    };
                    SaveAppointment(app);
                    MessageBox.Show("Вы успешно записались", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            
        }

        public void SaveAppointment(Appointmentclass app)
        {
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                
                    string query = @"INSERT INTO [Запись на услугу] 
                            ([Код записи], [Код клиента], [Код сотрудника], 
                             [Наименование услуги],[Стоимость], [Дата записи], [Время])
                            VALUES (?, ?, ?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@p1", app.AppointmentId);
                        cmd.Parameters.AddWithValue("@p2", app.ClientId);
                        cmd.Parameters.AddWithValue("@p3", app.EmployeeId);
                        cmd.Parameters.AddWithValue("@p4", app.Name);
                        cmd.Parameters.AddWithValue("@p5", app.Price);
                        cmd.Parameters.AddWithValue("@p6", app.Date);
                        cmd.Parameters.AddWithValue("@p7", app.Time.ToString());

                        cmd.ExecuteNonQuery();

                    }
            }
        }
        public void Select(DataGridView table, TextBox tb1, ComboBox cb1, ComboBox cb2, ComboBox cb3, DateTimePicker dtp, TextBox tb3, TextBox tb4)
        {
            int k = table.CurrentRow.Index;
            if (k >= 0)
            {
                tb1.Text = table.Rows[k].Cells[0].Value.ToString();
                cb2.Text = table.Rows[k].Cells[1].Value.ToString();
                cb1.Text = table.Rows[k].Cells[2].Value.ToString();
                cb3.Text = table.Rows[k].Cells[3].Value.ToString();
                DateTime.TryParse(table.Rows[k].Cells[5].Value.ToString(),out DateTime dateValue);
                dtp.Value = dateValue.Date;
                TimeSpan.TryParse(table.Rows[k].Cells[6].Value.ToString(), out TimeSpan time);
                tb3.Text = time.Hours.ToString();
                tb4.Text = time.Minutes.ToString();
            }
        }
        public void Delete(int id)
        {
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string query = "DELETE FROM [Запись на услугу] WHERE [Код записи] = ?";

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
        public void DeleteAppointment(DataGridView tabl1)
        {
            GetAppointments();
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
                    int IdToDelete = appointments[k].AppointmentId;
                    Delete(IdToDelete);
                    appointments.RemoveAt(k);
                    tabl1.Rows.RemoveAt(k);

                    MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                tabl1.Rows.Clear();
                GetAppointments();
                Appointmentable(tabl1, appointments);
            }
        }
        public void AddAppointment(DataGridView table, TextBox tb1, ComboBox cb1, ComboBox cb2, ComboBox cb3, DateTimePicker dtp, TextBox tb3, TextBox tb4)
        {
            GetAppointments();
            if (!int.TryParse(tb1.Text, out int appId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(tb3.Text, out int hours))
            {
                MessageBox.Show("Часы должны быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(tb4.Text, out int minutes))
            {
                MessageBox.Show("Минуты должны быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int tmp = 0;
            for (int i = 0; i < appointments.Count; i++)
            {
                if (appId == appointments[i].AppointmentId)
                { tmp++; }
            }
            if (tmp > 0)
            {
                MessageBox.Show("Такой айди уже есть", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(tb1.Text)  || string.IsNullOrEmpty(tb3.Text) || string.IsNullOrEmpty(cb2.Text) || string.IsNullOrEmpty(cb1.Text) || string.IsNullOrEmpty(cb3.Text) || string.IsNullOrEmpty(tb3.Text) || string.IsNullOrEmpty(tb4.Text))
            { MessageBox.Show("Поля нужно заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            Staff b = new Staff();
            b.GetStaff();
            int id1 = 0;
            for (int i = 0; i < b.staff.Count; i++)
            {
                if (cb2.Text == b.staff[i].FIO)
                { id1 = b.staff[i].Id; break; }
            }

            Clients a = new Clients();
            a.GetClient();
            int id2 = 0;
            for (int i = 0; i < a.clients.Count; i++)
            {
                if (cb1.Text == a.clients[i].FIO)
                { id2 = a.clients[i].Id; break; }
            }
            Service c = new Service();
            c.GetServices();
            decimal price = 0;
            for (int i = 0; i < c.services.Count; i++)
            {
                if (cb3.Text == c.services[i].Name)
                { price = c.services[i].Price; }
            }
            TimeSpan time = new TimeSpan(hours, minutes, 0);
            int k = 0;
            for (int i = 0; i < appointments.Count; i++)
            {
                double diffMinutes = (appointments[i].Time - time).TotalMinutes;
                if (appointments[i].Date == dtp.Value.Date && Math.Abs(diffMinutes) < 60)
                {
                    MessageBox.Show("Не менее часа между записями", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }
                else if (time.Hours < 10 || time.Hours > 22)
                {
                    MessageBox.Show("В это время салон закрыт", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }

                else if ((appointments[i].AppointmentId == appointments.Count + 1) && appointments[i].ClientId == id2 && appointments[i].EmployeeId == id1 && appointments[i].Name == cb2.Text && appointments[i].Price == price && appointments[i].Date == dtp.Value.Date && appointments[i].Time == time)
                {
                    MessageBox.Show("Такая запись уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }
                else
                {
                    k++;
                };
            }
            if (k == appointments.Count)
            {
                using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
                {
                    connection.Open();


                    string query = @"INSERT INTO [Запись на услугу] 
                            ([Код клиента], [Код сотрудника], 
                             [Наименование услуги],[Стоимость], [Дата записи], [Время])
                            VALUES ( ?, ?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@p1", id2);
                        cmd.Parameters.AddWithValue("@p2", id1);
                        cmd.Parameters.AddWithValue("@p3", cb3.Text);
                        cmd.Parameters.AddWithValue("@p4", price);
                        cmd.Parameters.AddWithValue("@p5", dtp.Value.Date);
                        cmd.Parameters.AddWithValue("@p6", time);

                        cmd.ExecuteNonQuery();

                    }
                }
                
                MessageBox.Show("Вы успешно записались", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            table.Rows.Clear();
            GetAppointments();
            Appointmentable(table, appointments);
        }
        public void EditAppointmentInDB(int oldId, int clientId, int staffId, string name, int price, DateTime ad, TimeSpan time)
        {

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string checkQuery = "SELECT COUNT(*) FROM [Запись на услугу] WHERE [Код записи] = ?";
                using (OleDbCommand checkCmd = new OleDbCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.Add("", OleDbType.VarWChar).Value = oldId;
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("Запись не найдена", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string updateQuery = @"UPDATE [Запись на услугу] 
                                    SET  
                                     [Код клиента]=?, 
                                     [Код сотрудника]=?, 
                                     [Наименование услуги]=?,
                                     [Стоимость]=?, 
                                     [Дата записи]=?, 
                                     [Время]=?
                                     WHERE [Код записи] = ?";

                        using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, connection))
                        {
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = clientId;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = staffId;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = name;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = price;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = ad.Date;
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = time;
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
        public void EditAppointments(DataGridView table, string appId, string clientId, string staffId, string name, DateTime ad, TextBox tb3, TextBox tb4)
        {
            GetAppointments();
            if (!int.TryParse(appId, out int newappId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(tb3.Text, out int hours))
            {
                MessageBox.Show("Часы должны быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(tb4.Text, out int minutes))
            {
                MessageBox.Show("Минуты должны быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(staffId) || string.IsNullOrEmpty(tb3.Text) || string.IsNullOrEmpty(tb4.Text) || string.IsNullOrEmpty(name))
            { MessageBox.Show("Поля нужно заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            Staff b = new Staff();
            b.GetStaff();
            int id1 = 0;
            for (int i = 0; i < b.staff.Count; i++)
            {
                if (staffId == b.staff[i].FIO)
                { id1 = b.staff[i].Id; break; }
            }

            Clients a = new Clients();
            a.GetClient();
            int id2 = 0;
            for (int i = 0; i < a.clients.Count; i++)
            {
                if (clientId == a.clients[i].FIO)
                { id2 = a.clients[i].Id; break; }
            }
            Service c = new Service();
            decimal price = 0;
            for (int i = 0; i < c.services.Count; i++)
            {
                if (name == c.services[i].Name)
                { price = c.services[i].Price; }
            }
            TimeSpan time = new TimeSpan(hours, minutes, 0);
            int k = 0;
            for (int i = 0; i < appointments.Count; i++)
            {
                double diffMinutes = (appointments[i].Time - time).TotalMinutes;
                if (appointments[i].Date == ad.Date && Math.Abs(diffMinutes) < 60)
                {
                    MessageBox.Show("Не менее часа между записями", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }
                else if (time.Hours < 10 || time.Hours > 22)
                {
                    MessageBox.Show("В это время салон закрыт", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }

                else if ((appointments[i].AppointmentId == appointments.Count + 1) && appointments[i].ClientId == id2 && appointments[i].EmployeeId == id1 && appointments[i].Name == name && appointments[i].Price == price && appointments[i].Date == ad.Date && appointments[i].Time == time)
                {
                    MessageBox.Show("Такая запись уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }
                else
                {
                    k++;
                };
            }
            if (k == appointments.Count)
            {
                Appointmentclass app = new Appointmentclass
                {
                    AppointmentId = newappId,
                    ClientId = id2,
                    EmployeeId = id1,
                    Name = name,
                    Price = price,
                    Date = ad.Date,
                    Time = time
                };
                SaveAppointment(app);
                MessageBox.Show("Вы успешно записались", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            table.Rows.Clear();
            GetAppointments();
            Appointmentable(table, appointments);
        
        }

        public void Document(CheckBox cb1, CheckBox cb2, ComboBox cb, DateTimePicker dtp)
        {
            GetAppointments();
            List<Appointmentclass> list = new List<Appointmentclass>();
            if (cb1.Checked && !cb2.Checked)
            {
                if(string.IsNullOrEmpty(cb.Text))
                { MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                Clients a = new Clients();
                a.GetClient();
                Staff b = new Staff();
                b.GetStaff();
                int id1 = 0;
                for (int i = 0; i < b.staff.Count; i++)
                {
                    if (cb.Text == b.staff[i].FIO)
                    { id1 = b.staff[i].Id; break; }
                }
                for (int i =0; i<appointments.Count; i++)
                {
                    if (appointments[i].EmployeeId == id1)
                    { list.Add(appointments[i]); }
                }
                string filePath = System.IO.Path.Combine(Application.StartupPath, "Расписание.txt");

                try
                {
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
                    {
                        file.WriteLine("Расписание для сотрудника "+cb.Text);
                        file.WriteLine(new string('=', 60));
                        file.WriteLine();

                        foreach (Appointmentclass app in list)
                        {
                            file.WriteLine($"{app.AppointmentId.ToString().PadRight(5)}{cb.Text.PadRight(40)}{ClientName(app.ClientId).PadRight(40)}{app.Name.PadRight(30)}{app.Price.ToString("C").PadRight(10)}{app.Date.ToString("dd.MM.yyyy").PadRight(12)}{app.Time.ToString("hh\\:mm")}");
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
            if (!cb1.Checked && cb2.Checked)
            {
                Clients a = new Clients();
                a.GetClient();
                Staff b = new Staff();
                b.GetStaff();
                int id1 = 0;
                for (int i = 0; i < b.staff.Count; i++)
                {
                    if (cb.Text == b.staff[i].FIO)
                    { id1 = b.staff[i].Id; break; }
                }
                for (int i = 0; i < appointments.Count; i++)
                {
                    if (appointments[i].Date == dtp.Value.Date)
                    { list.Add(appointments[i]); }
                }
                string filePath = System.IO.Path.Combine(Application.StartupPath, "Расписание.txt");

                try
                {
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
                    {
                        file.WriteLine("Расписание на " + dtp.Value.Date);
                        file.WriteLine(new string('=', 60));
                        file.WriteLine();

                        foreach (Appointmentclass app in list)
                        {
                            file.WriteLine($"{app.AppointmentId.ToString().PadRight(5)}{EmployeeName(app.EmployeeId).PadRight(40)}{ClientName(app.ClientId).PadRight(40)}{app.Name.PadRight(30)}{app.Price.ToString("C").PadRight(10)}{app.Date.ToString("dd.MM.yyyy").PadRight(12)}{app.Time.ToString("hh\\:mm")}");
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
            if (cb1.Checked && cb2.Checked)
            {
                if (string.IsNullOrEmpty(cb.Text))
                { MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                Clients a = new Clients();
                a.GetClient();
                Staff b = new Staff();
                b.GetStaff();
                int id1 = 0;
                for (int i = 0; i < b.staff.Count; i++)
                {
                    if (cb.Text == b.staff[i].FIO)
                    { id1 = b.staff[i].Id; break; }
                }
                for (int i = 0; i < appointments.Count; i++)
                {
                    if (appointments[i].Date == dtp.Value.Date && appointments[i].EmployeeId==id1)
                    { list.Add(appointments[i]); }
                }
                string filePath = System.IO.Path.Combine(Application.StartupPath, "Расписание.txt");

                try
                {
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(filePath))
                    {
                        file.WriteLine("Расписание на " + dtp.Value.Date+" для "+cb.Text);
                        file.WriteLine(new string('=', 60));
                        file.WriteLine();

                        foreach (Appointmentclass app in list)
                        {
                            file.WriteLine($"{app.AppointmentId.ToString().PadRight(5)}{cb.Text.PadRight(40)}{ClientName(app.ClientId).PadRight(40)}{app.Name.PadRight(30)}{app.Price.ToString("C").PadRight(10)}{app.Date.ToString("dd.MM.yyyy").PadRight(12)}{app.Time.ToString("hh\\:mm")}");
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
        public void EmployeeFIOSort(DataGridView table)
        {
            GetAppointments();
            appointments.Sort(Appointmentclass.SortByEmployeeName);
            Appointmentable(table, appointments);
        }
        public void ClientFIOSort(DataGridView table)
        {
            GetAppointments();
            appointments.Sort(Appointmentclass.SortByClientName);
            Appointmentable(table, appointments);
        }
        public void PriceSort(DataGridView table)
        {
            GetAppointments();
            appointments.Sort(Appointmentclass.SortByPrice);
            Appointmentable(table, appointments);
        }
        public void Sort (DataGridView table,RadioButton rb1, RadioButton rb2, RadioButton rb3)
        {
            table.Rows.Clear();
            if (rb1.Checked)
            { EmployeeFIOSort(table); }
            if (rb2.Checked)
            { ClientFIOSort(table); }
            if (rb3.Checked)
            { PriceSort(table); }
        }






    }
}

