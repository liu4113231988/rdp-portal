using System;

namespace RDP_Portal
{
    /// <summary>一次连接历史记录。</summary>
    public class ConnectionHistoryEntry
    {
        public int Id { get; set; }
        public int ProfileId { get; set; }
        public string ProfileName { get; set; } = "";
        public string Computer { get; set; } = "";
        public string ConnectedAt { get; set; } = "";
    }
}
