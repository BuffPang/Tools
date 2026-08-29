using System;
using System.Text;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Flyff_Password_Hasher
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string FlyffHasher(string str)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] hashed = md5.ComputeHash(Encoding.Default.GetBytes(str));
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < hashed.Length; i++)
                {
                    sb.AppendFormat("{0:x2}", hashed[i]);
                }

                return sb.ToString();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
            textBox3.Text = FlyffHasher(textBox2.Text + textBox1.Text);
        }
    }
}
