namespace Group2Flight.Models
{
    public class FlightSession
    {
        private const string FromKey    = "activeFrom";
        private const string ToKey      = "activeTo";
        private const string DateKey    = "activeDate";
        private const string CabinKey   = "activeCabin";
        private const string AirlineKey = "activeAirline";

        private ISession session { get; set; }

        public FlightSession(ISession session)
        {
            this.session = session;
        }

        public void SetActiveFrom(string value)    => session.SetString(FromKey, value);
        public string GetActiveFrom()              => session.GetString(FromKey) ?? string.Empty;

        public void SetActiveTo(string value)      => session.SetString(ToKey, value);
        public string GetActiveTo()                => session.GetString(ToKey) ?? string.Empty;

        public void SetActiveDate(string value)    => session.SetString(DateKey, value);
        public string GetActiveDate()              => session.GetString(DateKey) ?? string.Empty;

        public void SetActiveCabin(string value)   => session.SetString(CabinKey, value);
        public string GetActiveCabin()             => session.GetString(CabinKey) ?? string.Empty;

        public void SetActiveAirline(string value) => session.SetString(AirlineKey, value);
        public string GetActiveAirline()           => session.GetString(AirlineKey) ?? string.Empty;
    }
}
