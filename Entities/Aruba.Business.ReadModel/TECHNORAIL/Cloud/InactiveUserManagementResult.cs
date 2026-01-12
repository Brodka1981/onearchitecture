using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class InactiveUserManagementResult
    {
        public Dictionary<int, List<string>> LogByUserId { get; set; } = new Dictionary<int, List<string>>();

        public void AddLog(int userId, string message)
        {
            List<string> logList; 
            
            if (!LogByUserId.TryGetValue(userId, out logList))
            {
                logList = new List<string>();
                LogByUserId[userId] = logList;
            }

            logList.Add(message);
        }
    }
}
