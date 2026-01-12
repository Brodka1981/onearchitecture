using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WFEvent
{
    public static class EventDal
    {
        private static string _connectionString;
        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                    _connectionString = ConfigurationManager.ConnectionStrings["ArubaMessageBroker"].ConnectionString;
                return _connectionString;
            }
        }

        public static int? InsertEventRaised(EventRaised eventRaised)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_EventRaised_Insert @EventName, @MessageID, @IsProcessed, @IsProcessing, @CompanyCode, @BrandCode, @UserName, @Controller, @Action, @StartDate, @EndDate, @AppName, @ClientIP, @RequestID, @SessionID, @Version, @HasError, @Error";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@EventName", eventRaised.EventName);
                    command.Parameters.AddParameter("@MessageID", eventRaised.MessageID);
                    command.Parameters.AddParameter("@IsProcessed", eventRaised.IsProcessed);
                    command.Parameters.AddParameter("@IsProcessing", eventRaised.IsProcessing);
                    command.Parameters.AddParameter("@CompanyCode", eventRaised.CompanyCode);
                    command.Parameters.AddParameter("@BrandCode", eventRaised.BrandCode);
                    command.Parameters.AddParameter("@UserName", eventRaised.UserName);
                    command.Parameters.AddParameter("@Controller", eventRaised.Controller);
                    command.Parameters.AddParameter("@Action", eventRaised.Action);
                    command.Parameters.AddParameter("@StartDate", eventRaised.StartDate);
                    command.Parameters.AddParameter("@EndDate", eventRaised.EndDate);
                    command.Parameters.AddParameter("@AppName", eventRaised.AppName);
                    command.Parameters.AddParameter("@ClientIP", eventRaised.ClientIP);
                    command.Parameters.AddParameter("@RequestID", eventRaised.RequestID);
                    command.Parameters.AddParameter("@SessionID", eventRaised.SessionID);
                    command.Parameters.AddParameter("@Version", eventRaised.Version);
                    command.Parameters.AddParameter("@HasError", eventRaised.HasError);
                    command.Parameters.AddParameter("@Error", eventRaised.Error);
                    

                    using (var r = command.ExecuteReader())
                    {
                        if (r.Read())
                            return r["EventRaisedID"].ToIntNull();
                        else
                            throw new Exception("Error in insert EventRaised, EventRaisedID is null");
                    }
                }
            }
        }

        public static void UpdateEventRaised(EventRaised eventRaised)
        {
            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_EventRaised_Update @EventRaisedID, @EventName, @MessageID, @IsProcessed, @IsProcessing, @CompanyCode, @BrandCode, @UserName, @Controller, @Action, @StartDate, @EndDate, @AppName, @ClientIP, @RequestID, @SessionID, @Version, @HasError, @Error";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@EventRaisedID", eventRaised.EventRaisedID);
                    command.Parameters.AddParameter("@EventName", eventRaised.EventName);
                    command.Parameters.AddParameter("@MessageID", eventRaised.MessageID);
                    command.Parameters.AddParameter("@IsProcessed", eventRaised.IsProcessed);
                    command.Parameters.AddParameter("@IsProcessing", eventRaised.IsProcessing);
                    command.Parameters.AddParameter("@CompanyCode", eventRaised.CompanyCode);
                    command.Parameters.AddParameter("@BrandCode", eventRaised.BrandCode);
                    command.Parameters.AddParameter("@UserName", eventRaised.UserName);
                    command.Parameters.AddParameter("@Controller", eventRaised.Controller);
                    command.Parameters.AddParameter("@Action", eventRaised.Action);
                    command.Parameters.AddParameter("@StartDate", eventRaised.StartDate);
                    command.Parameters.AddParameter("@EndDate", eventRaised.EndDate);
                    command.Parameters.AddParameter("@AppName", eventRaised.AppName);
                    command.Parameters.AddParameter("@ClientIP", eventRaised.ClientIP);
                    command.Parameters.AddParameter("@RequestID", eventRaised.RequestID);
                    command.Parameters.AddParameter("@SessionID", eventRaised.SessionID);
                    command.Parameters.AddParameter("@Version", eventRaised.Version);
                    command.Parameters.AddParameter("@HasError", eventRaised.HasError);
                    command.Parameters.AddParameter("@Error", eventRaised.Error);

                    var affectedRows = command.ExecuteNonQuery();
                }
            }
        }

        public static List<EventSubscriber> GetEventSubscribers(int eventRaisedID)
        {
            var items = new List<EventSubscriber>();

            using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    string query = "exec USP_GetEventSubscribers @EventRaisedID";
                    command.CommandText = query;

                    command.Parameters.AddParameter("@EventRaisedID", eventRaisedID);
                    
                    using (var r = command.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            items.Add(new EventSubscriber() 
                            {
                                EventName = r["EventName"].ToStringEx(),
                                SubscriberID = r["SubscriberID"].ToInt(),
                                CompanyCode = r["CompanyCode"].ToStringEx(),
                                BrandCode = r["BrandCode"].ToStringEx(),
                                UserName = r["UserName"].ToStringEx(),
                                WorkflowClassAssembly = r["WorkflowClassAssembly"].ToStringEx(),
                                WorkflowClassName = r["WorkflowClassName"].ToStringEx()
                            });
                        }
                    }
                }
            }
            return items;
        }

        private static void AddParameter(this SqlParameterCollection parameters, string name, object value)
        {
            if (value != null)
                parameters.AddWithValue(name, value);
            else
                parameters.AddWithValue(name, DBNull.Value);
        }
    }
}
