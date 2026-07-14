using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Streamfy.Infrastructure.Payments.Models
{
    public class SourceData
    {
        public string Pan { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string SubType { get; set; } = string.Empty;
    }
}
