namespace FoodRescue.web.Api
{
    public class StoreDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string City { get; set; } = "";
        public string Address { get; set; } = "";
        public bool IsApproved { get; set; }
    }

    // Body for POST and PUT. Rules live in StoreFormViewModel (same as the web form).
    public class StoreInputDto
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string City { get; set; } = "";
        public string Address { get; set; } = "";
    }
}