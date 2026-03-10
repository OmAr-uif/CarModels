using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarModels.Infrastructure.Dtos
{
    public class ModelResultDto
    {
        public int Make_ID { get; set; }
        public string Make_Name { get; set; } 
        public int Model_ID { get; set; }
        public string Model_Name { get; set; }
        public string VehicleTypeName { get; set; }

    }
}
