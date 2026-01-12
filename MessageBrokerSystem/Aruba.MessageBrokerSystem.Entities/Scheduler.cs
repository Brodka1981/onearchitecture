using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class Scheduler
    {
        public int SchedulerID { get; set; }
        public string Name { get; set; }
        public int ConsoleID { get; set; }
        public int CompanyID { get; set; }
        public int BrandID { get; set; }
        public string Login { get; set; }
        public string WorkflowClassAssembly { get; set; }
        public string WorkflowClassName { get; set; }
        public string MessageBrokerRequest { get; set; }
        public bool Enabled { get; set; }
        public DateTime InitialDate { get; set; }
        public DateTime? NextDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? LastExecutionDate { get; set; }
        public string UM { get; set; }
        public int NextQuantity { get; set; }
        public bool? IsRunning { get; set; }
        public int? CurrentSchedulerExecutionsID { get; set; }
        public int? DeltaTryExecutionQuantity { get; set; }
        public string DeltaTryExecutionUM { get; set; }
        public TimeSpan? DeltaTryExecution { 
            get 
            {
                try 
                {                     
                    if (DeltaTryExecutionUM == null || DeltaTryExecutionQuantity == null)
                    {
                        return null;
                    }

                    //Try to calculate the TimeSpan of delta
                    int days = 0;
                    int hours = 0;
                    int minutes = 0;
                    int seconds = 0;

                    if (DeltaTryExecutionUM.Equals("MI", StringComparison.InvariantCultureIgnoreCase))   //Minutes
                        minutes = DeltaTryExecutionQuantity.Value;
                    else if (DeltaTryExecutionUM.Equals("HH", StringComparison.InvariantCultureIgnoreCase))  //Hours
                        hours = DeltaTryExecutionQuantity.Value;
                    else if (DeltaTryExecutionUM.Equals("DD", StringComparison.InvariantCultureIgnoreCase))  //Days
                        days = DeltaTryExecutionQuantity.Value;
                    else if (DeltaTryExecutionUM.Equals("WW", StringComparison.InvariantCultureIgnoreCase))  //Weeks
                        days = DeltaTryExecutionQuantity.Value * 7;
                    else if (DeltaTryExecutionUM.Equals("MM", StringComparison.InvariantCultureIgnoreCase))  //Months
                        days = DeltaTryExecutionQuantity.Value * 30;
                    else if (DeltaTryExecutionUM.Equals("YY", StringComparison.InvariantCultureIgnoreCase))  //Years
                        days = DeltaTryExecutionQuantity.Value * 365;                    

                    return new TimeSpan(days,hours,minutes,seconds);
                }
                catch
                { 
                    return null; 
                }
            } 
        }

        public SchedulerExecutions NewSchedulerExecutions()
        {
            return new SchedulerExecutions() 
                {
                    SchedulerID = SchedulerID,
                    StartDate = DateTime.Now,
                    WorkflowClassAssembly = WorkflowClassAssembly,
                    WorkflowClassName = WorkflowClassName,
                    MessageBrokerRequest = MessageBrokerRequest
                };
        }
    }
}
