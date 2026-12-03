using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TechService.Models
{
    public class RepairTask
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(RepairOrder))]
        public int RepairOrderId { get; set; }

        public RepairOrder RepairOrder { get; set; }

        [Required]
        [MaxLength(100)]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
    }
}
