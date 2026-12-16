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
        private const string ConnectionString = "Server=MARCELA\\SQLEXPRESS2;Database=ToDoDbEng;Trusted_Connection=true;TrustServerCertificate=true";
        public DashboardScreen()
        {
            InitializeComponent();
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
    }
}
