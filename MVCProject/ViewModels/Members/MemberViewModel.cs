namespace MVCProject.ViewModels.Members
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public String Name { get; set; }=default!;
        public String Email { get; set; }= default!;
        public String Phone { get; set; } = default!;
        public String Gender { get; set; } = default!;
    }
}
