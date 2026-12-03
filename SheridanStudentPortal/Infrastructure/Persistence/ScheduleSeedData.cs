// Author: Aybars Ay
// Creates and populates the Winter 2027 course catalogue.

using Forum.Data;
using Microsoft.EntityFrameworkCore;
using SheridanStudentPortal.Domain.Foundation.Course;

namespace SheridanStudentPortal.Infrastructure.Persistence
{
	public static class ScheduleSeedData
	{
		/// <summary>Populates the course catalogue if it is empty.</summary>
		public static async Task InitializeAsync(ForumContext db)
		{
			if(await db.ScheduleCourses.AnyAsync())
			{
				return;
			}

			db.ScheduleCourses.AddRange(CreateCourses());

			await db.SaveChangesAsync();
		}

		/// <summary>Creates a fresh catalogue with stable course, option and meeting IDs.</summary>
		public static List<Course> CreateCourses()
		{
			return new List<Course>
			{
				CreateCourse("INFO 31179", "Human Computer Interaction",
					CreateSection(1, true,
						CreateMeeting(DayOfWeek.Tuesday, 18, 21, "TRA-E106")),
					CreateSection(2, true,
						CreateMeeting(DayOfWeek.Wednesday, 16, 19, "TRA-G307"))),

				CreateCourse("INFO 36018", "Capstone & Thesis Proposal Seminar",
					CreateSection(1, true,
						CreateMeeting(DayOfWeek.Thursday, 13, 14, "VTL-VTL")),
					CreateSection(2, true,
						CreateMeeting(DayOfWeek.Monday, 8, 9, "VTL-VTL"))),

				CreateCourse("INFO 47546", "Theory of Computation",
					CreateSection(1, true,
						CreateMeeting(DayOfWeek.Monday, 14, 17, "TRA-B301")),
					CreateSection(2, true,
						CreateMeeting(DayOfWeek.Wednesday, 14, 17, "TRA-G203"))),

				CreateCourse("PROG 34104", "Distributed Mobility",
					CreateSection(1, true,
						CreateMeeting(DayOfWeek.Monday, 12, 14, "TRA-B303"),
						CreateMeeting(DayOfWeek.Friday, 12, 14, "TRA-B303"))),

				CreateCourse("SYST 30025", "Software Engineering",
					CreateSection(1, true,
						CreateMeeting(DayOfWeek.Wednesday, 19, 22, "TRA-S424"),
						CreateMeeting(DayOfWeek.Friday, 14, 17, "TRA-G204")),
					CreateSection(2, true,
						CreateMeeting(DayOfWeek.Tuesday, 14, 17, "TRA-G204"),
						CreateMeeting(DayOfWeek.Friday, 18, 21, "TRA-E207F")),
					CreateSection(3, true,
						CreateMeeting(DayOfWeek.Monday, 17, 20, "TRA-S424"),
						CreateMeeting(DayOfWeek.Tuesday, 17, 20, "TRA-E207F")),
					CreateSection(4, false,
						CreateMeeting(DayOfWeek.Wednesday, 11, 14, "TRA-E207F"),
						CreateMeeting(DayOfWeek.Friday, 9, 12, "TRA-E207F"))),

				CreateCourse("MATH 29599", "Calculus",
					CreateSection(1, true,
						CreateMeeting(DayOfWeek.Tuesday, 11, 12, "VTL-VTL"),
						CreateMeeting(DayOfWeek.Thursday, 11, 14, "TRA-G303"))),

				CreateCourse("DBAS 17370", "Database Implementation and Management",
					CreateSection(1, true,
						CreateMeeting(DayOfWeek.Wednesday, 11, 14, "TRA-B303")),
					CreateSection(2, true,
						CreateMeeting(DayOfWeek.Wednesday, 8, 11, "TRA-B303")),
					CreateSection(3, true,
						CreateMeeting(DayOfWeek.Thursday, 14, 17, "TRA-G307")),
					CreateSection(4, true,
						CreateMeeting(DayOfWeek.Tuesday, 14, 17, "DAV-H220"))),

				CreateCourse("DBAS 26745", "Storage Systems",
					CreateSection(1, true,
						CreateMeeting(DayOfWeek.Monday, 9, 11, "TRA-B303"),
						CreateMeeting(DayOfWeek.Thursday, 8, 10, "TRA-G307")),
					CreateSection(2, true,
						CreateMeeting(DayOfWeek.Monday, 15, 17, "TRA-B303"),
						CreateMeeting(DayOfWeek.Friday, 11, 13, "TRA-G407")),
					CreateSection(3, true,
						CreateMeeting(DayOfWeek.Wednesday, 19, 21, "TRA-E106"),
						CreateMeeting(DayOfWeek.Friday, 13, 15, "TRA-G407"))),

				CreateCourse("SYST 44998", "Wireless Security",
					CreateSection(1, true,
						CreateMeeting(DayOfWeek.Thursday, 18, 21, "TRA-G407")),
					CreateSection(2, true,
						CreateMeeting(DayOfWeek.Friday, 15, 18, "TRA-B303")),
					CreateSection(3, true,
						CreateMeeting(DayOfWeek.Thursday, 15, 18, "DAV-B215")))
			};
		}

		/// <summary>Creates a course and assigns its option and meeting IDs.</summary>
		private static Course CreateCourse(string code, string name, params CourseSection[] sections)
		{
			Course course = new()
			{
				Id = code.Replace(" ", ""),
				Code = code,
				Name = name,
				Sections = sections.ToList()
			};

			foreach(CourseSection section in course.Sections)
			{
				section.CourseId = course.Id;
				section.Id = $"{course.Id}-{section.OptionNumber}";

				for(int i = 0 ; i < section.TimeSlots.Count ; i++)
				{
					TimeSlot slot = section.TimeSlots[i];
					slot.CourseSectionId = section.Id;
					slot.Id = $"{section.Id}-{i + 1}";
				}
			}

			return course;
		}

		/// <summary>Groups the meetings of a single option.</summary>
		private static CourseSection CreateSection(int optionNumber, bool isOpen, params TimeSlot[] slots)
		{
			return new CourseSection
			{
				OptionNumber = optionNumber,
				IsOpen = isOpen,
				TimeSlots = slots.ToList()
			};
		}

		/// <summary>Creates a weekly meeting from the supplied timetable details.</summary>
		private static TimeSlot CreateMeeting(DayOfWeek day, int startHour, int endHour, string room)
		{
			return new TimeSlot
			{
				Day = day,
				StartHour = startHour,
				EndHour = endHour,
				Room = room
			};
		}
	}
}