using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yongjy_RecipeExplorer
{
    public class Recipe
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string ImageName { get; set; }
        public required string ImageCredits { get; set; }
    }
}
