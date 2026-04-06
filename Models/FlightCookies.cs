namespace Group2Flight.Models
{
    public class FlightCookies
    {
        private const string FlightsKey = "selectedFlights";
        private const string Delimiter  = "-";

        private IRequestCookieCollection requestCookies  { get; set; } = null!;
        private IResponseCookies         responseCookies { get; set; } = null!;

        public FlightCookies(IRequestCookieCollection cookies)
        {
            requestCookies = cookies;
        }

        public FlightCookies(IResponseCookies cookies)
        {
            responseCookies = cookies;
        }

        public string[] GetSelectedIds()
        {
            string cookie = requestCookies[FlightsKey] ?? string.Empty;
            if (string.IsNullOrEmpty(cookie))
                return Array.Empty<string>();
            else
                return cookie.Split(Delimiter);
        }

        public void SetSelectedIds(List<string> ids)
        {
            string idsString = string.Join(Delimiter, ids);
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(14)  // 2-week expiry per requirement
            };
            RemoveSelectedIds();
            responseCookies.Append(FlightsKey, idsString, options);
        }

        public void RemoveSelectedIds()
        {
            responseCookies.Delete(FlightsKey);
        }
    }
}
