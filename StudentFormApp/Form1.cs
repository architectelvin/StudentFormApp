using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace StudentFormApp
{
    public partial class Form1 : Form
    {
        SqlConnection conn;
        SqlDataAdapter adapter;
        DataTable dt;
        int currentIndex = 0;
        public Form1()
        {
            InitializeComponent();
            // connection to database
            string connString = "Data Source=ELVIN254\\SQLEXPRESS;Initial Catalog=students;Integrated Security=True;";
            conn = new SqlConnection(connString);

            LoadData();
            ShowRecord(currentIndex);

        }

        private void LoadData()
        {

            adapter = new SqlDataAdapter("SELECT* FROM Students", conn);
            dt = new DataTable();
            adapter.Fill(dt);

        }

        private void ShowRecord(int index)
        {
            if (dt.Rows.Count > 0 && index >= 0 && index < dt.Rows.Count)
            {
                txtFirstName.Text = dt.Rows[index]["FirstName"].ToString();
                txtLastName.Text = dt.Rows[index]["LastName"].ToString();
                txtCourseName.Text = dt.Rows[index]["CourseName"].ToString();
                txtCourseId.Text = dt.Rows[index]["CourseId"].ToString();
            }
        }



        private void btnNext_Click(object sender, EventArgs e)
        {

            if (currentIndex < dt.Rows.Count - 1)
            {
                currentIndex++;
                ShowRecord(currentIndex);
            }
            else
            {
                MessageBox.Show("This is the last record.");
            }
        }


        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                ShowRecord(currentIndex);
            }

            else
            {
                MessageBox.Show("This is the first record.");
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text) ||
                string.IsNullOrEmpty(txtLastName.Text) ||
                string.IsNullOrEmpty(txtCourseName.Text) ||
                string.IsNullOrEmpty(txtCourseId.Text))
            {

                MessageBox.Show("Please fill in all fields.");
                return;
            }
            string query = "INSERT INTO Students (FirstName, LastName, CourseName, CourseId) " +
                           "VALUES (@FirstName, @LastName, @CourseName, @CourseId)";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);


                cmd.Parameters.AddWithValue("@CourseName", txtCourseName.Text);
                cmd.Parameters.AddWithValue("@CourseId", txtCourseId.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Record added successfully!");

            LoadData();
            currentIndex = dt.Rows.Count - 1; // show new record
            ShowRecord(currentIndex);


        }

    }
}
