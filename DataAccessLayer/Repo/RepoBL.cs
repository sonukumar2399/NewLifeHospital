using DataAccessLayer.IRepo;
using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repo
{
    public class RepoBL:IRepository
    {
        public readonly PatientInfoDbContext _db;

        public RepoBL(PatientInfoDbContext db)
        {
            _db = db;
        }

        public bool RegisterForMembership(PatientInfoDetail pObj)
        {
            try
            {
                _db.PatientInfoDetails.Add(pObj);
                _db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool CancelMembership(int registrationId)
        {
            try
            {
                var data = _db.PatientInfoDetails.Find(registrationId);

                if (data != null)
                {
                    _db.PatientInfoDetails.Remove(data);
                    _db.SaveChanges();
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateEmail(int registrationId, string email)
        {
            try
            {
                var data = _db.PatientInfoDetails.Find(registrationId);

                if (data != null)
                {
                    data.EmailID = email;
                    _db.SaveChanges();
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
