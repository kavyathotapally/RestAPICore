namespace AgentRestAPI.Entities
{
    public class CityListResponse
    {
        public bool success { get; set; } = true;
        public _ErrorDetails Error { get; set; } = null;
        public dynamic data { get; set; }

        public class CityList
        {
            public CityItem[] Cities { get; set; }
            public string[] AllStates { get; set; }
        }
        public class CityItem
        {
            public string StateCode { get; set; }
            public string State { get; set; }
            public string City { get; set; }
            public int CityId { get; set; }
            public string[] LatLong { get; set; }
            public bool? IsPackage { get; set; }
        }
        public class _ErrorDetails
        {
            public string Msg { get; set; }
            public int Code { get; set; }
            public string ProvMsg { get; set; } = null;
            public string TraceId { get; set; } = null;
        }
    }
}
