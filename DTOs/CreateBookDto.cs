using System.ComponentModel.DataAnnotations;

public class CreateBookDto
{
    [Required(ErrorMessage = "Tiêu đề sách bắt buộc nhập.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tác giả bắt buộc chọn.")]
    public int Authorid { get; set; }

    [Required(ErrorMessage = "Thể loại bắt buộc chọn.")]
    public int Categoryid { get; set; }

    [Required(ErrorMessage = "Nhà xuất bản bắt buộc chọn.")]
    public int Publisherid { get; set; }

    public int? Publishyear { get; set; }
    public int? Pages { get; set; }
    public string? Imagepath { get; set; }
    public string? Description { get; set; }

    public string? ISBN { get; set; }
    public string? Language { get; set; }
}
