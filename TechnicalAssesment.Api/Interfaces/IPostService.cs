using TechnicalAssesment.Api.DTOs;

namespace TechnicalAssesment.Api.Interfaces
{
    public interface IPostService
    {
        Task<List<PostResponse>> GetPostsAsync();

        Task<PostResponse> CreatePostAsync(CreatePostRequest request);
    }
}
