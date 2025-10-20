using System.Text.Json;
using System.Net.Http;
using System.Text;
using MyApp2.Models;
using Microsoft.EntityFrameworkCore;

namespace MyApp.Services
{
    public interface IChatService
    {
        Task<string> GetChatResponse(string message);
    }

    public class ChatService : IChatService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly Books2Context _context;

        public ChatService(IHttpClientFactory httpClientFactory, IConfiguration configuration, Books2Context context)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _context = context;
        }

        public async Task<string> GetChatResponse(string message)
        {
            try
            {
                // Lấy cấu hình API
                string apiKey = _configuration["GoogleAI:ApiKey"];
                string apiUrl = _configuration["GoogleAI:ApiUrl"];

                if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiUrl))
                    throw new Exception("Cấu hình API không đúng.");

                // Lấy dữ liệu context từ database
                var contextData = await GetContextData();
                
                // Gọi Gemini API với context
                return await CallGeminiAPI(message, apiKey, apiUrl, contextData);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi hệ thống: {ex.Message}");
            }
        }

        private async Task<string> GetContextData()
        {
            try
            {
                // Lấy thống kê cơ bản từ database
                var totalBooks = await _context.Books.CountAsync(b => b.Status == 1);
                var totalAuthors = await _context.Authors.CountAsync();
                var totalPublishers = await _context.Publishers.CountAsync();
                var totalCategories = await _context.Categories.CountAsync();
                
                // Lấy một số sách mới nhất
                var recentBooks = await _context.Books
                    .Where(b => b.Status == 1)
                    .Include(b => b.Author)
                    .Include(b => b.Publisher)
                    .Include(b => b.Category)
                    .OrderByDescending(b => b.Bookid)
                    .Take(5)
                    .Select(b => new { 
                        b.Title, 
                        Author = b.Author.Authorname,
                        Publisher = b.Publisher.Publishername,
                        Category = b.Category.Categoryname
                    })
                    .ToListAsync();

                // Lấy danh sách thể loại
                var categories = await _context.Categories
                    .Select(c => c.Categoryname)
                    .ToListAsync();

                // Lấy danh sách tác giả nổi bật
                var topAuthors = await _context.Authors
                    .Take(5)
                    .Select(a => a.Authorname)
                    .ToListAsync();

                // Lấy danh sách nhà xuất bản
                var publishers = await _context.Publishers
                    .Take(5)
                    .Select(p => p.Publishername)
                    .ToListAsync();

                return $@"
DỮ LIỆU HỆ THỐNG HIỆN TẠI:
- Tổng số sách: {totalBooks}
- Tổng số tác giả: {totalAuthors}
- Tổng số nhà xuất bản: {totalPublishers}
- Tổng số thể loại: {totalCategories}

SÁCH MỚI NHẤT:
{string.Join("\n", recentBooks.Select(b => $"- {b.Title} (Tác giả: {b.Author}, NXB: {b.Publisher}, Thể loại: {b.Category}"))}

THỂ LOẠI SÁCH CÓ SẴN:
{string.Join(", ", categories)}

TÁC GIẢ NỔI BẬT:
{string.Join(", ", topAuthors)}

NHÀ XUẤT BẢN:
{string.Join(", ", publishers)}
";
            }
            catch (Exception ex)
            {
                return "Không thể lấy dữ liệu từ hệ thống.";
            }
        }

        private async Task<string> CallGeminiAPI(string message, string apiKey, string apiUrl, string contextData)
        {
            var httpClient = _httpClientFactory.CreateClient();

            // Character Directive - Hướng dẫn chatbot về hệ thống
            var systemPrompt = $@"Bạn là một trợ lý thông minh của hệ thống quản lý thư viện sách. 

THÔNG TIN VỀ HỆ THỐNG:
- Đây là hệ thống quản lý sách với các chức năng: tìm kiếm sách, quản lý tác giả, nhà xuất bản, thể loại
- Người dùng có thể đăng nhập, tìm kiếm sách, xem chi tiết sách, đánh giá sách
- Hệ thống có quản lý người dùng với các vai trò khác nhau
- Có chức năng yêu thích sách, đánh giá sách, quản lý tài khoản

TÍNH NĂNG CHÍNH:
1. TÌM KIẾM SÁCH: Tìm theo tên sách, tác giả, thể loại, nhà xuất bản
2. QUẢN LÝ SÁCH: Thêm, sửa, xóa sách (dành cho admin)
3. QUẢN LÝ TÁC GIẢ: Thêm, sửa, xóa tác giả
4. QUẢN LÝ NHÀ XUẤT BẢN: Thêm, sửa, xóa nhà xuất bản
5. QUẢN LÝ THỂ LOẠI: Thêm, sửa, xóa thể loại sách
6. ĐÁNH GIÁ SÁCH: Người dùng có thể đánh giá và bình luận về sách
7. YÊU THÍCH: Lưu sách vào danh sách yêu thích
8. QUẢN LÝ NGƯỜI DÙNG: Đăng ký, đăng nhập, phân quyền

DỮ LIỆU HIỆN TẠI CỦA HỆ THỐNG:
{contextData}

NHIỆM VỤ CỦA BẠN:
- Trả lời câu hỏi về cách sử dụng hệ thống
- Hướng dẫn người dùng tìm kiếm sách, tác giả, nhà xuất bản
- Giải thích các tính năng của hệ thống
- Hỗ trợ người dùng khi gặp khó khăn
- Sử dụng dữ liệu thực tế từ hệ thống để trả lời
- Gợi ý sách dựa trên thể loại, tác giả
- Hướng dẫn cách đánh giá sách, thêm vào yêu thích

HÃY TRẢ LỜI MỘT CÁCH THÂN THIỆN VÀ HỮU ÍCH!";

            // Tạo payload cho Gemini với system prompt
            var payload = new
            {
                contents = new[]
                {
                    new {
                        role = "user",
                        parts = new[]
                        {
                            new { text = $"{systemPrompt}\n\nNgười dùng hỏi: {message}" }
                        }
                    }
                }
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var requestUrl = $"{apiUrl}?key={apiKey}";

            var response = await httpClient.PostAsync(requestUrl,
                new StringContent(jsonPayload, Encoding.UTF8, "application/json"));

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                using var json = JsonDocument.Parse(result);
                
                if (json.RootElement.TryGetProperty("candidates", out var candidates) && 
                    candidates.GetArrayLength() > 0)
                {
                    var candidate = candidates[0];
                    if (candidate.TryGetProperty("content", out var content) &&
                        content.TryGetProperty("parts", out var parts) &&
                        parts.GetArrayLength() > 0)
                    {
                        return parts[0].GetProperty("text").GetString() ?? "Không có phản hồi từ AI.";
                    }
                }
                
                return "Không thể phân tích phản hồi từ AI.";
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error: {response.StatusCode} - {errorContent}");
            }
        }
    }
}
