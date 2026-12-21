using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace testt
{
    /// <summary>
    /// 窗体 B：饮品菜单与点单
    /// 功能：展示所有饮品、按“饮品类型”筛选、加入购物车、
    ///       结算下单（含库存校验与事务处理，保证数据一致性）。
    /// </summary>
    public class MenuForm : Form
    {
        private Label lblUser;
        private ComboBox cboCategory;
        private DataGridView dgvDrink;
        private NumericUpDown nudQty;
        private Button btnAddCart;
        private DataGridView dgvCart;
        private Label lblTotal;
        private Button btnCheckout;
        private Button btnHistory;
        private Button btnLogout;

        // 购物车（内存中的当前订单条目）
        private readonly List<CartItem> cart = new List<CartItem>();

        public MenuForm()
        {
            InitializeUi();
            LoadCategories();
            LoadDrinks(null);
        }

        private void InitializeUi()
        {
            this.Text = "饮品店点餐系统 - 饮品菜单与点单";
            this.ClientSize = new Size(920, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Microsoft YaHei", 9F);

            lblUser = new Label();
            lblUser.Text = "当前用户：" + Session.CurrentName + "（" + Session.CurrentPhone + "）";
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            lblUser.Location = new Point(15, 12);

            Label lblCate = new Label();
            lblCate.Text = "饮品类型：";
            lblCate.AutoSize = true;
            lblCate.Location = new Point(15, 48);
            cboCategory = new ComboBox();
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(90, 45);
            cboCategory.Size = new Size(130, 25);
            cboCategory.SelectedIndexChanged += (s, e) => LoadDrinks(cboCategory.Text);

            dgvDrink = new DataGridView();
            dgvDrink.Location = new Point(15, 85);
            dgvDrink.Size = new Size(560, 240);
            dgvDrink.ReadOnly = true;
            dgvDrink.AllowUserToAddRows = false;
            dgvDrink.AllowUserToDeleteRows = false;
            dgvDrink.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDrink.MultiSelect = false;
            dgvDrink.RowHeadersVisible = false;
            dgvDrink.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Label lblQty = new Label();
            lblQty.Text = "购买数量：";
            lblQty.AutoSize = true;
            lblQty.Location = new Point(15, 342);
            nudQty = new NumericUpDown();
            nudQty.Location = new Point(90, 339);
            nudQty.Size = new Size(85, 25);
            nudQty.Minimum = 1;
            nudQty.Maximum = 999;
            nudQty.Value = 1;

            btnAddCart = new Button();
            btnAddCart.Text = "加入购物车";
            btnAddCart.Location = new Point(195, 337);
            btnAddCart.Size = new Size(120, 30);
            btnAddCart.Click += btnAddCart_Click;

            Label lblCart = new Label();
            lblCart.Text = "购物车：";
            lblCart.AutoSize = true;
            lblCart.Location = new Point(15, 380);

            dgvCart = new DataGridView();
            dgvCart.Location = new Point(15, 405);
            dgvCart.Size = new Size(560, 160);
            dgvCart.ReadOnly = true;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.MultiSelect = false;
            dgvCart.RowHeadersVisible = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            lblTotal = new Label();
            lblTotal.Text = "合计：0.00 元";
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Microsoft YaHei", 11F, FontStyle.Bold);
            lblTotal.ForeColor = Color.Red;
            lblTotal.Location = new Point(15, 585);

            // 右侧操作按钮
            btnCheckout = new Button();
            btnCheckout.Text = "结算下单";
            btnCheckout.Location = new Point(610, 100);
            btnCheckout.Size = new Size(280, 55);
            btnCheckout.Font = new Font("Microsoft YaHei", 13F);
            btnCheckout.Click += btnCheckout_Click;

            btnHistory = new Button();
            btnHistory.Text = "历史订单查询";
            btnHistory.Location = new Point(610, 185);
            btnHistory.Size = new Size(280, 55);
            btnHistory.Font = new Font("Microsoft YaHei", 13F);
            btnHistory.Click += btnHistory_Click;

            btnLogout = new Button();
            btnLogout.Text = "退出登录";
            btnLogout.Location = new Point(610, 270);
            btnLogout.Size = new Size(280, 55);
            btnLogout.Font = new Font("Microsoft YaHei", 13F);
            btnLogout.Click += btnLogout_Click;

            this.Controls.Add(lblUser);
            this.Controls.Add(lblCate);
            this.Controls.Add(cboCategory);
            this.Controls.Add(dgvDrink);
            this.Controls.Add(lblQty);
            this.Controls.Add(nudQty);
            this.Controls.Add(btnAddCart);
            this.Controls.Add(lblCart);
            this.Controls.Add(dgvCart);
            this.Controls.Add(lblTotal);
            this.Controls.Add(btnCheckout);
            this.Controls.Add(btnHistory);
            this.Controls.Add(btnLogout);
        }

        // 加载饮品类型下拉框（去重 + “全部”）
        private void LoadCategories()
        {
            cboCategory.Items.Clear();
            cboCategory.Items.Add("全部");
            DataTable dt = DbHelper.ExecuteQuery(
                "SELECT DISTINCT category AS \"category\" FROM Drink ORDER BY category");
            foreach (DataRow row in dt.Rows)
                cboCategory.Items.Add(row["category"].ToString());
            cboCategory.SelectedIndex = 0;
        }

        // 加载饮品列表（支持按类型筛选，参数化查询）
        private void LoadDrinks(string category)
        {
            string sql =
                "SELECT drinkId AS \"drinkId\", name AS \"name\", category AS \"category\", " +
                "       price AS \"price\", stock AS \"stock\" " +
                "FROM Drink";
            OracleParameter[] ps = null;
            if (!string.IsNullOrEmpty(category) && category != "全部")
            {
                sql += " WHERE category = :category";
                ps = new[] { DbHelper.P(":category", category) };
            }
            sql += " ORDER BY drinkId";

            dgvDrink.DataSource = DbHelper.ExecuteQuery(sql, ps);
            SetHeader(dgvDrink, "drinkId", "饮品ID");
            SetHeader(dgvDrink, "name", "名称");
            SetHeader(dgvDrink, "category", "类型");
            SetHeader(dgvDrink, "price", "单价(元)");
            SetHeader(dgvDrink, "stock", "库存");
        }

        // 设置 DataGridView 列标题
        private void SetHeader(DataGridView dgv, string name, string header)
        {
            if (dgv.Columns.Contains(name))
                dgv.Columns[name].HeaderText = header;
        }

        // 加入购物车（含库存校验、同款合并）
        private void btnAddCart_Click(object sender, EventArgs e)
        {
            if (dgvDrink.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一款饮品！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvDrink.SelectedRows[0];
            int drinkId = Convert.ToInt32(row.Cells["drinkId"].Value);
            string name = row.Cells["name"].Value.ToString();
            decimal price = Convert.ToDecimal(row.Cells["price"].Value);
            int stock = Convert.ToInt32(row.Cells["stock"].Value);
            int qty = Convert.ToInt32(nudQty.Value);

            // 已在购物车则合并数量，并统一做库存校验
            CartItem exist = cart.Find(c => c.DrinkId == drinkId);
            int want = qty + (exist == null ? 0 : exist.Quantity);
            if (want > stock)
            {
                MessageBox.Show("库存不足！「" + name + "」当前库存仅 " + stock + " 件。",
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (exist != null)
                exist.Quantity = want;
            else
                cart.Add(new CartItem { DrinkId = drinkId, Name = name, Price = price, Quantity = qty });

            RefreshCart();
        }

        // 刷新购物车显示与合计
        private void RefreshCart()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("name", typeof(string));
            dt.Columns.Add("price", typeof(decimal));
            dt.Columns.Add("quantity", typeof(int));
            dt.Columns.Add("subtotal", typeof(decimal));
            foreach (CartItem c in cart)
                dt.Rows.Add(c.Name, c.Price, c.Quantity, c.Subtotal);

            dgvCart.DataSource = dt;
            SetHeader(dgvCart, "name", "名称");
            SetHeader(dgvCart, "price", "单价(元)");
            SetHeader(dgvCart, "quantity", "数量");
            SetHeader(dgvCart, "subtotal", "小计(元)");

            decimal total = 0;
            foreach (CartItem c in cart) total += c.Subtotal;
            lblTotal.Text = "合计：" + total.ToString("0.00") + " 元";
        }

        // 结算下单：事务处理（库存校验 -> 插入订单 -> 插入明细 -> 扣减库存）
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("购物车为空，请先加入饮品！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OracleConnection conn = DbHelper.GetConnection())
            {
                OracleTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1) 校验并锁定库存（FOR UPDATE 防止并发超卖）
                    foreach (CartItem item in cart)
                    {
                        OracleCommand check = new OracleCommand(
                            "SELECT stock FROM Drink WHERE drinkId = :drinkId FOR UPDATE", conn);
                        check.Transaction = tran;
                        check.Parameters.Add(DbHelper.P(":drinkId", item.DrinkId));
                        int stock = DbHelper.ToInt32(check.ExecuteScalar());
                        if (stock < item.Quantity)
                        {
                            MessageBox.Show("饮品「" + item.Name + "」库存不足，下单失败！当前库存：" + stock,
                                "下单失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            tran.Rollback();
                            return;
                        }
                    }

                    // 2) 计算订单总金额
                    decimal total = 0;
                    foreach (CartItem item in cart) total += item.Subtotal;

                    // 3) 插入订单，并用 RETURNING 取回生成的订单号
                    OracleCommand insOrder = new OracleCommand(
                        "INSERT INTO Orders (orderId, phone, orderTime, totalAmount) " +
                        "VALUES (seq_order.NEXTVAL, :phone, SYSDATE, :total) " +
                        "RETURNING orderId INTO :orderId", conn);
                    insOrder.Transaction = tran;
                    insOrder.Parameters.Add(DbHelper.P(":phone", Session.CurrentPhone));
                    insOrder.Parameters.Add(DbHelper.P(":total", total));
                    OracleParameter outId = new OracleParameter(":orderId", OracleDbType.Decimal);
                    outId.Direction = ParameterDirection.Output;
                    outId.Precision = 10;
                    outId.Scale = 0;
                    insOrder.Parameters.Add(outId);
                    insOrder.ExecuteNonQuery();
                    long orderId = DbHelper.ToInt64(outId.Value);

                    // 4) 插入订单明细 + 扣减库存
                    foreach (CartItem item in cart)
                    {
                        OracleCommand insDetail = new OracleCommand(
                            "INSERT INTO OrderDetail (orderId, drinkId, quantity, subtotal) " +
                            "VALUES (:orderId, :drinkId, :quantity, :subtotal)", conn);
                        insDetail.Transaction = tran;
                        insDetail.Parameters.Add(DbHelper.P(":orderId", orderId));
                        insDetail.Parameters.Add(DbHelper.P(":drinkId", item.DrinkId));
                        insDetail.Parameters.Add(DbHelper.P(":quantity", item.Quantity));
                        insDetail.Parameters.Add(DbHelper.P(":subtotal", item.Subtotal));
                        insDetail.ExecuteNonQuery();

                        OracleCommand updStock = new OracleCommand(
                            "UPDATE Drink SET stock = stock - :quantity WHERE drinkId = :drinkId", conn);
                        updStock.Transaction = tran;
                        updStock.Parameters.Add(DbHelper.P(":quantity", item.Quantity));
                        updStock.Parameters.Add(DbHelper.P(":drinkId", item.DrinkId));
                        updStock.ExecuteNonQuery();
                    }

                    // 5) 提交事务
                    tran.Commit();
                    MessageBox.Show("下单成功！订单号：" + orderId + "\n总金额：" + total.ToString("0.00") + " 元",
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 清空购物车并刷新
                    cart.Clear();
                    RefreshCart();
                    LoadDrinks(cboCategory.Text);
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("下单失败，事务已回滚：" + ex.Message, "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 打开历史订单查询
        private void btnHistory_Click(object sender, EventArgs e)
        {
            using (OrderHistoryForm hist = new OrderHistoryForm())
            {
                hist.ShowDialog();
            }
        }

        // 退出登录，返回登录窗体
        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentPhone = null;
            Session.CurrentName = null;
            this.Close();
        }
    }

    /// <summary>购物车条目。</summary>
    public class CartItem
    {
        public int DrinkId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get { return Price * Quantity; } }
    }
}
