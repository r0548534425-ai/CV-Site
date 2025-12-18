using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace Portfolio.Services
{
    public class PortfolioItem
    {
        public string Name { get; set; }
        public int Stars { get; set; }
        public DateTime? LastCommit { get; set; }
        public string Url { get; set; }
        public List<string> Languages { get; set; }
    }
}
