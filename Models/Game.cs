using System;

namespace Games.Models
{
    public class Game
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;           
        public string Studio { get; set; } = string.Empty;          
        public string Genre { get; set; } = string.Empty;           
        public DateTime ReleaseDate { get; set; }                   

        public GameMode Mode { get; set; }                          
        public long CopiesSold { get; set; }                        
    }

    public enum GameMode
    {
        SinglePlayer,       
        MultiPlayer,        
        Both                
    }
}