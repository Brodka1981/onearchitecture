using System;
using Aruba.ImportTool.Interfaces;
using Aruba.ImportTool.Mappers;
using Aruba.ImportTool.Models;
using System.Security;
using System.IO;

namespace Aruba.ImportTool
{
    public class ServerDedicatiImporter<Tin, Tout> where Tin: class, IImporter, new() where Tout: class, IExporter, new()
    {
        private Tin importer;
        private Tout exporter;

        public ServerDedicatiImporter(Tin importer, Tout exporter)
        {
            this.importer = importer;
            this.exporter = exporter;
        }

        public void Run()
        {
            ExportResult result;
            try
            {
                result = importer.Execute();
            }
            catch (ImporterException ex)
            {
                throw new ImporterException("Input data error", ex);
            }
            catch (SecurityException ex)
            {
                throw new ImporterException("Insufficient permissions to access input file", ex);
            }
            catch (IOException ex)
            {
                throw new ImporterException("Cannot access input file", ex);
            }
            catch (Exception ex)
            {
                throw new ImporterException("General exception encountered during import phase", ex);
            }

            var baseConfigurationMapper = new BaseConfigurationMapper();
            result.MappedBaseConfigurations = baseConfigurationMapper.GetBaseConfiguration(result.BaseConfigurations);

            var catalogRuleMapper = new CatalogRuleMapper();
            result.CatalogRules = catalogRuleMapper.MapApplicabilityVerifier(result.CatalogRules);

            var priceModifierMapper = new PriceModifierMapper();
            result.CustomPriceModifiers = priceModifierMapper.MapPriceModifiers(result.CustomPriceModifiers);

            try
            {
                exporter.Execute(result);
            }
            catch(ExporterException ex)
            {
                throw new ExporterException("Output data error", ex);
            }
            catch (SecurityException ex)
            {
                throw new ExporterException("Insufficient permissions to access output file", ex);
            }
            catch (IOException ex)
            {
                throw new ExporterException("Cannot access output file", ex);
            }
            catch (Exception ex)
            {
                throw new ExporterException("General exception encountered during export phase", ex);
            }
        }
    }
}