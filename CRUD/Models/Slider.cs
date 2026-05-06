using CRUD.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD.Models
{
    public class Slider:BaseEntity
    {
        [Required(ErrorMessage="Title required..")]
        [
            StringLength(100, ErrorMessage="Title max contains 100 characters.."),
            MinLength(5, ErrorMessage="Title min contains 5 characters..")
            ]
        public string Title { get; set; }


        [Required(ErrorMessage ="Description required..")]
        [
            StringLength(10, ErrorMessage="Desc contains max 10 characters.."),
            MinLength(2, ErrorMessage="Desc contains min 2 characters")
            ]


        public string Description { get; set; }
        public string ImgUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        
    }
}
