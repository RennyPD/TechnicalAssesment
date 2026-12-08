using FluentValidation;
using TechnicalAssesment.Api.DTOs;
using TechnicalAssesment.Api.Interfaces;

namespace TechnicalAssesment.Api.Services
{
    public class PostService : IPostService
    {
        private readonly HttpClient _httpClient;
        private readonly IValidator<CreatePostRequest> _validator;

        public PostService(HttpClient httpClient, IValidator<CreatePostRequest> validator)
        {
            _httpClient = httpClient;
            _validator = validator;
        }

        public async Task<List<PostResponse>> GetPostsAsync()
        {
            var posts = await _httpClient.GetFromJsonAsync<List<PostResponse>>("posts");

            if (posts == null)
            {
                throw new HttpRequestException("The external API returned an empty response.");
            }

            return posts;
        }

        public async Task<PostResponse> CreatePostAsync(CreatePostRequest request)
        {
            var result = await _validator.ValidateAsync(request);

            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }

            using var response = await _httpClient.PostAsJsonAsync("posts", request);

            response.EnsureSuccessStatusCode();

            var post = await response.Content.ReadFromJsonAsync<PostResponse>();

            if (post == null)
            {
                throw new HttpRequestException("The external API returned an empty response.");
            }

            return post;
        }
    }
}
