using System;
using System.Collections.Generic;
using Aruba.ImportTool.Models;

namespace Aruba.ImportTool.Interfaces
{
    public interface IExporter
    {
        void Execute(ExportResult exportResult);
        Dictionary<String, Object> Params { get; set; }
    }
}