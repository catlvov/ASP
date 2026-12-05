using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Academy.Models
{
	[PrimaryKey(nameof(direction),nameof(discipline))]
	public class DisciplinesDirectionRelation
	{
		[Column("direction",TypeName = "TINYINT")]
		[ForeignKey(nameof(Direction))]
		public int direction { get; set; }
		[Column("discipline", TypeName = "SMALLINT")]
		[ForeignKey(nameof(Discipline))]
		public int discipline { get; set; }

		//nav
		public Direction Direction { get; set; }
		public Discipline Discipline { get; set; }


	}
}
