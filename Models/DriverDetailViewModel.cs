namespace F1DriversApp.Models
{
    public class DriverDetailViewModel
    {
       
            public string DriverId { get; set; } = "";
            public string Name { get; set; } = "";
            public string Surname { get; set; } = "";
            public string Nationality { get; set; } = "";
            public string Birthday { get; set; } = "";
            public string UrlWiki { get; set; } = "";
            public string? Number { get; set; }
            public string? ShortName { get; set; }
        }
    
}
