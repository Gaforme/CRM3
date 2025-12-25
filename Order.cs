namespace NiniCRM2
{
    public record Order(int Id, int ClientId, string Description, decimal Amount, DateOnly DueDate);
}