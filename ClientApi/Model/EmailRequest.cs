namespace ClientApi.Model;

public sealed record EmailRequest(string To, string Subject, string Body);
