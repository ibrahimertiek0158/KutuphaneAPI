using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities.DTOs
{
    public class UserForUpdateDto
    {
        public int Id { get; set; } //Angular tarafında Id sadece okunacak. Güncelleme işlemi için kullanılmayacak.
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime BirthDate { get; set; }
        public int GenderId { get; set; }
        public int EducationLevelId { get; set; }
        public bool Status { get; set; } // Angular tarafında status toggle switch ile gösterilecek.
    }

    //SearchDto kullanıcı verilerini getirmek için kulllanılacak.
    //Kullanıcı verileri geldikten sonra bu dto ile kullanıcı verileri getirilecek.
}
