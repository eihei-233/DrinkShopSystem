/* ============================================================
   数据库大作业：饮品店点餐系统 数据库设计脚本 (DrinkShopDB.sql)
   目标数据库：Oracle XE（11g 及以上版本）
   运行方式：以 SQL*Plus 或 SQL Developer 打开本脚本执行

   设计要点：
     1) 满足第三范式(3NF)：
        - Users(用户)   ：主键 phone，其余属性完全函数依赖主键；
        - Drink(饮品)   ：主键 drinkId，其余属性完全函数依赖主键；
        - Orders(订单)  ：主键 orderId，phone 为外键引用 Users；
        - OrderDetail(订单明细)：联合主键(orderId, drinkId)，用于分解
          “订单—饮品”之间的多对多(M:N)联系（一个订单可含多个饮品，
          一个饮品可被多个订单购买）。
     2) 数据完整性约束：库存非负(stock>=0)、单价>0(price>0)、
        手机号11位数字、数量>0 等 CHECK 约束；
     3) 金额字段统一使用 NUMBER(10,2) 定点数，保证金额精度(不用 FLOAT)；
     4) 主键使用 SEQUENCE 生成，兼容 Oracle 11g(IDENTITY 列需 12c+)。
   ============================================================ */

/* ---------- 1. 清理旧对象（按依赖顺序：先子表后父表） ---------- */
DROP TABLE OrderDetail PURGE;
DROP TABLE Orders      PURGE;
DROP TABLE Drink       PURGE;
DROP TABLE Users       PURGE;
DROP SEQUENCE seq_drink;
DROP SEQUENCE seq_order;

/* ---------- 2. 用户表 Users ---------- */
-- 说明：Oracle 中 USER 为保留字，故物理表名使用复数 Users，
--       逻辑实体仍对应 E-R 图中的“用户(User)”。
CREATE TABLE Users (
    phone       VARCHAR2(11)  NOT NULL,          -- 手机号（主键）
    name        VARCHAR2(50)  NOT NULL,          -- 姓名
    address     VARCHAR2(200),                   -- 地址
    password    VARCHAR2(50)  NOT NULL,          -- 登录密码
    CONSTRAINT pk_users PRIMARY KEY (phone),
    CONSTRAINT chk_users_phone CHECK (REGEXP_LIKE(phone, '^[0-9]{11}$'))  -- 手机号11位数字
);

/* ---------- 3. 饮品表 Drink ---------- */
CREATE TABLE Drink (
    drinkId     NUMBER(10)    NOT NULL,          -- 饮品ID（主键）
    name        VARCHAR2(50)  NOT NULL,          -- 名称
    category    VARCHAR2(20)  NOT NULL,          -- 类型（奶茶/咖啡/果汁/茶饮等）
    price       NUMBER(10,2)  NOT NULL,          -- 单价（定点数，保留2位小数）
    stock       NUMBER(10)    DEFAULT 0 NOT NULL,-- 库存量
    CONSTRAINT pk_drink PRIMARY KEY (drinkId),
    CONSTRAINT chk_drink_price CHECK (price > 0),      -- 价格必须大于0
    CONSTRAINT chk_drink_stock CHECK (stock >= 0)      -- 库存不能为负数
);

/* ---------- 4. 订单表 Orders ---------- */
CREATE TABLE Orders (
    orderId      NUMBER(10)   NOT NULL,          -- 订单ID（主键）
    phone        VARCHAR2(11) NOT NULL,          -- 下单用户手机号（外键）
    orderTime    DATE         DEFAULT SYSDATE NOT NULL, -- 下单时间
    totalAmount  NUMBER(10,2) NOT NULL,          -- 订单总金额
    CONSTRAINT pk_orders PRIMARY KEY (orderId),
    CONSTRAINT fk_orders_user FOREIGN KEY (phone) REFERENCES Users(phone),
    CONSTRAINT chk_orders_amount CHECK (totalAmount >= 0)
);

/* ---------- 5. 订单明细表 OrderDetail（关联实体，分解 M:N） ---------- */
CREATE TABLE OrderDetail (
    orderId     NUMBER(10)   NOT NULL,           -- 订单ID（外键，联合主键之一）
    drinkId     NUMBER(10)   NOT NULL,           -- 饮品ID（外键，联合主键之一）
    quantity    NUMBER(10)   NOT NULL,           -- 购买数量
    subtotal    NUMBER(10,2) NOT NULL,           -- 小计 = 单价 × 数量
    CONSTRAINT pk_orderdetail PRIMARY KEY (orderId, drinkId),
    CONSTRAINT fk_od_order FOREIGN KEY (orderId) REFERENCES Orders(orderId),
    CONSTRAINT fk_od_drink FOREIGN KEY (drinkId) REFERENCES Drink(drinkId),
    CONSTRAINT chk_od_qty      CHECK (quantity > 0),
    CONSTRAINT chk_od_subtotal CHECK (subtotal >= 0)
);

/* ---------- 6. 序列（用于生成主键，兼容 11g） ---------- */
CREATE SEQUENCE seq_drink START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE seq_order START WITH 1 INCREMENT BY 1 NOCACHE;

/* ---------- 7. 示例数据 ---------- */
-- 示例用户（手机号：13800138000，密码：123456）
INSERT INTO Users (phone, name, address, password)
VALUES ('13800138000', '张三', '北京市海淀区中关村大街1号', '123456');

-- 示例饮品
INSERT INTO Drink (drinkId, name, category, price, stock) VALUES (seq_drink.NEXTVAL, '珍珠奶茶',   '奶茶', 15.00, 100);
INSERT INTO Drink (drinkId, name, category, price, stock) VALUES (seq_drink.NEXTVAL, '波霸奶茶',   '奶茶', 16.00, 100);
INSERT INTO Drink (drinkId, name, category, price, stock) VALUES (seq_drink.NEXTVAL, '美式咖啡',   '咖啡', 18.00, 80);
INSERT INTO Drink (drinkId, name, category, price, stock) VALUES (seq_drink.NEXTVAL, '拿铁咖啡',   '咖啡', 20.00, 80);
INSERT INTO Drink (drinkId, name, category, price, stock) VALUES (seq_drink.NEXTVAL, '鲜榨橙汁',   '果汁', 12.00, 60);
INSERT INTO Drink (drinkId, name, category, price, stock) VALUES (seq_drink.NEXTVAL, '西瓜汁',     '果汁', 13.00, 60);
INSERT INTO Drink (drinkId, name, category, price, stock) VALUES (seq_drink.NEXTVAL, '柠檬红茶',   '茶饮', 10.00, 90);
INSERT INTO Drink (drinkId, name, category, price, stock) VALUES (seq_drink.NEXTVAL, '蜂蜜柚子茶', '茶饮', 14.00, 70);

COMMIT;
