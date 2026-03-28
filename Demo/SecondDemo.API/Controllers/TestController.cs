using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace SecondDemo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Test";
        }

        [HttpGet]
        public string Get1()
        {
            return "Test1";
        }

        [HttpGet]
        public string Get2()
        {
            return "Test2";
        }
    }
}