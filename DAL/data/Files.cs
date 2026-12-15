using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.data
{
    internal class Files
    {
        public int Id { get; set; }
        public string FilePath { get; set; }
        public int type { get; set; } // 1 = image, 2 = video, 3 = link for Portfolio
        public int BusinessId { get; set; }
        public Business Business { get; set; }

    }
}
