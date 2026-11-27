using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ForumApp.Data.Entitites
{
	public class User
	{
		[Key]
		public int Id { get; set; }

		[Required]
		[MaxLength(50)]
		public string Username { get; set; }

		[MaxLength(100)]
		public string Email { get; set; }

		public ICollection<Post> Posts { get; set; } = new List<Post>();
	}
}
