namespace Shopping.Application.Service.Users.Queries.GetUsers
{
    public class GetUsersDto
    {
        public long  ID { get; set; }
        public string FulName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}
