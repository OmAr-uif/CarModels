using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarModels.Infrastructure.Dtos
{
    public class ModelsResponseDto
    {
        public int Count { get; set; }
        public List<ModelResultDto> Results { get; set; }

    }
}
