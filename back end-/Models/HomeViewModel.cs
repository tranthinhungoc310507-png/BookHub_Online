using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace back_end_.Models
{
    public class HomeViewModel
    {
        public List<Categories> DanhMuc { get; set; }
        public List<Books> SachNoiBat { get; set; }
    }
}