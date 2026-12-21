using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace testt
{
    /// <summary>
    /// 窗体 A.2：用户注册
    /// 功能：输入姓名、密码、手机号、地址；校验手机号格式(11位数字)、
    ///       是否已注册，然后向 Users 表插入记录（参数化 Insert）。
    /// </summary>
    public class RegisterForm : Form
    {
        private TextBox txtName;
        private TextBox txtPwd;
        private TextBox txtPwd2;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private Button btnReg;
        private Button btnBack;

        public RegisterForm()
        {
            InitializeUi();
        }

        private void InitializeUi()
        {
            this.Text = "饮品店点餐系统 - 用户注册";
            this.ClientSize = new Size(460, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Microsoft YaHei", 10F);

            Label lblTitle = new Label();
            lblTitle.Text = "用户注册";
            lblTitle.Font = new Font("Microsoft YaHei", 18F, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(170, 20);

            Label lblName = new Label();
            lblName.Text = "姓名：";
            lblName.AutoSize = true;
            lblName.Location = new Point(95, 75);
            txtName = new TextBox();
            txtName.Location = new Point(170, 72);
            txtName.Size = new Size(190, 28);
            txtName.MaxLength = 50;

            Label lblPwd = new Label();
            lblPwd.Text = "密码：";
            lblPwd.AutoSize = true;
            lblPwd.Location = new Point(95, 118);
            txtPwd = new TextBox();
            txtPwd.Location = new Point(170, 115);
            txtPwd.Size = new Size(190, 28);
            txtPwd.PasswordChar = '*';
            txtPwd.MaxLength = 50;

            Label lblPwd2 = new Label();
            lblPwd2.Text = "确认密码：";
            lblPwd2.AutoSize = true;
            lblPwd2.Location = new Point(70, 161);
            txtPwd2 = new TextBox();
            txtPwd2.Location = new Point(170, 158);
            txtPwd2.Size = new Size(190, 28);
            txtPwd2.PasswordChar = '*';
            txtPwd2.MaxLength = 50;

            Label lblPhone = new Label();
            lblPhone.Text = "手机号：";
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(95, 204);
            txtPhone = new TextBox();
            txtPhone.Location = new Point(170, 201);
            txtPhone.Size = new Size(190, 28);
            txtPhone.MaxLength = 11;

            Label lblAddr = new Label();
            lblAddr.Text = "地址：";
            lblAddr.AutoSize = true;
            lblAddr.Location = new Point(95, 247);
            txtAddress = new TextBox();
            txtAddress.Location = new Point(170, 244);
            txtAddress.Size = new Size(190, 28);
            txtAddress.MaxLength = 200;

            btnReg = new Button();
            btnReg.Text = "注册";
            btnReg.Location = new Point(110, 320);
            btnReg.Size = new Size(95, 38);
            btnReg.Click += btnReg_Click;

            btnBack = new Button();
            btnBack.Text = "返回登录";
            btnBack.Location = new Point(250, 320);
            btnBack.Size = new Size(95, 38);
            btnBack.Click += btnBack_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblName); this.Controls.Add(txtName);
            this.Controls.Add(lblPwd); this.Controls.Add(txtPwd);
            this.Controls.Add(lblPwd2); this.Controls.Add(txtPwd2);
            this.Controls.Add(lblPhone); this.Controls.Add(txtPhone);
            this.Controls.Add(lblAddr); this.Controls.Add(txtAddress);
            this.Controls.Add(btnReg);
            this.Controls.Add(btnBack);
        }

        private void btnReg_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string pwd = txtPwd.Text;
            string pwd2 = txtPwd2.Text;
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            // 1. 非空校验
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone) ||
                string.IsNullOrEmpty(pwd) || string.IsNullOrEmpty(pwd2))
            {
                MessageBox.Show("请完整填写注册信息！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. 手机号格式校验：必须为 11 位数字
            if (!Regex.IsMatch(phone, "^[0-9]{11}$"))
            {
                MessageBox.Show("手机号格式错误，必须为11位数字！", "校验失败",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. 两次密码一致性校验
            if (pwd != pwd2)
            {
                MessageBox.Show("两次输入的密码不一致！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 4. 校验手机号是否已注册（参数化）
                string checkSql = "SELECT COUNT(*) FROM Users WHERE phone = :phone";
                int cnt = DbHelper.ToInt32(DbHelper.ExecuteScalar(checkSql, DbHelper.P(":phone", phone)));
                if (cnt > 0)
                {
                    MessageBox.Show("该手机号已注册，请直接登录！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 5. 插入用户记录（参数化 Insert）
                string insertSql =
                    "INSERT INTO Users (phone, name, address, password) " +
                    "VALUES (:phone, :name, :address, :password)";
                int rows = DbHelper.ExecuteNonQuery(insertSql,
                    DbHelper.P(":phone", phone),
                    DbHelper.P(":name", name),
                    DbHelper.P(":address", address),
                    DbHelper.P(":password", pwd));

                if (rows > 0)
                {
                    MessageBox.Show("注册成功！请登录。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // 返回登录窗体
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("注册失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
