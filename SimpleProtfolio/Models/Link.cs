using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SimpleProtfolio.Models
{
    public class Link
    {
        public string Website { get; set; }
        public string Username { get; set; }
        public string Url { get; set; }

        public Link(string website, string username, string url) { 
            Website = website;
            Username = username;
            Url = url;
        }
    }
}
