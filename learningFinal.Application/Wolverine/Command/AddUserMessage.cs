using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learningFinal.Application.Wolverine.Command
{
	public record AddUserMessage(
		string FullName,
		string Email,
		string PhoneNumber,
		string Gender);
	
}
