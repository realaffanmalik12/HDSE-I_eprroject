namespace NGO.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public int? StatusCode { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public string Title => StatusCode switch
        {
            400 => "Invalid request",
            403 => "Access denied",
            404 => "Page not found",
            _ => "Something went wrong"
        };

        public string Why => StatusCode switch
        {
            400 => "The request sent to the server was not valid.",
            403 => "Your account does not have permission to open this page.",
            404 => "This address does not match any page on Give-AID.",
            _ => "The server could not complete your request."
        };

        public string Fix => StatusCode switch
        {
            400 => "Go back and try again from the site menu.",
            403 => "Log in with the right account. Admin pages need an administrator account.",
            404 => "Check the link for a typing mistake, or open the home page and use the menu.",
            _ => "Try again in a moment. If it keeps happening, send the reference below to the administrator."
        };
    }
}
