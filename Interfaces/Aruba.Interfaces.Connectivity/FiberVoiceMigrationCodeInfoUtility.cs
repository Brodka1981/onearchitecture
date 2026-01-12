using Aruba.Business.ReadModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Connectivity
{
    public class FiberVoiceMigrationCodeInfoUtility
    {
        private const int CodeMinLength = 13;

        private const int CowIndex = 0;
        private const int CorIndex = 3;
        private const int CowLength = 3;
        private const int CosLength = 3;
        private const int CtrlLength = 1;

        private const int AlgorithmModule = 26;

        private static Dictionary<char, int> OddPosition = new Dictionary<char, int>
        {
            { '0', 1 },
            { '1', 0 },
            { '2', 5 },
            { '3', 7 },
            { '4', 9 },
            { '5', 13 },
            { '6', 15 },
            { '7', 17 },
            { '8', 19 },
            { '9', 21 },
            { 'A', 1 },
            { 'B', 0 },
            { 'C', 5 },
            { 'D', 7 },
            { 'E', 9 },
            { 'F', 13 },
            { 'G', 15 },
            { 'H', 17 },
            { 'I', 19 },
            { 'J', 21 },
            { 'K', 2 },
            { 'L', 4 },
            { 'M', 18 },
            { 'N', 20 },
            { 'O', 11 },
            { 'P', 3 },
            { 'Q', 6 },
            { 'R', 8 },
            { 'S', 12 },
            { 'T', 14 },
            { 'U', 16 },
            { 'V', 10 },
            { 'W', 22 },
            { 'X', 25 },
            { 'Y', 24 },
            { 'Z', 23 }
        };

        public FiberServiceVoiceMigrationCodeInfoResult GetCodeInfo(string migrationCode)
        {
            var result = new FiberServiceVoiceMigrationCodeInfoResult
            {
                IsValid = false
            };

            var parsedCode = ParseCode(migrationCode);
            if (parsedCode != null)
            {
                var parsedCodeCowCor = parsedCode.Cow + parsedCode.Cor;

                int sum = 0;
                for (int i = 1; i <= parsedCodeCowCor.Length; i++)
                {
                    if (i % 2 == 0)
                    {
                        sum += CalculateEvenPosition(parsedCodeCowCor[i - 1]);
                    }
                    else
                    {
                        sum += CalculateOddPosition(parsedCodeCowCor[i - 1]);
                    }
                }                

                result.IsValid = parsedCode.Checksum == CalculateRemainderChar(sum % AlgorithmModule).ToString();
            }

            return result;
        }

        private FiberMigrationCodeInfoUtility.ParsedCode ParseCode(string code)
        {
            code = code?.Replace(" ", "").ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(code) || code.Length < CodeMinLength) return null;

            int middlePartLength = code.Length - CowLength - CtrlLength;   // COR + COS
            int ctrlIndex = code.Length - CtrlLength;

            string middlePart = Regex.Replace(code.Substring(CorIndex, middlePartLength), @"[^A-Z0-9]*$", "");
            int corLength = middlePart.Length - CosLength;
            int cosIndex = middlePart.Length - CosLength;
            if (corLength < 0 || cosIndex < 0) return null;

            return new FiberMigrationCodeInfoUtility.ParsedCode
            {
                Cow = code.Substring(CowIndex, CowLength),
                Cor = middlePart.Substring(0, corLength),
                Cos = middlePart.Substring(cosIndex),
                Checksum = code.Substring(ctrlIndex)
            };
        }         

        private int CalculateOddPosition(char c)
        {
            return OddPosition[c];
        }

        private char CalculateRemainderChar(int v)
        {
            return (char)(v + 65);
        }

        private int CalculateEvenPosition(char c)
        {
            if (char.IsDigit(c))
            {
                return (int)c - 48;
            }
            else
            {
                return (int)c - 65;
            }
        }
    }
}
