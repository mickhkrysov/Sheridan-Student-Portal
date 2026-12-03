// Author: Aybars Ay
// Generates valid schedules from the selected courses.

using SheridanStudentPortal.Domain.Foundation.Course;

namespace SheridanStudentPortal.Domain.Schedule
{
	public class ScheduleGenerator
	{
		/// <summary>Checks whether two time slots collide.</summary>
		public bool Overlaps(TimeSlot first, TimeSlot second)
		{
			return first.Day == second.Day &&
				first.StartHour < second.EndHour && second.StartHour < first.EndHour;
		}

		/// <summary>Checks whether any hour of a time slot is blocked.</summary>
		public bool IsBlocked(TimeSlot slot, HashSet<(DayOfWeek Day, int Hour)> blockedHours)
		{
			for(int hour = slot.StartHour ; hour < slot.EndHour ; hour++)
			{
				if(blockedHours.Contains((slot.Day, hour)))
					return true;
			}

			return false;
		}

		/// <summary>Checks whether all time slots of a section can be added.</summary>
		public bool CanAddSection(CourseSection section, List<TimeSlot> occupied,
			HashSet<(DayOfWeek Day, int Hour)> blockedHours)
		{
			if(!section.IsOpen || section.TimeSlots.Count == 0)
				return false;

			List<TimeSlot> timeSlots = new(occupied);

			foreach(TimeSlot slot in section.TimeSlots)
			{
				if(IsBlocked(slot, blockedHours) || timeSlots.Any(other => Overlaps(slot, other)))
					return false;

				timeSlots.Add(slot);
			}

			return true;
		}

		/// <summary>Generates all possible schedules without collisions.</summary>
		public List<List<CourseSection>> Generate(List<Course> courses, List<TimeSlot> fixedTimeSlots,
			HashSet<(DayOfWeek Day, int Hour)> blockedHours)
		{
			List<List<CourseSection>> schedules = new();

			if(courses.Count == 0 || courses.Select(course => course.Id).Distinct().Count() != courses.Count)
				return schedules;

			courses = courses.OrderBy(course => course.Id, StringComparer.Ordinal).ToList();
			GenerateSchedules(courses, new(), fixedTimeSlots, blockedHours, schedules);

			return schedules;
		}

		/// <summary>Tries each available section for the next course.</summary>
		private void GenerateSchedules(List<Course> courses, List<CourseSection> selected,
			List<TimeSlot> occupied, HashSet<(DayOfWeek Day, int Hour)> blockedHours,
			List<List<CourseSection>> schedules)
		{
			if(selected.Count == courses.Count)
			{
				schedules.Add(selected);
				return;
			}

			Course course = courses[selected.Count];

			foreach(CourseSection section in course.Sections.OrderBy(section => section.OptionNumber))
			{
				if(!CanAddSection(section, occupied, blockedHours))
					continue;

				// Keep the current combination intact while trying the next section.
				List<CourseSection> nextSections = new(selected) { section };
				List<TimeSlot> nextTimeSlots = new(occupied);
				nextTimeSlots.AddRange(section.TimeSlots);

				GenerateSchedules(courses, nextSections, nextTimeSlots, blockedHours, schedules);
			}
		}
	}
}