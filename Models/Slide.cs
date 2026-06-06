using Bilet15Exam.Models.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Bilet15Exam.Models
{
    public class Slide:Base
    {
        public string Image {  get; set; }

        [MinLength(2,ErrorMessage ="qisadir")]
        [MaxLength(20,ErrorMessage ="uzundur")]
        public string Name { get; set;}


        [MinLength(2, ErrorMessage = "qisadir")]
        [MaxLength(20, ErrorMessage = "uzundur")]
        public string Job {  get; set;}


        [MinLength(2, ErrorMessage = "qisadir")]
        [MaxLength(20, ErrorMessage = "uzundur")]
        public string Description {  get; set;}

    }
}
