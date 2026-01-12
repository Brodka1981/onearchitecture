using System;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Connectivity
{
    public class FiberMigrationCodeInfoUtility
    {
        private const int CodeMinLength = 15;

        private const int CowIndex = 0;
        private const int CorIndex = 3;
        private const int CowLength = 3;
        private const int CosLength = 3;
        private const int CtrlLength = 1;

        private readonly string[] OpenFiberCosValues = (ConfigurationManager.AppSettings.Get("Fiber.OpenFiberMigrationCodeCosValues") ?? "OFA;OFB")
            .Split(';')
            .Select(cow => cow.Trim())
            .Where(cow => !string.IsNullOrEmpty(cow))
            .ToArray();

        private readonly Olo2olo.ApiClient olo2oloApiClient = new Olo2olo.ApiClient();

        public ReadModel.FiberServiceMigrationCodeInfoResult GetCodeInfo(string code)
        {
            ParsedCode parsedCode = ParseCode(code);
            if (parsedCode == null) return new ReadModel.FiberServiceMigrationCodeInfoResult { IsValid = false };

            Olo2olo.ApiResult<bool?> migrationCodeCheckResult = olo2oloApiClient.CheckMigrationCode(parsedCode.Cow, parsedCode.Cor, parsedCode.Checksum);
            if (migrationCodeCheckResult.ResultData == null)
            {
                migrationCodeCheckResult.EnsureSuccess();
            }

            bool isValid = migrationCodeCheckResult.ResultData.Value;

            return new ReadModel.FiberServiceMigrationCodeInfoResult
            {
                CowCode = parsedCode.Cow,
                CorCode = parsedCode.Cor,
                CosCode = parsedCode.Cos,
                Checksum = parsedCode.Checksum,

                Provider = isValid && OpenFiberCosValues.Contains(parsedCode.Cos, StringComparer.InvariantCultureIgnoreCase) ? ReadModel.Enums.FiberServiceProvider.OpenFiber : ReadModel.Enums.FiberServiceProvider.Unknown,

                IsValid = isValid,
                ValidationDetails = !isValid ? migrationCodeCheckResult.FaultMessage : null
            };
        }

        private ParsedCode ParseCode(string code)
        {
            code = code?.Replace(" ", "").ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(code) || code.Length < CodeMinLength) return null;

            int middlePartLength = code.Length - CowLength - CtrlLength;   // COR + COS
            int ctrlIndex = code.Length - CtrlLength;

            string middlePart = Regex.Replace(code.Substring(CorIndex, middlePartLength), @"[^A-Z0-9]*$", "");
            int corLength = middlePart.Length - CosLength;
            int cosIndex = middlePart.Length - CosLength;
            if (corLength < 0 || cosIndex < 0) return null;

            return new ParsedCode
            {
                Cow = code.Substring(CowIndex, CowLength),
                Cor = middlePart.Substring(0, corLength),
                Cos = middlePart.Substring(cosIndex),
                Checksum = code.Substring(ctrlIndex)
            };
        }

        internal class ParsedCode
        {
            public string Cow { get; set; }
            public string Cor { get; set; }
            public string Cos { get; set; }
            public string Checksum { get; set; }
        }
    }
}