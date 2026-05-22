using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learningFinal.Application.Wolverine.Command
{
	public record AddProductMessage(string Name, string Description, decimal Price, int? categoryId);
}
