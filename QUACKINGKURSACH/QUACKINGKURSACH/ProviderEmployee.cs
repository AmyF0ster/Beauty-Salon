using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUACKINGKURSACH
{
    internal class ProviderEmployee:ProviderStaffClass
    {
        public List <ProviderStaffClass> ps = new List <ProviderStaffClass> ();
        public List<ProviderStaffClass> GetProvidersStaff()
        {
            ps.Clear();
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();
                string tmp = "SELECT * FROM [Сотрудник/поставщик]";
                OleDbCommand command = new OleDbCommand(tmp, connection);

                using (OleDbDataReader reader = command.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        ps.Add(new ProviderStaffClass
                        {
                            CompanyId = (int)reader["Код поставщика"],
                            EmployeeId = (int)reader["Код сотрудника"]
                           

                        });
                    }
                }
            }
            return ps;
        }
        public void ProviderStaffTable(DataGridView table, List<ProviderStaffClass> list)
        {

            for (int i = 0; i < list.Count; i++)
            {
                table.Rows.Add(list[i].EmployeeId, list[i].CompanyId);
            }
        }

        public void AddPS(DataGridView table, TextBox tb1, TextBox tb2)
        {
            GetProvidersStaff();
            if (!int.TryParse(tb2.Text, out int provId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(tb1.Text, out int emplId))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(tb1.Text) || string.IsNullOrEmpty(tb2.Text))
            { MessageBox.Show("Поля нужно заполнить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            Providers a = new Providers();
            a.GetProviders();
            if (provId > a.providers.Count)
            {
                MessageBox.Show("Нет поставщика с таким айди", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Staff b = new Staff();
            b.GetStaff();
            if (emplId > b.staff.Count)
            {
                MessageBox.Show("Нет сотрудника с таким айди", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ProviderStaffClass app = new ProviderStaffClass
            {
                CompanyId = provId,
                EmployeeId = emplId
            };

            int tmp = 0;
            int p = 0;
            for (int i = 0; i < ps.Count; i++)
            {
                if (provId == ps[i].CompanyId)
                { tmp++; }
               
                if (provId == ps[i].CompanyId && ps[i].EmployeeId==emplId)
                {
                    p++;
                }

            }
            if (tmp > 0)
            { MessageBox.Show("Поставщик уже закреплен за сотрудником", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (p > 0)
            { MessageBox.Show("Такая запись уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();


                string query = @"INSERT INTO [Сотрудник/поставщик] 
                            ([Код сотрудника], [Код поставщика])
                            VALUES (?, ?)";

                using (OleDbCommand cmd = new OleDbCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@p1", app.EmployeeId);
                    cmd.Parameters.AddWithValue("@p2", app.CompanyId);

                    cmd.ExecuteNonQuery();
                }

            }
            table.Rows.Clear();
            GetProvidersStaff();
            ProviderStaffTable(table, ps);
        }
        public void Select(DataGridView table, TextBox tb1, TextBox tb2)
        {
            int k = table.CurrentRow.Index;
            if (k >= 0)
            { tb1.Text = table.Rows[k].Cells[0].Value.ToString();
                tb2.Text = table.Rows[k].Cells[1].Value.ToString();
            }
        }
        public void EditPsInDB(int oldId, int newId)
        {

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string checkQuery = "SELECT COUNT(*) FROM [Сотрудник/поставщик] WHERE [Код поставщика] = ?";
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
                        string updateQuery = @"UPDATE [Сотрудник/поставщик] 
                                    SET  
                                     [Код поставщика] = ?
                                     WHERE [Код поставщика] = ?";

                        using (OleDbCommand updateCmd = new OleDbCommand(updateQuery, connection))
                        {
                            updateCmd.Parameters.Add("", OleDbType.VarWChar).Value = newId;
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

        public void EditPS(DataGridView table, string newId, string newEmplId)
        {
            GetProvidersStaff();
            int k = table.CurrentRow.Index;
            
            if (!int.TryParse(newId, out int newId1))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(newEmplId, out int newEmplId1))
            {
                MessageBox.Show("ID должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Providers a = new Providers();
            a.GetProviders();
            if(newId1>a.providers.Count)
            {
                MessageBox.Show("Нет поставщика с таким айди", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Staff b = new Staff();
            b.GetStaff();
            if (newEmplId1 > b.staff.Count)
            {
                MessageBox.Show("Нет сотрудника с таким айди", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int oldId = ps[k].CompanyId;
            if (k >= 0 && k < table.RowCount)
            {
                if (string.IsNullOrWhiteSpace(newId))
                {
                    MessageBox.Show("Поля не могут быть пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                else
                {

                    int tmp = 0;
                    int p = 0;
                    for (int i = 0; i < ps.Count; i++)
                    {
                        if (newId1 == ps[i].CompanyId)
                        { tmp++; }

                        if (newId1 == ps[i].CompanyId && ps[i].EmployeeId == newEmplId1)
                        {
                            p++;
                        }

                    }
                    if (tmp > 0)
                    { MessageBox.Show("Поставщик уже закреплен за сотрудником", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    if (p > 1)
                    { MessageBox.Show("Такая запись уже сущетвует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    else { EditPsInDB(oldId, newId1); }
                }
            }
            else { MessageBox.Show("Выберите строку для изменения", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            table.Rows.Clear();
            GetProvidersStaff();
            ProviderStaffTable(table, ps);
        }
        public void Delete(int id)
        {
            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=тппо.accdb;"))
            {
                connection.Open();

                string query = "DELETE FROM [Сотрудник/поставщик] WHERE [Код поставщика] = ?";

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
        public void DeletePS(DataGridView tabl1)
        {
            GetProvidersStaff();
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
                    int IdToDelete = ps[k].CompanyId;
                    Delete(IdToDelete);
                    ps.RemoveAt(k);
                    tabl1.Rows.RemoveAt(k);

                    MessageBox.Show("Запись успешно удалена", "Успешное удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                tabl1.Rows.Clear();
                GetProvidersStaff();
                ProviderStaffTable(tabl1, ps);
            }
        }











    }
}
