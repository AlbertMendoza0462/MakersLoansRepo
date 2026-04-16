namespace Application.Interfaces
{
    public interface ICurrentUserService
    {
        string Id { get; }
        public string GetIpAddress();
    }
}