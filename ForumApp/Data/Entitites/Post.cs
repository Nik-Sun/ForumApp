using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ForumApp.Data.Entitites
{
	public class Post
	{
		[Key]
		public int Id { get; set; }

		public string Title { get; set; }

		public string Content { get; set; }

		
		[ForeignKey(nameof(Content))]
		public int AuthorId { get; set; }

		public User Author { get; set; }
	}
}
