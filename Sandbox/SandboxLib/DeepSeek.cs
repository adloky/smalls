using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Sandbox {
    public class DeepSeek {
        public static string Get(string s, byte[] img = null) {
            s = JsonConvert.ToString(s);
            var url = $"https://api.proxyapi.ru/openrouter/v1/chat/completions";
            var request = WebRequest.Create(url);
            request.Timeout = 200000;
            request.Method = "POST";
            request.ContentType = "application/json"; // deepseek/deepseek-v3.2, deepseek/deepseek-chat
            s = "{'model':'deepseek/deepseek-v4.1-flash-1017','messages':[{'role':'user','content':XXX}],'thinking':{'type':'disabled'},'reasoning':{'enabled':false,'effort':'none'}}".Replace("'", "\"").Replace("XXX", s);
            var data = Encoding.UTF8.GetBytes(s);
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.Headers.Add("Authorization", $"Bearer {SandboxConfig.Default["proxyapiKey"]}");
            using (var stream = request.GetRequestStream()) {
                stream.Write(data, 0, data.Length);
            }
            var r = (string)null;

            using (var response = request.GetResponse())
            using (Stream dataStream = response.GetResponseStream()) {
                var reader = new StreamReader(dataStream);
                r = reader.ReadToEnd();
            }

            var obj = JObject.Parse(r);

            return string.Join("\r\n", obj.SelectTokens("$.choices[*].message.content").Select(x => x.Value<string>()));
        }

    }
}
