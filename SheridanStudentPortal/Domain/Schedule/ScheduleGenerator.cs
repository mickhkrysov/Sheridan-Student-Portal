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
		public bool IsBlocked(TimeSlot slot, List<(DayOfWeek Day, int Hour)> blockedHours)
		{
			for(int hour = slot.StartHour ; hour < slot.EndHour ; hour++)
			{
				if(blockedHours.Contains((slot.Day, hour)))
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>Checks whether all time slots of a section can be added.</summary>
		public bool CanAddSection(CourseSection section, List<TimeSlot> occupied,
			List<(DayOfWeek Day, int Hour)> blockedHours)
		{
			if(!section.IsOpen || section.TimeSlots.Count == 0)
			{
				return false;
			}

			for(int iSlot = 0 ; iSlot < section.TimeSlots.Count ; iSlot++)
			{
				TimeSlot slot = section.TimeSlots[iSlot];

				if(IsBlocked(slot, blockedHours))
				{
					return false;
				}

				foreach(TimeSlot other in occupied)
				{
					if(Overlaps(slot, other))
					{
						return false;
					}
				}

				// Check meetings belonging to the same section as well.
				for(int iOther = 0 ; iOther < iSlot ; iOther++)
				{
					if(Overlaps(slot, section.TimeSlots[iOther]))
					{
						return false;
					}
				}
			}

			return true;
		}

		/// <summary>Generates all possible schedules without collisions.</summary>
		public List<List<CourseSection>> Generate(List<Course> courses, List<TimeSlot> fixedTimeSlots,
			List<(DayOfWeek Day, int Hour)> blockedHours)
		{
			List<List<CourseSection>> schedules = new();

			if(courses.Count == 0 || courses.Select(course => course.Id).Distinct().Count() != courses.Count)
			{
				return schedules;
			}

			courses = courses.OrderBy(course => course.Id, StringComparer.Ordinal).ToList();
			GenerateSchedules(courses, new(), fixedTimeSlots, blockedHours, schedules);

			return schedules;
		}

		/// <summary>Tries each available section for the next course.</summary>
		private void GenerateSchedules(List<Course> courses, List<CourseSection> selected,
			List<TimeSlot> occupied, List<(DayOfWeek Day, int Hour)> blockedHours,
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
				{
					continue;
				}

				// Keep the current combination intact while trying the next section.
				List<CourseSection> nextSections = new(selected) { section };
				List<TimeSlot> nextTimeSlots = new(occupied);
				nextTimeSlots.AddRange(section.TimeSlots);

				GenerateSchedules(courses, nextSections, nextTimeSlots, blockedHours, schedules);
			}
		}
	}
}