namespace RPL.Api.Configuration;

public class RplOptions
{
    public const string SectionName = "Rpl";

    public string XmlSourceUrl { get; set; } = "https://rejestry.ezdrowie.gov.pl/api/rpl/medicinal-products/public-pl-report/6.0.0/overall.xml";
    public string CronSchedule { get; set; } = "0 0 3 * * ?";
    public bool RunOnStartup { get; set; } = true;
    public int DownloadTimeoutSeconds { get; set; } = 300;
}
