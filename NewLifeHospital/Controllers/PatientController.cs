using DataAccessLayer.IRepo;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace NewLifeHospital.Controllers
{
    public class PatientController : Controller
    {
        public readonly IRepository _repository;

        public PatientController(IRepository repository)
        {
            _repository = repository;
        }

        public IActionResult RegisterForMembership()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegisterForMembership(PatientInfoDetail pObj)
        {
            if (ModelState.IsValid)
            {
                PatientInfoDetail patient = new PatientInfoDetail()
                {
                    PatientName = pObj.PatientName,
                    Age = pObj.Age,
                    Gender = pObj.Gender,
                    BloodGroup = pObj.BloodGroup,
                    ContactNumber = pObj.ContactNumber,
                    EmailID = pObj.EmailID
                };

                bool result = _repository.RegisterForMembership(patient);

                ViewBag.Message = result ? "Registration Successful" : "Registration Failed";
            }

            return View();
        }

        public IActionResult CancelMembership()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CancelMembership(int registrationId)
        {
            bool result = _repository.CancelMembership(registrationId);

            ViewBag.Message = result ? "Membership Cancelled" : "Invalid ID";

            return View();
        }

        public IActionResult UpdateEmail()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UpdateEmail(int registrationId, string email)
        {
            bool result = _repository.UpdateEmail(registrationId, email);

            ViewBag.Message = result ? "Email Updated" : "Update Failed";

            return View();
        }
    }
}
