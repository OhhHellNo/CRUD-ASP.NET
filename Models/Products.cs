namespace FinalCrud.Models
{
    public class Products
    {
        public int Id{ get; set; }
        public required string Name { get; set; }
        public  required string  Description { get; set; } 
        public string ? Image {  get; set; }
        public DateTime CreatedAT { get; set; }
        public DateTime UpdatedAT { get; set; }


    }
}
