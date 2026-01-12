using System;
using System.Collections.Generic;
using Aruba.ImportTool.Models;

namespace Aruba.ImportTool.Interfaces
{
    public interface IImporter
    {
        ExportResult Execute();
        Dictionary<String, Object> Params { get; set; }
    }
}