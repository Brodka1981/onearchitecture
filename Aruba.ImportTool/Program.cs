using System;
using System.Collections.Generic;
using System.Configuration;
using Aruba.ImportTool.Exporters;
using Aruba.ImportTool.Importers;
using log4net;

[assembly: log4net.Config.XmlConfigurator(Watch = true)]
namespace Aruba.ImportTool
{
    class Program
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(Program));

        static void Main(string[] args)
        {
            logger.Info("Import started");

            string inputPathExcel = ConfigurationManager.AppSettings["InputPathExcel"];
            string outputPathSql = ConfigurationManager.AppSettings["OutputPathSql"];
            string brandID = ConfigurationManager.AppSettings["BrandID"];
            string companyID = ConfigurationManager.AppSettings["CompanyID"];
            string priceListCode = ConfigurationManager.AppSettings["PriceListCode"];
            string priceListBeginDate = ConfigurationManager.AppSettings["PriceListBeginDate"];
            string productCategoryCode = ConfigurationManager.AppSettings["ProductCategoryCode"];


            if (args.Length == 4)
            {
                inputPathExcel = args[0];
                outputPathSql = args[1];
                brandID = args[2];
                companyID = args[3];
            }

            if (args.Length == 5)
            {
                inputPathExcel = args[0];
                outputPathSql = args[1];
                brandID = args[2];
                companyID = args[3];
                priceListCode = args[4];
            }

            ExcelImporter excelImporter = new ExcelImporter();
            excelImporter.Params = new Dictionary<string, object>();
            excelImporter.Params.Add("InputPath", inputPathExcel);

            SqlExporter sqlExporter = new SqlExporter();
            sqlExporter.Params = new Dictionary<string, object>();
            sqlExporter.Params.Add("OutputPath", outputPathSql);
            sqlExporter.Params.Add("BrandID", brandID);
            sqlExporter.Params.Add("CompanyID", companyID);
            sqlExporter.Params.Add("PriceListCode", priceListCode);
            sqlExporter.Params.Add("PriceListBeginDate", priceListBeginDate);
            sqlExporter.Params.Add("ProductCategoryCode", productCategoryCode);

            ServerDedicatiImporter<ExcelImporter, SqlExporter> serverDedicatiImporter = new ServerDedicatiImporter<ExcelImporter, SqlExporter>(excelImporter, sqlExporter);

            try
            {
                serverDedicatiImporter.Run();
                logger.Info("Import finished successfully");
            }
            catch (Exception ex)
            {
                logger.InfoFormat("{0}. Details: {1}", ex.Message, ex.InnerException.Message);
                logger.Info("Import terminated because of error");
            }
        }
    }
}