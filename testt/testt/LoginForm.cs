using System;
using System.Drawing;
using System.Windows.Forms;

namespace testt
{
    /// <summary>
    /// 窗体 A.1：用户登录
    /// 功能：输入手机号和密码，通过参数化查询验证 Users 表（Select）。
    /// </summary>
    public class LoginForm : Form
    {
        private TextBox txtPhone;
        private TextBox txtPwd;
        private Button btnLogin;
        private Button btnRegister;

        public LoginForm()
        {
            InitializeUi();
        }

        private void InitializeUi()
        {
            this.Text = "饮品店点餐系统 - 用户登录";
            this.ClientSize = new Size(440, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Microsoft YaHei", 10F);

            Label lblTitle = new Label();
            lblTitle.Text = "用户登录";
            lblTitle.Font = new Font("Microsoft YaHei", 18F, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(160, 25);

            Label lblPhone = new Label();
            lblPhone.Text = "手机号：";
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(85, 95);

            txtPhone = new TextBox();
            txtPhone.Location = new Point(165, 92);
            txtPhone.Size = new Size(180, 28);
            txtPhone.MaxLength = 11;

            Label lblPwd = new Label();
            lblPwd.Text = "密码：";
            lblPwd.AutoSize = true;
            lblPwd.Location = new Point(99, 145);

            txtPwd = new TextBox();
            txtPwd.Location = new Point(165, 142);
            txtPwd.Size = new Size(180, 28);
            txtPwd.PasswordChar = '*';
            txtPwd.MaxLength = 50;

            btnLogin = new Button();
            btnLogin.Text = "登录";
            btnLogin.Location = new Point(100, 205);
            btnLogin.Size = new Size(100, 40);
            btnLogin.Click += btnLogin_Click;

            btnRegister = new Button();
            btnRegister.Text = "注册新用户";
            btnRegister.Location = new Point(240, 205);
            btnRegister.Size = new Size(110, 40);
            btnRegister.Click += btnRegister_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblPhone);
            this.Controls.Add(txtPhone);
            this.Controls.Add(lblPwd);
            this.Controls.Add(txtPwd);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);
        }

        // 登录：参数化查询验证手机号与密码
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            string pwd = txtPwd.Text;

            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("请输入手机号和密码！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 使用绑定变量（参数化查询），防止 SQL 注入
                string sql = "SELECT name FROM Users WHERE phone = :phone AND password = :password";
                object name = DbHelper.ExecuteScalar(sql,
                    DbHelper.P(":phone", phone),
                    DbHelper.P(":password", pwd));

                if (name != null)
                {
                    Session.CurrentPhone = phone;
                    Session.CurrentName = name.ToString();
                    MessageBox.Show("登录成功，欢迎 " + Session.CurrentName + "！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    using (MenuForm menu = new MenuForm())
                    {
                        menu.ShowDialog();
                    }
                    txtPwd.Clear();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("手机号或密码错误，登录失败！", "登录失败",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据库连接或查询失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 跳转到注册窗体
        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (RegisterForm reg = new RegisterForm())
            {
                reg.ShowDialog();
            }
            this.Show();
        }
    }
}
