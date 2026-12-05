using Services.Exceptions;
using System.Net;

public class EmailAlreadyTakenException : ClientException
{
    public EmailAlreadyTakenException(string? value) : base($"{value} email has already taken")
    {
    }

    public override HttpStatusCode HttpStatusCode => HttpStatusCode.Conflict;
}