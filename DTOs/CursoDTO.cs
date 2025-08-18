using System.Text.Json.Serialization;

namespace DTOs
{
    public class CursoDTO
    {
        [JsonPropertyName("idCurso")]
        public int IdCurso { get; set; }
        
        [JsonPropertyName("descripcion")]
        public string Descripcion { get; set; }
        
        [JsonPropertyName("idMateria")]
        public int IdMateria { get; set; }
    }
}
