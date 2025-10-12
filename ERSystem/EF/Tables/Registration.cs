using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ERSystem.EF.Tables
{
	public class Registration
	{
		[Key]
		public int id {  get; set; }
		[ForeignKey("student")]
		public int s_id { get; set; }
		public virtual Student student { get; set; }
		private string status { get; set; }

		[ForeignKey("events")]
		public List<int> e_id { get; set; }
		public virtual List<Event> events { get; set; }
	}
}