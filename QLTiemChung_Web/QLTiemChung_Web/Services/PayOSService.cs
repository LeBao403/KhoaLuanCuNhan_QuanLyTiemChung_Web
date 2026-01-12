using System;
using System.Configuration;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace QLTiemChung_Web.Services
{
    public class PayOSPaymentLink
    {
        public string checkoutUrl { get; set; }   // link trang thanh toán payOS
        public long orderCode { get; set; }
    }

    public static class PayOSService
    {
        private static readonly string clientId =
            ConfigurationManager.AppSettings["PayOS:ClientId"];
        private static readonly string apiKey =
            ConfigurationManager.AppSettings["PayOS:ApiKey"];
        private static readonly string checksumKey =
            ConfigurationManager.AppSettings["PayOS:ChecksumKey"];

        private const string BaseUrl = "https://api-merchant.payos.vn";

        private static readonly HttpClient httpClient;

        static PayOSService()
        {
            // Bật TLS 1.2
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            httpClient = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = TimeSpan.FromSeconds(30) // set timeout 30s
            };
            httpClient.DefaultRequestHeaders.Add("x-client-id", clientId);
            httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        }

        public static async Task<PayOSPaymentLink> CreatePaymentLinkAsync(int maPhieuDK, long amount, string returnUrl)
        {
            // Tạo orderCode mới, luôn unique
            long orderCode = long.Parse(DateTime.Now.ToString("yyMMddHHmmss") + maPhieuDK);
            string description = $"Thanh toan phieu DK #{maPhieuDK}";
            string rawData = $"amount={amount}&cancelUrl={returnUrl}&description={description}&orderCode={orderCode}&returnUrl={returnUrl}";
            string signature = CreateSignature(rawData, checksumKey);

            var requestBody = new
            {
                orderCode,
                amount,
                description,
                cancelUrl = returnUrl,
                returnUrl,
                signature
            };

            for (int attempt = 0; attempt < 2; attempt++) // retry 1 lần nếu thất bại
            {
                try
                {
                    var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
                    var response = await httpClient.PostAsync("/v2/payment-requests", content);
                    string respJson = await response.Content.ReadAsStringAsync();
                    dynamic resp = JsonConvert.DeserializeObject(respJson);

                    if (resp.code != "00")
                    {
                        string msg = resp.desc != null ? (string)resp.desc : "Unknown error";
                        throw new Exception("PayOS error: " + msg);
                    }

                    return new PayOSPaymentLink
                    {
                        checkoutUrl = (string)resp.data.checkoutUrl,
                        orderCode = (long)resp.data.orderCode
                    };
                }
                catch (HttpRequestException ex)
                {
                    if (attempt == 1) throw; // nếu retry lần 2 vẫn fail thì ném
                }
            }

            throw new Exception("Không thể tạo link PayOS sau 2 lần thử.");
        }

        public static async Task<string> GetPaymentStatusAsync(long orderCode)
        {
            try
            {
                var response = await httpClient.GetAsync($"/v2/payment-requests/{orderCode}");
                string respJson = await response.Content.ReadAsStringAsync();
                dynamic resp = JsonConvert.DeserializeObject(respJson);

                if (resp.code != "00")
                {
                    string msg = resp.desc != null ? (string)resp.desc : "Unknown error";
                    throw new Exception("PayOS status error: " + msg);
                }

                return (string)resp.data.status;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy trạng thái thanh toán PayOS: " + ex.Message, ex);
            }
        }

        public static string CreateSignature(string data, string key)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var dataBytes = Encoding.UTF8.GetBytes(data);
            using (var hmac = new HMACSHA256(keyBytes))
            {
                var hash = hmac.ComputeHash(dataBytes);
                var sb = new StringBuilder();
                foreach (var b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
