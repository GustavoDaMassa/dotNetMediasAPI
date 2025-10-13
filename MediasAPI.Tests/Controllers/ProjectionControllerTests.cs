using AutoMapper;
using MediasAPI.Controllers;
using MediasAPI.Dtos;
using MediasAPI.Dtos;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediasAPI.Tests.Controllers
{
    public class ProjectionControllerTests
    {
        private readonly Mock<IProjectionService> _mockProjectionService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ProjectionController _controller;

        public ProjectionControllerTests()
        {
            _mockProjectionService = new Mock<IProjectionService>();
            _mockMapper = new Mock<IMapper>();
            _controller = new ProjectionController(_mockProjectionService.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task CreateProjection_ValidInput_ReturnsCreatedAtAction()
        {
            // Arrange
            var courseId = 1L;
            var requestDto = new StringRequestDTO { String = "New Projection" };
            var projection = new Projection { Id = 1L, CourseId = courseId, Name = "New Projection" };
            var projectionDto = new ProjectionDTO { Id = 1L, Name = "New Projection" };

            _mockProjectionService.Setup(s => s.CreateProjection(courseId, requestDto)).ReturnsAsync(projection);
            _mockMapper.Setup(m => m.Map<ProjectionDTO>(projection)).Returns(projectionDto);

            // Act
            var result = _controller.CreateProjection(courseId, requestDto);

            // Assert
            var actionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(ProjectionController.ShowProjections), actionResult.ActionName);
            Assert.Equal(projectionDto, actionResult.Value);
        }

        [Fact]
        public async Task ShowProjections_WhenProjectionsExist_ReturnsOkResultWithProjections()
        {
            // Arrange
            var courseId = 1L;
            var projections = new List<Projection> { new Projection { Id = 1, Name = "Projection 1" } };
            var projectionDtos = new List<ProjectionDTO> { new ProjectionDTO { Id = 1, Name = "Projection 1" } };

            _mockProjectionService.Setup(s => s.ListProjection(courseId)).ReturnsAsync(projections);
            _mockMapper.Setup(m => m.Map<IEnumerable<ProjectionDTO>>(projections)).Returns(projectionDtos);

            // Act
            var result = _controller.ShowProjections(courseId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(projectionDtos, okResult.Value);
        }

        [Fact]
        public async Task DeleteAllProjections_WhenCalled_ReturnsNoContent()
        {
            // Arrange
            var courseId = 1L;
            _mockProjectionService.Setup(s => s.DeleteAllProjections(courseId)).Returns(Task.CompletedTask);

            // Act
            var result = _controller.DeleteAllProjections(courseId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }
    }
}