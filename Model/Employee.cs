namespace ASPWebAPI.Model
{
    public class Employee
    {
        public int Id { get; set; }
        public string EmployeeNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Designation { get; set; }  // No using here
        public string Status { get; set; }
        public string Address { get; set; }
        public string Description { get; set; } // New field you added
        public string? ProfileImage { get; set; }

    }
}
