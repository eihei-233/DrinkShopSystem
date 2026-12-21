# 饮品店点餐系统（数据库大作业）

基于 **Oracle** + **C#（WinForms）** 的饮品店点餐系统，实现用户注册、登录、饮品菜单与点单、历史订单查询等完整功能。

## 技术栈

- 数据库：Oracle（本机用 Docker 运行 Oracle 26ai Free，PDB 服务名 `FREEPDB1`）
- 客户端：C# / .NET Framework 4.7.2 / Windows Forms
- 数据访问：ODP.NET（`Oracle.ManagedDataAccess`）
- 数据库设计：满足第三范式（3NF），含主键 / 外键 / CHECK 约束；金额使用定点数 `NUMBER(10,2)` 保证精度；全部 SQL 采用参数化查询防止注入

## 目录结构

```
├── DrinkShopDB.sql        # 建库脚本：4 张表 + 序列 + 示例数据（3NF + 完整性约束）
├── 实验报告.md             # 实验报告（E-R 图、表结构、功能与逻辑说明）
└── testt/                  # C# WinForms 客户端工程
    ├── testt.sln
    └── testt/
        ├── Program.cs          # 入口
        ├── DbHelper.cs         # 数据访问层（参数化查询、事务）
        ├── Session.cs          # 会话状态
        ├── LoginForm.cs        # A.1 用户登录
        ├── RegisterForm.cs     # A.2 用户注册
        ├── MenuForm.cs         # B 饮品菜单与点单
        ├── OrderHistoryForm.cs # C 历史订单查询
        └── build.bat           # 无需 VS 的一键编译脚本
```

## 快速开始

### 1. 准备数据库（Docker）

```bash
docker start oracle-free    # 启动 Oracle 容器
```

> 连接串在 `testt/testt/DbHelper.cs` 的 `ConnString` 中。请把其中的 `your_username` / `your_password` 替换为你实际的数据库账号和密码，服务名为 `FREEPDB1`。

首次建库：以你的数据库账号执行 `DrinkShopDB.sql`。

### 2. 运行

- **方式一（推荐，标准）**：用 Visual Studio 打开 `testt/testt.sln`，还原 NuGet 包后 F5 运行。
- **方式二（无需 VS）**：运行 `testt/testt/build.bat` 编译，然后双击 `testt/testt/bin/DrinkShop.exe`。

### 3. 登录

示例账号：手机号 `13800138000`，密码 `123456`。

## 功能

- **用户登录**：手机号 + 密码，参数化查询验证
- **用户注册**：手机号格式校验（11 位数字）、查重、插入用户
- **饮品菜单与点单**：展示与按类型筛选饮品、加入购物车、事务结算下单（含库存校验、防并发超卖）
- **历史订单查询**：查看当前用户历史订单及饮品明细
