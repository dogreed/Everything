using learningFinal.Domain.Model;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learningFinal.Application.Extension
{
	public static class ProductExtension
	{
		public static decimal ApplyDiscount(this Product product)
		{
			return product.Price -(product.Price * 0.10m);
		} 
	}
}
