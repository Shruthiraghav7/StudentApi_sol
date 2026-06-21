using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTO_s
{
    public class CreatestudentDto
    {
        [Required]
        public string Name { get; set; }
        [Range(18,60)]
        public int age { get; set; }
        [Required]
        public string Department {  get; set; }

    }
}
