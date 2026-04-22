using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace appbb
{
    public partial class Form1 : Form
    {
        // Thay đổi Server Name và Database cho đúng với SSMS của bạn
        string connB = @"Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        // Load dữ liệu từ AppB
        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(connB))
                {
                    conn.Open();
                    string query = "SELECT * FROM ProductsB";

                    // Sử dụng SqlDataAdapter thay cho SQLiteDataAdapter
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Hiển thị lên DataGridView
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load dữ liệu: " + ex.Message);
            }
        }
    }
}