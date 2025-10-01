namespace squad_dotnet.ViewModels.Config
{
    public class SquadConfig
    {
        public string BaseUrl { get; set; } = "https://api.squadco.com";
        public string SecretKey { get; set; }
        public string PublicKey { get; set; }
        public int TimeoutSeconds { get; set; } = 30;
    }
}