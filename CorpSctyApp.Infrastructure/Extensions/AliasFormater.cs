using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure.Extensions
{
    public class AliasFormater
    {
        public static string FriendlyAlias(string _url)
        {
            _url = _url.Replace("/", "||");
            _url = _url.Replace(" ", "_");
            return _url;
        }
    }
}
