using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cs_http_requests
{
    internal class Response
    {
        public string Status {  get; set; }
        public string Code {  get; set; }
        public List<Person> Results {  get; set; }
    }
}
