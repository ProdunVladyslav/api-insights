namespace BLL.DTOs.Responses
{
    public sealed record StudentResponse(int Id, string Name, int Age, int? TeacherId);
}
