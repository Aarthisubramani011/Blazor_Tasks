namespace BlazorTask.Services
{
    public interface IEmailService
    {
        void SendEmail();
    }
    public class EmailService : IEmailService
    {
        public void SendEmail()
        {
            Console.WriteLine("Sending gmail.....");
        }
    }
}
