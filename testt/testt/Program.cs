using System;
using System.Windows.Forms;

namespace testt
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // 以“用户登录”窗体作为启动窗体
            Application.Run(new LoginForm());
        }
    }
}
