using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace SailwindLocal
{
    public static class Words
    {
        static readonly Dictionary<string,string> exact = new Dictionary<string,string>(StringComparer.Ordinal);
        static readonly Dictionary<string,string> folded = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        static readonly Dictionary<string,string> terms = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        static readonly List<KeyValuePair<Regex,string>> rules = new List<KeyValuePair<Regex,string>>();
        static readonly List<KeyValuePair<string,string>> fragments = new List<KeyValuePair<string,string>>();
        static readonly Dictionary<string,string> cache = new Dictionary<string,string>();
        static Regex compound;
        public static bool Russian {get; private set;}
        static string Field(BinaryReader r) { return Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32())); }
        public static void Load(string file)
        {
            using (var r = new BinaryReader(File.OpenRead(file)))
            {
                if (r.ReadInt32() != 1) throw new InvalidDataException(file);
                for (int group=0; group<4; group++)
                {
                    int count = r.ReadInt32();
                    for (int i=0; i<count; i++)
                    {
                        string key=Field(r), value=Field(r);
                        switch(group)
                        {
                            case 0: exact[key]=value; folded[key]=value; break;
                            case 1: rules.Add(new KeyValuePair<Regex,string>(new Regex(key,RegexOptions.CultureInvariant|RegexOptions.IgnoreCase),value)); break;
                            case 2: fragments.Add(new KeyValuePair<string,string>(key,value)); break;
                            case 3: terms[key]=value; break;
                        }
                    }
                }
            }
            var keys = new List<string>(terms.Keys);
            keys.Sort((a,b)=>b.Length.CompareTo(a.Length));
            compound = new Regex(@"(?<![\p{L}0-9_])(?:" + string.Join("|",keys.ConvertAll(Regex.Escape).ToArray()) + @")(?![\p{L}0-9_])",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        }
        public static void SetLanguage(bool ru) { Russian=ru; cache.Clear(); }
        // Keep long source passages out of the translation files.
        static bool Lookup(string input, bool ignoreCase, out string value)
        {
            if (exact.TryGetValue(input,out value)) return true;
            if (ignoreCase && folded.TryGetValue(input,out value)) return true;
            if (input.Length<=100) return false;
            using (var sha=SHA256.Create())
            {
                var bytes=sha.ComputeHash(Encoding.UTF8.GetBytes(input.ToUpperInvariant()));
                string key="sha256:"+BitConverter.ToString(bytes).Replace("-","").ToLowerInvariant();
                return exact.TryGetValue(key,out value);
            }
        }

        static string TranslatePart(string input)
        {
            string value;
            if (Lookup(input,true,out value)) return value;
            string core=input.Trim();
            if (core.Length==0) return input;
            if (!Lookup(core,true,out value))
            {
                foreach (var rule in rules)
                {
                    Match m=rule.Key.Match(core);
                    if (!m.Success) continue;
                    value=m.Result(rule.Value);
                    break;
                }
                if (value==null) value=core;
                value=compound.Replace(value,m=>terms[m.Value]);
            }
            int start=input.IndexOf(core,StringComparison.Ordinal);
            return input.Substring(0,start)+value+input.Substring(start+core.Length);
        }
        public static string Display(string input)
        {
            if (string.IsNullOrEmpty(input) || compound==null) return input;
            string value;
            if (cache.TryGetValue(input,out value)) return value;
            value=input;
            if (Russian && !Lookup(input,false,out value))
            {
                value=input;
                // Full multiline templates (for example, salvage) take precedence over pieces.
                bool matched=false;
                if (input.IndexOf('\n')>=0)
                    foreach (var rule in rules)
                    {
                        if (rule.Key.ToString().IndexOf(@"\n",StringComparison.Ordinal)<0) continue;
                        var match=rule.Key.Match(input);
                        if (match.Success) { value=match.Result(rule.Value); matched=true; break; }
                    }
                if (!matched)
                {
                    foreach (var f in fragments)
                        if (value.IndexOf(f.Key,StringComparison.Ordinal)>=0) value=value.Replace(f.Key,f.Value);
                    string[] lines=value.Split('\n');
                    for (int i=0;i<lines.Length;i++) lines[i]=TranslatePart(lines[i]);
                    value=string.Join("\n",lines);
                }
            }
            value=Metric.Annotate(value,Russian);
            if (cache.Count>=8192) cache.Clear();
            cache[input]=value;
            return value;
        }
    }

    public static class Metric
    {
        // A plain mile in Sailwind's shipping contracts is a nautical mile.
        const string unit = @"(?>nautical[ -]+miles?|statute[ -]+miles?|land[ -]+miles?|(?:мор(?:ская|ские|ских|ской|скую|\.)|сух(?:опутн(?:ая|ые|ых|ую|ой)|\.))[\p{Zs}]*мил(?:ь|я|и|ю)|фут(?:ов|а|ы)?|feet|foot|ft\.?|n\.?mi\.?|nm|miles?|mi\.?|мил(?:ь|я|и|ю))";
        const string number = @"[+−-]?(?:\d+(?:[ \u00a0\u202f]\d+)?/\d+|\d+(?:[.,]\d+|[ \u00a0\u202f]\d{3}(?!\d))*)";
        const string alreadyMetric = @"(?!\.?[\p{Zs}]*\(\s*[+−\d.,\s–—-]+(?:к?м|k?m)\s*\))";
        const string speed = @"(?![\p{Zs}]*/)(?![\p{Zs}]+(?:per|an?|в|за)[\p{Zs}]+(?:s(?:ec(?:ond)?s?)?|min(?:ute)?s?|h(?:ours?|rs?)?|days?|секунд[уы]?|минут[уы]?|час(?:а|ов)?|сутки)\b)";
        static readonly Regex length=new Regex(@"(?<![\p{L}\d.,/])(?<a>"+number+@")(?:[\p{Zs}]*[–—-][\p{Zs}]*(?<b>"+number+@"))?[\p{Zs}]*(?<u>"+unit+@")(?![\p{L}\d])"+speed+alreadyMetric,RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        static readonly Regex per=new Regex(@"(?<p>\bper\s+|/\s*|\bза\s+)(?<u>"+unit+@")(?![\p{L}\d])"+speed+alreadyMetric,RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        static readonly Regex englishGrouping=new Regex(@"^[+-]?[1-9]\d{0,2}(?:,\d{3})+(?:\.\d+)?$");
        static readonly Regex europeanGrouping=new Regex(@"^[+-]?[1-9]\d{0,2}(?:\.\d{3})+(?:,\d+)?$");
        static decimal Factor(string u)
        {
            u=u.ToLowerInvariant();
            if (u.StartsWith("f") || u.StartsWith("фут")) return 0.3048m;
            return u.StartsWith("statute") || u.StartsWith("land") || u.StartsWith("сух") ? 1.609344m : 1.852m;
        }
        static string Format(decimal n,bool ru) { return n.ToString("0.####",CultureInfo.InvariantCulture).Replace('.',ru?',':'.'); }
        static string Unit(decimal factor,bool ru) { return factor==0.3048m ? (ru?"м":"m") : (ru?"км":"km"); }
        static bool Number(string s, bool englishUnit, out decimal n)
        {
            n=0;
            s=s.Replace('−','-').Replace('\u00a0',' ').Replace('\u202f',' ');
            int slash=s.IndexOf('/');
            if (slash>=0)
            {
                bool negative=s[0]=='-';
                string[] parts=s.TrimStart('+','-').Split(' ','/');
                decimal whole=0, numerator, denominator;
                if ((parts.Length==3 && !decimal.TryParse(parts[0],out whole)) ||
                    !decimal.TryParse(parts[parts.Length-2],out numerator) ||
                    !decimal.TryParse(parts[parts.Length-1],out denominator) ||
                    denominator==0 || whole>=1000000000000m || numerator>=1000000000000m) return false;
                n=(whole+numerator/denominator)*(negative?-1:1);
            }
            else
            {
                s=s.Replace(" ","");
                // An English label can be displayed in either language. A lone comma
                // followed by three digits is grouping in "2,000 feet", decimal in "2,000 фута".
                if (englishGrouping.IsMatch(s) && (englishUnit || s.Contains(".") || s.IndexOf(',')!=s.LastIndexOf(',')))
                    s=s.Replace(",","");
                else if (europeanGrouping.IsMatch(s) && (s.Contains(",") || s.IndexOf('.')!=s.LastIndexOf('.')))
                    s=s.Replace(".","");
                if (!decimal.TryParse(s.Replace(',','.'),NumberStyles.AllowLeadingSign|NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out n)) return false;
            }
            return n>-1000000000000m && n<1000000000000m;
        }
        static string RussianUnit(decimal n,decimal factor)
        {
            n=Math.Abs(n);
            bool one=n%10==1 && n%100!=11;
            bool few=n%10>=2 && n%10<=4 && (n%100<12 || n%100>14);
            bool fractional=n!=decimal.Truncate(n);
            if (factor==0.3048m) return fractional?"фута":one?"фут":few?"фута":"футов";
            string kind=factor==1.852m?"мор. ":"сух. ";
            return kind+(fractional?"мили":one?"миля":few?"мили":"миль");
        }
        public static string Annotate(string text,bool ru)
        {
            if (string.IsNullOrEmpty(text)) return text;
            string converted=length.Replace(text,m=>
            {
                string sourceUnit=m.Groups["u"].Value;
                bool englishUnit=sourceUnit[0]<128;
                decimal a,b; if (!Number(m.Groups["a"].Value,englishUnit,out a)) return m.Value;
                decimal factor=Factor(sourceUnit);
                bool range=m.Groups["b"].Success;
                b=a;
                if(range && !Number(m.Groups["b"].Value,englishUnit,out b)) return m.Value;
                string original=ru ? Format(a,true)+(range?"–"+Format(b,true):"")+" "+RussianUnit(b,factor) : m.Value;
                return original+" ("+Format(a*factor,ru)+(range?"–"+Format(b*factor,ru):"")+" "+Unit(factor,ru)+")";
            });
            return per.Replace(converted,m=>
            {
                decimal factor=Factor(m.Groups["u"].Value);
                string label=ru ? (m.Groups["p"].Value.Trim()=="/"?"/ ":"за ")+(factor==0.3048m?"фут":factor==1.852m?"морскую милю":"сухопутную милю") : m.Value;
                return label+" ("+Format(factor,ru)+" "+Unit(factor,ru)+")";
            });
        }
    }
}
