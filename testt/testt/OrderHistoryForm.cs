using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace testt
{
    /// <summary>
    /// 窗体 C：历史订单查询
    /// 功能：显示当前登录用户的历史订单列表，选中订单后展示其饮品明细。
    /// </summary>
    public class OrderHistoryForm : Form
    {
        private DataGridView dgvOrders;
        private DataGridView dgvDetail;
        private Button btnBack;

        public OrderHistoryForm()
        {
            InitializeUi();
            LoadOrders();
        }

        private void InitializeUi()
        {
            this.Text = "饮品店点餐系统 - 历史订单查询";
            this.ClientSize = new Size(920, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Microsoft YaHei", 9F);

            Label lblTitle = new Label();
            lblTitle.Text = "当前用户：" + Session.CurrentName + "（" + Session.CurrentPhone + "）的历史订单";
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(15, 15);

            Label lblOrders = new Label();
            lblOrders.Text = "订单列表：";
            lblOrders.AutoSize = true;
            lblOrders.Location = new Point(15, 55);

            dgvOrders = new DataGridView();
            dgvOrders.Location = new Point(15, 80);
            dgvOrders.Size = new Size(880, 200);
            dgvOrders.ReadOnly = true;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;

            Label lblDetail = new Label();
            lblDetail.Text = "订单明细：";
            lblDetail.AutoSize = true;
            lblDetail.Location = new Point(15, 295);

            dgvDetail = new DataGridView();
            dgvDetail.Location = new Point(15, 320);
            dgvDetail.Size = new Size(880, 190);
            dgvDetail.ReadOnly = true;
            dgvDetail.AllowUserToAddRows = false;
            dgvDetail.AllowUserToDeleteRows = false;
            dgvDetail.RowHeadersVisible = false;
            dgvDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnBack = new Button();
            btnBack.Text = "返回菜单";
            btnBack.Location = new Point(790, 525);
            btnBack.Size = new Size(105, 35);
            btnBack.Click += btnBack_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblOrders);
            this.Controls.Add(dgvOrders);
            this.Controls.Add(lblDetail);
            this.Controls.Add(dgvDetail);
            this.Controls.Add(btnBack);
        }

        // 加载当前用户的历史订单（参数化查询）
        private void LoadOrders()
        {
            string sql =
                "SELECT orderId AS \"orderId\", orderTime AS \"orderTime\", totalAmount AS \"totalAmount\" " +
                "FROM Orders WHERE phone = :phone ORDER BY orderTime DESC";
            dgvOrders.DataSource = DbHelper.ExecuteQuery(sql, DbHelper.P(":phone", Session.CurrentPhone));
            SetHeader(dgvOrders, "orderId", "订单号");
            SetHeader(dgvOrders, "orderTime", "下单时间");
            SetHeader(dgvOrders, "totalAmount", "总金额(元)");
        }

        // 选中订单时，加载对应订单的饮品明细（参数化查询）
        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            object v = dgvOrders.SelectedRows[0].Cells["orderId"].Value;
            if (v == null) return;
            long orderId = Convert.ToInt64(v);

            string sql =
                "SELECT d.name AS \"name\", d.category AS \"category\", d.price AS \"price\", " +
                "       od.quantity AS \"quantity\", od.subtotal AS \"subtotal\" " +
                "FROM OrderDetail od JOIN Drink d ON od.drinkId = d.drinkId " +
                "WHERE od.orderId = :orderId ORDER BY d.drinkId";
            dgvDetail.DataSource = DbHelper.ExecuteQuery(sql, DbHelper.P(":orderId", orderId));
            SetHeader(dgvDetail, "name", "饮品名称");
            SetHeader(dgvDetail, "category", "类型");
            SetHeader(dgvDetail, "price", "单价(元)");
            SetHeader(dgvDetail, "quantity", "数量");
            SetHeader(dgvDetail, "subtotal", "小计(元)");
        }

        private void SetHeader(DataGridView dgv, string name, string header)
        {
            if (dgv.Columns.Contains(name))
                dgv.Columns[name].HeaderText = header;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
