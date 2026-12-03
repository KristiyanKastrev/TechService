using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TechService.Models
{
    public class RepairOrder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Device))]
        public int DeviceId { get; set; }

        public Device Device { get; set; }

        [Required]
        [MaxLength(300)]
        public string ReportedProblem { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; }

        public bool IsCompleted { get; set; }

        public ICollection<RepairTask> RepairTasks { get; set; } = new List<RepairTask>();
    }
}
