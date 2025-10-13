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
    public class AssessmentControllerTests
    {
        private readonly Mock<IAssessmentService> _mockAssessmentService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly AssessmentController _controller;

        public AssessmentControllerTests()
        {
            _mockAssessmentService = new Mock<IAssessmentService>();
            _mockMapper = new Mock<IMapper>(); // AutoMapper
            _controller = new AssessmentController(_mockMapper.Object, _mockAssessmentService.Object);
        }

        [Fact]
        public void InsertGrade_ValidInput_ReturnsOkResult()
        {
            // Arrange
            var projectionId = 1L;
            var assessmentId = 1L;
            var gradeDto = new DoubleRequestDTO { Value = 8.5 };
            var assessment = new Assessment { Id = assessmentId, Grade = 8.5, Fixed = true };
            var assessmentDto = new AssessmentDTO { Id = assessmentId, Grade = 8.5, Fixed = true };

            _mockAssessmentService.Setup(s => s.InsertGrade(projectionId, assessmentId, gradeDto)).ReturnsAsync(assessment);
            _mockMapper.Setup(m => m.Map<AssessmentDTO>(assessment)).Returns(assessmentDto);

            // Act
            var result = _controller.InsertGrade(projectionId, assessmentId, gradeDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(assessmentDto, okResult.Value);
        }

        [Fact]
        public void ShowAssessment_WhenAssessmentsExist_ReturnsOkResultWithAssessments()
        {
            // Arrange
            var projectionId = 1L;
            var assessments = new List<Assessment> { new Assessment { Id = 1, Identifier = "P1" } };
            var assessmentDtos = new List<AssessmentDTO> { new AssessmentDTO { Id = 1, Identifier = "P1" } };
            
            _mockAssessmentService.Setup(s => s.ListAssessment(projectionId)).ReturnsAsync(assessments);
            _mockMapper.Setup(m => m.Map<List<AssessmentDTO>>(assessments)).Returns(assessmentDtos);

            // Act
            var result = _controller.ShowAssessment(projectionId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(assessmentDtos, okResult.Value);
        }
    }
}