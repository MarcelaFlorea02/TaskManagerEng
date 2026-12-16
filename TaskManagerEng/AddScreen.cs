using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TaskManagerEng
{
    public partial class AddScreen : Form
    {
        private readonly string connectionString;
        private readonly DataTable tasks;
        public AddScreen()
        {
            InitializeComponent();
        }

        public AddScreen(string connectionString, DataTable categories, DataTable tasks) : this()
        {
            this.connectionString = connectionString;
            this.tasks = tasks;
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "Id";
            comboBox1.DataSource = categories;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (connectionString == null || tasks == null)
            {
                MessageBox.Show("Open this form from the dashboard to add a task.");
                return;
            }

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Select a category.");
                return;
            }

            object description = string.IsNullOrEmpty(textBox2.Text) ? DBNull.Value : textBox2.Text;
            DateTime dueDate = dateTimePicker1.Value.Date;

            try
            {
                using SqlConnection connection = new SqlConnection(connectionString);
                using SqlCommand command = new SqlCommand(
                    "INSERT INTO Tasks (Title, Description, CategoryId, DueDate, IsCompleted) OUTPUT INSERTED.Id VALUES (@Title, @Description, @CategoryId, @DueDate, @IsCompleted)", connection);
                command.Parameters.Add("@Title", SqlDbType.VarChar, 200).Value = textBox1.Text;
                command.Parameters.Add("@Description", SqlDbType.VarChar, 1000).Value = description;
                command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = comboBox1.SelectedValue;
                command.Parameters.Add("@DueDate", SqlDbType.Date).Value = dueDate;
                command.Parameters.Add("@IsCompleted", SqlDbType.Bit).Value = checkBox1.Checked;

                connection.Open();
                int id = (int)command.ExecuteScalar()!;

                DataRow task = tasks.NewRow();
                task["Id"] = id;
                task["Title"] = textBox1.Text;
                task["Description"] = description;
                task["CategoryId"] = comboBox1.SelectedValue;
                task["DueDate"] = dueDate;
                task["IsCompleted"] = checkBox1.Checked;
                tasks.Rows.Add(task);
                task.AcceptChanges();
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Could not add the task: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Could not add the task: {ex.Message}");
            }

        }
    }
}
