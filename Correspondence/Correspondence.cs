using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Correspondence:Identity
    {
        public int collectionid { get; set; }
        public int detailid { get; set; }
        public Company? Company { get; set; }
        public Employee? Employee { get; set; }
        public Identity? Sender { get; set; }
        public Identity? Recipient { get; set; }
        public DateTime? Date { get; set; } = null;
        public string? Subject { get; set; }
        public string? Protocol { get; set; }
        public string? Reference { get; set; }
        public string? Text { get; set; }
        public List<SaveDto>? Attachments { get; set; }
        public List<Identity>? Related { get; set; }
        public object? DetailObject { get; set; }

    }

}
