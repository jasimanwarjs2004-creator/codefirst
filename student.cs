using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codefirst
{
   /* [Table("Studentstbl")]
   public class student
    {
        [Key]   //applies primary key for student id column    
        [DatabaseGenerated(DatabaseGeneratedOption.None)]        //non identity
        [Column("Sid")]
        public int studentid { get; set; }
        [Column("Sname",TypeName ="varchar")]
        [MaxLength(25,ErrorMessage ="max length is 25 characters")]
        [Required(ErrorMessage ="Please enter student name")]
        public string studentname { get; set; }
        [Column("dateOfBirth",TypeName ="date")]
        public DateTime DOB { get; set; }
       // [Column("phone", TypeName = "varchar")]
        [MinLength(5,ErrorMessage ="min length should be 5 characters")]
        [MaxLength(8,ErrorMessage ="max length should be 8 characters")]
        [RegularExpression("^[0-9]+$",ErrorMessage ="Invalid phone number")]
        public string phone { get; set; }
        [Column("address",TypeName ="varchar")]
        [MaxLength(30, ErrorMessage = "max length should be 30 characters")]
        public string address { get; set; } 

    }*/
    [Table("Studentstbl")]
    public class student
    {
       
        public int studentid { get; set; }
       
        public string studentname { get; set; }

        public DateTime DOB { get; set; }
  
        public string phone { get; set; }
       
        public string address { get; set; }

    }
    public class studentvalidator : AbstractValidator<student>
    {
        public studentvalidator()
        {
            RuleFor(s => s.DOB)
                .LessThan(DateTime.Today)
                .WithMessage("Date of birth must be in past");
            RuleFor(s => s.phone)
                .NotEmpty()
                .WithMessage("Phone number is required")
                .Matches("^[0-9]+$")
                .WithMessage("invalid phone number")
                .Length(5, 8)
                .WithMessage("Invalid length");
        }
    }

}
