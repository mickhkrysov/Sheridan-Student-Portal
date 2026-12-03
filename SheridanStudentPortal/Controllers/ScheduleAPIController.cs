// Author: Aybars Ay
// Provides the details of a course and its sections.

using Forum.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SheridanStudentPortal.Application.ScheduleBuilder;
using SheridanStudentPortal.Domain.Foundation.Course;
using System.Security.Claims;

namespace SheridanStudentPortal.Controllers
{
	[ApiController]
	[Route("api/schedule/courses")]
	[Authorize(Roles = "Student")]
	public class ScheduleAPIController : ControllerBase
	{
		/// <summary>Checks the student's account.</summary>
		private readonly ForumContext _db;
		/// <summary>Loads the course catalogue.</summary>
		private readonly ScheduleQueries _queries;

		/// <summary>Initializes the required services.</summary>
		public ScheduleAPIController(ForumContext db, ScheduleQueries queries)
		{
			_db = db;
			_queries = queries;
		}

		/// <summary>Returns the requested course and all its options.</summary>
		[HttpGet("{courseId}")]
		public async Task<ActionResult<CourseDetailsDto>> GetCourse(string courseId)
		{
			if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId) ||
				!await _db.Users.AnyAsync(user => user.Id == userId && user.Role == "Student"))
				return Forbid();

			List<Course> courses = await _queries.GetCoursesAsync();
			Course? course = courses.Find(item => item.Id == courseId);

			if(course is null)
				return NotFound();

			CourseDetailsDto details = new()
			{
				Id = course.Id,
				Code = course.Code,
				Name = course.Name
			};

			foreach(CourseSection section in course.Sections)
			{
				SectionDetailsDto option = new()
				{
					Id = section.Id,
					OptionNumber = section.OptionNumber,
					IsOpen = section.IsOpen
				};

				foreach(TimeSlot slot in section.TimeSlots)
				{
					option.TimeSlots.Add(new MeetingDetailsDto
					{
						Day = slot.Day.ToString(),
						StartHour = slot.StartHour,
						EndHour = slot.EndHour,
						Room = slot.Room
					});
				}

				details.Sections.Add(option);
			}

			return Ok(details);
		}
	}
}