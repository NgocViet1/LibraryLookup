using System.ComponentModel.DataAnnotations;

public class CreateAuthorDto
{
    [Required(ErrorMessage = "Tên tác giả bắt buộc nhập.")]
    public string Authorname { get; set; } = string.Empty;

    public string? Nationality { get; set; }
}