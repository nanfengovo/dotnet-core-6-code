using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using SecondDemo.API.DTO;

namespace SecondDemo.API.Controllers
{
    [EnableCors("any")]
    //[ApiController]
    [Route("api/[controller]/[action]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Test";
        }

        [HttpPost]
        public string Post([FromBody]TestPostDTO dto)
        {
            return dto.i + dto.name;
        }

        [HttpPut]
        public string Put()
        {
            return "Test2";
        }

        [HttpDelete]
        public string Delete()
        {
            return "Test2";
        }
    }
}