using System;

namespace testt
{
    /// <summary>
    /// 全局会话状态：保存当前登录用户信息。
    /// </summary>
    public static class Session
    {
        /// <summary>当前登录用户的手机号（主键）。</summary>
        public static string CurrentPhone { get; set; }

        /// <summary>当前登录用户的姓名。</summary>
        public static string CurrentName { get; set; }
    }
}
