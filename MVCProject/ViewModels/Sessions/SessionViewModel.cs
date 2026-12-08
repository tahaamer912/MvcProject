namespace MVCProject.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TrainerId { get; set; }
        public string TrainerName { get; set; } = default!;

        public TimeSpan Duration => EndDate - StartDate;

        public string TimeRangeDisplay => StartDate.Date == EndDate.Date
            ? $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}"
            : $"{StartDate:d MMM, hh:mm tt} - {EndDate:d MMM, hh:mm tt}";

        public string Status
        {
            get
            {
                var now = DateTime.Now;
                if (StartDate > now) return "Upcoming";
                if (EndDate <= now) return "Completed";
                return "Ongoing";
            }
        }
    }
}
