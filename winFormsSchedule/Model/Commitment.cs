using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace winFormsSchedule.Model
{
    public class Commitment
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Descr { get; set; }
        public DateTime TimeDate { get; set; }

    }
}
