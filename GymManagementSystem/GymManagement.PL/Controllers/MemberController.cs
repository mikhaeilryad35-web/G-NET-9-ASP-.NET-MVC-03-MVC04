using G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models;
using G_NET_9_ASP_.NET_MVC_03___MVC04.GymManagementSystem.GymManagement.DAL.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_03___MVC04.GymManagementSystem.GymManagement.PL.Controllers
{
    public class MemberController : Controller
    {
        private readonly IUnitOfWork _unit;

        public MemberController(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public IActionResult Index()
        {
            return View(_unit.Members.GetAll());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Member member)
        {
            if (ModelState.IsValid)
            {
                _unit.Members.Add(member);
                _unit.Complete();

                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }
    }
}
