namespace Homely.Api.Contracts.Reviews;

public sealed record AddReviewRequest(string Title, string Message, int Rating);
