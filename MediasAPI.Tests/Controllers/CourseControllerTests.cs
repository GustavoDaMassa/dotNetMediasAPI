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
    public class CourseControllerTests
    {
        private readonly Mock<ICourseService> _mockCourseService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CourseController _controller;

        public CourseControllerTests()
        {
            _mockCourseService = new Mock<ICourseService>();
            _mockMapper = new Mock<IMapper>();
            _controller = new CourseController(_mockMapper.Object, _mockCourseService.Object);
        }

        [Fact]
        public async Task CreateCourse_ValidInput_ReturnsCreatedAtAction()
        {
            // Arrange
            var userId = 1L;
            var requestDto = new RequestCourseDTO { Name = "New Course", AverageMethod = "A+B", CutOffGrade = 7.0 };
            var course = new Course { Id = 1L, UserId = userId, Name = "New Course", AverageMethod = "A+B", CutOffGrade = 7.0 };
            var courseDto = new CourseDTO { Id = 1L, Name = "New Course", AverageMethod = "A+B", CutOffGrade = 7.0 };

            _mockCourseService.Setup(s => s.CreateCourse(userId, requestDto)).ReturnsAsync(course);
            _mockMapper.Setup(m => m.Map<CourseDTO>(course)).Returns(courseDto);

            // Act
            var result = await _controller.CreateCourse(userId, requestDto);

            // Assert
            var actionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(CourseController.ShowCourses), actionResult.ActionName);
            Assert.Equal(courseDto, actionResult.Value);
        }

        [Fact]
        public async Task ShowCourses_WhenCoursesExist_ReturnsOkResultWithCourses()
        {
            // Arrange
            var userId = 1L;
            var courses = new List<Course> { new Course { Id = 1, Name = "Course 1" } };
            var courseDtos = new List<CourseDTO> { new CourseDTO { Id = 1, Name = "Course 1" } };

            _mockCourseService.Setup(s => s.ListCourses(userId)).ReturnsAsync(courses);
            _mockMapper.Setup(m => m.Map<IEnumerable<CourseDTO>>(courses)).Returns(courseDtos);

            // Act
            var result = await _controller.ShowCourses(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedDtos = Assert.IsAssignableFrom<IEnumerable<CourseDTO>>(okResult.Value);
            Assert.Equal(courseDtos, returnedDtos);
        }

        [Fact]
        public async Task DeleteCourse_ExistingCourse_ReturnsOkResult()
        {
            // Arrange
            var userId = 1L;
            var courseId = 1L;
            var deletedCourse = new Course { Id = courseId, Name = "Deleted Course" };
            var deletedCourseDto = new CourseDTO { Id = courseId, Name = "Deleted Course" };

            _mockCourseService.Setup(s => s.DeleteCourse(userId, courseId)).ReturnsAsync(deletedCourse);
            _mockMapper.Setup(m => m.Map<CourseDTO>(deletedCourse)).Returns(deletedCourseDto);

            // Act
            var result = await _controller.DeleteCourse(userId, courseId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(deletedCourseDto, okResult.Value);
        }
    }
}
