using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace okuletkinliksistem.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık alanı zorunludur.")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        public string Description { get; set; }

        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }

        [Display(Name = "Yer / Konum")]
        public string Location { get; set; }

        [Display(Name = "Kapasite")]
        [Range(1, 1000, ErrorMessage = "Kapasite en az {1} en fazla {2} olabilir.")]
        public int Capacity { get; set; }

        [Display(Name = "Katılımcılar")]
        public List<Participant> Participants { get; set; } = new List<Participant>();
    }
}
