using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter.Views
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void UserTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(UserTxt.Text) || string.IsNullOrEmpty(PasswordTxt.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور", "إدخال البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (UserTxt.Text == "Admin" && PasswordTxt.Text == "123")
            {
                MainForm mainForm = new MainForm();
                Hide();
                mainForm.ShowDialog();

                if (mainForm.LoggedOut)
                {
                    UserTxt.Text = string.Empty;
                    PasswordTxt.Text = string.Empty;
                    Show();
                }
                else
                {
                    Close();
                }
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "خطأ في الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                PasswordTxt.Text = string.Empty;
                PasswordTxt.Focus();
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
