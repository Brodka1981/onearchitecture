using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses
{

    public class GetUserData
    {
        public int id { get; set; }
        public int uid { get; set; }
        public string username { get; set; }
        public string unixhash { get; set; }
        public string smbhash { get; set; }
        public string home { get; set; }
        public string shell { get; set; }
        public string full_name { get; set; }
        public bool builtin { get; set; }
        public bool smb { get; set; }
        public bool password_disabled { get; set; }
        public bool locked { get; set; }
        public List<string> sudo_commands { get; set; }
        public List<object> sudo_commands_nopasswd { get; set; }
        public Attributes attributes { get; set; }
        public object email { get; set; }
        public Group group { get; set; }
        public List<int> groups { get; set; }
        public object sshpubkey { get; set; }
        public bool immutable { get; set; }
        public bool local { get; set; }
        public bool id_type_both { get; set; }
        public object nt_name { get; set; }
        public object sid { get; set; }

        public class Attributes
        {
            public Preferences preferences { get; set; }
        }

        public class Col
        {
            public string name { get; set; }
            public string prop { get; set; }
            public bool? showLockedStatus { get; set; }
            public bool? checkbox { get; set; }
        }

        public class Group
        {
            public int id { get; set; }
            public int bsdgrp_gid { get; set; }
            public string bsdgrp_group { get; set; }
            public bool bsdgrp_builtin { get; set; }
            public List<object> bsdgrp_sudo_commands { get; set; }
            public List<object> bsdgrp_sudo_commands_nopasswd { get; set; }
            public bool bsdgrp_smb { get; set; }
        }

        public class Preferences
        {
            public string userTheme { get; set; }
            public string dateFormat { get; set; }
            public string timeFormat { get; set; }
            public SidenavStatus sidenavStatus { get; set; }
            public List<TableDisplayedColumn> tableDisplayedColumns { get; set; }
            public bool hideBuiltinUsers { get; set; }
            public bool hideBuiltinGroups { get; set; }
            public bool showSnapshotExtraColumns { get; set; }
            public bool rebootAfterManualUpdate { get; set; }
            public bool autoRefreshReports { get; set; }
        }

        public class SidenavStatus
        {
            public bool isOpen { get; set; }
            public string mode { get; set; }
            public bool isCollapsed { get; set; }
            public string type { get; set; }
        }

        public class TableDisplayedColumn
        {
            public string title { get; set; }
            public List<Col> cols { get; set; }
        }
    }
}
