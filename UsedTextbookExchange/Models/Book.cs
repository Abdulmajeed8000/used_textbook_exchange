namespace UsedTextbookExchange.Models
{
    
    public class Book
    {
        public int Id { get; set; }                     

        public string Title { get; set; } = "";         
        public string? Author { get; set; }             
        public string CourseCode { get; set; } = "";    
        public string Condition { get; set; } = "";     
        public int Price { get; set; }                  

        public string? SellerEmail { get; set; }        
        public string? SellerPhone { get; set; }        
        public string? Notes { get; set; }              
    }
}