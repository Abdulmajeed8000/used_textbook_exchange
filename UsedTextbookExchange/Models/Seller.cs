namespace UsedTextbookExchange.Models
{
    
    public class Seller
    {
        public int Id { get; set; }                     

        public string FullName { get; set; } = "";      
        public string Email { get; set; } = "";         
        public string Password { get; set; } = "";      
        public string Major { get; set; } = "";        
        public int Year { get; set; }                   
        public string? Phone { get; set; }
        public string? RememberToken { get; set; }      // secret "remember me" code (null = not remembered)
    }
}