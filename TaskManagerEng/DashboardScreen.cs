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
    public partial class DashboardScreen : Form
    {
        private readonly string ConnectionString = string.Empty;

        public DashboardScreen()
        {
            InitializeComponent();
        }

        public DashboardScreen(string connectionString) : this()
        {
            ConnectionString = connectionString;
        }

        private void DashboardScreen_Load(object sender, EventArgs e)
        {
            LoadTasks();
        }

        private void LoadTasks()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                //create virtual tables 
                DataTable dtCategories = new DataTable();
                //define the sql script 
                SqlDataAdapter daCategories = new SqlDataAdapter("select Id, Name from Categories", connection);
                daCategories.Fill(dtCategories);

                DataTable dtTasks = new DataTable();
                SqlDataAdapter daTasks = new SqlDataAdapter("select Id, Title, Description, CategoryId, DueDate, IsCompleted from Tasks", connection);
                daTasks.Fill(dtTasks);

                if (dataGridView1.Columns.Count == 0)
                {
                    dataGridView1.AutoGenerateColumns = false;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", Visible = false });
                    dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", DataPropertyName = "Title", HeaderText = "Title" });
                    dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", DataPropertyName = "Description", HeaderText = "Description" });

                    dataGridView1.Columns.Add(new DataGridViewComboBoxColumn()
                    {
                        Name = "Categoryid",
                        HeaderText = "Category",
                        DataPropertyName = "Categoryid",
                        DisplayMember = "Name",
                        ValueMember = "Id",
                        DataSource = dtCategories
                    });

                    dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { Name = "DueDate", HeaderText = "DueDate (dd/MM/yyyy)", DataPropertyName = "DueDate" });

                    dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn() { Name = "IsCompleted", HeaderText = "Done", DataPropertyName = "IsCompleted" });

                }

                dataGridView1.DataSource = dtTasks;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable tasks = (DataTable)dataGridView1.DataSource;
            DataTable categories = (DataTable)((DataGridViewComboBoxColumn)dataGridView1.Columns["CategoryId"]).DataSource;

            using AddScreen addForm = new AddScreen(ConnectionString, categories, tasks);
            addForm.ShowDialog(this);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not DataRowView task)
            {
                MessageBox.Show("Select a task to delete.");
                return;
            }

            if (MessageBox.Show("Delete the selected task?", "Delete task", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using SqlConnection connection = new SqlConnection(ConnectionString);
                using SqlCommand command = new SqlCommand("DELETE FROM Tasks WHERE Id = @Id", connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = task["Id"];

                connection.Open();
                if (command.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("The task was not found in the database.");
                    return;
                }

                task.Row.Table.Rows.Remove(task.Row);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Could not delete the task: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Could not delete the task: {ex.Message}");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.EndEdit();

            if (dataGridView1.CurrentRow?.DataBoundItem is not DataRowView task)
            {
                return;
            }

            task.EndEdit();

            using SqlConnection connection = new SqlConnection(ConnectionString);
            using SqlCommand command = new SqlCommand(
                "UPDATE Tasks SET Title = @Title, Description = @Description, CategoryId = @CategoryId, DueDate = @DueDate, IsCompleted = @IsCompleted WHERE Id = @Id", connection);
            command.Parameters.Add("@Title", SqlDbType.VarChar, 200).Value = task["Title"];
            command.Parameters.Add("@Description", SqlDbType.VarChar, 1000).Value = task["Description"];
            command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = task["CategoryId"];
            command.Parameters.Add("@DueDate", SqlDbType.Date).Value = task["DueDate"];
            command.Parameters.Add("@IsCompleted", SqlDbType.Bit).Value = task["IsCompleted"];
            command.Parameters.Add("@Id", SqlDbType.Int).Value = task["Id"];

            connection.Open();
            command.ExecuteNonQuery();
            task.Row.AcceptChanges();

        }
    }
}
