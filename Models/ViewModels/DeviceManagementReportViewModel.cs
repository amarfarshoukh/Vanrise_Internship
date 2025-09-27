using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace vanrise_internship.Models.ViewModels
{
    public class DeviceManagementReportViewModel
    {
        public string Device { get; set; }
        public string ClientType { get; set; }
        public int NumberOfClients { get; set; }
    }
}