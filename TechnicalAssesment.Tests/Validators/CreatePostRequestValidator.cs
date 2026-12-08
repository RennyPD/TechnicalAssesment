using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAssesment.Api.DTOs;
using TechnicalAssesment.Api.Validators;

namespace TechnicalAssesment.Tests.Validators
{
    public class CreatePostRequestValidatorTests
    {
        [Fact]
        public void Validate_ValidRequest_ShouldPass()
        {
            // Arrange
            var validator = new CreatePostRequestValidator();

            var request = new CreatePostRequest
            {
                UserId = 1,
                Title = "Test title",
                Body = "Test body"
            };

            // Act
            var result = validator.Validate(request);

            // Assert
            Assert.True(result.IsValid);
        }

        [Theory]
        [InlineData(0, "Test title", "Test body", "UserId")]
        [InlineData(-1, "Test title", "Test body", "UserId")]
        [InlineData(1, "", "Test body", "Title")]
        [InlineData(1, "Test title", "", "Body")]
        public void Validate_InvalidRequest_ShouldFail(
            int userId,
            string title,
            string body,
            string expectedProperty)
        {
            // Arrange
            var validator = new CreatePostRequestValidator();

            var request = new CreatePostRequest
            {
                UserId = userId,
                Title = title,
                Body = body
            };

            // Act
            var result = validator.Validate(request);

            // Assert
            Assert.False(result.IsValid);

            Assert.Contains(result.Errors,
                error => error.PropertyName == expectedProperty);
        }
    }
}
